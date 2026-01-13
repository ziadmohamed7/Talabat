using System.Text;
using Talabat.Core.Entities;

namespace Talabat.Core.Specifications.ProductSpecs
{
    public class ProductWithCategoryAndBrandSpecifications : BaseSpecifications<Product>
    {
        public ProductWithCategoryAndBrandSpecifications(ProductSpecificationParams specParams):base(p =>
            (string.IsNullOrEmpty(specParams.Search) || p.Name.ToLower().Contains(specParams.Search))&&
            (!specParams.BrandId.HasValue || p.BrandId == specParams.BrandId.Value) &&
            (!specParams.CategoryId.HasValue || p.CategoryId == specParams.CategoryId.Value)
        )
        {
            ApplyInclouds();
            
            if (!string.IsNullOrEmpty(specParams.Sort))
            {
                switch (specParams.Sort)
                {
                    case "price":
                        ApplyOrderBy(P => P.Price);
                        break;
                    case "priceDesc":
                        ApplyOrderByDesc(P => P.Price);
                        break;

                    default: ApplyOrderBy(P => P.Name);
                        break;
                }
            }
            
            else ApplyOrderBy(P=>P.Name);
            
            ApplyPagination(((specParams.PageSize * specParams.PageIndex) - specParams.PageSize) ,specParams.PageSize );
        }

        public ProductWithCategoryAndBrandSpecifications(int id):base(p => p.Id ==id)
        {
            ApplyInclouds();
        }
        
        private void ApplyInclouds()
        {
            Includes.Add(p=>p.Brand);
            Includes.Add(p=>p.Category);
        }
    
    }
}
