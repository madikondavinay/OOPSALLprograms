namespace parameterizedconstr
{
    class Employee
    {
        int eid;
        string ename;
        int sal;
        static string companyName = "Infosys";
        public Employee(int Eid, string Ename, int sal)
        {
            eid = Eid;
            ename = Ename;
           this. sal = sal;
        }
        public void displayEmployee()
        {
            Console.WriteLine("Employee id is:" + eid);
            Console.WriteLine("Employee name is:" + ename);
            Console.WriteLine("Employee salary is:" + sal);
            Console.WriteLine("Employee company is:" + companyName);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee obj = new Employee(101, "ABC", 30000);
            obj.displayEmployee();
            Employee emp = new Employee(102, "XYZ", 35000);
            emp.displayEmployee();
            Employee empobj = new Employee(103, "ABCD", 40000);
        }
    }
}
