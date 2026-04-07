using System.Collections.ObjectModel;

namespace WPFEFC;

public class Category
{
    public int CategoryID { get; set; }
    public string Name { get; set; }

    public virtual ICollection<Product> Products { get; private set; } =
        new ObservableCollection<Product>();
}