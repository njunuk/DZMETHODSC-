using System;

class Card
{
    private int cardNumber;
    private string PIB;
    private DateTime exparetionDate;
    private int PIN;
    private int creditLimit;
    private int money;
    private int setMoney;
    private bool setTrue;

    public Card(int cardNumber, string pIB, DateTime exparetionDate, int pIN, int creditLimit, int money)
    {
        this.cardNumber = cardNumber;
        PIB = pIB;
        this.exparetionDate = exparetionDate;
        PIN = pIN;
        this.creditLimit = creditLimit;
        this.money = money;
    }

    public void AddMoney(int amount)
    {
        money += amount;

        if (setMoney <= money)
        {
            if (setTrue == true)
            {
                Console.WriteLine("Reached your target: " + setMoney);
            }
        }
    }
    public void MinusMoney(int amount)
    {
        money -= amount;
    }
    public void CreditAlert()
    {
        if (money < 0)
        {
            Console.WriteLine("Started using credit money");
        }
    }

    public void SetTarget(int set)
    {
        setMoney = set;
        setTrue = true;
    }

    public void NewPIN(int newpin)
    {
        PIN = newpin;
    }

}

class Program
{
    static void Time()
    {
        DateTime currentTime = DateTime.Now;
        int hour = currentTime.Hour;
        Console.WriteLine(hour);
    }

    static void Date()
    {
        DateTime currentTime = DateTime.Now;
        DateTime date = currentTime.Date;
        Console.WriteLine(date);
    }

    static void Day()
    {
        DateTime currentTime = DateTime.Now;
        DayOfWeek day = currentTime.DayOfWeek;
        Console.WriteLine(day);
    }

    static void AreaTriangle(int side) //ідеаальний трикутник
    {
        int x = (side * side) / 2;
        Console.WriteLine(x);
    }

    static void AreaRectangle(int side)
    {
        int x = side * side;
        Console.WriteLine(x);
    }

    static void Main(string[] args)
    {
        Time();
        Date();
        Day();
        AreaTriangle(4);
        AreaRectangle(3);
    }
}
