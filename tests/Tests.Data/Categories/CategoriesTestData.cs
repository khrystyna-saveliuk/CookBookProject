using Domain.Categories;

namespace Tests.Data.Categories;

public static class CategoriesTestData
{
    public static Category FirstTestCategory() => Category.New(CategoryId.New(), "Сніданок");
    public static Category SecondTestCategory() => Category.New(CategoryId.New(), "Вечеря");
    public static Category ThirdTestCategory() => Category.New(CategoryId.New(), "Десерт");
}