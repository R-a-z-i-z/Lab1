using System;
using System.Linq;
using System.IO;
using System.Diagnostics.Metrics;
using System.Linq.Expressions;
using System.Diagnostics.Tracing;
using System.Text;
using System.Text.RegularExpressions;
using System.Diagnostics;

namespace Assignemnt1;

class Lab1
{
   public static void Menu()
    {
        
        Console.WriteLine("1.Import Words from File");
        Console.WriteLine("2.Bubble Sort words");
        Console.WriteLine("3.LINQ/Lambda sort words");
        Console.WriteLine("4.Count the Distinct Words");
        Console.WriteLine("5.Take the last 50 words");
        Console.WriteLine("6.Reverse print the words");
        Console.WriteLine("7.Get and display words that end with 'd' and display the count");
        Console.WriteLine("8.Get and display words that start with ‘r’ and display the count");
        Console.WriteLine("9.Get and display words that are more than 3 characters long and start with the letter 'a', and display the count");
        Console.WriteLine("10. Exit");
        Console.WriteLine("Please enter a choice");



    }
    
   
    static IList<string> BubbleSort(IList<string> words) 
    {
        if(words.Count == 0) 
        {
            Console.WriteLine("run first  option");
            return new List<string>();
        }

        int n = words.Count-1;
        String temp;
        IList<string> wordsSorted = words;
        // creating and starting of the time calculations here
        Stopwatch st = new Stopwatch();
        st.Start(); 
        //implementing the bubble sort calc
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                if (wordsSorted[j].CompareTo(wordsSorted[i]) <= 0)
                {
                    temp = wordsSorted[i];
                    wordsSorted[i] = wordsSorted[j];
                    wordsSorted[j] = temp;
                    
                }
            }
        }
        //ending of the caluclation and also the timer
        st.Stop();
        TimeSpan tp = st.Elapsed;
        foreach (string word in wordsSorted) 
        {
            Console.WriteLine(word);

        }

        Console.WriteLine("Bubble sort took " + Convert.ToInt32(tp.TotalMilliseconds) + " Milli-Seconds ");





        return words;
    }
  
    static IList<string> wordFunc()
    {
        string wordReader;
        string fileLocation = "C:\\Users\\Ramses\\Desktop\\words.txt";
        int count = 0;
        IList<string> words = new List<string>();
        string[] secondWord;

        try
        {
            // Read the entire file as a single string
            wordReader = File.ReadAllText(fileLocation, Encoding.UTF8);


            // split the words in file based on new line
            words = wordReader.Split(new[] { '\n' }).ToList(); 


            // Process each word
            foreach (string word in words)
            {
                
               
                Console.WriteLine(word);

            }
           



        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("File not found.");
        }
        catch (Exception e)
        {
            Console.WriteLine("An error occurred: " + e.Message);
        }
        
        return words;

    }
     static IList<string> LINQSort(IList<string>words)
    {
        try { 
        string  fileLocation = "C:\\Users\\Ramses\\Desktop\\words.txt";
        IList  <string> orderWords = words.ToList();
       
       words = File.ReadAllLines(fileLocation)
            .SelectMany(line => line.Split(new[] {'\n'}))
            .ToList();

            Stopwatch st = new Stopwatch();
            st.Start();
            orderWords = orderWords.OrderBy(word => word).ToList();

        st.Stop();
        TimeSpan tp = st.Elapsed;

            foreach (string word in orderWords)
            {
                Console.WriteLine(word);
                

            }
            Console.WriteLine("LINQ - sort took " + Convert.ToInt32(tp.TotalMilliseconds) + " Milli-Seconds ");


            return orderWords;
        }catch (Exception e)
        {
            Console.WriteLine("not working");
            return words;
        }
        
    }



    public static IList<string> CountDistinctWords()
    {
        // Read the .txt file
        string LocationFile = File.ReadAllText("C:\\Users\\Ramses\\Desktop\\words.txt");

        // Remove punctuation and convert to lowercase
       
        string[] words = LocationFile.ToLower()
                               .Split('\n')
                               .Select(word => new string(word.Where(c => Char.IsLetterOrDigit(c)).ToArray()))
                               .ToArray();

        // Get the distinct words using LINQ
        IList<string> distinctWords = words.Distinct().ToList();

        return distinctWords;
    }



    public static IList<string> FiftyLastWords()
    {
        string fileLocation = "C:\\Users\\Ramses\\Desktop\\words.txt";
        int count = 50;

        // Reading the text file from file location  
        string locationContainer = File.ReadAllText(fileLocation);

        // convert all to lower-case
        
        string[] words = locationContainer.ToLower().Split("\n");

        // Take the last fifty words
        IList<string> lastFiftyWords = words.Skip(Math.Max(0, words.Length - count)).ToList();

        return lastFiftyWords;
    }


     static IList<string> BackToFrontFunc()
    {
        IList<string> words = new List<string>();

        string filePath = "C:\\Users\\Ramses\\Desktop\\words.txt";

        using (StreamReader streamReader = new StreamReader(filePath))
        {
            string content = streamReader.ReadToEnd();

         
            string[] wordsArray = content.ToLower()
                                       .Split('\n');

            //  words in reverse order
            for (int i = wordsArray.Length - 1; i >= 0; i--)
            {
                words.Add(wordsArray[i]);
            }
        }

        return words;
    }


    static IList<string> EndWithD()
    {
        string file = "C:\\Users\\Ramses\\Desktop\\words.txt";

        return File.ReadLines(file)
            .SelectMany(line => line.Split(new[] {'\n' }))
            .Where(word => word.EndsWith("d", StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
    static IList<string> StartsWithR()
    {
        string file = "C:\\Users\\Ramses\\Desktop\\words.txt";

        return File.ReadLines(file)
            .SelectMany(line => line.Split(new[] { '\n' }))
            .Where(word => word.StartsWith("r", StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
    static IList<string> GreaterThenThree()
    {
        string fileLocation = "C:\\Users\\Ramses\\Desktop\\words.txt";
        return File.ReadLines(fileLocation)
            .SelectMany(line => line.Split(new[] { '\n' }))
            .Where(word => word.Length > 3 && word.Contains("a", StringComparison.OrdinalIgnoreCase)).ToList();
    }











    static void Main(string[] args)
    {
       //Lab1 lab = new Lab1();
        bool menu=false;
        string choice;
        IList<string> words = new List<string>();
        
        string filePath = "";
       
        while (!menu)
        {
            Menu();
            choice = Console.ReadLine();
            
            switch (choice)
            {

                case "1":

                    words = wordFunc();
                    Console.WriteLine("the number of words are " + (words.Count-1));
                    //CountWords();

                    break;
                case "2":
                    BubbleSort(words);
                    break;
                case "3":

                   words = LINQSort(words);
                  
                    break;
                case "4":
                   words = CountDistinctWords();
                    Console.WriteLine("the number of distinct words are: " + (words.Count));
                   
                    break;
                case "5":
                     words = FiftyLastWords();
                    Console.WriteLine("The Last Fifty Words: ");
                    foreach (string word in words)
                    {
                        Console.WriteLine(word);
                    }

                    break;
                case "6":
                    words = BackToFrontFunc();
                    foreach (string word in words) 
                    {
                        Console.WriteLine(word);
                    }
                    break;
                case "7":
                    words = EndWithD();
                    foreach (string word in words)
                    {
                        Console.WriteLine(word);
                        
                    }
                    Console.WriteLine("the number of words ending with d :" + (words.Count - 1));
                    break;
                case "8":
                    words = StartsWithR();
                    foreach (string word in words)
                    {
                        Console.WriteLine(word);

                    }
                    Console.WriteLine("the number of words ending with d :" + (words.Count - 1));
                    break;
                case "9":
                    words = GreaterThenThree();
                    foreach (string word in words) 
                    {
                        Console.WriteLine(word);
                    }
                    Console.WriteLine("the number of words ending with d :" + (words.Count - 1));
                    break;
                default:
                    Console.Write("please make anotehr choice");
                    
                    break;
            }


        }

      
    }

   

}



        
