using Talabat.Core.Entities;

namespace Talabat.Core.Specifications.ProductSpecs;

public class ProductsForFiltrationWithCountSpecification : BaseSpecifications<Product>
{
    public ProductsForFiltrationWithCountSpecification(ProductSpecificationParams specParams):base(
            p =>
                (string.IsNullOrEmpty(specParams.Search) || p.Name.ToLower().Contains(specParams.Search))&&
                (!specParams.BrandId.HasValue || p.BrandId == specParams.BrandId.Value) &&
                (!specParams.CategoryId.HasValue || p.CategoryId == specParams.CategoryId.Value))
    {
        
    }
}