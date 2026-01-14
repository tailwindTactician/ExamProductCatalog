using Grpc.Net.Client;
using GrpcService.Protos;
using ProductService = GrpcService.Protos.ProductService;


using var channel = GrpcChannel.ForAddress("https://localhost:5001");

        var client = new ProductService.ProductServiceClient(channel);


        var created = await client.CreateProductAsync(new ProductRequest
        {
            Name = "Laptop",
            Description = "Gaming laptop",
            Price = 1500,
            StockQuantity = 10
        });

        Console.WriteLine($"Created: {created.Id} - {created.Name}");
        
        var all = await client.GetAllProductsAsync(new EmptyRequest());
        Console.WriteLine("All products:");
        foreach (var p in all.Products)
        {
            Console.WriteLine($"{p.Id} | {p.Name} | {p.Price}");
        }

        var one = await client.GetProductByIdAsync(new ProductIdRequest
        {
            Id = created.Id
        });

        Console.WriteLine($"By id: {one.Name}");


        var updated = await client.UpdateProductAsync(new ProductRequest
        {
            Id = created.Id,
            Name = "Updated Laptop",
            Description = "Updated desc",
            Price = 1700,
            StockQuantity = 5
        });product

        Console.WriteLine($"Updated: {updated.Name}");


        var deleted = await client.DeleteProductAsync(new ProductIdRequest
        {
            Id = created.Id
        });

        Console.WriteLine($"Deleted: {deleted.Success}");
    