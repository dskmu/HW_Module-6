// Pattern стратегия
public interface IPaymentStrategy
{
    void Pay(decimal amount);
}

public class PaymentContext
{
    private readonly IPaymentStrategy _paymentStrategy;
    public PaymentContext(IPaymentStrategy paymentStrategy)
    {
        _paymentStrategy = paymentStrategy;
    }
    public void Pay(decimal amount)
    {
        _paymentStrategy.Pay(amount);
    }
}

public class PayPalPayment : IPaymentStrategy
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Оплата {amount} через PayPal");
    }
}


public class CryptoCurrencyPayment : IPaymentStrategy
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Оплата {amount} через Криптовалюту");
    }
}

public class CreditCardPayment : IPaymentStrategy
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Оплата {amount} через Кредитную карту");
    }
}

class ProgramStrategy
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("Выберите способ оплаты: 1 - PayPal, 2 - Криптовалюта, 3 - Кредитная карта, 0 - Выход");
            var choice = Console.ReadLine();
            if (choice == "0") break;
            IPaymentStrategy paymentStrategy = choice switch
            {
                "1" => new PayPalPayment(),
                "2" => new CryptoCurrencyPayment(),
                "3" => new CreditCardPayment(),
                _ => null
            };
            if (paymentStrategy != null)
            {
                var paymentContext = new PaymentContext(paymentStrategy);
                Console.WriteLine("Введите сумму для оплаты:");
                if (decimal.TryParse(Console.ReadLine(), out decimal amount))
                {
                    paymentContext.Pay(amount);
                }
                else
                {
                    Console.WriteLine("Некорректная сумма.");
                }
            }
            else
            {
                Console.WriteLine("Некорректный выбор.");
            }
        }



        //var paymentContext = new PaymentContext(new PayPalPayment());
        //paymentContext.Pay(100);
        //paymentContext = new PaymentContext(new CriptalCurrencyPayment());
        //paymentContext.Pay(200);
        //paymentContext = new PaymentContext(new CreditCardPayment());
        //paymentContext.Pay(300);
    }
}





// ====================================================================================




// Pattern наблюдатель

public interface IObserver
{
    void Update(decimal newRate);
}

public interface ISubject
{
    void Attach(IObserver observer);
    void Detach(IObserver observer);
    void Notify(string message);
}

public class CurrencyExchange : ISubject
{
    private readonly List<IObserver> _observers = new List<IObserver>();
    private decimal _exchangeRate;
    public void Attach(IObserver observer)
    {
        _observers.Add(observer);
    }
    public void Detach(IObserver observer)
    {
        _observers.Remove(observer);
    }
    public void Notify(string message)
    {
        foreach (var observer in _observers)
        {
            observer.Update(_exchangeRate);
        }
        Console.WriteLine($"Уведомление: {message}");
    }
    public void SetExchangeRate(decimal newRate)
    {
        _exchangeRate = newRate;
        Notify($"Курс валют изменился: {_exchangeRate}");
    }
}

public class CurrencyUpObserver : IObserver
{
    private readonly string _name;
    private decimal _lastRate;
    public CurrencyUpObserver(string name)
    {
        _name = name;
    }
    
    public void Update(decimal newRate)
    {
        if (newRate > _lastRate)
        {
            Console.WriteLine($"{_name} получил уведомление о росте: новый курс {newRate}");
        }
        _lastRate = newRate;
    }
}

public class CurrencyDownObserver : IObserver
{
    private readonly string _name;
    private decimal _lastRate;
    
    public CurrencyDownObserver(string name)
    {
        _name = name;
    }

    public void Update(decimal newRate)
    {
        if (newRate < _lastRate)
        {
            Console.WriteLine($"{_name} получил уведомление о падении: новый курс {newRate}");
        }
        _lastRate = newRate;
    }
}

public class CurrencyStableObserver : IObserver
{
    private readonly string _name;
    private decimal _lastRate;
    
    public CurrencyStableObserver(string name)
    {
        _name = name;
    }
    public void Update(decimal newRate)
    {
        if (newRate == _lastRate)
        {
            Console.WriteLine($"{_name} получил уведомление о стабильности: курс не изменился {newRate}");
        }
        _lastRate = newRate;
    }
}

class ProgramObserver
{
    static void Main(string[] args)
    {
        var currencyExchange = new CurrencyExchange();
        var observer1 = new CurrencyUpObserver("Observer 1");
        var observer2 = new CurrencyDownObserver("Observer 2");
        var observer3 = new CurrencyStableObserver("Observer 3");
        
        currencyExchange.Attach(observer1);
        currencyExchange.Attach(observer2);
        currencyExchange.Attach(observer3);
        
        currencyExchange.SetExchangeRate(1.0m);
        currencyExchange.SetExchangeRate(1.2m);
        currencyExchange.SetExchangeRate(0.8m);
        currencyExchange.SetExchangeRate(0.8m);
    }
}






