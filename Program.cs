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
       // string[] secondWord;

        try
        {
            // Read the entire file as a single string
            wordReader = File.ReadAllText(fileLocation, Encoding.UTF8);


            // split the words in file on new line
            words = wordReader.Split(new[] { '\n' }).ToList(); 


            //looping throug all words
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
        //the try and catch 
        try { 
            //reading the file using a basing string variable
        string  fileLocation = "C:\\Users\\Ramses\\Desktop\\words.txt";
        IList  <string> orderWords = words.ToList();
       //reading all lines in the file then splitting into words and ultimately converts into list.
       words = File.ReadAllLines(fileLocation)
            .SelectMany(line => line.Split(new[] {'\n'}))
            .ToList();
            // a time to check how long it takes to sort
            Stopwatch st = new Stopwatch();
            st.Start();
            // using  linq orderby to to sort words 
            orderWords = orderWords.OrderBy(word => word).ToList();
        //the time it takes LINQ-sort
        st.Stop();
        TimeSpan tp = st.Elapsed;

            //all sorted words printed in the for loop
            foreach (string word in orderWords)
            {
                Console.WriteLine(word);
                

            }
            
            Console.WriteLine("LINQ - sort took " + Convert.ToInt32(tp.TotalMilliseconds) + " Milli-Seconds ");


            return orderWords;
        }catch (Exception e)
        {
            // handles all exceptions 
            Console.WriteLine("not working");
            return words;
        }
        
    }



    public static IList<string> CountDistinctWords()
    {
        // file read from adress location 
        string LocationFile = File.ReadAllText("C:\\Users\\Ramses\\Desktop\\words.txt");

        // convert all words into ToLower case
       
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
        //retreaving file from location 
        string fileLocation = "C:\\Users\\Ramses\\Desktop\\words.txt";

        using (StreamReader streamReader = new StreamReader(fileLocation))
        {
            string content = streamReader.ReadToEnd();

         //splitting words by new line 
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
        string fileLocation = "C:\\Users\\Ramses\\Desktop\\words.txt";
        //using lambda expression and then calling the endswith func to get all words 
        //ending with the letter D
        return File.ReadLines(fileLocation)
            .SelectMany(line => line.Split(new[] {'\n' }))
            .Where(word => word.EndsWith("d", StringComparison.OrdinalIgnoreCase)).ToList();
    }
    static IList<string> StartsWithR()
    {
        string fileLocation = "C:\\Users\\Ramses\\Desktop\\words.txt";
        //using the lambda to get all the words which begins with the 
        //letter R by implememnting startwith func
        return File.ReadLines(fileLocation)
            .SelectMany(line => line.Split(new[] { '\n' }))
            .Where(word => word.StartsWith("r", StringComparison.OrdinalIgnoreCase)).ToList();
    }
    static IList<string> GreaterThenThree()
    {
        string fileLocation = "C:\\Users\\Ramses\\Desktop\\words.txt";
        //implementing lambda and retrieving all words which are greater then 3 and start with "a" also ignoring 
        //upper and lower case at where.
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
        
        
       
        while (!menu)
        {
            Menu();
            choice = Console.ReadLine();
            
            switch (choice)
            {

                case "1":

                    words = wordFunc();
                    Console.WriteLine("The number of words are " + (words.Count-1));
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
                    Console.WriteLine("The number of distinct words are: " + (words.Count-1));
                   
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
                    Console.WriteLine("the number of words startin with r :" + (words.Count - 1));
                    break;
                case "9":
                    words = GreaterThenThree();
                    foreach (string word in words) 
                    {
                        Console.WriteLine(word);
                    }
                    Console.WriteLine("words which are greater thenn three and start with a :" + (words.Count - 1));
                    break;
                case "x":
                    Console.WriteLine("Succesfully Ended Application: ");
                    break;
                default:
                    Console.Write("please make anotehr choice");

                    
                    break;
            }


        }

      
    }

   

}



        
