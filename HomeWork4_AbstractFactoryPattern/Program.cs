using HomeWork4_AbstractFactoryPattern;

Client client = new Client(Order(SelectedTaxiType()));
client.Drive();
client.Move();
static TaxiType SelectedTaxiType()
{
    while (true)
    {
        Console.WriteLine("Выберете тип такси: ");
        foreach (var value in Enum.GetValues(typeof(TaxiType)))
        {
            Console.WriteLine($"{(int)value}.{value}");
        }
        string input = Console.ReadLine();

        if (int.TryParse(input, out int selection) && Enum.IsDefined(typeof(TaxiType), selection))
        {
            return (TaxiType)selection;
        }
        else
        {
            Console.WriteLine("Вы ввели некорректное значение, попробуйте еще раз");
        }
    }
}
static AbstractTaxiFactory Order(TaxiType type)
{
    switch (type)
    {
        case TaxiType.Грузовое:
            return new CargoTaxi();
        case TaxiType.Гужевое:
            return new CarriageTaxi();
        case TaxiType.Мотоцикл:
            return new MotoTaxi();
        case TaxiType.Легковое:
            return new RegularTaxi();
        default:
            throw new NotImplementedException($"Данный вид такcи пока не доступен");
    }
}




