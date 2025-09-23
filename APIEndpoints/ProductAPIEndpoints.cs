
using BusinessLogicLayer.DTO;
using BusinessLogicLayer.ServiceContracts;
using DataAccessLayer.RepositoryContracts;
using FluentValidation;
using FluentValidation.Results;

namespace eCommerceSolution.ProductsService.APIEndpoints
{
    public static class ProductAPIEndpoints
    {
        public static IEndpointRouteBuilder MapProductAPIEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapGet("/api/products", async (IProductsService productsService) =>
            {
                List<ProductResponse?> products = await productsService.GetProducts();
                return Results.Ok(products);
            });


            app.MapGet("/api/products/search/product-id/{ProductID:guid}", async (Guid ProductID, IProductsService productsService) =>
            {
                //await Task.Delay(10000)
                //throw new NotImplementedException("This is a test argument null exception");
                ProductResponse? product = await productsService.GetProductByCondition(temp => temp.ProductID == ProductID);
                if (product == null)
                {
                    return Results.NotFound();
                }
                return Results.Ok(product);
            });


            app.MapGet("/api/products/search/{SearchString}", async (string SearchString, IProductsService productsService) =>
            {
                List<ProductResponse?> productsByProductName = await productsService.GetProductsByCondition(temp=>temp.ProductName!= null && temp.ProductName.Contains(
                    SearchString,StringComparison.OrdinalIgnoreCase));


                List<ProductResponse?> productsByCategory = await productsService.GetProductsByCondition(temp => temp.Category != null && temp.Category.Contains(
                    SearchString, StringComparison.OrdinalIgnoreCase));

                var products = productsByProductName.Union(productsByCategory);
                if (products == null)
                {
                    return Results.NotFound();
                }
                return Results.Ok(products);
            });


            app.MapPost("/api/products", async (IProductsService productsService, IValidator<ProductAddRequest> productAddRequestValidator, ProductAddRequest productAddRequest) =>
            {
                if (productAddRequest == null)
                {
                    return Results.BadRequest();
                }
                ValidationResult validationResult = await productAddRequestValidator.ValidateAsync(productAddRequest);

                if (!validationResult.IsValid)
                {
                    Dictionary<string, string[]> errors = validationResult.Errors.GroupBy(error => error.PropertyName).ToDictionary(
                        g => g.Key,
                        g => g.Select(error => error.ErrorMessage).ToArray()
                        );
                    return Results.ValidationProblem(errors);

                }


                ProductResponse? addedProductResponse = await productsService.AddProduct(productAddRequest);

                if (addedProductResponse == null)
                {
                    return Results.Problem("Error Adding Product!");
                }
                return Results.Created($"/api/products/search/product-id/{addedProductResponse.ProductID}", addedProductResponse);
            });



            app.MapPut("/api/products", async (IProductsService productsService, IValidator<ProductUpdateRequest> productUpdateRequestValidator, ProductUpdateRequest productUpdateRequest) =>
            {
                if (productUpdateRequest == null)
                {
                    return Results.BadRequest();
                }
                ValidationResult validationResult = await productUpdateRequestValidator.ValidateAsync(productUpdateRequest);

                if (!validationResult.IsValid)
                {
                    Dictionary<string, string[]> errors = validationResult.Errors.GroupBy(error => error.PropertyName).ToDictionary(
                        g => g.Key,
                        g => g.Select(error => error.ErrorMessage).ToArray()
                        );
                    return Results.ValidationProblem(errors);

                }


                ProductResponse? updatedProductResponse = await productsService.UpdateProduct(productUpdateRequest);

                if (updatedProductResponse == null)
                {
                    return Results.Problem("Error updating Product!");
                }
                return Results.Ok( updatedProductResponse);
            });


            app.MapDelete("/api/products/{ProductID:guid}", async (IProductsService productsService, Guid ProductID) =>
            {
                if (ProductID == null|| ProductID==Guid.Empty)
                {
                    return Results.BadRequest();
                }
             

                bool isDeleted = await productsService.DeleteProduct(ProductID);

                if (isDeleted == false)
                {
                    return Results.Problem("Error deleting Product!");
                }
                return Results.Ok(true);
            });




            return app;
        }
    }
}
