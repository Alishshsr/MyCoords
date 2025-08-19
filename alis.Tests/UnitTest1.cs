using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
using alis.Controllers;
using alis.Application.Services;
using alis.Data;
using alis.Dtos;
using alis.Models;
using System.IO;
using Microsoft.Extensions.Configuration;

namespace alis.Tests
{
    public class UnitTest1
    {
        // AccContr тесты

        [Fact]
        public async Task AccController_RegisterAndLogin_Works()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase("AccDb1")
                .Options;

            using var context = new ApplicationDbContext(options);


            var inMemorySettings = new Dictionary<string, string>
            {
                ["Jwt:Key"] = "thisis16byteskey" 
            };
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();

            var service = new AccService(context, configuration);
            var controller = new AccController(service);

            var newUser = new User { Username = "testuser", Email = "test@mail.com", Password = "123456" };

            //  Register
            var registerResult = await controller.Register(newUser) as OkObjectResult;
            Assert.NotNull(registerResult);
            Assert.IsType<User>(registerResult.Value);
            var createdUser = (User)registerResult.Value;
            Assert.Equal("testuser", createdUser.Username);

            // Login
            var loginResult = await controller.Login("test@mail.com", "123456") as OkObjectResult;
            Assert.NotNull(loginResult);
        }

        [Fact]
        public async Task AccController_UpdateAndGet_Works()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase("AccDb2")
                .Options;

            using var context = new ApplicationDbContext(options);
            var config = new Mock<Microsoft.Extensions.Configuration.IConfiguration>();
            config.Setup(c => c["Jwt:Key"]).Returns("thisis16byteskey");

            var service = new AccService(context, config.Object);
            var controller = new AccController(service);

            var user = new User { Username = "user1", Email = "a@mail.com", Password = "123456" };
            await service.RegisterAsync(user);

            var updateResult = await controller.Update(user.Id, "b@mail.com") as OkObjectResult;
            Assert.NotNull(updateResult);

            var getResult = await controller.Get(user.Id) as OkObjectResult;
            Assert.NotNull(getResult);
            var fetchedUser = (User)getResult.Value;
            Assert.Equal("b@mail.com", fetchedUser.Email);
        }


    
        [Fact]
        public async Task CoordsController_AddAndGetAll_Works()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase("CoordsDb1")
                .Options;

            using var context = new ApplicationDbContext(options);
            var service = new CoordsService(context);
            var controller = new CoordsController(service);

            var dto = new CoordsDto { Latitude = 51.1, Longitude = 71.2, Accuracy = 10 };

            // Add
            var addResult = await controller.Add(dto) as OkObjectResult;
            Assert.NotNull(addResult);

            // GetAll
            var getAllResult = await controller.GetAll() as OkObjectResult;
            Assert.NotNull(getAllResult);
            var list = getAllResult.Value as IEnumerable<object>;
            Assert.NotNull(list);
            Assert.Single(list);
        }

        [Fact]
        public async Task CoordsController_GetInBoundingBox_Works()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase("CoordsDb2")
                .Options;

            using var context = new ApplicationDbContext(options);
            var service = new CoordsService(context);
            var controller = new CoordsController(service);
//добавлеие двух точек
            await service.AddAsync(new CoordsDto { Latitude = 51.0, Longitude = 71.0, Accuracy = 5 });
            await service.AddAsync(new CoordsDto { Latitude = 52.0, Longitude = 72.0, Accuracy = 5 });

            var result = await controller.GetInBoundingBox(50, 70, 52, 72) as OkObjectResult;
            Assert.NotNull(result);
            var list = result.Value as IEnumerable<object>;
            Assert.Single(list); 
        }

        [Fact]
        public async Task CoordsController_ImportExcel_EmptyFile_ReturnsBadRequest()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase("CoordsDbEmptyFile")
                .Options;

            using var context = new ApplicationDbContext(options);
            var service = new CoordsService(context);
            var controller = new CoordsController(service);

            var emptyStream = new MemoryStream();
            var file = new FormFile(emptyStream, 0, 0, "File", "empty.xlsx");
            var dto = new ExcelUploadDto { File = file };

            var result = await controller.ImportExcel(dto) as BadRequestObjectResult;

            Assert.NotNull(result);
            Assert.Equal("Файл не выбран", result.Value);
        }
    }
}