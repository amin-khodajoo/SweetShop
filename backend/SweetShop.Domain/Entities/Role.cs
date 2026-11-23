using SweetShop.Domain.Entities;

namespace SweetShop.Domain.Entities;
public class Role: BaseEntity
{
    public string Name { get; set; }
    public ICollection<User> Users { get; set; }
}
