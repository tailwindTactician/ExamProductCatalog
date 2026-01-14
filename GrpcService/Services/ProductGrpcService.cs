using Grpc.Core;
using AutoMapper;
using Application.Interfaces;
using Application.DTOs;
using GrpcService.Protos;
using ProductService = GrpcService.Protos.ProductService;

namespace GrpcService.Services
{
    public class ProductGrpcService : ProductService.ProductServiceBase
    {
        private readonly IProductService _productService;
        private readonly IMapper _mapper;

        public ProductGrpcService(IProductService productService, IMapper mapper)
        {
            _productService = productService;
            _mapper = mapper;
        }

        public override async Task<ProductListResponse> GetAllProducts(
            EmptyRequest request,
            ServerCallContext context)
        {
            var dtos = await _productService.GetAllAsync();

            var response = new ProductListResponse();
            response.Products.AddRange(
                dtos.Select(d => _mapper.Map<ProductResponse>(d))
            );

            return response;
        }

        public override async Task<ProductResponse> GetProductById(
            ProductIdRequest request,
            ServerCallContext context)
        {
            var dto = await _productService.GetByIdAsync(request.Id);

            if (dto == null)
            {
                throw new RpcException(
                    new Status(StatusCode.NotFound, "Product not found")
                );
            }

            return _mapper.Map<ProductResponse>(dto);
        }

        public override async Task<ProductResponse> CreateProduct(
            ProductRequest request,
            ServerCallContext context)
        {
            var dto = _mapper.Map<ProductDto>(request);
            var created = await _productService.CreateAsync(dto);

            return _mapper.Map<ProductResponse>(created);
        }

        public override async Task<ProductResponse> UpdateProduct(
            ProductRequest request,
            ServerCallContext context)
        {
            var dto = _mapper.Map<ProductDto>(request);
            var updated = await _productService.UpdateAsync(dto);

            if (updated == null)
            {
                throw new RpcException(
                    new Status(StatusCode.NotFound, "Product not found")
                );
            }

            return _mapper.Map<ProductResponse>(updated);
        }

        public override async Task<DeleteResponse> DeleteProduct(
            ProductIdRequest request,
            ServerCallContext context)
        {
            var result = await _productService.DeleteAsync(request.Id);

            if (!result)
            {
                throw new RpcException(
                    new Status(StatusCode.NotFound, "Product not found")
                );
            }

            return new DeleteResponse { Success = true };
        }
    }
}
