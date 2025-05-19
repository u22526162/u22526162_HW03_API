using u22526162_HW03_API.Models;

namespace u22526162_HW03_API.Models
{
    public class Brand : BaseEntity
    {
        public int BrandId { get; set; }
        public virtual ICollection<Product> Products { get; set; }
    }
}
