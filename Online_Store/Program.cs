using System;
using System.Collections.Generic;

namespace Online_Store
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Good iPhone12 = new Good("IPhone 12");
            Good iPhone11 = new Good("IPhone 11");

            Warehouse warehouse = new Warehouse();

            Shop shop = new Shop(warehouse);

            warehouse.Deliver(iPhone12, 10);
            warehouse.Deliver(iPhone11, 1);

            warehouse.ShowProducts(); //Вывод всех товаров на складе с их остатком

            Cart cart = shop.GetCart();
            cart.TryAdd(iPhone12, 4);
            cart.TryAdd(iPhone11, 3); //при такой ситуации возникает ошибка так, как нет нужного количества товара на складе

            cart.ShowContents();//Вывод всех товаров в корзине

            Console.WriteLine(cart.Order().Paylink);

            cart.TryAdd(iPhone12, 9); //Ошибка, после заказа со склада убираются заказанные товары
        }
    }

    class Shop
    {
        public IStorage _storage;
        private Cart _cart;

        public string Paylink { get; private set; } = "Ссылка для оплаты";

        public Shop(Warehouse warehouse)
        {
            _storage = warehouse;
            _cart = new Cart(this);

            _cart.PurchaseCompleted += warehouse.RemoveGoods;
        }

        public Cart GetCart()
        {
            return _cart;
        }
    }

    class Good
    {
        public string Name { get; private set; }

        public Good(string name)
        {
            Name = name;
        }
    }

    interface IStorage
    {
        int GetStock(Good good);
    }

    class Warehouse : IStorage
    {
        private readonly Dictionary<Good, int> _goods = new Dictionary<Good, int>();

        public void Deliver(Good good, int count)
        {
            if (good != null && count > 0)
            {
                if (_goods.ContainsKey(good))
                {
                    _goods[good] += count;
                }
                else
                {
                    _goods.Add(good, count);
                }
            }
        }

        public void ShowProducts()
        {
            if (_goods.Count == 0)
            {
                Console.WriteLine("Склад пуст.");
                return;
            }

            Console.WriteLine("Товары на складе:");

            foreach (KeyValuePair<Good, int> item in _goods)
            {
                Console.WriteLine($"{item.Key.Name} — количество: {item.Value}");
            }
        }

        public int GetStock(Good good)
        {
            if (good != null && _goods.ContainsKey(good))
            {
                return _goods[good];
            }

            return 0;
        }

        public void RemoveGoods(Dictionary<Good, int> goods)    
        {
            if (goods == null || goods.Count == 0)
            {
                return;
            }

            foreach (KeyValuePair<Good, int> item in goods)
            {
                if (item.Key == null || item.Value <= 0)
                {
                    continue;
                }

                if (_goods.ContainsKey(item.Key))
                {
                    _goods[item.Key] -= item.Value;

                    if (_goods[item.Key] <= 0)
                    {
                        _goods.Remove(item.Key);
                    }
                }
            }
        }
    }

    class Cart
    {
        private readonly Dictionary<Good, int> _goods = new Dictionary<Good, int>();
        private Shop _shop;

        public event Action<Dictionary<Good, int>> PurchaseCompleted;

        public Cart(Shop shop)
        {
            _shop = shop;
        }

        public void TryAdd(Good good, int count)
        {
            if (good != null && count > 0)
            {
                if (_shop._storage.GetStock(good) >= count)
                {
                    if (_goods.ContainsKey(good))
                    {
                        _goods[good] += count;
                    }
                    else
                    {
                        _goods.Add(good, count);
                    }
                }
                else
                {
                    Console.WriteLine($"На остатках лишь {_shop._storage.GetStock(good)} товара {good.Name}");
                }
            }
        }

        public void ShowContents()
        {
            if (_goods.Count == 0)
            {
                Console.WriteLine("Карзина пуста");
                return;
            }

            Console.WriteLine("Товары в корзине:");

            foreach (KeyValuePair<Good, int> item in _goods)
            {
                Console.WriteLine($"{item.Key.Name} — количество: {item.Value}");
            }
        }

        public Shop Order()
        {
            PurchaseCompleted?.Invoke(_goods);
            return _shop;
        }
    }
}
