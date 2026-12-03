using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;


namespace StoreDB
{  
    internal class Program
    {
        public static string MyDataBaseConnection = "server=localhost\\SQLEXPRESS;";
        public static void CreateDB()
        {
            try
            {
                SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection +"Integrated Security=SSPI;");
                SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                mysqlCommand.CommandText = "create database ChenGameStore";
                mysqlConnection.Open();
                int message = mysqlCommand.ExecuteNonQuery();
                Console.WriteLine(message + " row affected");
                mysqlConnection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            try                 /* -- Replace YOUR_USERNAME and YOUR_PASSWORD with local SQL Server credentials */
            {
                SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "Integrated Security=SSPI;");
                SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                mysqlCommand.CommandText = "if not exists (select * from sys.server_principals where name = 'YOUR_USERNAME')\r" +
                    "\nbegin\r" +           
                    "\ncreate login YOUR_USERNAME with password =  'YOUR_PASSWORD', check_policy = off;" +
                    "\nend\r\n\r\nuse chengamestore;" +
                    "\n" +
                    "\nif not exists (select * from sys.database_principals where name = 'YOUR_USERNAME')" +
                    "\nbegin" +
                    "\ncreate user YOUR_USERNAME for login YOUR_USERNAME;" +
                    "\nend" +
                    "\n" +
                    "\nalter role db_owner add member YOUR_USERNAME;";
                mysqlConnection.Open();
                int message = mysqlCommand.ExecuteNonQuery();
                Console.WriteLine(message + " row affected");
                mysqlConnection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }
        public static void DropDB()
        {
            try
            {
                SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "Integrated Security=SSPI;");
                SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                mysqlCommand.CommandText = "drop database ChenGameStore;";
                mysqlConnection.Open();
                int message = mysqlCommand.ExecuteNonQuery();
                Console.WriteLine(message + " row affected");
                mysqlConnection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public static void CreateTable()
        {
            try
            {
                
                   
                        {
                            SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection+"database=ChenGameStore;Integrated Security=SSPI;");
                            SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                            mysqlCommand.CommandText = "create table Games" +
                                "(GameID int identity(1,1) primary key," +
                                "GameName nvarchar(100) not null," +
                                "GamePrice float," +
                                "GameCategory nvarchar(100)," +
                                "GameDateAdded datetime default getdate() );";
                            mysqlConnection.Open();
                            int message = mysqlCommand.ExecuteNonQuery();
                            Console.WriteLine(message + " row affected");
                            mysqlConnection.Close();
                            
                        }
                   
                        {
                            SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                            SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                            mysqlCommand.CommandText = "create table Workers" +
                                "(WorkerID int identity(1,1) primary key," +
                                "WorkerName nvarchar(100) not null," +
                                "WorkerRole nvarchar(100) not null," +
                                "WorkerSalary float not null," +
                                "WorkerEmail nvarchar(100) unique not null," +
                                "WorkerPassword nvarchar(100) not null)";
                    mysqlConnection.Open();
                            int message = mysqlCommand.ExecuteNonQuery();
                            Console.WriteLine(message + " row affected");
                            mysqlConnection.Close();
                           
                        }

                {
                    SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                    SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                    mysqlCommand.CommandText = "create table Users" +
                        "(UserID int identity(1,1) primary key," +
                        "UserName nvarchar(100) not null," +
                        "UserPassword nvarchar(100)," +
                        "UserEmail nvarchar(50) unique not null," +
                        "UserPhone nvarchar(15)," +
                        "UserCountry nvarchar(50))";
                    mysqlConnection.Open();
                    int message = mysqlCommand.ExecuteNonQuery();
                    Console.WriteLine(message + " row affected");
                    mysqlConnection.Close();

                }



                {
                    SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                    SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                    mysqlCommand.CommandText = "create table Orders" +
                         "(OrderID int identity(1,1) primary key," +
                         "UserID int not null," +
                         "GameID int not null," +
                         "OrderCount int not null check (OrderCount > 0)," +
                         "OrderDate datetime not null default getdate()," +
                         "WorkerID int null," +
                         "constraint FK_Orders_Games " +
                         "foreign key (GameID) " +
                         "references Games(GameID)," +
                         "constraint FK_Orders_Workers " +
                         "foreign key (WorkerID) " +
                         "references Workers(WorkerID)," +
                         "constraint FK_Orders_Users " +
                         "foreign key (UserID) " +
                         "references Users(UserID));";
                    mysqlConnection.Open();
                    int message = mysqlCommand.ExecuteNonQuery();
                    Console.WriteLine(message + " row affected");
                    mysqlConnection.Close();

                }  
                
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public static void CreateAdmin()
        {
            Console.Write("Enter admin email: ");
            string email = Console.ReadLine();

            Console.Write("Enter admin password: ");
            string password = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(password) ||   password.Length < 6 || Encoding.UTF8.GetByteCount(password) > 72)
            {
                Console.WriteLine("Invalid password");
                return;
            }
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(password, 10);


            try
            {
                using (SqlConnection connection = new SqlConnection(
                    MyDataBaseConnection +
                    "database=ChenGameStore;Integrated Security=SSPI;"))
                {
                    SqlCommand command = connection.CreateCommand();

                    command.CommandText =
                        "insert into Workers " +
                        "(WorkerName, WorkerRole, WorkerSalary, " +
                        "WorkerEmail, WorkerPassword) " +
                        "values (@name, @role, @salary, @email, @password)";

                    command.Parameters.AddWithValue("@name", "Ella");
                    command.Parameters.AddWithValue("@role", "Store manager");
                    command.Parameters.AddWithValue("@salary", 18000);
                    command.Parameters.AddWithValue("@email", email);
                    command.Parameters.AddWithValue("@password", passwordHash);

                    connection.Open();
                    command.ExecuteNonQuery();

                    Console.WriteLine("Admin created successfully");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public static void DropTable()
        {

            try
            {

                SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                mysqlConnection.Open();
                mysqlCommand.CommandText = "drop table Orders";
                int message = mysqlCommand.ExecuteNonQuery();
                Console.WriteLine(message + " row affected");
                mysqlConnection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }


            try
            {

                SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                mysqlConnection.Open();
                mysqlCommand.CommandText = "drop table Workers";
                int message = mysqlCommand.ExecuteNonQuery();
                Console.WriteLine(message + " row affected");
                mysqlConnection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }



            try
            {

                SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                mysqlConnection.Open();
                mysqlCommand.CommandText = "drop table Games";
                int message = mysqlCommand.ExecuteNonQuery();
                Console.WriteLine(message + " row affected");
                mysqlConnection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            try
            {

                SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                mysqlConnection.Open();
                mysqlCommand.CommandText = "drop table Users";
                int message = mysqlCommand.ExecuteNonQuery();
                Console.WriteLine(message + " row affected");
                mysqlConnection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public static void InsertIntoTable()
        {
            try
            {
                SqlConnection mysqlConnection = new SqlConnection(
                    MyDataBaseConnection +
                    "database=ChenGameStore;Integrated Security=SSPI;");

                SqlCommand mysqlCommand = mysqlConnection.CreateCommand();

                mysqlCommand.CommandText =
                    "insert into Games (GameName,GamePrice,GameCategory) " +
                    "values" +
                    "('The Isle',73.95,'Survival')," +
                    "('SCUM',67.98,'Survival')," +
                    "('Rust',145.00,'Survival')," +
                    "('Battlefield',299.00,'Action')," +
                    "('Squad',189.95,'Action')," +
                    "('Arma 3',284.95,'Action')," +
                    "('Guild Wars',73.99,'MMORPG')," +
                    "('V Rising',131.95,'MMORPG')," +
                    "('Diablo IV',201.00,'MMORPG');";

                mysqlConnection.Open();
                int message = mysqlCommand.ExecuteNonQuery();
                Console.WriteLine(message + " row affected");
                mysqlConnection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public static void DeleteContentByID(int num)
        {
            switch (num)
            {
                case 1:
                    try
                    {
                        Console.WriteLine("Enter Game ID:");
                        int id = int.Parse(Console.ReadLine());
                        SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                        SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                        mysqlCommand.CommandText = "delete from Games where GameID="+id+"";
                        mysqlConnection.Open();
                        int message = mysqlCommand.ExecuteNonQuery();
                        Console.WriteLine(message + " row affected");
                        mysqlConnection.Close();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;
            
            case 2:
                try
                {
                        Console.WriteLine("Enter Worker ID:");
                        int id = int.Parse(Console.ReadLine());
                        SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                        SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                    mysqlCommand.CommandText = "delete from Workers where WorkerID="+id+"";
                    mysqlConnection.Open();
                    int message = mysqlCommand.ExecuteNonQuery();
                    Console.WriteLine(message + " row affected");
                    mysqlConnection.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                break;

                case 3:
                    try
                    {
                        Console.WriteLine("Enter Order ID:");
                        int id = int.Parse(Console.ReadLine());
                        SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                        SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                        mysqlCommand.CommandText = "delete from Orders where OrderID="+id+"";
                        mysqlConnection.Open();
                        int message = mysqlCommand.ExecuteNonQuery();
                        Console.WriteLine(message + " row affected");
                        mysqlConnection.Close();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;
                case 4:
                    {
                        Console.WriteLine("Back to menu...");
                        break;
                    }
            }
        }
        public static void ShowTablesByNumber(int num)
        {
            switch (num)
            {
                case 1:
                    try
                    {
                        SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                        SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                        mysqlCommand.CommandText = "select * from Games";
                        mysqlConnection.Open();
                        SqlDataReader mysqlDataReader = mysqlCommand.ExecuteReader();
                        Console.WriteLine("{0,-5}{1,-45}{2,-12:F}{3,-15} {4,-12}",
                            "ID", "Name", "Price(NIS)", "Category","Games Date");
                        Console.WriteLine("============================================================================================");
                        while (mysqlDataReader.Read())
                        {
                            Console.WriteLine("{0,-5}{1,-45}{2,-12:F}{3,-15}{4,-12}",
                                mysqlDataReader["GameID"],
                                mysqlDataReader["GameName"],
                                mysqlDataReader["GamePrice"],
                                mysqlDataReader["GameCategory"],
                                ((DateTime)mysqlDataReader["GameDateAdded"]).ToString("yyyy-MM-dd HH:mm:ss"));
                        }
                        mysqlDataReader.Close();
                        mysqlConnection.Close();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;
                case 2:
                    try
                    {
                        SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                        SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                        mysqlCommand.CommandText = "select * from Workers";
                        mysqlConnection.Open();
                        SqlDataReader mysqlDataReader = mysqlCommand.ExecuteReader();
                        Console.WriteLine("{0,-6}{1,-15}{2,-20}{3,-12}",
                            "ID", "Name", "Role", "Salary(NIS)");
                        Console.WriteLine("=========================================================================");
                        while (mysqlDataReader.Read())
                        {
                            Console.WriteLine("{0,-6}{1,-15}{2,-20}{3,-12}",
                                mysqlDataReader["WorkerID"],
                                mysqlDataReader["WorkerName"],
                                mysqlDataReader["WorkerRole"],
                                mysqlDataReader["WorkerSalary"]);
                        }
                        mysqlDataReader.Close();
                        mysqlConnection.Close();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;
                case 3:
                    try
                    {
                        SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                        SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                        mysqlCommand.CommandText = "select * from Orders";
                        mysqlConnection.Open();
                        SqlDataReader mysqlDataReader = mysqlCommand.ExecuteReader();
                        Console.WriteLine("{0,-8}{1,-10}{2,-12}{3,-15}{4,-22}{5,-10}",
                            "OrderID","UserID","GameID","OrderCount","OrderDate","WorkerID");
                        Console.WriteLine("=========================================================================");
                        while (mysqlDataReader.Read())
                        {
                            Console.WriteLine("{0,-8}{1,-10}{2,-12}{3,-15}{4,-22}{5,-10}",
                                mysqlDataReader["OrderID"],
                                mysqlDataReader["UserID"],
                                mysqlDataReader["GameID"],
                                mysqlDataReader["OrderCount"],
                               ((DateTime)mysqlDataReader["OrderDate"]).ToString("yyyy-MM-dd HH:mm:ss"),
                                mysqlDataReader["WorkerID"]);
                        }
                        mysqlDataReader.Close();
                        mysqlConnection.Close();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;
                case 4:
                    Console.WriteLine("Enter year:");
                    string year = Console.ReadLine();
                    Console.WriteLine("Enter month:");
                    string month = Console.ReadLine();
                    Console.WriteLine("Enter day:");
                    string day = Console.ReadLine();
                    try
                    {
                        SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                        SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                        mysqlCommand.CommandText = "select * from Orders where OrderDate='"+year+month+day+"';";
                        mysqlConnection.Open();
                        SqlDataReader mysqlDataReader = mysqlCommand.ExecuteReader();
                        Console.WriteLine("{0,-8}{1,-10}{2,-12}{3,-15}{4,-22}{5,-10}",
                            "OrderID","UserID", "GameID", "OrderCount", "OrderDate", "WorkerID");
                        Console.WriteLine("=========================================================================");
                        while (mysqlDataReader.Read())
                        {
                            Console.WriteLine("{0,-8}{1,-10}{2,-12}{3,-15}{4,-22}{5,-10}",
                                mysqlDataReader["OrderID"],
                                 mysqlDataReader["UserID"],
                                mysqlDataReader["GameID"],
                                mysqlDataReader["OrderCount"],
                               ((DateTime)mysqlDataReader["OrderDate"]).ToString("yyyy-MM-dd"),
                                mysqlDataReader["WorkerID"]);
                        }
                        mysqlDataReader.Close();
                        mysqlConnection.Close();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;

                case 5:
                    try
                    {
                        SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                        SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                        mysqlCommand.CommandText = "select * from Users";
                        mysqlConnection.Open();
                        SqlDataReader mysqlDataReader = mysqlCommand.ExecuteReader();
                        Console.WriteLine("{0,-8}{1,-10}{2,-25}{3,-15}{4,-15}",
                        "UserID", "UserName", "UserEmail", "UserPhone", "UserCountry");
                        Console.WriteLine("============================================================================================");
                        while (mysqlDataReader.Read())
                        {
                            Console.WriteLine("{0,-8}{1,-10}{2,-25}{3,-15}{4,-15}",
                                mysqlDataReader["UserID"],
                                mysqlDataReader["UserName"],
                                mysqlDataReader["UserEmail"],
                                mysqlDataReader["UserPhone"],
                                mysqlDataReader["UserCountry"]);
                        }
                        mysqlDataReader.Close();
                        mysqlConnection.Close();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;
                case 6:
                    {
                        Console.WriteLine("Back to menu...");
                        break;
                    }
            }  
        }
        public static void UpdateTableByID()
        {
            Console.WriteLine("Choose table to update:");
            Console.WriteLine("1.Games\n2.Workers\n3.Orders\n4.Back\nChoose: ");
            int option = int.Parse(Console.ReadLine());

            switch (option)
            {
                case 1:
                    Console.WriteLine("What do you want to update?\n" +
                        "1.Game Name\n" +
                        "2.Game Price\n" +
                        "3.Game Category\n" +
                        "4.Back");
                    int option1 = int.Parse(Console.ReadLine());
                    if (option1 == 1)
                    {
                        Console.WriteLine("Enter ID:");
                        int id = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter new game name:");
                        string str=Console.ReadLine();
                        try
                        {
                            SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                            SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                            mysqlCommand.CommandText = "update Games set GameName='"+str+"' where GameID="+id+"";
                            mysqlConnection.Open();
                            int message = mysqlCommand.ExecuteNonQuery();
                            Console.WriteLine(message + " row affected");
                            mysqlConnection.Close();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }
                    if (option1 == 2)
                    {
                        Console.WriteLine("Enter ID:");
                        int id = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter new game price:");
                        float price = float.Parse(Console.ReadLine());
                        try
                        {
                            SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                            SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                            mysqlCommand.CommandText = "update Games set GamePrice=" +price+" where GameID="+id+"";
                            mysqlConnection.Open();
                            int message = mysqlCommand.ExecuteNonQuery();
                            Console.WriteLine(message + " row affected");
                            mysqlConnection.Close();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }
                    if (option1 == 3)
                    {
                        Console.WriteLine("Enter ID:");
                        int id = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter new game category:");
                        string str = Console.ReadLine();
                        try
                        {
                            SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                            SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                            mysqlCommand.CommandText = "update Games set GameCategory='"+str+"' where GameID="+id+"";
                            mysqlConnection.Open();
                            int message = mysqlCommand.ExecuteNonQuery();
                            Console.WriteLine(message + " row affected");
                            mysqlConnection.Close();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }
                    if (option1 == 4)
                    {
                        Console.WriteLine("Back to menu...");
                        return;
                    }
                    break;
                case 2:
                    Console.WriteLine("What do you want to update?\n" +
                        "1. Name\n" +
                        "2. Role\n" +
                        "3. Salary\n" +
                        "4.Back");
                    int option2 = int.Parse(Console.ReadLine());
                    if (option2 == 1)
                    {
                        Console.WriteLine("Enter ID:");
                        int id = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter new worker name:");
                        string str = Console.ReadLine();
                        try
                        {
                            SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                            SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                            mysqlCommand.CommandText = "update Workers set WorkerName='" + str + "' where WorkerID=" + id + "";
                            mysqlConnection.Open();
                            int message = mysqlCommand.ExecuteNonQuery();
                            Console.WriteLine(message + " row affected");
                            mysqlConnection.Close();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }
                    if (option2 == 2)
                    {
                        Console.WriteLine("Enter ID:");
                        int id = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter new worker role:");
                        string role = Console.ReadLine();
                        try
                        {
                            SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                            SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                            mysqlCommand.CommandText = "update Workers set WorkerRole='" + role + "' where WorkerID=" + id + "";
                            mysqlConnection.Open();
                            int message = mysqlCommand.ExecuteNonQuery();
                            Console.WriteLine(message + " row affected");
                            mysqlConnection.Close();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }
                    if (option2 == 3)
                    {
                        Console.WriteLine("Enter ID:");
                        int id = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter new worker salary:");
                        double newsalary = double.Parse(Console.ReadLine());
                        try
                        {
                            SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                            SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                            mysqlCommand.CommandText = "update Workers set WorkerSalary=" + newsalary+ " where WorkerID=" + id + "";
                            mysqlConnection.Open();
                            int message = mysqlCommand.ExecuteNonQuery();
                            Console.WriteLine(message + " row affected");
                            mysqlConnection.Close();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }
                    if (option2 == 4)
                    {
                        Console.WriteLine("Back to menu...");
                        return;
                    }
                    break;         
                case 3:
                    Console.WriteLine("What do you want to update?\n" +
                        "1.Game ID\n" +
                        "2.Order count\n" +
                        "3.Order date\n" +
                        "4.Worker ID\n" +
                        "5.Back");
                    int option3 = int.Parse(Console.ReadLine()); 
                    if (option3 == 1)
                    {
                        Console.WriteLine("Enter ID:");
                        int id = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter new game id:");
                        int gameID = int.Parse(Console.ReadLine());
                        try
                        {
                            SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                            SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                            mysqlCommand.CommandText = "update Orders set GameID=" +gameID+" where OrderID=" +id+ "";
                            mysqlConnection.Open();
                            int message = mysqlCommand.ExecuteNonQuery();
                            Console.WriteLine(message + " row affected");
                            mysqlConnection.Close();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }
                    if (option3 == 2)
                    {
                        Console.WriteLine("Enter ID:");
                        int id = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter new order count:");
                        int ordersCount = int.Parse(Console.ReadLine());
                        try
                        {
                            SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                            SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                            mysqlCommand.CommandText = "update Orders set OrderCount="+ordersCount+" where OrderID=" +id+"";
                            mysqlConnection.Open();
                            int message = mysqlCommand.ExecuteNonQuery();
                            Console.WriteLine(message + " row affected");
                            mysqlConnection.Close();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }
                    if (option3 == 3)
                    {

                        Console.WriteLine("Enter ID:");
                        int id = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter new year\nEnter new month\nEnter new day:");
                        int year = int.Parse(Console.ReadLine()); int month = int.Parse(Console.ReadLine()); int day = int.Parse(Console.ReadLine());
                        DateTime orderDate = new DateTime(year,month,day);
                        try
                        {
                            SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                            SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                            mysqlCommand.CommandText = "update Orders set OrderDate='" +orderDate.ToString("yyyy-MM-dd")+ "' where OrderID=" +id +"";
                            mysqlConnection.Open();
                            int message = mysqlCommand.ExecuteNonQuery();
                            Console.WriteLine(message + " row affected");
                            mysqlConnection.Close();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }
                    if (option3 == 4)
                    {

                        Console.WriteLine("Enter ID:");
                        int id = int.Parse(Console.ReadLine()); 
                        Console.WriteLine("Enter new worker id:");
                        int workerID = int.Parse(Console.ReadLine());
                        try
                        {
                            SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                            SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                            mysqlCommand.CommandText = "update Orders set WorkerID=" +workerID+" where OrderID=" +id +"";
                            mysqlConnection.Open();
                            int message = mysqlCommand.ExecuteNonQuery();
                            Console.WriteLine(message + " row affected");
                            mysqlConnection.Close();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }
                    if (option3 == 5)
                    {
                        Console.WriteLine("Back to menu...");
                        return;
                    }
                    break;
                case 4:
                    Console.WriteLine("Back to menu...");
                    break;
            }
        }
        public static void JoinTables()
        {
            try
            {
                SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                mysqlCommand.CommandText = "select" +
                    "\nOrders.OrderID," +
                    "\nOrders.OrderDate," +
                    "Users.UserName," +
                    "\nWorkers.WorkerName," +
                    "\nGames.GameName" +
                    "\nfrom Orders " +
                    "inner join Users on Orders.UserID=Users.UserID" +
                   "\nleft join Workers on Orders.WorkerID=Workers.WorkerID" + 
                    "\ninner join Games on Orders.GameID=Games.GameID";
                mysqlConnection.Open();
                SqlDataReader mysqlDataReader = mysqlCommand.ExecuteReader();
                Console.WriteLine("{0,-8}{1,-22}{2,-12}{3,-15}{4,-20}",
                        "OrderID", "OrderDate", "UserName", "WorkerName", "GameName");
                Console.WriteLine("=======================================================================");
                while (mysqlDataReader.Read())
                {
                    Console.WriteLine("{0,-8}{1,-22}{2,-12}{3,-15}{4,-20}",
                               mysqlDataReader["OrderID"],
                               ((DateTime)mysqlDataReader["OrderDate"]).ToString("yyyy-MM-dd HH:mm:ss"),
                               mysqlDataReader["UserName"],
                               mysqlDataReader["WorkerName"],
                               mysqlDataReader["GameName"]);
                } 
                mysqlDataReader.Close();
                mysqlConnection.Close();
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public static void CountOrders(int num) 
        {
            switch (num)
            {
                case 1:
                    try
                    {
                        SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                        SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                        mysqlCommand.CommandText = "select Games.GameName, sum(Orders.OrderCount) as TotalOfOrders" +
                            "\nfrom Orders" +
                            "\ninner join Games" +
                            "\non Orders.GameID = Games.GameID" +
                            "\ngroup by Games.GameName";
                        mysqlConnection.Open();
                        SqlDataReader mysqlDataReader = mysqlCommand.ExecuteReader();
                        Console.WriteLine("{0,11}\t{1,11}",
                       "GameName", "TotalOfOrders");
                        Console.WriteLine("==============================");
                        while (mysqlDataReader.Read())
                        {
                            Console.WriteLine("{0,11}\t{1,11}",
                                       mysqlDataReader["GameName"],
                                       mysqlDataReader["TotalOfOrders"]);
                        }
                        mysqlDataReader.Close();
                        mysqlConnection.Close();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;
                case 2:
                    try
                    {
                        SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                        SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                        mysqlCommand.CommandText = "select Games.GameName, max(Orders.OrderCount) as MaxOfOrders" +
                            "\nfrom Orders" +
                            "\ninner join Games" +
                            "\non Orders.GameID = Games.GameID" +
                            "\ngroup by Games.GameName";
                        mysqlConnection.Open();
                        SqlDataReader mysqlDataReader = mysqlCommand.ExecuteReader();
                        Console.WriteLine("{0,11}\t{1,11}",
                       "GameName", "MaxOfOrders");
                        Console.WriteLine("==============================");
                        while (mysqlDataReader.Read())
                        {
                            Console.WriteLine("{0,11}\t{1,11}",
                                       mysqlDataReader["GameName"],
                                       mysqlDataReader["MaxOfOrders"]);
                        }
                        mysqlDataReader.Close();
                        mysqlConnection.Close();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;
                case 3:
                    try
                    {
                        SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                        SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                        mysqlCommand.CommandText = "select Games.GameName, min(Orders.OrderCount) as MinOfOrders" +
                            "\nfrom Orders" +
                            "\ninner join Games" +
                            "\non Orders.GameID = Games.GameID" +
                            "\ngroup BY Games.GameName";
                        mysqlConnection.Open();
                        SqlDataReader mysqlDataReader = mysqlCommand.ExecuteReader();
                        Console.WriteLine("{0,11}\t{1,11}",
                       "GameName"," MinOfOrders");
                        Console.WriteLine("==============================");
                        while (mysqlDataReader.Read())
                        {
                            Console.WriteLine("{0,11}\t{1,11}",
                                       mysqlDataReader["GameName"],
                                       mysqlDataReader["MinOfOrders"]);
                        }
                        mysqlDataReader.Close();
                        mysqlConnection.Close();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;
                case 4:
                    try
                    {
                        SqlConnection mysqlConnection = new SqlConnection(MyDataBaseConnection + "database=ChenGameStore;Integrated Security=SSPI;");
                        SqlCommand mysqlCommand = mysqlConnection.CreateCommand();
                        mysqlCommand.CommandText = "select " +
                            "Workers." +
                            "WorkerID," +
                            "Workers.WorkerName," +
                            "sum(Orders.OrderCount) as TotalofSales" +
                            "\nfrom Orders"+
                            "\ninner join Workers on Orders.WorkerID=Workers.WorkerID"+
                            "\ngroup by Workers.WorkerID,WorkerName" +
                            "\norder by TotalOfSales desc";
                        mysqlConnection.Open();
                        SqlDataReader mysqlDataReader = mysqlCommand.ExecuteReader();
                        Console.WriteLine("{0,-10}{1,-15}{2,-25}",
                        "WorkerID","WorkerName","TotalOfSales");
                        Console.WriteLine("=======================================");
                        while (mysqlDataReader.Read())
                        {
                            Console.WriteLine("{0,-10}{1,-15}{2,-25}",
                                       mysqlDataReader["WorkerID"],
                                       mysqlDataReader["WorkerName"],
                                       mysqlDataReader["TotalOfSales"]);
                        }
                        mysqlDataReader.Close();
                        mysqlConnection.Close();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                  break;
                case 5:
                    return;
            }
        }
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("==============================================");
                Console.WriteLine("1.Create ChenGameStore DB: ");
                Console.WriteLine("2.Drop ChenGameStore DB: ");
                Console.WriteLine("3.Create Table: ");
                Console.WriteLine("4.Drop Table: ");
                Console.WriteLine("5.Delete Table content by id: (Optional)");
                Console.WriteLine("6.Show Tables: ");
                Console.WriteLine("7.Insert Table options: ");
                Console.WriteLine("8.Update Table options: ");
                Console.WriteLine("9.Create Admin:");
                Console.WriteLine("10.Join Tables:");
                Console.WriteLine("11.Count Orders:");
                Console.WriteLine("12.Exit");
                Console.WriteLine("==============================================");
                Console.Write("Choose option: ");
                int options = int.Parse(Console.ReadLine());
                if(options<1 || options >12)
                {

                    continue;
                }
                switch (options)
                {
                    case 1:

                        CreateDB();
                        break;
                    case 2:
                        DropDB();
                        break;
                    case 3:
                        CreateTable();
                        break;
                    case 4:
                       
                        DropTable();
                        break;
                    case 5:
                        Console.WriteLine("1.Games\n2.Workers\n3.Orders\n4.Back\nChoose: "); 
                        DeleteContentByID(int.Parse(Console.ReadLine()));
                        break;
                    case 6:
                        Console.WriteLine("1.Games\n2.Workers\n3.Orders\n4.Orders by date\n5.Users\n6.Back\nChoose: "); 
                        ShowTablesByNumber(int.Parse(Console.ReadLine()));
                        break;
                    case 7:
                        InsertIntoTable();
                        break;
                    case 8:
                        UpdateTableByID();
                        break;
                    case 9:
                        CreateAdmin();
                        break;
                    case 10:
                        JoinTables();
                        break;
                    case 11:
                        Console.WriteLine("1.Total orders \n2.Max orders\n3.Minimun orders\n4.Total worker sales\n5.Back\nChoose: ");
                        CountOrders(int.Parse(Console.ReadLine()));
                        break;
                    case 12: Console.WriteLine("Good Bye!"); 
                        return;
                }
                Console.WriteLine("press any key..");
                Console.ReadLine();
                Console.Clear();
            }
        }
    }
}
