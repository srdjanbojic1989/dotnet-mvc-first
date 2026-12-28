namespace DotnetMvcFirst.ViewModels.Products;

public class ProductIndexViewModel
{
    public IReadOnlyList<ProductListItemViewModel> Products { get; set; } = [];

    public bool CanCreate { get; set; }
}
