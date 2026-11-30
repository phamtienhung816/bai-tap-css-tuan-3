using System.Text.Json;
namespace _31241025521_PhamTienHung.Extension;

public static class SessionExtensions {
    public static Dictionary<int,int> ReadCart(this ISession session) =>
        JsonSerializer.Deserialize<Dictionary<int,int>>(session.GetString("Cart") ?? "{}") ?? [];
    public static void SaveCart(this ISession session, Dictionary<int,int> cart) {
        session.SetString("Cart",JsonSerializer.Serialize(cart));
        session.Remove("CheckoutKey");
    }
}