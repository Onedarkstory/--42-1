using System;
using System.Collections.Generic;

public class Item
{
    private string _name;
    private int _price;

    public Item(string name, int price)
    {
        _name = name;
        _price = price;
    }

    public string Name => _name;
    public int Price => _price;

    public void Display()
    {
        Console.WriteLine($"{_name} - {_price} монет");
    }
}

public class Person
{
    protected string Name;
    protected int Money;
    protected List<Item> Items;

    public Person(string name, int initialMoney)
    {
        Name = name;
        Money = initialMoney;
        Items = new List<Item>();
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Имя: {Name}");
        Console.WriteLine($"Деньги: {Money} монет");
        Console.WriteLine($"Количество предметов: {Items.Count}");
    }

    public void ShowItems()
    {
        if (Items.Count == 0)
        {
            Console.WriteLine($"У {Name} нет предметов.");
            return;
        }

        Console.WriteLine($"Предметы {Name}:");
        
        for (int i = 0; i < Items.Count; i++)
        {
            Console.Write($"{i + 1}. ");
            Items[i].Display();
        }
    }
}

public class Seller : Person
{
    public Seller(string name, int initialMoney) : base(name, initialMoney)
    {
        InitializeInventory();
    }

    private void InitializeInventory()
    {
        Items.Add(new Item("Яблоко", 10));
        Items.Add(new Item("Хлеб", 15));
        Items.Add(new Item("Молоко", 25));
        Items.Add(new Item("Мясо", 50));
        Items.Add(new Item("Рыба", 40));
        Items.Add(new Item("Сыр", 35));
        Items.Add(new Item("Вода", 5));
        Items.Add(new Item("Сок", 30));
    }

    public bool HasItem(int itemIndex)
    {
        bool isValidIndex = itemIndex >= 0 && itemIndex < Items.Count;
        return isValidIndex;
    }

    public Item GetItemInfo(int itemIndex)
    {
        if (HasItem(itemIndex) == false)
        {
            return null;
        }

        return Items[itemIndex];
    }

    public bool SellItem(int itemIndex)
    {
        if (HasItem(itemIndex) == false)
        {
            return false;
        }

        Item item = Items[itemIndex];
        Items.RemoveAt(itemIndex);
        Money += item.Price;
        
        return true;
    }

    public void ShowItemsForSale()
    {
        Console.WriteLine("\n=== ТОВАРЫ В ПРОДАЖЕ ===");
        
        if (Items.Count == 0)
        {
            Console.WriteLine("У продавца нет товаров для продажи.");
            return;
        }

        for (int i = 0; i < Items.Count; i++)
        {
            Console.Write($"{i + 1}. ");
            Items[i].Display();
        }
    }
}

public class Buyer : Person
{
    public Buyer(string name, int initialMoney) : base(name, initialMoney) { }

    public bool CanAfford(int price)
    {
        bool hasEnoughMoney = Money >= price;
        return hasEnoughMoney;
    }

    public bool BuyItem(Item item)
    {
        if (item == null)
        {
            return false;
        }

        bool canAfford = CanAfford(item.Price);
        
        if (canAfford == false)
        {
            return false;
        }

        Money -= item.Price;
        Items.Add(item);
        
        return true;
    }
}

public class ShopInterface
{
    private const string CommandShowSellerItems = "1";
    private const string CommandBuyItem = "2";
    private const string CommandShowBuyerInfo = "3";
    private const string CommandShowBuyerItems = "4";
    private const string CommandExit = "0";

    private const string ItemSoldMessage = "Товар успешно продан!";
    private const string ItemBoughtMessage = "Товар успешно куплен!";
    private const string NotEnoughMoneyMessage = "У покупателя недостаточно денег!";
    private const string InvalidItemIndexMessage = "Неверный номер товара!";
    private const string InvalidChoiceMessage = "Неверный выбор. Попробуйте снова.";
    private const string FarewellMessage = "Выход из программы. До свидания!";
    private const string EnterItemNumberMessage = "Введите номер товара: ";
    private const string InvalidNumberMessage = "Ошибка: введите корректное число!";

    private Seller _seller;
    private Buyer _buyer;
    private bool _isRunning;

    public ShopInterface()
    {
        _seller = new Seller("Продавец Иван", 1000);
        _buyer = new Buyer("Покупатель Максим", 500);
        _isRunning = true;
    }

    public void Run()
    {
        Console.WriteLine("=== МАГАЗИН ===");
        ProcessMainLoop();
    }

    private void ProcessMainLoop()
    {
        while (_isRunning == true)
        {
            ShowMainMenu();
            ProcessMainCommand();
        }
    }

    private void ShowMainMenu()
    {
        Console.WriteLine("\n=== ГЛАВНОЕ МЕНЮ ===");
        Console.WriteLine($"{CommandShowSellerItems}. Показать товары продавца");
        Console.WriteLine($"{CommandBuyItem}. Купить товар");
        Console.WriteLine($"{CommandShowBuyerInfo}. Показать информацию о покупателе");
        Console.WriteLine($"{CommandShowBuyerItems}. Показать купленные товары");
        Console.WriteLine($"{CommandExit}. Выход");
        Console.Write("\nВыберите действие: ");
    }

    private void ProcessMainCommand()
    {
        string command = Console.ReadLine();

        switch (command)
        {
            case CommandShowSellerItems:
                ProcessShowSellerItems();
                break;

            case CommandBuyItem:
                ProcessBuyItem();
                break;

            case CommandShowBuyerInfo:
                ProcessShowBuyerInfo();
                break;

            case CommandShowBuyerItems:
                ProcessShowBuyerItems();
                break;

            case CommandExit:
                ProcessExit();
                break;

            default:
                ProcessInvalidCommand();
                break;
        }
    }

    private void ProcessShowSellerItems()
    {
        _seller.ShowItemsForSale();
    }

    private void ProcessBuyItem()
    {
        Console.Write(EnterItemNumberMessage);
        string input = Console.ReadLine();

        if (int.TryParse(input, out int itemIndex) == false)
        {
            Console.WriteLine(InvalidNumberMessage);
            return;
        }

        itemIndex -= 1;

        bool itemExists = _seller.HasItem(itemIndex);

        if (itemExists == false)
        {
            Console.WriteLine(InvalidItemIndexMessage);
            return;
        }

        Item item = _seller.GetItemInfo(itemIndex);
        bool canBuy = _buyer.CanAfford(item.Price);

        if (canBuy == false)
        {
            Console.WriteLine(NotEnoughMoneyMessage);
            return;
        }

        bool purchaseSuccessful = _buyer.BuyItem(item);
        bool saleSuccessful = _seller.SellItem(itemIndex);

        if (purchaseSuccessful == true && saleSuccessful == true)
        {
            Console.WriteLine(ItemSoldMessage);
            Console.WriteLine(ItemBoughtMessage);
        }
    }

    private void ProcessShowBuyerInfo()
    {
        Console.WriteLine("\n=== ИНФОРМАЦИЯ О ПОКУПАТЕЛЕ ===");
        _buyer.ShowInfo();
    }

    private void ProcessShowBuyerItems()
    {
        Console.WriteLine("\n=== КУПЛЕННЫЕ ТОВАРЫ ===");
        _buyer.ShowItems();
    }

    private void ProcessExit()
    {
        Console.WriteLine(FarewellMessage);
        _isRunning = false;
    }

    private void ProcessInvalidCommand()
    {
        Console.WriteLine(InvalidChoiceMessage);
    }
}

class Program
{
    static void Main()
    {
        ShopInterface shop = new ShopInterface();
        shop.Run();
    }
}