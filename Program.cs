namespace PilotakFeladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> fileData = ReadDataFromFile("pilotak.csv");

            Console.WriteLine($"3. feladat: {fileData.Count}");

            Console.WriteLine($"4. feladat: {fileData[fileData.Count - 1].Split(";")[0]}");

            Console.WriteLine("5. feladat:");
            foreach (string data in BornBefore1901(fileData))
            {
                string[] rowSplit = data.Split(";");
                Console.WriteLine($"\t{rowSplit[0]} ({rowSplit[1]}.)");
            }

            Console.WriteLine($"6. feladat: {SmallestRaceNumPilot(fileData)}");

            Console.Write($"7. feladat: ");

            List<int> duplicatedNums = DuplicatedRaceNumbers(fileData);
            foreach (var data in duplicatedNums)
            {
                if (duplicatedNums.IndexOf(data) == duplicatedNums.Count - 1)
                {
                    Console.WriteLine($"{data}");
                }
                else
                {
                    Console.Write($"{data}, ");
                }
            }

            Console.WriteLine("P1 feladat: ");
            foreach (var item in EvenkentiSzuletesiSzam(fileData))
            {
                Console.WriteLine($"{item.Key} - {item.Value} fő");
            }
        }

        static List<string> ReadDataFromFile(string fileName)
        {
            StreamReader sr = new StreamReader(fileName);
            List<string> datas = new();
            int rowNum = 0;
            while (!sr.EndOfStream)
            {
                string row = sr.ReadLine();
                if (rowNum == 0)
                {
                    rowNum++;
                    continue;
                }

                datas.Add(row);
            }
            sr.Close();
            return datas;
        }

        static List<string> BornBefore1901(List<string> dataList)
        {
            List<string> before1901 = new();
            foreach (var data in dataList)
            {
                if (Convert.ToInt32(data.Split(";")[1].Substring(0, 4)) < 1901)
                {
                    before1901.Add(data);
                }
            }
            return before1901;
        }
        static string SmallestRaceNumPilot(List<string> fileData)
        {
            int smallestRaceNum = int.MaxValue;
            string smallestRaceNumNat = "";
            foreach (var data in fileData)
            {
                string[] helpVar = data.Split(";");
                if (helpVar[3] != "")
                {
                    int helpInt = Convert.ToInt32(helpVar[3]);
                    if (helpInt < smallestRaceNum)
                    {
                        smallestRaceNum = helpInt;
                        smallestRaceNumNat = helpVar[2];
                    }
                }
            }
            return smallestRaceNumNat;
        }
        private static List<int> DuplicatedRaceNumbers(List<string> fileData)
        {
            List<int> duplicatedNum = new();
            Dictionary<int, int> numbers = new();

            foreach (var data in fileData)
            {
                string[] helpVar = data.Split(";");
                if (helpVar[3] != "")
                {
                    int key = Convert.ToInt32(data.Split(";")[3]);
                    if (numbers.ContainsKey(key))
                    {
                        numbers[key]++;
                    }
                    else
                    {
                        numbers.Add(key, 1);
                    }
                }

            }

            foreach (var item in numbers)
            {
                if (item.Value > 1) duplicatedNum.Add(item.Key);
            }

            return duplicatedNum;
        }

        static Dictionary<int, int> EvenkentiSzuletesiSzam(List<string> dataList)
        {
            Dictionary<int, int> evDict = new();
            foreach (var data in dataList)
            {
                int key = Convert.ToInt32(data.Split(";")[1].Split(".")[0]);
                if (evDict.ContainsKey(key))
                {
                    evDict[key]++;
                }
                else
                {
                    evDict.Add(key, 1);
                }
            }
            return evDict;
        }

    }
}
