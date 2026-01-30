public class PaymentTerminal
{
    public double money { get; private set; }

    private const double LunchPrice = 2.50;
    private const double CoffeePrice = 1.50;

    public PaymentTerminal()
    {
        money = 1000;
    }
    public double EatLunch(double cash)
    {
        if (cash >= LunchPrice)
        {
            money += LunchPrice;
            return cash - LunchPrice;
        }
        return cash;
    }
    public double DrinkCoffee(double cash)
    {
        if (cash >= CoffeePrice)
        {
            money += CoffeePrice;
            return cash - CoffeePrice;
        }
        return cash;
    }
    public bool EatLunch(PaymentCard card)
    {
        return card.TakeMoney(LunchPrice);
    }
    public bool DrinkCoffee(PaymentCard card)
    {
        return card.TakeMoney(CoffeePrice);
    }
        public void AddMoneyToCard(PaymentCard card, double amount)
    {
        if (amount > 0)
        {
            card.AddMoney(amount);
            money += amount;
        }
    }
}