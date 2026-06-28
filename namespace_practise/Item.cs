using System;
using System.Collections.Generic;
using System.Text;

enum Category
{
    Electronics = 1,
    Furniture,
    Food
}

namespace namespace_practise
{
    internal class Item
    {
        private string name;
        private int number;
        private int price;
        private Category category;

        public Item(string? name, int number, int price, Category category)
        {
            this.name = !string.IsNullOrWhiteSpace(name) ? name : "Не названий товар";
            this.number = number < 0 ? 0 : number;
            this.price = price < 0 ? 0 : price;
            this.category = category;
        }

        public string getName() { return name; }
        public int getNumber() { return number; }
        public int getPrice() { return price; }
        public Category getCategory() { return category; }
        public void setName(string name) { this.name = name; }
        public void setNumber(int number) { this.number = number; }
        public void setPrice(int price) { this.price = price; }
        public void setCategory(Category category) { this.category = category; }
    }
}
