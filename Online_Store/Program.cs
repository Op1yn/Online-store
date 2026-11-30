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

            Cart cart = shop.CreateCard();
            cart.TryAdd(iPhone12, 4);
            cart.TryAdd(iPhone11, 3); //при такой ситуации возникает ошибка так, как нет нужного количества товара на складе

            cart.ShowContents();//Вывод всех товаров в корзине

            Console.WriteLine(cart.Order().Paylink);

            cart.TryAdd(iPhone12, 9); //Ошибка, после заказа со склада убираются заказанные товары
        }
    }

    interface ITransactable
    {
        string Paylink { get; }
    }

    class Shop : ITransactable
    {
        public IStorage _storage;

        public string Paylink { get; private set; } = "Ссылка для оплаты";

        public Shop(Warehouse warehouse)
        {
            _storage = warehouse;

        }

        public Cart CreateCard()
        {
            return new Cart(_storage, this);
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

        void RemoveGoods(Dictionary<Good, int> goods);
    }

    class Warehouse : IStorage
    {
        private readonly Dictionary<Good, int> _goods = new Dictionary<Good, int>();

        public void Deliver(Good good, int count)
        {
            if (good == null)
            {
                throw new ArgumentNullException(nameof(good), "Товар не может быть null.");
            }

            if (count <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count), count, "Количество должно быть больше нуля.");
            }

            if (_goods.ContainsKey(good))
            {
                _goods[good] += count;
            }
            else
            {
                _goods.Add(good, count);
            }
        }

        public void ShowProducts()
        {
            if (_goods.Count == 0)
            {
                throw new InvalidOperationException("Склад пуст.");
            }

            Console.WriteLine("Товары на складе:");

            foreach (KeyValuePair<Good, int> item in _goods)
            {
                Console.WriteLine($"{item.Key.Name} — количество: {item.Value}");
            }
        }

        public int GetStock(Good good)
        {
            if (good == null)
            {
                throw new ArgumentNullException(nameof(good), "Товар не может быть null.");
            }

            if (_goods.ContainsKey(good) == false)
            {
                throw new KeyNotFoundException("Товар не найден на складе.");
            }

            return _goods[good];
        }

        public void RemoveGoods(Dictionary<Good, int> goods)
        {
            if (goods == null)
            {
                throw new ArgumentNullException(nameof(goods), "Словарь товаров не может быть null.");
            }

            if (goods.Count == 0)
            {
                throw new ArgumentException("Словарь товаров не должен быть пустым.", nameof(goods));
            }

            foreach (KeyValuePair<Good, int> item in goods)
            {
                if (item.Key == null)
                {
                    throw new ArgumentException("Словарь содержит null в качестве товара.", nameof(goods));
                }

                if (item.Value <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(goods), item.Value, $"Количество товара «{item.Key.Name}» должно быть больше нуля.");
                }

                if (_goods.ContainsKey(item.Key) == false)
                {
                    throw new KeyNotFoundException($"Товара «{item.Key.Name}» нет на складе.");
                }

                if (_goods[item.Key] < item.Value)
                {
                    throw new InvalidOperationException($"Недостаточно товара «{item.Key.Name}» на складе. Доступно: {_goods[item.Key]}, требуется: {item.Value}.");
                }

                _goods[item.Key] -= item.Value;

                if (_goods[item.Key] == 0)
                {
                    _goods.Remove(item.Key);
                }
            }
        }
    }

    class Cart
    {
        private readonly Dictionary<Good, int> _goods = new Dictionary<Good, int>();
        private readonly IStorage _storage;
        private readonly ITransactable _transactable;

        public Cart(IStorage storage, ITransactable transactable)
        {
            if (storage == null)
            {
                throw new ArgumentNullException(nameof(storage), "Склад не может быть null.");
            }

            if (transactable == null)
            {
                throw new ArgumentNullException(nameof(transactable), "Транзакция не может быть null.");
            }

            _storage = storage;
            _transactable = transactable;
        }

        public void TryAdd(Good good, int count)
        {
            if (good == null)
            {
                throw new ArgumentNullException(nameof(good), "Товар не может быть null.");
            }

            int stock = _storage.GetStock(good);

            if (count <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count), count, "Количество должно быть больше нуля.");
            }

            if (stock < count)
            {
                throw new InvalidOperationException($"На складе лишь {stock} товара «{good.Name}», запрошено: {count}.");
            }

            if (_goods.ContainsKey(good))
            {
                _goods[good] += count;
            }
            else
            {
                _goods.Add(good, count);
            }
        }

        public void ShowContents()
        {
            if (_goods.Count == 0)
            {
                throw new InvalidOperationException("Корзина пуста.");
            }

            Console.WriteLine("Товары в корзине:");

            foreach (KeyValuePair<Good, int> item in _goods)
            {
                Console.WriteLine($"{item.Key.Name} — количество: {item.Value}");
            }
        }

        public ITransactable Order()
        {
            if (_goods.Count == 0)
            {
                throw new InvalidOperationException("Нельзя оформить заказ с пустой корзиной.");
            }

            _storage.RemoveGoods(_goods);

            return _transactable;
        }
    }
}
