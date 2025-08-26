// variable setup
int looper = 0;
string file = "Mario.txt";
string? choicer;






// loops through program as long as the user wants too
while (looper == 0)
{
    Console.WriteLine("Hello, do you wish to append to the Mario.txt? Y/N");
    choicer = Console.ReadLine().ToUpper();

    if (choicer.Equals("Y"))
    {
        StreamWriter sw = new(file);
        //works up to here so far
        Console.WriteLine("How many characters do you wish to add? ");
        int x = Convert.ToInt32(Console.ReadLine());
        string? name;
        string? relation;

        for (int i = 1; i <= x; i++)
        {
            Console.WriteLine("Enter character name: ");
            name = Console.ReadLine();

            Console.WriteLine("Enter character relation to mario: ");
            relation = Console.ReadLine();

            sw.WriteLine("{0},{1},{2}", i, name, relation);
        }

        sw.Close();



    }
    else
    {
        Console.WriteLine("Do you wish to see the Mario.txt file? Y/N");
        choicer = Console.ReadLine().ToUpper();

        if (choicer.Equals("Y"))
        {
            StreamReader sr = new(file);

            while (!sr.EndOfStream)
            {
                string? line = sr.ReadLine();
                string[] arr = String.IsNullOrEmpty(line) ? [] : line.Split(',');



                Console.WriteLine(" Id: {0}\n Name: {1}\n Relationship: {2}", arr[0], arr[1], arr[2]);


            }
            sr.Close();


        }








    }

    Console.WriteLine("Do you wish to close the program? Y/N");
    choicer = Console.ReadLine().ToUpper();

    if (choicer.Equals("Y"))
    {
        looper = 1;
    }









}