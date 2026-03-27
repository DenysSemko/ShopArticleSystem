using System.Text.Json;

namespace ShopArticleSystem.SharedKernel;

public static class SerializerOptions
{
    public static JsonSerializerOptions Intended =>
        new() { WriteIndented = true, PropertyNameCaseInsensitive = true };
    
    public static JsonSerializerOptions NonIntended =>
        new() { WriteIndented = false, PropertyNameCaseInsensitive = true };
}