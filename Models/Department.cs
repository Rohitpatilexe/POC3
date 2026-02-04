namespace CompanyApi.Models
{
    public class Department
    {
        public int Id{get;set;}
        public string Name{get;set;}=string.Empty;
        public int CurrentHeadCount{get;set;}=0;

    }
}