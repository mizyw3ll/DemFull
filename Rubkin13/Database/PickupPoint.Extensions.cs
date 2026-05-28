namespace Rubkin13.Database
{
    public partial class PickupPoint
    {
        public string Address => $"{PostCode}, г.{City}, ул.{Street}, {House}".TrimEnd(' ', ',');

    }
}
