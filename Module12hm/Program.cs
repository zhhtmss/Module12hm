using System.Threading.Tasks;

namespace Module12hm
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var companies = CreateSampleCompanies();

            Console.WriteLine("=== TASK 1 - LINQ Query Syntax ===");
            Task1(companies);
            Console.WriteLine("\n=== TASK 2 - LINQ Method Syntax ===");
            Task2(companies);
            Console.WriteLine("\n=== TASK 3 - Employee Queries ===");
            Task3(companies);
            Console.WriteLine("\n=== TASK 4 - Custom Number Sorting ===");
            Task4();
        }
        
        static Company[] CreateSampleCompanies()
        {
            var company1 = new Company
            {
                Name = "Global Food Corp",
                FoundationDate = new DateTime(2018, 3, 15),
                BusinessProfile = "Food Production",
                DirectorFullName = "John White",
                EmployeeCount = 250,
                Address = "London, UK"
            };

            var company2 = new Company
            {
                Name = "Tech Innovations",
                FoundationDate = new DateTime(2020, 7, 20),
                BusinessProfile = "IT",
                DirectorFullName = "Sarah Black",
                EmployeeCount = 85,
                Address = "New York, USA"
            };

            var company3 = new Company
            {
                Name = "Marketing Pro",
                FoundationDate = DateTime.Now.AddDays(-150),
                BusinessProfile = "Marketing",
                DirectorFullName = "Michael Brown",
                EmployeeCount = 120,
                Address = "London, UK"
            };

            var company4 = new Company
            {
                Name = "White Solutions",
                FoundationDate = new DateTime(2019, 11, 5),
                BusinessProfile = "IT",
                DirectorFullName = "Robert Black",
                EmployeeCount = 300,
                Address = "Berlin, Germany"
            };
            company1.Employees.AddRange(new[]
        {
            new Employee { FullName = "Lionel Smith", Position = "Manager", Phone = "231-555-0100", Email = "lionel.smith@foodcorp.com", Salary = 50000 },
            new Employee { FullName = "Alice Johnson", Position = "Developer", Phone = "234-555-0101", Email = "alice.j@foodcorp.com", Salary = 45000 }
        });

            company2.Employees.AddRange(new[]
            {
            new Employee { FullName = "Bob Wilson", Position = "Manager", Phone = "235-555-0102", Email = "director@tech.com", Salary = 60000 },
            new Employee { FullName = "Lionel Davis", Position = "Analyst", Phone = "236-555-0103", Email = "lionel.d@tech.com", Salary = 55000 }
        });

            company3.Employees.AddRange(new[]
            {
            new Employee { FullName = "Carol Miller", Position = "Manager", Phone = "237-555-0104", Email = "carol.m@marketing.com", Salary = 48000 }
        });

            return new[] { company1, company2, company3, company4 };
        }
        static void Task1(Company[] companies)
        {
            var allCompanies = from c in companies select c;
            Console.WriteLine("1. All companies:");
            PrintCompanies(allCompanies);

            var foodCompanies = from c in companies
                                where c.Name.Contains("Food")
                                select c;
            Console.WriteLine("\n2. Companies with 'Food' in name:");
            PrintCompanies(foodCompanies);

            var marketingCompanies = from c in companies
                                     where c.BusinessProfile == "Marketing"
                                     select c;
            Console.WriteLine("\n3. Marketing companies:");
            PrintCompanies(marketingCompanies);

            var marketingOrIT = from c in companies
                                where c.BusinessProfile == "Marketing" ||
                                      c.BusinessProfile == "IT"
                                select c;
            Console.WriteLine("\n4. Marketing or IT companies:");
            PrintCompanies(marketingOrIT);

            var largeCompanies = from c in companies
                                 where c.EmployeeCount > 100
                                 select c;
            Console.WriteLine("\n5. Companies with >100 employees:");
            PrintCompanies(largeCompanies);

            var mediumCompanies = from c in companies
                                  where c.EmployeeCount >= 100 &&
                                        c.EmployeeCount <= 300
                                  select c;
            Console.WriteLine("\n6. Companies with 100-300 employees:");
            PrintCompanies(mediumCompanies);

            var londonCompanies = from c in companies
                                  where c.Address.Contains("London")
                                  select c;
            Console.WriteLine("\n7. Companies in London:");
            PrintCompanies(londonCompanies);

            var whiteDirectorCompanies = from c in companies
                                         where c.DirectorFullName.Contains("White")
                                         select c;
            Console.WriteLine("\n8. Companies with director White:");
            PrintCompanies(whiteDirectorCompanies);

            var oldCompanies = from c in companies
                               where (DateTime.Now - c.FoundationDate).TotalDays > 730
                               select c;
            Console.WriteLine("\n9. Companies founded >2 years ago:");
            PrintCompanies(oldCompanies);

            var exactDayCompanies = from c in companies
                                    where (DateTime.Now - c.FoundationDate).TotalDays == 123
                                    select c;
            Console.WriteLine("\n10. Companies founded exactly 123 days ago:");
            PrintCompanies(exactDayCompanies);

            var specificCompanies = from c in companies
                                    where c.DirectorFullName.Contains("Black") &&
                                          c.Name.Contains("White")
                                    select c;
            Console.WriteLine("\n11. Companies with director Black and name White:");
            PrintCompanies(specificCompanies);
        }
        static void Task2(Company[] companies)
        {
            var allCompanies = companies.Select(c => c);
            Console.WriteLine("1. All companies:");
            PrintCompanies(allCompanies);

            var foodCompanies = companies.Where(c => c.Name.Contains("Food"));
            Console.WriteLine("\n2. Companies with 'Food' in name:");
            PrintCompanies(foodCompanies);

            var marketingCompanies = companies.Where(c => c.BusinessProfile == "Marketing");
            Console.WriteLine("\n3. Marketing companies:");
            PrintCompanies(marketingCompanies);

            var marketingOrIT = companies.Where(c => c.BusinessProfile == "Marketing" ||
                                                   c.BusinessProfile == "IT");
            Console.WriteLine("\n4. Marketing or IT companies:");
            PrintCompanies(marketingOrIT);

            var largeCompanies = companies.Where(c => c.EmployeeCount > 100);
            Console.WriteLine("\n5. Companies with >100 employees:");
            PrintCompanies(largeCompanies);

            var mediumCompanies = companies.Where(c => c.EmployeeCount >= 100 &&
                                                     c.EmployeeCount <= 300);
            Console.WriteLine("\n6. Companies with 100-300 employees:");
            PrintCompanies(mediumCompanies);

            var londonCompanies = companies.Where(c => c.Address.Contains("London"));
            Console.WriteLine("\n7. Companies in London:");
            PrintCompanies(londonCompanies);

            var whiteDirectorCompanies = companies.Where(c => c.DirectorFullName.Contains("White"));
            Console.WriteLine("\n8. Companies with director White:");
            PrintCompanies(whiteDirectorCompanies);

            var oldCompanies = companies.Where(c => (DateTime.Now - c.FoundationDate).TotalDays > 730);
            Console.WriteLine("\n9. Companies founded >2 years ago:");
            PrintCompanies(oldCompanies);

            var exactDayCompanies = companies.Where(c => (DateTime.Now - c.FoundationDate).TotalDays == 123);
            Console.WriteLine("\n10. Companies founded exactly 123 days ago:");
            PrintCompanies(exactDayCompanies);

            var specificCompanies = companies.Where(c => c.DirectorFullName.Contains("Black") &&
                                                       c.Name.Contains("White"));
            Console.WriteLine("\n11. Companies with director Black and name contains White:");
            PrintCompanies(specificCompanies);
        }

        static void Task3(Company[] companies)
        {
            var targetCompany = companies.First(c => c.Name == "Global Food Corp");
            var companyEmployees = targetCompany.Employees;
            Console.WriteLine("1. All employees of Global Food Corp:");
            PrintEmployees(companyEmployees);

            decimal minSalary = 48000;
            var highSalaryEmployees = targetCompany.Employees.Where(e => e.Salary > minSalary);
            Console.WriteLine($"\n2. Employees with salary > {minSalary:C}:");
            PrintEmployees(highSalaryEmployees);

            var allManagers = companies.SelectMany(c => c.Employees)
                                     .Where(e => e.Position == "Manager");
            Console.WriteLine("\n3. All managers from all companies:");
            PrintEmployees(allManagers);

            var phoneFiltered = companies.SelectMany(c => c.Employees)
                                       .Where(e => e.Phone.StartsWith("23"));
            Console.WriteLine("\n4. Employees with phone starting with '23':");
            PrintEmployees(phoneFiltered);

            var emailFiltered = companies.SelectMany(c => c.Employees)
                                       .Where(e => e.Email.StartsWith("di"));
            Console.WriteLine("\n5. Employees with email starting with 'di':");
            PrintEmployees(emailFiltered);

            var lionelEmployees = companies.SelectMany(c => c.Employees)
                                         .Where(e => e.FullName.StartsWith("Lionel"));
            Console.WriteLine("\n6. Employees with name Lionel:");
            PrintEmployees(lionelEmployees);
        }

        static void Task4()
        {
            int[] numbers = { 121, 75, 81, 45, 123, 9, 100 };

            Console.WriteLine("Original array: " + string.Join(", ", numbers));

            int GetDigitSum(int number)
            {
                int sum = 0;
                int n = Math.Abs(number);

                while (n > 0)
                {
                    sum += n % 10;
                    n /= 10;
                }

                return sum;
            }

            var ascending = numbers.OrderBy(n => GetDigitSum(n));
            Console.WriteLine("Ascending by digit sum: " + string.Join(", ", ascending));

            var descending = numbers.OrderByDescending(n => GetDigitSum(n));
            Console.WriteLine("Descending by digit sum: " + string.Join(", ", descending));

            Console.WriteLine("\nDigit sums for verification:");
            foreach (var number in numbers)
            {
                Console.WriteLine($"{number} -> digit sum = {GetDigitSum(number)}");
            }
        }
        static void PrintCompanies(IEnumerable<Company> companies)
        {
            foreach (var company in companies)
            {
                Console.WriteLine($"- {company.Name}, Profile: {company.BusinessProfile}, Employees: {company.EmployeeCount}, Director: {company.DirectorFullName}, Founded: {company.FoundationDate.ToShortDateString()}, Address: {company.Address}");
            }
        }
        static void PrintEmployees(IEnumerable<Employee> employees)
        {
            foreach (var employee in employees)
            {
                Console.WriteLine($"- {employee.FullName}, Position: {employee.Position}, Phone: {employee.Phone}, Email: {employee.Email}, Salary: {employee.Salary:C}");
            }
        }
    }
}
