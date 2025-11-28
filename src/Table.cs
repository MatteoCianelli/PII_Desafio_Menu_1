using System.Collections.Generic;

namespace Ucu.Poo.Restaurant
{
    /// <summary>
    /// Representa una mesa en el restaurante.
    /// </summary>
    public class Table
    {
        private List<Dish> order = new List<Dish>();
        public int Number { get; private set; }

        public bool IsOccupied { get; private set; }

        public Table(int number)
        {
            this.Number = number;
        }

        public void Ocupy()
        {
            IsOccupied = true;
        }

        public void Free()
        {
            IsOccupied = false;
            order.Clear();
        }

        public void AddToOrder(Dish dish)
        {
            order.Add(dish);
        }
        
        public bool HasOrders()
        {
            return order.Count > 0;
        }
    }
}