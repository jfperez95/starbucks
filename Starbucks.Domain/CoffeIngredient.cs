using System;
using System.Collections.Generic;
using System.Text;

namespace Starbucks.Domain
{
    public class CoffeIngredient
    {
        public Guid IngredientId { get; set; }
        public Guid CoffeId { get; set; }
    }
}
