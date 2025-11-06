using System.Collections;

namespace Assigment_04_Adv
{
    internal class Program
    {
        static void Main()
        {
            #region Question 1
            /*
            int[] Numbers = { 1, 6, 5, 3, 1, 3, 2, 4, 6 };

            Hashtable Frequency = new Hashtable();

            foreach (int item in Numbers)
            {
                if(Frequency.ContainsKey(item))
                {
                    Frequency[item] = (int?) Frequency[item] + 1;
                }
                else
                {
                    Frequency[item] = 1;
                }
            }

            foreach(DictionaryEntry item in Frequency)
            {
                Console.WriteLine($"Number : { item.Key} , Repeated : {item.Value}");
            }
            */
            #endregion

            #region Question 2
            /*
            Hashtable Numbers = new Hashtable();
            Numbers["1st"] = 10;
            Numbers["2nd"] = 90;
            Numbers["3rd"] = 100;
            Numbers["4th"] = 20;

            string? maxKey = null;
            int maxValue =int.MinValue; //Smallest Value

            foreach(DictionaryEntry item in Numbers)
            {
                int Value = (int)item.Value;

                if(Value > maxValue)
                {  
                    maxValue = Value; 
                    maxKey = (string)item.Key;
                }
                    
            }
            Console.WriteLine($"Key OF Highest Value is {maxKey} , its Value {maxValue}");
            */
            #endregion

            #region Question 3
            /*
            Hashtable table = new Hashtable();

            Console.WriteLine("Enter How Mant Elemnts: ");
            int.TryParse(Console.ReadLine(), out int Size);

            for(int i = 0;i <Size; i++)
            {
                Console.WriteLine($"Enter Key {i + 1} ");
                string? key = Console.ReadLine();

                Console.WriteLine($"Enter Value OF Key : {key}");
                string? Value = Console.ReadLine();

                table[key] = Value;
            }

            Console.WriteLine("Enter Target: ");
            string? TargetValue = Console.ReadLine();

            bool Result = false;

            Console.WriteLine("Keys That Have This Value: ");
            foreach(DictionaryEntry item in table)
            {
                if(item.Value.ToString() == TargetValue)//ToString --> TO Ensure That Value Is String
                {
                    Console.WriteLine(item.Key);
                    Result = true;
                }
            }

            if (!Result)
            {
                Console.WriteLine("Key Not Found");
            }
            */

            #endregion

            #region Question 4

            //Anagrams --> tea , eat , ate
            /*
            string[] words = { "eat", "tea", "tan", "ate", "nat", "bat" };

            Hashtable table = new Hashtable();

            foreach(string word in words)
            {
                char[] chars = word.ToCharArray();//convert word to letters
                Array.Sort(chars);//Sort Them Asc
                string sorted = new string(chars);//Then Convert Them To String
                //we can write it in one line by LINQ --> string sorted = new string(word.OrderBy(c => c).ToArray());

                if(!table.ContainsKey(sorted))//if key not exist add it sorted
                {
                    table[sorted] = new List<string>();//make new list to it & store its value on it,table[sorted] --> Value
                }
                 ((List<string>)table[sorted]).Add(word);//casting
            }

            foreach(DictionaryEntry item in table)
            {
                List<string> tables = (List<string>)item.Value;
                Console.WriteLine($"[{string.Join(",", tables)}]");
            }
            */
            #endregion

            #region Question 5
            //use HashSet Bec It know if there is any Duplicate  , O(1)
            /*
            int[] array = { 1, 1, 2, 2, 3, 3, 5, 4, 8 };

            HashSet<int> Table = new HashSet<int>();

            bool HasDuplicate = false;

            foreach(int num in array)
            {
                if(Table.Contains(num))
                {
                    HasDuplicate = true;
                    break;
                }
                else
                {
                    Table.Add(num);
                }
            }

            if(HasDuplicate)
            {
                Console.WriteLine("There are duplicates in the array");
            }
            else
            {
                Console.WriteLine("There Is No Duplicate ");
            }
            */
            #endregion

            #region Question 6
            /*
            SortedDictionary<int, string> Students = new SortedDictionary<int, string>();

            Students.Add(10, "Maysoon");
            Students.Add(20, "Malek");
            Students.Add(30, "Abdelrahman");
            Students.Add(40, "Mohamed");

            Console.WriteLine(Students[10]);
            Console.WriteLine(Students[20]);
            Console.WriteLine(Students[30]);
            Console.WriteLine(Students[40]);

            Students.Remove(20);
            Console.WriteLine("------------------------------");
            foreach (KeyValuePair<int,string> item in Students)
            {
                Console.WriteLine(item.Value);
            }
            */
            #endregion

            #region Question 7
            /*
            SortedList<int, string> Employees = new SortedList<int, string>();


            Employees.Add(30, "Maysoon");
            Employees.Add(20, "Salma");
            Employees.Add(10, "Farah");

            Console.WriteLine("Employee Directory:");
            foreach (var emp in Employees)
            {
                Console.WriteLine($"ID: {emp.Key}, Name: {emp.Value}");
            }//retrieve Employee in order to thier Ordered IDs
            */
            #endregion

            #region Quedtion 8
            /*
            int[] Numbers = { 1, 2, 4, 6, 7 };
            int Size = 7;

            Console.WriteLine("Missing Numbers: ");
            for(int i = 1;i <= Size; i++ )
            {
                if(Array.IndexOf(Numbers,i) == -1)// i will count from 1 to N , Array.IndexOf(Numbers, i) --> search of i in Array Numbers if exist return its index , if not exist return -1
                {
                    Console.WriteLine(i);
                }
            }
            */
            #endregion

            #region Question 9
            /*
            List<int> Numbers = new List<int> { 1, 2, 3, 2, 4, 3, 5, 1 ,6,4,8};

            HashSet<int> Unique = new HashSet<int>(Numbers);//Convert List To HashSet

            Console.WriteLine("Unique numbers:");
            foreach(int num in Unique)
            {
                Console.WriteLine(num);
            }
            */
            #endregion

            #region Question 10
            /*
            Hashtable Hash01 = new Hashtable();

            Hash01.Add(10, "Maysoon");
            Hash01.Add(20, "Salma");
            Hash01.Add(30, "Farah");

            Hashtable Hash02 = new Hashtable();

            foreach(DictionaryEntry item in Hash01)
            {
                Hash02[item.Value] = item.Key;
            }
            Console.WriteLine("Swappes Hashtable: ");
            foreach(DictionaryEntry item in Hash02)
            {
                Console.WriteLine($"{item.Key} : {item.Value}");
            }
            */
            #endregion

            #region Question 11
            /*
            HashSet<int> Set01 = new HashSet<int> { 1, 2 ,3, 4, 5 };
            HashSet<int> Set02 = new HashSet<int> { 3 , 4 , 5 , 6 };

            Set01.UnionWith(Set02);//Add to List & Remove Duplicate

            Console.WriteLine("Union: ");
            foreach(int num in Set01)
            {
                Console.WriteLine(num + "");
            }
            */
            #endregion

            #region Question 12
            /*
            Dictionary<string, int> Dict = new Dictionary<string, int>()
            {

                { "apple", 1 },
                { "animal", 2 },
                { "airport", 3 },
                { "banana", 4 }
            };

            Console.Write("Enter target: ");
            char.TryParse(Console.ReadLine(),out char Target);

            int count = 0;

            foreach(KeyValuePair<string,int> item in Dict)
            {
                if(item.Key.StartsWith(Target.ToString(), StringComparison.OrdinalIgnoreCase))//item.Key.StartsWith(Target.ToString() --> IF The Key Start With The Char That User Entered , And Ignore Case Sensetive
                {
                    count++;
                }
            }
            Console.WriteLine("Number of keys starting with '" + Target + "': " + count);
            */
            #endregion

            #region Question 13
            /*
            SortedSet<int> Numbers = new SortedSet<int> { 3, 56, 33, 6, 0, 9 };

            Console.Write("Enter target: ");
            int.TryParse(Console.ReadLine(), out int Target);

            List<int> GreaterNumbers = new List<int>();

            foreach(int num in Numbers)
            {
                if(num > Target)
                {
                    GreaterNumbers.Add(num);
                }
            }
            Console.WriteLine("Numbers greater than Target:");
            foreach (int num in GreaterNumbers)
            {
                Console.WriteLine(num);
            }
            */
            #endregion

            #region Question 14
            /*
            SortedList<string, int> Numbers = new SortedList<string, int>()
            {
                 { "10", 10 },
                 { "20", 20 },
                 { "15", 15 },
                 { "90", 90 },
                 { "44", 44 },
                 { "99", 99 }
            };

            Console.WriteLine("Keys with even values:");

            foreach(KeyValuePair<string,int> item in Numbers )
            {
                if(item.Value %2 == 0)
                {
                    Console.WriteLine(item.Key);
                }
            }
            */
            #endregion

        }
    }
}
