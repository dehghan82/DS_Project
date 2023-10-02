using System;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace DS_Project
{
    public class Genre
    {
        public string name;
        int index = 0;
        string[] Words = new string[750];
        public Genre(string name, string[] str)
        {
            for (index = 0; index < str.Length; index++)
            {
                Words[index] = str[index].Replace(" ", "");
            }
            this.name = name;
        }
        public bool Contains(string a)
        {
            foreach (string i in Words)
            {
                if (i == a)
                {
                    return true;
                }
            }
            return false;
        }
    }
    public class Graph
    {
        int v;
        List<int>[] neighbours;
        public Graph(int v)
        {
            this.v = v;

            neighbours = new List<int>[v];

            for (int i = 0; i < v; i++)
            {
                neighbours[i] = new List<int>();
            }
        }

        public void new_edge(int start, int stop, int index)
        {
            neighbours[start - index].Add(stop - index);
            neighbours[stop - index].Add(start - index);
        }

        public void dfs(int v, bool[] visited)
        {
            visited[v] = true;
            foreach (int x in neighbours[v])
            {
                if (!visited[x])
                {
                    Console.Write("-" + (x + 5501));
                    dfs(x, visited);
                }
            }
        }
        public void connected()
        {
            int books = 0;
            bool[] visited = new bool[v];
            for (int i = 0; i < v; i++)
            {
                if (!visited[i] && neighbours[i].Count > 0)
                {
                    Console.Write("book " + (books + 1) + ": " + (i + 5501));
                    dfs(i, visited);
                    Console.WriteLine();
                    books++;
                }
            }
            Console.WriteLine("Number of books: " + books);
        }
        public void FindMaxClique()
        {
            List<int> Qmax = new List<int>();
            List<int> Q = new List<int>();
            List<int> N;
            List<int> CN = new List<int>();
            List<int> CNmax = new List<int>();
            int Vmax;

            for (int i = 0; i < v; i++)
            {
                N = new List<int>(neighbours[i]);
                Q.Add(i);
                while (true)
                {
                    Vmax = -1;
                    foreach (int j in N)
                    {
                        foreach (int k in neighbours[j])
                        {
                            if (N.Contains(k))
                            {
                                CN.Add(k);
                            }
                        }
                        if (CN.Count > CNmax.Count)
                        {
                            CNmax.Clear();
                            CNmax.AddRange(CN);
                            Vmax = j;
                        }
                        CN.Clear();
                    }
                    if (Vmax == -1)
                    {
                        if (N.Count > 0)
                        {
                            Q.Add(N[0]);
                        }
                    }
                    else
                    {
                        Q.Add(Vmax);
                    }
                    if (Q.Count > Qmax.Count)
                    {
                        Qmax.Clear();
                        Qmax.AddRange(Q);
                    }
                    N.Clear();
                    N.AddRange(CNmax);
                    CNmax.Clear();
                    if (Vmax == -1)
                    {
                        break;
                    }
                }
                Q.Clear();
            }
            if (Qmax.Count < 2)
            {
                Console.WriteLine("There is no book!");
            }
            else
            {
                Console.Write("Largest complete book: ");
                foreach (int i in Qmax)
                {
                    Console.Write("(" + (i + 1101) + ") ");
                }
                Console.WriteLine("\n" + "Number of pages: " + Qmax.Count);
            }
        }
    }
    class Program
    {
        public static void Preprocess(Genre[] Genres)
        {
            Process currentProcess = Process.GetCurrentProcess();
            var watch = Stopwatch.StartNew();
            watch.Start();
            string adjectives_a = "\\c#\\term 3\\DS\\project\\DS_Project\\Genres\\Adjectives.txt";
            string adjectives_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\Genres\\Adjectives.txt";
            string adjectives_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\Genres\Adjectives.txt";
            string[] str = new string[750];
            str = File.ReadAllLines(adjectives_d);
            Genre genre = new Genre("Adjectives", str);
            Genres[0] = genre;
            string animal_a = "\\c#\\term 3\\DS\\project\\DS_Project\\Genres\\animal.txt";
            string animal_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\Genres\\animal.txt";
            string animal_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\Genres\animal.txt";
            str = File.ReadAllLines(animal_d);
            genre = new Genre("animal", str);
            Genres[1] = genre;
            string binarynumber_a = "\\c#\\term 3\\DS\\project\\DS_Project\\Genres\\BinaryNumber.txt";
            string binarynumber_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\Genres\\BinaryNumber.txt";
            string binarynumber_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\Genres\BinaryNumber.txt";
            str = File.ReadAllLines(binarynumber_d);
            genre = new Genre("BinaryNumber", str);
            Genres[2] = genre;
            string colors_a = "\\c#\\term 3\\DS\\project\\DS_Project\\Genres\\Colors.txt";
            string colors_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\Genres\\Colors.txt";
            string colors_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\Genres\Colors.txt";
            str = File.ReadAllLines(colors_d);
            genre = new Genre("Colors", str);
            Genres[3] = genre;
            string computer_a = "\\c#\\term 3\\DS\\project\\DS_Project\\Genres\\computer.txt";
            string computer_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\Genres\\computer.txt";
            string computer_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\Genres\computer.txt";
            str = File.ReadAllLines(computer_d);
            genre = new Genre("computer", str);
            Genres[4] = genre;
            string crime_a = "\\c#\\term 3\\DS\\project\\DS_Project\\Genres\\Crime.txt";
            string crime_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\Genres\\Crime.txt";
            string crime_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\Genres\Crime.txt";
            str = File.ReadAllLines(crime_d);
            genre = new Genre("Crime", str);
            Genres[5] = genre;
            string cubenumber_a = "\\c#\\term 3\\DS\\project\\DS_Project\\Genres\\CubeNumber.txt";
            string cubenumber_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\Genres\\CubeNumber.txt";
            string cubenumber_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\Genres\CubeNumber.txt";
            str = File.ReadAllLines(cubenumber_d);
            genre = new Genre("CubeNumber", str);
            Genres[6] = genre;
            string food_a = "\\c#\\term 3\\DS\\project\\DS_Project\\Genres\\food.txt";
            string food_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\Genres\\food.txt";
            string food_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\Genres\food.txt";
            str = File.ReadAllLines(food_d);
            genre = new Genre("food", str);
            Genres[7] = genre;
            string fruits_a = "\\c#\\term 3\\DS\\project\\DS_Project\\Genres\\Fruits.txt";
            string fruits_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\Genres\\Fruits.txt";
            string fruits_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\Genres\Fruits.txt";
            str = File.ReadAllLines(fruits_d);
            genre = new Genre("Fruits", str);
            Genres[8] = genre;
            string furnitures_a = "\\c#\\term 3\\DS\\project\\DS_Project\\Genres\\Furnitures.txt";
            string furnitures_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\Genres\\Furnitures.txt";
            string furnitures_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\Genres\Furnitures.txt";
            str = File.ReadAllLines(furnitures_d);
            genre = new Genre("Furnitures", str);
            Genres[9] = genre;
            string music_a = "\\c#\\term 3\\DS\\project\\DS_Project\\Genres\\Music.txt";
            string music_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\Genres\\Music.txt";
            string music_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\Genres\Music.txt";
            str = File.ReadAllLines(music_d);
            genre = new Genre("Music", str);
            Genres[10] = genre;
            string organs_a = "\\c#\\term 3\\DS\\project\\DS_Project\\Genres\\Organs.txt";
            string organs_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\Genres\\Organs.txt";
            string organs_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\Genres\Organs.txt";
            str = File.ReadAllLines(organs_d);
            genre = new Genre("Organs", str);
            Genres[11] = genre;
            string politics_a = "\\c#\\term 3\\DS\\project\\DS_Project\\Genres\\Politics.txt";
            string politics_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\Genres\\Politics.txt";
            string politics_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\Genres\Politics.txt";
            str = File.ReadAllLines(politics_d);
            genre = new Genre("Politics", str);
            Genres[12] = genre;
            string primenumber_a = "\\c#\\term 3\\DS\\project\\DS_Project\\Genres\\PrimeNumber.txt";
            string primenumber_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\Genres\\PrimeNumber.txt";
            string primenumber_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\Genres\PrimeNumber.txt";
            str = File.ReadAllLines(primenumber_d);
            genre = new Genre("PrimeNumber", str);
            Genres[13] = genre;
            string sports_a = "\\c#\\term 3\\DS\\project\\DS_Project\\Genres\\Sports.txt";
            string sports_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\Genres\\Sports.txt";
            string sports_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\Genres\Sports.txt";
            str = File.ReadAllLines(sports_d);
            genre = new Genre("Sports", str);
            Genres[14] = genre;
            string squarenumber_a = "\\c#\\term 3\\DS\\project\\DS_Project\\Genres\\SquareNumber.txt";
            string squarenumber_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\Genres\\SquareNumber.txt";
            string squarenumber_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\Genres\SquareNumber.txt";
            str = File.ReadAllLines(squarenumber_d);
            genre = new Genre("SquareNumber", str);
            Genres[15] = genre;
            string temperature_a = "\\c#\\term 3\\DS\\project\\DS_Project\\Genres\\temperature.txt";
            string temperature_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\Genres\\temperature.txt";
            string temperature_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\Genres\temperature.txt";
            str = File.ReadAllLines(temperature_d);
            genre = new Genre("temperature", str);
            Genres[16] = genre;
            string time_a = "\\c#\\term 3\\DS\\project\\DS_Project\\Genres\\time.txt";
            string time_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\Genres\\time.txt";
            string time_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\Genres\time.txt";
            str = File.ReadAllLines(time_d);
            genre = new Genre("time", str);
            Genres[17] = genre;
           

            for (int page = 10001; page <= 20000; page++)
            {

                Dictionary<string, string> genreofpaper = new Dictionary<string, string>();
                string path_a = "\\c#\\term 3\\DS\\project\\ds-project\\ds-project\\DataSet\\";
                string path_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\DataSet\\";
                string path_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\DataSet\";
                //string[] lines = new string[99];
                string[] lines = File.ReadAllLines(path_d + "Text_" + page.ToString() + ".txt");
                var str0 = lines[0].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[1].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[2].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str1 = lines[11].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[12].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[13].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str2 = lines[22].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[23].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[24].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str3 = lines[33].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[34].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[35].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str4 = lines[44].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[45].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[46].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str5 = lines[55].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[56].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[57].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str6 = lines[66].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[67].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[68].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str7 = lines[77].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[78].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[79].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str8 = lines[88].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[89].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[90].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                string genre0 = GetGenreMainParagraph(str0);
                string genre1 = GetGenreMainParagraph(str1);
                string genre2 = GetGenreMainParagraph(str2);
                string genre3 = GetGenreMainParagraph(str3);
                string genre4 = GetGenreMainParagraph(str4);
                string genre5 = GetGenreMainParagraph(str5);
                string genre6 = GetGenreMainParagraph(str6);
                string genre7 = GetGenreMainParagraph(str7);
                string genre8 = GetGenreMainParagraph(str8);

                var allWords = File.ReadAllText(path_d + "Text_" + page.ToString() + ".txt").Split(new[] { " ", "  ", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                genreofpaper.Add(genre0, allWords[0] + "-");
                genreofpaper.Add(genre1, allWords[110] + "-");
                genreofpaper.Add(genre2, allWords[220] + "-");
                genreofpaper.Add(genre3, allWords[330] + "-");
                genreofpaper.Add(genre4, allWords[440] + "-");
                genreofpaper.Add(genre5, allWords[550] + "-");
                genreofpaper.Add(genre6, allWords[660] + "-");
                genreofpaper.Add(genre7, allWords[770] + "-");
                genreofpaper.Add(genre8, allWords[880] + "-");
                for (int i = 0; i < allWords.Length; i++)
                {



                    if (0 < i && i <= 109)
                    {
                        genreofpaper[genre0] += allWords[i] + "-";
                    }
                    else if (110 < i && i <= 219)
                    {
                        genreofpaper[genre1] += allWords[i] + "-";
                    }
                    else if (220 < i && i <= 329)
                    {
                        genreofpaper[genre2] += allWords[i] + "-";
                    }
                    else if (330 < i && i <= 439)
                    {
                        genreofpaper[genre3] += allWords[i] + "-";
                    }
                    else if (440 < i && i <= 549)
                    {
                        genreofpaper[genre4] += allWords[i] + "-";
                    }
                    else if (550 < i && i <= 659)
                    {
                        genreofpaper[genre5] += allWords[i] + "-";
                    }
                    else if (660 < i && i <= 769)
                    {
                        genreofpaper[genre6] += allWords[i] + "-";
                    }
                    else if (770 < i && i <= 879)
                    {
                        genreofpaper[genre7] += allWords[i] + "-";
                    }
                    else if (880 < i && i <= 989)
                    {
                        genreofpaper[genre8] += allWords[i] + "-";
                    }

                }

                Paper_3_5[page - 10001] = genreofpaper;
            }

            for (int page = 50001; page <= 55000; page++)
            {
                Dictionary<string, string> genreofpaper = new Dictionary<string, string>();
                string path_a = "\\c#\\term 3\\DS\\project\\ds-project\\ds-project\\DataSet\\";
                string path_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\DataSet\\";
                string path_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\DataSet\";
                //string[] lines = new string[99];
                string[] lines = File.ReadAllLines(path_d + "Text_" + page.ToString() + ".txt");
                var str0 = lines[0].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[1].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[2].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str1 = lines[11].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[12].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[13].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str2 = lines[22].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[23].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[24].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str3 = lines[33].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[34].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[35].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str4 = lines[44].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[45].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[46].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str5 = lines[55].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[56].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[57].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str6 = lines[66].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[67].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[68].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str7 = lines[77].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[78].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[79].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str8 = lines[88].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[89].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[90].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                string genre0 = GetGenreMainParagraph(str0);
                string genre1 = GetGenreMainParagraph(str1);
                string genre2 = GetGenreMainParagraph(str2);
                string genre3 = GetGenreMainParagraph(str3);
                string genre4 = GetGenreMainParagraph(str4);
                string genre5 = GetGenreMainParagraph(str5);
                string genre6 = GetGenreMainParagraph(str6);
                string genre7 = GetGenreMainParagraph(str7);
                string genre8 = GetGenreMainParagraph(str8);

                var allWords = File.ReadAllText(path_d + "Text_" + page.ToString() + ".txt").Split(new[] { " ", "  ", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                genreofpaper.Add(genre0, allWords[0] + "-");
                genreofpaper.Add(genre1, allWords[110] + "-");
                genreofpaper.Add(genre2, allWords[220] + "-");
                genreofpaper.Add(genre3, allWords[330] + "-");
                genreofpaper.Add(genre4, allWords[440] + "-");
                genreofpaper.Add(genre5, allWords[550] + "-");
                genreofpaper.Add(genre6, allWords[660] + "-");
                genreofpaper.Add(genre7, allWords[770] + "-");
                genreofpaper.Add(genre8, allWords[880] + "-");
                for (int i = 0; i < allWords.Length; i++)
                {



                    if (0 < i && i <= 109)
                    {
                        genreofpaper[genre0] += allWords[i] + "-";
                    }
                    else if (110 < i && i <= 219)
                    {
                        genreofpaper[genre1] += allWords[i] + "-";
                    }
                    else if (220 < i && i <= 329)
                    {
                        genreofpaper[genre2] += allWords[i] + "-";
                    }
                    else if (330 < i && i <= 439)
                    {
                        genreofpaper[genre3] += allWords[i] + "-";
                    }
                    else if (440 < i && i <= 549)
                    {
                        genreofpaper[genre4] += allWords[i] + "-";
                    }
                    else if (550 < i && i <= 659)
                    {
                        genreofpaper[genre5] += allWords[i] + "-";
                    }
                    else if (660 < i && i <= 769)
                    {
                        genreofpaper[genre6] += allWords[i] + "-";
                    }
                    else if (770 < i && i <= 879)
                    {
                        genreofpaper[genre7] += allWords[i] + "-";
                    }
                    else if (880 < i && i <= 989)
                    {
                        genreofpaper[genre8] += allWords[i] + "-";
                    }

                }

                Paper_4[page - 50001] = genreofpaper;
            }
            for (int page = 5501; page <= 6000; page++)
            {

                Dictionary<string, string> genreofpaper = new Dictionary<string, string>();
                string path_a = "\\c#\\term 3\\DS\\project\\ds-project\\ds-project\\DataSet\\";
                string path_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\DataSet\\";
                string path_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\DataSet\";
                //string[] lines = new string[99];
                string[] lines = File.ReadAllLines(path_d + "Text_" + page.ToString() + ".txt");
                var str0 = lines[0].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[1].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[2].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str1 = lines[11].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[12].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[13].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str2 = lines[22].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[23].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[24].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str3 = lines[33].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[34].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[35].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str4 = lines[44].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[45].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[46].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str5 = lines[55].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[56].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[57].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str6 = lines[66].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[67].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[68].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str7 = lines[77].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[78].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[79].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str8 = lines[88].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[89].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[90].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                string genre0 = GetGenreMainParagraph(str0);
                string genre1 = GetGenreMainParagraph(str1);
                string genre2 = GetGenreMainParagraph(str2);
                string genre3 = GetGenreMainParagraph(str3);
                string genre4 = GetGenreMainParagraph(str4);
                string genre5 = GetGenreMainParagraph(str5);
                string genre6 = GetGenreMainParagraph(str6);
                string genre7 = GetGenreMainParagraph(str7);
                string genre8 = GetGenreMainParagraph(str8);

                var allWords = File.ReadAllText(path_d + "Text_" + page.ToString() + ".txt").Split(new[] { " ", "  ", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                genreofpaper.Add(genre0, allWords[0] + "-");
                genreofpaper.Add(genre1, allWords[110] + "-");
                genreofpaper.Add(genre2, allWords[220] + "-");
                genreofpaper.Add(genre3, allWords[330] + "-");
                genreofpaper.Add(genre4, allWords[440] + "-");
                genreofpaper.Add(genre5, allWords[550] + "-");
                genreofpaper.Add(genre6, allWords[660] + "-");
                genreofpaper.Add(genre7, allWords[770] + "-");
                genreofpaper.Add(genre8, allWords[880] + "-");
                for (int i = 0; i < allWords.Length; i++)
                {



                    if (0 < i && i <= 109)
                    {
                        genreofpaper[genre0] += allWords[i] + "-";
                    }
                    else if (110 < i && i <= 219)
                    {
                        genreofpaper[genre1] += allWords[i] + "-";
                    }
                    else if (220 < i && i <= 329)
                    {
                        genreofpaper[genre2] += allWords[i] + "-";
                    }
                    else if (330 < i && i <= 439)
                    {
                        genreofpaper[genre3] += allWords[i] + "-";
                    }
                    else if (440 < i && i <= 549)
                    {
                        genreofpaper[genre4] += allWords[i] + "-";
                    }
                    else if (550 < i && i <= 659)
                    {
                        genreofpaper[genre5] += allWords[i] + "-";
                    }
                    else if (660 < i && i <= 769)
                    {
                        genreofpaper[genre6] += allWords[i] + "-";
                    }
                    else if (770 < i && i <= 879)
                    {
                        genreofpaper[genre7] += allWords[i] + "-";
                    }
                    else if (880 < i && i <= 989)
                    {
                        genreofpaper[genre8] += allWords[i] + "-";
                    }

                }

                Paper_6_7[page - 5501] = genreofpaper;
            }
            for (int page = 1101; page <= 1200; page++)
            {
                Dictionary<string, string> genreofpaper = new Dictionary<string, string>();
                string path_a = "\\c#\\term 3\\DS\\project\\ds-project\\ds-project\\DataSet\\";
                string path_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\DataSet\\";
                string path_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\DataSet\";

                string[] lines = File.ReadAllLines(path_d + "Text_" + page.ToString() + ".txt");
                var str0 = lines[0].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[1].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[2].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str1 = lines[11].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[12].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[13].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str2 = lines[22].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[23].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[24].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str3 = lines[33].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[34].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[35].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str4 = lines[44].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[45].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[46].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str5 = lines[55].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[56].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[57].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str6 = lines[66].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[67].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[68].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str7 = lines[77].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[78].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[79].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str8 = lines[88].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[89].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[90].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                string genre0 = GetGenreMainParagraph(str0);
                string genre1 = GetGenreMainParagraph(str1);
                string genre2 = GetGenreMainParagraph(str2);
                string genre3 = GetGenreMainParagraph(str3);
                string genre4 = GetGenreMainParagraph(str4);
                string genre5 = GetGenreMainParagraph(str5);
                string genre6 = GetGenreMainParagraph(str6);
                string genre7 = GetGenreMainParagraph(str7);
                string genre8 = GetGenreMainParagraph(str8);

                var allWords = File.ReadAllText(path_d + "Text_" + page.ToString() + ".txt").Split(new[] { " ", "  ", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                genreofpaper.Add(genre0, allWords[0] + "-");
                genreofpaper.Add(genre1, allWords[110] + "-");
                genreofpaper.Add(genre2, allWords[220] + "-");
                genreofpaper.Add(genre3, allWords[330] + "-");
                genreofpaper.Add(genre4, allWords[440] + "-");
                genreofpaper.Add(genre5, allWords[550] + "-");
                genreofpaper.Add(genre6, allWords[660] + "-");
                genreofpaper.Add(genre7, allWords[770] + "-");
                genreofpaper.Add(genre8, allWords[880] + "-");
                for (int i = 0; i < allWords.Length; i++)
                {



                    if (0 < i && i <= 109)
                    {
                        genreofpaper[genre0] += allWords[i] + "-";
                    }
                    else if (110 < i && i <= 219)
                    {
                        genreofpaper[genre1] += allWords[i] + "-";
                    }
                    else if (220 < i && i <= 329)
                    {
                        genreofpaper[genre2] += allWords[i] + "-";
                    }
                    else if (330 < i && i <= 439)
                    {
                        genreofpaper[genre3] += allWords[i] + "-";
                    }
                    else if (440 < i && i <= 549)
                    {
                        genreofpaper[genre4] += allWords[i] + "-";
                    }
                    else if (550 < i && i <= 659)
                    {
                        genreofpaper[genre5] += allWords[i] + "-";
                    }
                    else if (660 < i && i <= 769)
                    {
                        genreofpaper[genre6] += allWords[i] + "-";
                    }
                    else if (770 < i && i <= 879)
                    {
                        genreofpaper[genre7] += allWords[i] + "-";
                    }
                    else if (880 < i && i <= 989)
                    {
                        genreofpaper[genre8] += allWords[i] + "-";
                    }

                }

                Paper_8[page - 1101] = genreofpaper;
            }
            watch.Stop();
            long usedMemory = currentProcess.PrivateMemorySize64;
            Console.WriteLine("time(s) = " + Math.Round((decimal)watch.ElapsedMilliseconds / 1000, 2));
            Console.WriteLine("memory(MB) = " + usedMemory / 1024 / 1024);
        }

        public static Dictionary<string, string>[] Paper_3_5 = new Dictionary<string, string>[10000];
        public static Dictionary<string, string>[] Paper_4 = new Dictionary<string, string>[5000];
        public static Dictionary<string, string>[] Paper_6_7 = new Dictionary<string, string>[500];
        public static Dictionary<string, string>[] Paper_8 = new Dictionary<string, string>[100];
        public static Dictionary<string, string>[] paper_1 = new Dictionary<string, string>[100000];
        static public Genre[] Genres = new Genre[18];
        public static string ConvertGenre(string genre)
        {
            switch (genre)
            {
                case "Adjectives":
                    return "11";
                case "animal":
                    return "12";
                case "BinaryNumber":
                    return "13";
                case "Colors":
                    return "14";
                case "computer":
                    return "15";
                case "Crime":
                    return "16";
                case "CubeNumber":
                    return "17";
                case "food":
                    return "18";
                case "Fruits":
                    return "19";
                case "Furnitures":
                    return "20";
                case "Music":
                    return "21";
                case "Organs":
                    return "22";
                case "Politics":
                    return "23";
                case "PrimeNumber":
                    return "24";
                case "Sports":
                    return "25";
                case "SquareNumber":
                    return "26";
                case "temperature":
                    return "27";
                case "time":
                    return "28";
                default:
                    return "Unknown";

            }
        }
        public static string GetGenre(string word)
        {
            string Result = "";
            if (word.Contains(":"))
                return "28";
            if (word.Contains("temperature_"))
                return "27";
            if (word.Contains("SquareNumber_"))
                return "26";
            if (word.Contains("PrimeNumber_"))
                return "24";
            if (word.Contains("CubeNumber_"))
                return "17";
            if (word.Contains("BinaryNumber_"))
                return "13";
            if (Genres[0].Contains(word))
                Result += "11-";
            if (Genres[1].Contains(word))
                Result += "12-";
            if (Genres[3].Contains(word))
                Result += "14-";
            if (Genres[4].Contains(word))
                Result += "15-";
            if (Genres[5].Contains(word))
                Result += "16-";
            if (Genres[7].Contains(word))
                Result += "18-";
            if (Genres[8].Contains(word))
                Result += "19-";
            if (Genres[9].Contains(word))
                Result += "20-";
            if (Genres[10].Contains(word))
                Result += "21-";
            if (Genres[11].Contains(word))
                Result += "22-";
            if (Genres[12].Contains(word))
                Result += "23-";
            if (Genres[14].Contains(word))
                Result += "25-";
            if (Result == "")
            {
                return null;
            }
            Result = Result.Remove(Result.Length - 1, 1);
            return Result;
        }
        public static string GetGenreMainParagraph(string[] words)
        {
            int a = words.Length - 1;
            for (int i = 0; i < a; i++)
            {
                string[] s1 = GetGenre(words[i]).Split("-");
                string[] s2 = GetGenre(words[i + 1]).Split("-");
                var listCommon = s1.Where(x => s2.Contains(x)).ToArray();
                if (listCommon.Length == 1)
                {
                    return listCommon[0];
                }
            }
            return null;
        }
        public static string pargenre(string[] words)
        {
            int a = words.Length - 1;
            for (int i = 0; i < a; i++)
            {
                string[] s1 = GetGenre(words[i]).Split("-");
                string[] s2 = GetGenre(words[i + 1]).Split("-");
                List<string> commonlist = new List<string>();
                for (int j = 0; j < s1.Length; j++)
                {
                    for (int x = 0; x < s2.Length; x++)
                    {
                        if (s1[j] == s2[x])
                        {
                            commonlist.Add(s1[j]);
                        }
                    }
                }
                if (commonlist.Count == 1)
                {
                    return commonlist[0];
                }
            }
            return null;
        }
        public static bool IsThereNTimes(int index, string word, int N)
        {
            string path_a = "\\c#\\term 3\\DS\\project\\ds-project\\ds-project\\DataSet\\Text_";
            string path_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\DataSet\\Text_";
            string path_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\DataSet\";
            var txt = File.ReadAllText(path_d + "Text_" + index.ToString() + ".txt").Split(new[] { " ", "  ", "   ", "\n", "\r" }, StringSplitOptions.None);
            int counter = 0;
            foreach (string w in txt)
            {
                if (w == word)
                {
                    counter++;
                }
                if (counter >= N)
                {
                    return true;
                }
            }
            return false;
        }
        public static void Part_1(string word, int freq)
        {
            Process currentProcess = Process.GetCurrentProcess();
            var watch = Stopwatch.StartNew();
            string path_a = "\\c#\\term 3\\DS\\project\\ds-project\\ds-project\\DataSet\\Text_";
            string path_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\DataSet\\Text_";
            string path_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\DataSet\";
            string[] str = new string[99];
            int maincounter = 0;
            watch.Start();
            for (int i = 0; i < 100000; i++)
            {
                int counter = 0;
                str = File.ReadAllLines(path_d + "text_" + i.ToString() + ".txt");
                foreach (string s in str)
                {
                    string[] a = s.Split(new[] { "  ", " ", "   " }, StringSplitOptions.None);
                    foreach (string q in a)
                    {
                        if (q == word)
                        {
                            counter++;
                        }
                    }
                    if (counter >= freq)
                    {
                        break;

                    }
                }
                if (counter >= freq)
                {
                    maincounter++;
                }
            }
           
            long usedMemory = currentProcess.PrivateMemorySize64;
            watch.Stop();
            Console.WriteLine(maincounter);
            Console.WriteLine("time(s) = " + Math.Round((decimal)watch.ElapsedMilliseconds / 1000, 2));
            Console.WriteLine("memory(MB) = " + usedMemory / 1024 / 1024);
        }
        public static int Part_2(string Genre)
        {
            Process currentProcess = Process.GetCurrentProcess();
            var watch = Stopwatch.StartNew();
            string path_a = "\\c#\\term 3\\DS\\project\\ds-project\\ds-project\\DataSet\\Text_";
            string path_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\DataSet\";
            string path_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\DataSet\\Text_";
            string[] str = new string[99];
            int maincounter = 0;
            watch.Start();
            for (int i = 0; i < 100000; i++)
            {
                str = File.ReadAllLines(path_d + "Text_" + i.ToString() + ".txt");
                var str2 = str[44].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(str[45].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(str[46].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();

                if (GetGenreMainParagraph(str2) == Genre)
                {
                    maincounter++;
                    //File.AppendAllText(@"C:\Users\Lenovo\Documents\ds dr rahmani\output2.txt", i + Environment.NewLine);
                }
            }
            long usedMemory = currentProcess.PrivateMemorySize64;
            watch.Stop();
            Console.WriteLine(maincounter);
            Console.WriteLine("time(s) = " + Math.Round((decimal)watch.ElapsedMilliseconds / 1000, 2));
            Console.WriteLine("memory(MB) = " + usedMemory / 1024 / 1024);
            return maincounter;
        }
        public static void Part_3(int index, string Genre, int N)
        {
            Process currentProcess = Process.GetCurrentProcess();
            var watch = Stopwatch.StartNew();
            //int counter = 0;
            string path_a = "\\c#\\term 3\\DS\\project\\ds-project\\ds-project\\DataSet\\";
            string path_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\DataSet\\";
            string path_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\DataSet\";
            //var str = File.ReadAllText(path_d + "Text_" + index.ToString() + ".txt").Split(new[] { " ", "  ", "   ", "\n", "\r" }, StringSplitOptions.None);
            Dictionary<string, string> genreofpaper = new Dictionary<string, string>();
            //string[] lines = new string[99];
            string[] lines = File.ReadAllLines(path_d + "Text_" + index.ToString() + ".txt");
            var str0 = lines[0].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[1].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[2].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
            var str1 = lines[11].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[12].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[13].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
            var str2 = lines[22].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[23].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[24].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
            var str3 = lines[33].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[34].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[35].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
            var str4 = lines[44].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[45].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[46].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
            var str5 = lines[55].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[56].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[57].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
            var str6 = lines[66].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[67].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[68].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
            var str7 = lines[77].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[78].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[79].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
            var str8 = lines[88].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[89].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[90].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
            string genre0 = GetGenreMainParagraph(str0);
            string genre1 = GetGenreMainParagraph(str1);
            string genre2 = GetGenreMainParagraph(str2);
            string genre3 = GetGenreMainParagraph(str3);
            string genre4 = GetGenreMainParagraph(str4);
            string genre5 = GetGenreMainParagraph(str5);
            string genre6 = GetGenreMainParagraph(str6);
            string genre7 = GetGenreMainParagraph(str7);
            string genre8 = GetGenreMainParagraph(str8);

            var allWords = File.ReadAllText(path_d + "Text_" + index.ToString() + ".txt").Split(new[] { " ", "  ", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            genreofpaper.Add(genre0, allWords[0] + "-");
            genreofpaper.Add(genre1, allWords[110] + "-");
            genreofpaper.Add(genre2, allWords[220] + "-");
            genreofpaper.Add(genre3, allWords[330] + "-");
            genreofpaper.Add(genre4, allWords[440] + "-");
            genreofpaper.Add(genre5, allWords[550] + "-");
            genreofpaper.Add(genre6, allWords[660] + "-");
            genreofpaper.Add(genre7, allWords[770] + "-");
            genreofpaper.Add(genre8, allWords[880] + "-");
            for (int i = 0; i < allWords.Length; i++)
            {


                if (0 < i && i <= 109)
                {
                    genreofpaper[genre0] += allWords[i] + "-";
                }
                else if (110 < i && i <= 219)
                {
                    genreofpaper[genre1] += allWords[i] + "-";
                }
                else if (220 < i && i <= 329)
                {
                    genreofpaper[genre2] += allWords[i] + "-";
                }
                else if (330 < i && i <= 439)
                {
                    genreofpaper[genre3] += allWords[i] + "-";
                }
                else if (440 < i && i <= 549)
                {
                    genreofpaper[genre4] += allWords[i] + "-";
                }
                else if (550 < i && i <= 659)
                {
                    genreofpaper[genre5] += allWords[i] + "-";
                }
                else if (660 < i && i <= 769)
                {
                    genreofpaper[genre6] += allWords[i] + "-";
                }
                else if (770 < i && i <= 879)
                {
                    genreofpaper[genre7] += allWords[i] + "-";
                }
                else if (880 < i && i <= 989)
                {
                    genreofpaper[genre8] += allWords[i] + "-";
                }

            }
            if (genreofpaper.ContainsKey(Genre) == false)
            {
                
                Console.WriteLine("\nNumber of adjacent papers = " + 0);
            }
            else
            {
                int cnt = 0;
                for (int i = 10001; i <= 20000; i++)
                {

                    if (Paper_3_5[i - 10001].ContainsKey(Genre) && index!=i)
                    {
                        var wordsingenre = genreofpaper[Genre].Split('-');
                        
                        var page=Paper_3_5[i-10001][Genre].Split('-');
                        var Commons = page.Where(x => wordsingenre.Contains(x));
                        
                        if (Commons.Count() >= N)
                        {
                            cnt++;
                        }
                        Console.WriteLine(i);
                    }
                   
                    
                }
                Console.WriteLine("\nNumber of adjacent papers = " + cnt);
            }
            
            watch.Stop();
            long usedMemory = currentProcess.PrivateMemorySize64;
            Console.WriteLine("time(s) = " + Math.Round((decimal)watch.ElapsedMilliseconds / 1000, 2));
            Console.WriteLine("memory(MB) = " + usedMemory / 1024 / 1024);
        }
        public static void Part_4(int index, int N)
        {
            Process currentProcess = Process.GetCurrentProcess();
            var watch = Stopwatch.StartNew();
            string path_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\DataSet\\Text_";
            string path_a = "\\c#\\term 3\\DS\\project\\ds-project\\ds-project\\DataSet\\Text_";
            string path_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\DataSet\";
            Dictionary<string, string> genreofpaper = new Dictionary<string, string>();
            //string[] lines = new string[99];
            string[] lines = File.ReadAllLines(path_d + "Text_" + index.ToString() + ".txt");
            var str0 = lines[0].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[1].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[2].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
            var str1 = lines[11].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[12].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[13].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
            var str2 = lines[22].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[23].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[24].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
            var str3 = lines[33].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[34].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[35].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
            var str4 = lines[44].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[45].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[46].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
            var str5 = lines[55].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[56].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[57].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
            var str6 = lines[66].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[67].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[68].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
            var str7 = lines[77].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[78].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[79].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
            var str8 = lines[88].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[89].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[90].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
            string genre0 = GetGenreMainParagraph(str0);
            string genre1 = GetGenreMainParagraph(str1);
            string genre2 = GetGenreMainParagraph(str2);
            string genre3 = GetGenreMainParagraph(str3);
            string genre4 = GetGenreMainParagraph(str4);
            string genre5 = GetGenreMainParagraph(str5);
            string genre6 = GetGenreMainParagraph(str6);
            string genre7 = GetGenreMainParagraph(str7);
            string genre8 = GetGenreMainParagraph(str8);

            var allWords = File.ReadAllText(path_d + "Text_" + index.ToString() + ".txt").Split(new[] { " ", "  ", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            genreofpaper.Add(genre0, allWords[0] + "-");
            genreofpaper.Add(genre1, allWords[110] + "-");
            genreofpaper.Add(genre2, allWords[220] + "-");
            genreofpaper.Add(genre3, allWords[330] + "-");
            genreofpaper.Add(genre4, allWords[440] + "-");
            genreofpaper.Add(genre5, allWords[550] + "-");
            genreofpaper.Add(genre6, allWords[660] + "-");
            genreofpaper.Add(genre7, allWords[770] + "-");
            genreofpaper.Add(genre8, allWords[880] + "-");
            for (int i = 0; i < allWords.Length; i++)
            {


                if (0 < i && i <= 109)
                {
                    genreofpaper[genre0] += allWords[i] + "-";
                }
                else if (110 < i && i <= 219)
                {
                    genreofpaper[genre1] += allWords[i] + "-";
                }
                else if (220 < i && i <= 329)
                {
                    genreofpaper[genre2] += allWords[i] + "-";
                }
                else if (330 < i && i <= 439)
                {
                    genreofpaper[genre3] += allWords[i] + "-";
                }
                else if (440 < i && i <= 549)
                {
                    genreofpaper[genre4] += allWords[i] + "-";
                }
                else if (550 < i && i <= 659)
                {
                    genreofpaper[genre5] += allWords[i] + "-";
                }
                else if (660 < i && i <= 769)
                {
                    genreofpaper[genre6] += allWords[i] + "-";
                }
                else if (770 < i && i <= 879)
                {
                    genreofpaper[genre7] += allWords[i] + "-";
                }
                else if (880 < i && i <= 989)
                {
                    genreofpaper[genre8] += allWords[i] + "-";
                }

            }

            int cnt = 0; ;
                for (int i = 50001; i <= 55000; i++)
                {
                    for (int j = 11; j < 29; j++)
                    {
                     
                        if (genreofpaper.ContainsKey(j.ToString()) && Paper_4[i - 50001].ContainsKey(j.ToString()) && index != i)
                        {
                            var wordsingenre = genreofpaper[j.ToString()].Split('-');

                            var page = Paper_4[i - 50001][j.ToString()].Split('-');
                            var Commons = page.Where(x => wordsingenre.Contains(x));

                            if (Commons.Count() >= N)
                            {
                                cnt++;
                                Console.WriteLine(i);
                                break;
                            }

                        }
                    }


               
               
            }
            Console.WriteLine("\nNumber of adjacent papers = " + cnt);
            watch.Stop();
            long usedMemory = currentProcess.PrivateMemorySize64;
            Console.WriteLine("time(s) = " + Math.Round((decimal)watch.ElapsedMilliseconds / 1000, 2));
            Console.WriteLine("memory(MB) = " + usedMemory / 1024 / 1024);
        }
        public static void Part_5(int index, int M, int N)
        {
            Process currentProcess = Process.GetCurrentProcess();
            var watch = Stopwatch.StartNew();
            //int counter = 0;
            string path_a = "\\c#\\term 3\\DS\\project\\ds-project\\ds-project\\DataSet\\";
            string path_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\DataSet\\";
            string path_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\DataSet\";
            //var str = File.ReadAllText(path_d + "Text_" + index.ToString() + ".txt").Split(new[] { " ", "  ", "   ", "\n", "\r" }, StringSplitOptions.None);
            Dictionary<string, string> genreofpaper = new Dictionary<string, string>();
            //string[] lines = new string[99];
            string[] lines = File.ReadAllLines(path_d + "Text_" + index.ToString() + ".txt");
            var str0 = lines[0].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[1].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[2].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
            var str1 = lines[11].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[12].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[13].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
            var str2 = lines[22].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[23].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[24].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
            var str3 = lines[33].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[34].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[35].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
            var str4 = lines[44].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[45].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[46].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
            var str5 = lines[55].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[56].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[57].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
            var str6 = lines[66].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[67].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[68].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
            var str7 = lines[77].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[78].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[79].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
            var str8 = lines[88].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[89].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[90].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
            string genre0 = GetGenreMainParagraph(str0);
            string genre1 = GetGenreMainParagraph(str1);
            string genre2 = GetGenreMainParagraph(str2);
            string genre3 = GetGenreMainParagraph(str3);
            string genre4 = GetGenreMainParagraph(str4);
            string genre5 = GetGenreMainParagraph(str5);
            string genre6 = GetGenreMainParagraph(str6);
            string genre7 = GetGenreMainParagraph(str7);
            string genre8 = GetGenreMainParagraph(str8);

            var allWords = File.ReadAllText(path_d + "Text_" + index.ToString() + ".txt").Split(new[] { " ", "  ", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            genreofpaper.Add(genre0, allWords[0] + "-");
            genreofpaper.Add(genre1, allWords[110] + "-");
            genreofpaper.Add(genre2, allWords[220] + "-");
            genreofpaper.Add(genre3, allWords[330] + "-");
            genreofpaper.Add(genre4, allWords[440] + "-");
            genreofpaper.Add(genre5, allWords[550] + "-");
            genreofpaper.Add(genre6, allWords[660] + "-");
            genreofpaper.Add(genre7, allWords[770] + "-");
            genreofpaper.Add(genre8, allWords[880] + "-");
            for (int i = 0; i < allWords.Length; i++)
            {


                if (0 < i && i <= 109)
                {
                    genreofpaper[genre0] += allWords[i] + "-";
                }
                else if (110 < i && i <= 219)
                {
                    genreofpaper[genre1] += allWords[i] + "-";
                }
                else if (220 < i && i <= 329)
                {
                    genreofpaper[genre2] += allWords[i] + "-";
                }
                else if (330 < i && i <= 439)
                {
                    genreofpaper[genre3] += allWords[i] + "-";
                }
                else if (440 < i && i <= 549)
                {
                    genreofpaper[genre4] += allWords[i] + "-";
                }
                else if (550 < i && i <= 659)
                {
                    genreofpaper[genre5] += allWords[i] + "-";
                }
                else if (660 < i && i <= 769)
                {
                    genreofpaper[genre6] += allWords[i] + "-";
                }
                else if (770 < i && i <= 879)
                {
                    genreofpaper[genre7] += allWords[i] + "-";
                }
                else if (880 < i && i <= 989)
                {
                    genreofpaper[genre8] += allWords[i] + "-";
                }

            }
            
           
                int cnt = 0;
            for (int i = 10001; i <= 20000; i++)
            {
                int cntgenres = 0;
                for (int j = 11; j < 29; j++)
                {

                    if (genreofpaper.ContainsKey(j.ToString()) && Paper_3_5[i - 10001].ContainsKey(j.ToString()) && index != i)
                    {
                        var wordsingenre = genreofpaper[j.ToString()].Split('-');

                        var page = Paper_3_5[i - 10001][j.ToString()].Split('-');
                        var Commons = page.Where(x => wordsingenre.Contains(x));

                        if (Commons.Count() >= N)
                        {
                            cntgenres++;

                        }

                    }
                }
                if (cntgenres == M)
                {
                    Console.WriteLine(i);
                    cnt++;
                }


            } 
                Console.WriteLine("\nNumber of adjacent papers = " + cnt);
            

            watch.Stop();
            long usedMemory = currentProcess.PrivateMemorySize64;
            Console.WriteLine("time(s) = " + Math.Round((decimal)watch.ElapsedMilliseconds / 1000, 2));
            Console.WriteLine("memory(MB) = " + usedMemory / 1024 / 1024);
        }
        public static void part_6(string Genre, int N)
        {
            Process currentProcess = Process.GetCurrentProcess();
            var watch = Stopwatch.StartNew();
            watch.Start();
            string path_a = "\\c#\\term 3\\DS\\project\\ds-project\\ds-project\\DataSet\\";
            string path_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\DataSet\";
            string path_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\DataSet\\";
            Graph g = new Graph(500);
            for (int j = 5501; j < 6000; j++)
            {
               
                Dictionary<string, string> genreofpaper = new Dictionary<string, string>();
                
                string[] lines = File.ReadAllLines(path_d + "Text_" + j.ToString() + ".txt");
                var str0 = lines[0].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[1].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[2].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str1 = lines[11].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[12].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[13].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str2 = lines[22].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[23].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[24].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str3 = lines[33].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[34].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[35].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str4 = lines[44].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[45].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[46].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str5 = lines[55].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[56].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[57].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str6 = lines[66].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[67].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[68].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str7 = lines[77].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[78].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[79].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str8 = lines[88].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[89].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[90].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                string genre0 = GetGenreMainParagraph(str0);
                string genre1 = GetGenreMainParagraph(str1);
                string genre2 = GetGenreMainParagraph(str2);
                string genre3 = GetGenreMainParagraph(str3);
                string genre4 = GetGenreMainParagraph(str4);
                string genre5 = GetGenreMainParagraph(str5);
                string genre6 = GetGenreMainParagraph(str6);
                string genre7 = GetGenreMainParagraph(str7);
                string genre8 = GetGenreMainParagraph(str8);

                var allWords = File.ReadAllText(path_d + "Text_" + j.ToString() + ".txt").Split(new[] { " ", "  ", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                genreofpaper.Add(genre0, allWords[0] + "-");
                genreofpaper.Add(genre1, allWords[110] + "-");
                genreofpaper.Add(genre2, allWords[220] + "-");
                genreofpaper.Add(genre3, allWords[330] + "-");
                genreofpaper.Add(genre4, allWords[440] + "-");
                genreofpaper.Add(genre5, allWords[550] + "-");
                genreofpaper.Add(genre6, allWords[660] + "-");
                genreofpaper.Add(genre7, allWords[770] + "-");
                genreofpaper.Add(genre8, allWords[880] + "-");
                for (int i = 0; i < allWords.Length; i++)
                {


                    if (0 < i && i <= 109)
                    {
                        genreofpaper[genre0] += allWords[i] + "-";
                    }
                    else if (110 < i && i <= 219)
                    {
                        genreofpaper[genre1] += allWords[i] + "-";
                    }
                    else if (220 < i && i <= 329)
                    {
                        genreofpaper[genre2] += allWords[i] + "-";
                    }
                    else if (330 < i && i <= 439)
                    {
                        genreofpaper[genre3] += allWords[i] + "-";
                    }
                    else if (440 < i && i <= 549)
                    {
                        genreofpaper[genre4] += allWords[i] + "-";
                    }
                    else if (550 < i && i <= 659)
                    {
                        genreofpaper[genre5] += allWords[i] + "-";
                    }
                    else if (660 < i && i <= 769)
                    {
                        genreofpaper[genre6] += allWords[i] + "-";
                    }
                    else if (770 < i && i <= 879)
                    {
                        genreofpaper[genre7] += allWords[i] + "-";
                    }
                    else if (880 < i && i <= 989)
                    {
                        genreofpaper[genre8] += allWords[i] + "-";
                    }

                }

                    int cnt = 0;
                    for (int i = j+1; i <= 6000; i++)
                    {

                        if (Paper_6_7[i - 5501].ContainsKey(Genre) && j != i && genreofpaper.ContainsKey(Genre))
                        {
                            var wordsingenre = genreofpaper[Genre].Split('-');

                            var page = Paper_6_7[i - 5501][Genre].Split('-');
                            var Commons = page.Where(x => wordsingenre.Contains(x));

                            if (Commons.Count() >= N)
                            {
                                g.new_edge(j, i,5501);
                            }
                          
                        }


                    }
                    
                
            }
            g.connected();
            watch.Stop();
            long usedMemory = currentProcess.PrivateMemorySize64;
            Console.WriteLine("time(s) = " + Math.Round((decimal)watch.ElapsedMilliseconds / 1000, 2));
            Console.WriteLine("memory(MB) = " + usedMemory / 1024 / 1024);
        }
        public static void part_7(string Genre, int n, string word, int N)
        {
            Process currentProcess = Process.GetCurrentProcess();
            var watch = Stopwatch.StartNew();
            watch.Start();
            string path_a = "\\c#\\term 3\\DS\\project\\ds-project\\ds-project\\DataSet\\";
            string path_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\DataSet\";
            string path_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\DataSet\\";
            Graph g = new Graph(500);
            for (int j = 5501; j < 6000; j++)
            {

                Dictionary<string, string> genreofpaper = new Dictionary<string, string>();

                string[] lines = File.ReadAllLines(path_d + "Text_" + j.ToString() + ".txt");
                var str0 = lines[0].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[1].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[2].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str1 = lines[11].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[12].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[13].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str2 = lines[22].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[23].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[24].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str3 = lines[33].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[34].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[35].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str4 = lines[44].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[45].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[46].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str5 = lines[55].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[56].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[57].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str6 = lines[66].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[67].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[68].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str7 = lines[77].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[78].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[79].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str8 = lines[88].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[89].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[90].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                string genre0 = GetGenreMainParagraph(str0);
                string genre1 = GetGenreMainParagraph(str1);
                string genre2 = GetGenreMainParagraph(str2);
                string genre3 = GetGenreMainParagraph(str3);
                string genre4 = GetGenreMainParagraph(str4);
                string genre5 = GetGenreMainParagraph(str5);
                string genre6 = GetGenreMainParagraph(str6);
                string genre7 = GetGenreMainParagraph(str7);
                string genre8 = GetGenreMainParagraph(str8);

                var allWords = File.ReadAllText(path_d + "Text_" + j.ToString() + ".txt").Split(new[] { " ", "  ", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                genreofpaper.Add(genre0, allWords[0] + "-");
                genreofpaper.Add(genre1, allWords[110] + "-");
                genreofpaper.Add(genre2, allWords[220] + "-");
                genreofpaper.Add(genre3, allWords[330] + "-");
                genreofpaper.Add(genre4, allWords[440] + "-");
                genreofpaper.Add(genre5, allWords[550] + "-");
                genreofpaper.Add(genre6, allWords[660] + "-");
                genreofpaper.Add(genre7, allWords[770] + "-");
                genreofpaper.Add(genre8, allWords[880] + "-");
                for (int i = 0; i < allWords.Length; i++)
                {


                    if (0 < i && i <= 109)
                    {
                        genreofpaper[genre0] += allWords[i] + "-";
                    }
                    else if (110 < i && i <= 219)
                    {
                        genreofpaper[genre1] += allWords[i] + "-";
                    }
                    else if (220 < i && i <= 329)
                    {
                        genreofpaper[genre2] += allWords[i] + "-";
                    }
                    else if (330 < i && i <= 439)
                    {
                        genreofpaper[genre3] += allWords[i] + "-";
                    }
                    else if (440 < i && i <= 549)
                    {
                        genreofpaper[genre4] += allWords[i] + "-";
                    }
                    else if (550 < i && i <= 659)
                    {
                        genreofpaper[genre5] += allWords[i] + "-";
                    }
                    else if (660 < i && i <= 769)
                    {
                        genreofpaper[genre6] += allWords[i] + "-";
                    }
                    else if (770 < i && i <= 879)
                    {
                        genreofpaper[genre7] += allWords[i] + "-";
                    }
                    else if (880 < i && i <= 989)
                    {
                        genreofpaper[genre8] += allWords[i] + "-";
                    }

                }

                int cnt = 0;
                for (int i = j + 1; i <= 6000; i++)
                {

                    if (Paper_6_7[i - 5501].ContainsKey(Genre) && j != i && genreofpaper.ContainsKey(Genre))
                    {
                        var wordsingenre = genreofpaper[Genre].Split('-');

                        var page = Paper_6_7[i - 5501][Genre].Split('-');
                        var Commons = page.Where(x => wordsingenre.Contains(x));

                        if (Commons.Count() >= N)
                        {
                            if (IsThereNTimes(i, word, N) && IsThereNTimes(j, word, N))
                            {
                                g.new_edge(j,i, 5501);
                            }
                        }

                    }


                }


            }
            g.connected();
            watch.Stop();
            long usedMemory = currentProcess.PrivateMemorySize64;
            Console.WriteLine("time(s) = " + Math.Round((decimal)watch.ElapsedMilliseconds / 1000, 2));
            Console.WriteLine("memory(MB) = " + usedMemory / 1024 / 1024);
        }
        public static void part_8(string Genre, int N)
        {
            Process currentProcess = Process.GetCurrentProcess();
            var watch = Stopwatch.StartNew();
            watch.Start();
            string path_a = "\\c#\\term 3\\DS\\project\\ds-project\\ds-project\\DataSet\\Text_";
            string path_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\DataSet\\Text_";
            string path_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\DataSet\";
            Graph g = new Graph(100);
            for (int j = 1101; j < 1200; j++)
            {
                Dictionary<string, string> genreofpaper = new Dictionary<string, string>();

                string[] lines = File.ReadAllLines(path_d + "Text_" + j.ToString() + ".txt");
                var str0 = lines[0].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[1].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[2].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str1 = lines[11].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[12].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[13].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str2 = lines[22].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[23].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[24].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str3 = lines[33].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[34].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[35].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str4 = lines[44].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[45].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[46].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str5 = lines[55].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[56].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[57].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str6 = lines[66].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[67].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[68].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str7 = lines[77].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[78].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[79].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                var str8 = lines[88].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None).Union(lines[89].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).Union(lines[90].Split(new[] { "  ", " ", "   " }, StringSplitOptions.None)).ToArray();
                string genre0 = GetGenreMainParagraph(str0);
                string genre1 = GetGenreMainParagraph(str1);
                string genre2 = GetGenreMainParagraph(str2);
                string genre3 = GetGenreMainParagraph(str3);
                string genre4 = GetGenreMainParagraph(str4);
                string genre5 = GetGenreMainParagraph(str5);
                string genre6 = GetGenreMainParagraph(str6);
                string genre7 = GetGenreMainParagraph(str7);
                string genre8 = GetGenreMainParagraph(str8);

                var allWords = File.ReadAllText(path_d + "Text_" + j.ToString() + ".txt").Split(new[] { " ", "  ", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                genreofpaper.Add(genre0, allWords[0] + "-");
                genreofpaper.Add(genre1, allWords[110] + "-");
                genreofpaper.Add(genre2, allWords[220] + "-");
                genreofpaper.Add(genre3, allWords[330] + "-");
                genreofpaper.Add(genre4, allWords[440] + "-");
                genreofpaper.Add(genre5, allWords[550] + "-");
                genreofpaper.Add(genre6, allWords[660] + "-");
                genreofpaper.Add(genre7, allWords[770] + "-");
                genreofpaper.Add(genre8, allWords[880] + "-");
                for (int i = 0; i < allWords.Length; i++)
                {


                    if (0 < i && i <= 109)
                    {
                        genreofpaper[genre0] += allWords[i] + "-";
                    }
                    else if (110 < i && i <= 219)
                    {
                        genreofpaper[genre1] += allWords[i] + "-";
                    }
                    else if (220 < i && i <= 329)
                    {
                        genreofpaper[genre2] += allWords[i] + "-";
                    }
                    else if (330 < i && i <= 439)
                    {
                        genreofpaper[genre3] += allWords[i] + "-";
                    }
                    else if (440 < i && i <= 549)
                    {
                        genreofpaper[genre4] += allWords[i] + "-";
                    }
                    else if (550 < i && i <= 659)
                    {
                        genreofpaper[genre5] += allWords[i] + "-";
                    }
                    else if (660 < i && i <= 769)
                    {
                        genreofpaper[genre6] += allWords[i] + "-";
                    }
                    else if (770 < i && i <= 879)
                    {
                        genreofpaper[genre7] += allWords[i] + "-";
                    }
                    else if (880 < i && i <= 989)
                    {
                        genreofpaper[genre8] += allWords[i] + "-";
                    }

                }

                int cnt = 0;
                for (int i = j + 1; i <= 1200; i++)
                {

                    if (Paper_8[i - 1101].ContainsKey(Genre) && j != i && genreofpaper.ContainsKey(Genre))
                    {
                        var wordsingenre = genreofpaper[Genre].Split('-');

                        var page = Paper_8[i - 1101][Genre].Split('-');
                        var Commons = page.Where(x => wordsingenre.Contains(x));

                        if (Commons.Count() >= N)
                        {
                            g.new_edge(j, i, 1101);
                        }

                    }


                }


            }
            g.FindMaxClique();
            watch.Stop();
            long usedMemory = currentProcess.PrivateMemorySize64;
            Console.WriteLine("time(s) = " + Math.Round((decimal)watch.ElapsedMilliseconds / 1000, 2));
            Console.WriteLine("memory(MB) = " + usedMemory / 1024 / 1024);
        }
        static void Main()
        {
            Console.WriteLine("Preprocessing....");
            Preprocess(Genres);
            int MenuIndex = 1;
            for (; ; )
            {
                try
                {
                    MenuIndex = int.Parse(Console.ReadLine());
                }
                catch
                {
                    Console.WriteLine("Enter again!");
                    continue;
                }
                if (MenuIndex == 0)
                {
                    break;
                }
                else if (MenuIndex == 1)
                {
                    Console.WriteLine("Enter the word");
                    string word = Console.ReadLine();
                    Console.WriteLine("Enter the frequency:");
                    int freq = int.Parse(Console.ReadLine());
                    Part_1(word, freq);
                }
                else if (MenuIndex == 2)
                {
                    Console.WriteLine("Enter the genre:");
                    string Genre = Console.ReadLine();
                    Part_2(ConvertGenre(Genre));
                }
                else if (MenuIndex == 3)
                {
                    Console.WriteLine("Enter the index of paper :");
                    int index = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter the N :");
                    int N = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter the Genre : ");
                    string genre = Console.ReadLine();
                    Part_3(index, ConvertGenre(genre), N);
                }
                else if (MenuIndex == 4)
                {
                    Console.WriteLine("Enter the index of paper :");
                    int index = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter the N :");
                    int N = int.Parse(Console.ReadLine());
                    Part_4(index, N);
                }
                else if (MenuIndex == 5)
                {
                    Console.WriteLine("Enter the index of paper :");
                    int index = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter the N :");
                    int N = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter the M :");
                    int M = int.Parse(Console.ReadLine());
                    Part_5(index, M, N);
                }
                else if (MenuIndex == 6)
                {
                    Console.WriteLine("Enter the genre:");
                    string genre = Console.ReadLine();
                    Console.WriteLine("Enter the N for adjacency:");
                    int n = int.Parse(Console.ReadLine());
                    part_6(ConvertGenre(genre), n);
                }
                else if (MenuIndex == 7)
                {
                    Console.WriteLine("Enter the genre: ");
                    string genre = Console.ReadLine();
                    Console.WriteLine("Enter the n for adjacency:");
                    int n = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter the word:");
                    string word = Console.ReadLine();
                    Console.WriteLine("Enter the N for word:");
                    int N = int.Parse(Console.ReadLine());
                    part_7(ConvertGenre(genre), n, word, N);
                }
                else if (MenuIndex == 8)
                {
                    Console.WriteLine("Enter the genre:");
                    string genre = Console.ReadLine();
                    Console.WriteLine("Enter the N for adjacency:");
                    int n = int.Parse(Console.ReadLine());
                    part_8(ConvertGenre(genre), n);
                }
                else if (MenuIndex == 9)
                {
                    string path_d = @"C:\Users\Lenovo\Documents\ds dr rahmani\ds-project\ds-project\DataSet\";
                    string path_m = "\\Users\\Lotus\\Desktop\\Univercity\\Data Structure\\Project\\ds-project\\DataSet\\Text_";
                    Process currentProcess = Process.GetCurrentProcess();
                    var watch = Stopwatch.StartNew();
                    string path_a = "\\c#\\term 3\\DS\\project\\ds-project\\ds-project\\DataSet\\Text_";
                    watch.Start();
                    for (int i = 0; i < 100000; i++)
                    {
                        File.ReadAllLines(path_d + "Text_" + i.ToString() + ".txt");
                    }
                    long usedMemory = currentProcess.PrivateMemorySize64;
                    watch.Stop();
                    Console.WriteLine("time(s) = " + Math.Round((decimal)watch.ElapsedMilliseconds / 1000, 2));
                    Console.WriteLine("memory(MB) = " + usedMemory / 1024 / 1024);
                }
            }
        }
    }
}



