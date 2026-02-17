using Autos.Api.Controllers;
using Autos.Api.Dtos;
using Autos.Api.Dtos.Input;
using Autos.Api.Dtos.Output;
using Autos.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace Autos.ApiTests.Controllers
{
    public class MarcasAutosControllerTest
    {
        private readonly Mock<IMarcasAutosService> _mockService;
        private readonly MarcasAutosController _controller;

        public MarcasAutosControllerTest()
        {
            _mockService = new Mock<IMarcasAutosService>();
            _controller = new MarcasAutosController(_mockService.Object);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsOkResult()
        {
            // Arrange
            var response = BaseResponse<IEnumerable<MarcaAutoOutputDTO>>.CreateSuccessResponse(
                new List<MarcaAutoOutputDTO>(), "Marcas de autos obtenidas con éxito", 200);
            _mockService.Setup(s => s.GetAllAsync()).ReturnsAsync(response);

            // Act
            var result = await _controller.GetAllAsync();

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, objectResult.StatusCode);
            var value = Assert.IsType<BaseResponse<IEnumerable<MarcaAutoOutputDTO>>>(objectResult.Value);
            Assert.True(value.Success);
            Assert.Equal(200, value.StatusCode);
            Assert.Empty(value.Response);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsNotFound_WhenMarcaDoesNotExist()
        {
            // Arrange
            var response = BaseResponse<MarcaAutoOutputDTO>.CreateErrorResponse("Marca de auto no encontrada", 404);
            _mockService.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(response);

            // Act
            var result = await _controller.GetByIdAsync(1);

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(404, objectResult.StatusCode);
            var value = Assert.IsType<BaseResponse<MarcaAutoOutputDTO>>(objectResult.Value);
            Assert.False(value.Success);
            Assert.Equal(404, value.StatusCode);
            Assert.Equal("Marca de auto no encontrada", value.Message);
        }

        [Fact]
        public async Task AddAsync_ReturnsCreated_WhenSuccessful()
        {
            // Arrange
            var dto = new MarcasAutoInputDTO { Name = "Mazda", Description = "Auto" };
            var response = BaseResponse<string>.CreateSuccessResponse("Marca de auto agregada con éxito", "Marca de auto agregada con éxito", 201);
            _mockService.Setup(s => s.AddAsync(dto)).ReturnsAsync(response);

            // Act
            var result = await _controller.AddAsync(dto);

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(201, objectResult.StatusCode);
            var value = Assert.IsType<BaseResponse<string>>(objectResult.Value);
            Assert.True(value.Success);
            Assert.Equal(201, value.StatusCode);
            // Verify service was called with an object having the same properties
            _mockService.Verify(s => s.AddAsync(It.Is<MarcasAutoInputDTO>(m => m.Name == dto.Name && m.Description == dto.Description)), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ReturnsOk_WhenSuccessful()
        {
            // Arrange
            var dto = new MarcasAutoInputDTO { Name = "Mazda Updated", Description = "Auto" };
            var response = BaseResponse<string>.CreateSuccessResponse("Marca de auto actualizada con éxito", "Marca de auto actualizada con éxito", 200);
            _mockService.Setup(s => s.UpdateAsync(1, dto)).ReturnsAsync(response);

            // Act
            var result = await _controller.UpdateAsync(1, dto);

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, objectResult.StatusCode);
            var value = Assert.IsType<BaseResponse<string>>(objectResult.Value);
            Assert.True(value.Success);
            Assert.Equal(200, value.StatusCode);
            _mockService.Verify(s => s.UpdateAsync(1, It.Is<MarcasAutoInputDTO>(m => m.Name == dto.Name && m.Description == dto.Description)), Times.Once);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsOk_WhenMarcaExists()
        {
            // Arrange
            var marca = new MarcaAutoOutputDTO { Name = "Toyota", Description = "Auto", IsActive = true };
            var response = BaseResponse<MarcaAutoOutputDTO>.CreateSuccessResponse(marca, "Marca de auto obtenida con éxito", 200);
            _mockService.Setup(s => s.GetByIdAsync(2)).ReturnsAsync(response);

            // Act
            var result = await _controller.GetByIdAsync(2);

            // Assert
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, objectResult.StatusCode);
            var value = Assert.IsType<BaseResponse<MarcaAutoOutputDTO>>(objectResult.Value);
            Assert.True(value.Success);
            Assert.Equal("Toyota", value.Response?.Name);
        }
    }
}
