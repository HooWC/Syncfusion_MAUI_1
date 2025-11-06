using System.Collections.ObjectModel;

namespace Syncfusion_MAUI_2;

public partial class ProductCategory : ContentPage
{
	public ProductCategory()
	{
        InitializeComponent();
    }
}

public class ListCategoryInfo
{
    public string? CategoryName { get; set; }
    public string? CategoryDescription { get; set; }
    public string? CategoryImage { get; set; }
}

public class CategoryRepository
{
    public CategoryRepository(){}

    internal ObservableCollection<ListCategoryInfo> GetListCategories()
    {
        var listCategoryInfo = new ObservableCollection<ListCategoryInfo>();
        var categories = new[]
        {
            new
            {
                CategoryName = "Fashion",
                Description = "Buy Footwear, Clothing and Fashion Accessories online for Men, Women and kids.",
                CategoryImage = ""
            },
            new
            {
                CategoryName = "Books",
                Description = "Buy Footwear, Clothing and Fashion Accessories online for Men, Women and kids.",
                CategoryImage = ""
            },
            new
            {
                CategoryName = "Electronics",
                Description = "Buy Footwear, Clothing and Fashion Accessories online for Men, Women and kids.",
                CategoryImage = ""
            },
            new
            {
                CategoryName = "Luggage",
                Description = "Buy Footwear, Clothing and Fashion Accessories online for Men, Women and kids.",
                CategoryImage = ""
            },
            new
            {
                CategoryName = "Toys",
                Description = "Buy Footwear, Clothing and Fashion Accessories online for Men, Women and kids.",
                CategoryImage = ""
            },
            new
            {
                CategoryName = "Watches",
                Description = "Buy Footwear, Clothing and Fashion Accessories online for Men, Women and kids.",
                CategoryImage = ""
            },
            new
            {
                CategoryName = "Fashion",
                Description = "Buy Footwear, Clothing and Fashion Accessories online for Men, Women and kids.",
                CategoryImage = ""
            },
            new
            {
                CategoryName = "Books",
                Description = "Buy Footwear, Clothing and Fashion Accessories online for Men, Women and kids.",
                CategoryImage = ""
            },
            new
            {
                CategoryName = "Electronics",
                Description = "Buy Footwear, Clothing and Fashion Accessories online for Men, Women and kids.",
                CategoryImage = ""
            },
            new
            {
                CategoryName = "Luggage",
                Description = "Buy Footwear, Clothing and Fashion Accessories online for Men, Women and kids.",
                CategoryImage = ""
            },
            new
            {
                CategoryName = "Toys",
                Description = "Buy Footwear, Clothing and Fashion Accessories online for Men, Women and kids.",
                CategoryImage = ""
            },
            new
            {
                CategoryName = "Watches",
                Description = "Buy Footwear, Clothing and Fashion Accessories online for Men, Women and kids.",
                CategoryImage = ""
            },
        };

        for(int i = 0; i < categories.Length; i++)
        {
            var info = new ListCategoryInfo()
            {
                CategoryName = categories[i].CategoryName,
                CategoryDescription = categories[i].Description,
                CategoryImage = categories[i].CategoryImage,
            };
            listCategoryInfo.Add(info);
        }

        return listCategoryInfo;
    }
}

public class LinearLayoutViewModel
{
    public LinearLayoutViewModel()
    {
        GenerateSource();
    }

    public ObservableCollection<ListCategoryInfo> ListCategoryDetails { get; set; }
    private void GenerateSource()
    {
        CategoryRepository categoryRepository = new CategoryRepository();
        ListCategoryDetails = categoryRepository.GetListCategories();
    }
}