using Application.DTOs;
using Application.Interfaces;
using Application.Services;
using AutoMapper;
using Domain.Entities;
using Moq;
using Xunit;

namespace Tests;

public class ProductAppServiceTests
{
    private readonly ProductService _service;
    private readonly Mock<IProductRepository> _repoMock = new();

    public ProductAppServiceTests()
    {
        
        var config = new MapperConfiguration(cfg => 
        {
            cfg.CreateMap<Product, ProductDto>().ReverseMap();
        });
        var mapper = config.CreateMapper();

        
        _service = new ProductService(_repoMock.Object, mapper);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsProducts()
    {
        
        _repoMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<Product> { new Product { Id = 1, Name = "Test" } });

        
        var result = await _service.GetAllAsync();
        
        Assert.Single(result);
        Assert.Equal("Test", result[0].Name);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsProduct()
    {
        _repoMock.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(new Product { Id = 1, Name = "TestById" });

        
        var result = await _service.GetByIdAsync(1);
        
        Assert.NotNull(result);
        Assert.Equal("TestById", result.Name);
    }

    [Fact]
    public async Task CreateAsync_CreatesProduct()
    {
        var dto = new ProductDto { Name = "NewProduct" };
        _repoMock.Setup(r => r.AddAsync(It.IsAny<Product>()))
            .ReturnsAsync((Product p) => { p.Id = 10; return p; });

        
        var result = await _service.CreateAsync(dto);

      
        Assert.NotNull(result);
        Assert.Equal(10, result.Id);
        Assert.Equal("NewProduct", result.Name);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesProduct()
    {
        var dto = new ProductDto { Id = 1, Name = "UpdatedProduct" };
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Product>()))
            .ReturnsAsync((Product p) => p);
        
        var result = await _service.UpdateAsync(dto);

       
        Assert.NotNull(result);
        Assert.Equal("UpdatedProduct", result.Name);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsTrue()
    {
        _repoMock.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);
        
        var result = await _service.DeleteAsync(1);
        
        Assert.True(result);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenNotFound()
    {
        _repoMock.Setup(r => r.DeleteAsync(999)).ReturnsAsync(false);
        
        var result = await _service.DeleteAsync(999);
        
        Assert.False(result);
    }
}