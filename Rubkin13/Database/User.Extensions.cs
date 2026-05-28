namespace Rubkin13.Database
{
    public partial class User
    {
        public string FullName => $"{Surname} {Name} {Patronymic}";
    }
}
