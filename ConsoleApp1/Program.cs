using System;
namespace ConsoleApp1
{
    internal class Program
    {

        static void wordsprocessor()
        { //part1

            Console.WriteLine("enter words , Input: ");
            string input = Console.ReadLine();
            List<string> words = input.Split(' ').ToList();

            Console.WriteLine("total words:" + words.Count);

            for (int i = 0; i < words.Count; i++)
            { words[i] = words[i].ToLower(); }

            HashSet<string> unique = new HashSet<string>(words);
            Console.WriteLine("unique words:" + string.Join(", ", unique));

            Dictionary<string, int> counter = new Dictionary<string, int>();

            foreach (string w in words)
            {
                if (counter.ContainsKey(w))
                    counter[w]++;
                else
                    counter.Add(w, 1);

            }

            var orderofwords = counter.OrderByDescending(w => w.Value);

            foreach (var word in orderofwords)
            {
                Console.WriteLine(word.Key + " -> " + word.Value);
            }

        }


       //part 2 stack

        static bool Isbalanced(string Bracket)
        {

            Stack<char> stack = new Stack<char>();
            foreach (char b in Bracket)
            { 
              if (b =='(' || b=='[' || b=='{')
                    stack.Push(b);

             else if (b == ')' || b == ']' || b == '}')
                {
                    if(stack.Count ==0)
                        return false;

                    char top = stack.Pop();
                    if(b==')' && top!='(')
                            return false;

                    if (b == ']' && top != '[')
                            return false;

                    if (b == '}' && top != '{')
                            return false;
                }
            }
            return stack.Count == 0;

        }


        //part 2  queue

        static void printjob()
        {
            Queue<string> job = new Queue<string>();

            int choice = 0;

            while (choice != 4)
            {
                Console.WriteLine(" 1) Add job   2) Print next   3) Peek   4) Exit");
                Console.WriteLine("choose: ");
                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("enter job name :");
                        string j = Console.ReadLine();
                        job.Enqueue(j);

                        Console.WriteLine("job added");
                        break;

                    case 2:
                        if (job.Count > 0)
                            Console.WriteLine("Print : " + job.Dequeue());
                        else
                            Console.WriteLine("queue is empty");
                        break;

                    case 3:

                        if (job.Count > 0)
                            Console.WriteLine("next job : " + job.Peek());
                        else
                            Console.WriteLine("queue is empty");
                        break;

                    case 4:
                        Console.WriteLine("exit");
                        break;

                    default:

                        Console.WriteLine("invalid choice");
                        break;

                }

            } 
        }



        //part 3.a
         class Box<T>
        {
            public T Value { get; set; }
            public Box(T val) 
            { Value = val; }

            public string getdescription()
            {
                return "value :"+ Value;
            }
        }
       
        
        //3.b
        
        public static T Max<T>(T a, T b) where T : IComparable<T>
        {
            if (a.CompareTo(b) > 0)
                return a;
            else 
                return b;

        }

// List<int> is better than Array list because it is strongly typed. It stores only integers and does not require boxing or unboxing.
// It also prevents inserting values of the wrong data type.














































        static void Main(string[] args)
        {
      //1
            wordsprocessor();

            //2.a
            Console.WriteLine(Isbalanced("{[()]}"));
            Console.WriteLine(Isbalanced("{[(])}"));
            Console.WriteLine(Isbalanced("(("));
            //2.b
            printjob();

            // 3
       
            Box<int> box1 = new Box<int>(100);
            Box<string> box2 = new Box<string>("Hello");
            Box<double> box3 = new Box<double>(15.5);

            Console.WriteLine(box1.getdescription());
            Console.WriteLine(box2.getdescription());
            Console.WriteLine(box3.getdescription());

            Console.WriteLine("Max int: " + Max(10, 20));
            Console.WriteLine("Max string: " + Max("Apple", "Banana"));
            Console.WriteLine("Max double: " + Max(5.5, 2.3));






















        }
    }
}
