using System;
using System.Collections.Generic;
using System.Text;

namespace Starbucks.Domain
{
    public class Ingredients : BaseEntity
    {
        public required string Name { get; set; }
        public ICollection<Coffe> Coffes { get; set; } = [];
        public ICollection<CoffeIngredient> CoffeIngredients { get; set; }
    }
}
