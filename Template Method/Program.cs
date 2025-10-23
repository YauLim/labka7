public abstract class Beverage
{
    public void PrepareRecipe()
    {
        if (!CheckIngredients())
        {
            Console.WriteLine("Приготовление отменено.");
            return;
        }

        BoilWater();
        Brew();
        PourInCup();
        if (CustomerWantsCondiments())
        {
            AddCondiments();
        }
    }

    private void BoilWater() => Console.WriteLine("Кипячение воды...");
    private void PourInCup() => Console.WriteLine("Наливание в чашку...");
    
    protected abstract void Brew();
    protected abstract void AddCondiments();

    protected virtual bool CustomerWantsCondiments() => true;
    protected virtual bool CheckIngredients() => true;
}

public class Tea : Beverage
{
    protected override void Brew() => Console.WriteLine("Заваривание чая...");
    protected override void AddCondiments() => Console.WriteLine("Добавление лимона...");
}

public class Coffee : Beverage
{
    private readonly string _milkType;

    public Coffee(string milkType = "обычное молоко")
    {
        _milkType = milkType;
    }

    protected override void Brew() => Console.WriteLine("Заваривание кофе...");

    protected override void AddCondiments()
    {
        Console.WriteLine($"Добавление сахара и {_milkType}...");
    }

    protected override bool CustomerWantsCondiments()
    {
        Console.Write("Хотите добавить сахар и молоко? (y/n): ");
        return Console.ReadLine()?.ToLower() == "y";
    }
}

public class HotChocolate : Beverage
{
    protected override void Brew() => Console.WriteLine("Растапливание шоколада в молоке...");
    protected override void AddCondiments() => Console.WriteLine("Добавление зефира...");

    protected override bool CheckIngredients()
    {
        Console.WriteLine("Проверка ингредиентов для горячего шоколада...");
        return false;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- Приготовление чая ---");
        Beverage tea = new Tea();
        tea.PrepareRecipe();

        Console.WriteLine("\n--- Приготовление кофе ---");
        Beverage coffee = new Coffee();
        coffee.PrepareRecipe();

        Console.WriteLine("\n--- Приготовление горячего шоколада ---");
        Beverage hotChocolate = new HotChocolate();
        hotChocolate.PrepareRecipe();
    }
}