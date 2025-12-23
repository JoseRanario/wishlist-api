using WishlistApi.Models;

namespace WishlistApi.Data
{
    public static class WishlistStore
    {
        public static List<WishlistItem> Items = new();
        public static int NextId = 1;
    }
}
