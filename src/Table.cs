using System.Collections.Generic;

namespace Ucu.Poo.Restaurant
{
    /// <summary>
    /// Representa una mesa en el restaurante.
    /// </summary>
    public class Table
    {
        private List<Dish> order = new List<Dish>();
        public int Number { get; }

        public bool IsOccupied { get; private set; }

        public Table(int number)
        {
            this.Number = number;
        }

        public void Ocupy()
        {
            this.IsOccupied = true;
        }

        public void Free()
        {
            this.IsOccupied = false;
            order.Clear();
        }

        public void AddToOrder(Dish dish)
        {
            order.Add(dish);
        }
        
        public bool HasOrders()
        {
            return this.order.Count > 0;
        }
    }
}