namespace DummyJson.Client.Endpoints;

/// <summary>All DummyJSON routes in one place, relative to the configured base URL.</summary>
public static class ApiRoutes
{
    public static class Auth
    {
        public const string Login = "auth/login";
        public const string CurrentUser = "auth/me";
    }

    public static class Users
    {
        public const string All = "users";
        public const string Filter = "users/filter";
        public const string Add = "users/add";
    }

    public static class Products
    {
        public const string All = "products";
        public const string Search = "products/search";

        public static string ById(int id) => $"products/{id}";
    }

    public static class Carts
    {
        public const string Add = "carts/add";

        public static string ById(int id) => $"carts/{id}";

        public static string ByUser(int userId) => $"carts/user/{userId}";
    }
}
