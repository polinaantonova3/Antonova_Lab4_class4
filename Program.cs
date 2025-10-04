namespace Antonova_Lab4_class4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //#5
            int[] numbers = [1, 2, 3, 4, 5];
            int[] numbers2 = new int[5] { 1, 2, 3, 4, 5 };
            numbers[0] = 32;
            Console.WriteLine(numbers[1]);
            Console.WriteLine(numbers.Length);
            foreach (var i in numbers)
            {
                Console.WriteLine(i);
            }
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine(numbers[i]);
            }
            dynamic[] text = [1, 2, 'v', 3, "Anton"];
            object[] text1 = [1, 2, 'v', 3, "Anton"];
            //#6
            int[] number = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12, 45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
            int result = 0;
            int r = 0;
            int r1 = 0;
            foreach (int i in number)
            {
                if (i > 0)
                    result++;
            }
            Console.WriteLine($"Число элементов больше нуля:{result}");
            for (int i = 0; i < number.Length; i++)
            {
                if (number[i] > 0)
                    r++;
            }
            Console.WriteLine(r);
            while (r1 < number.Length)
            {
                foreach (int i in number)
                {
                    if (i > 0)
                        r1++;
                }
                break;
            }
            Console.WriteLine(r1);
            int[] numbe = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12, 45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
            int n = numbe.Length;
            int k = n / 2;
            int temp;
            for (int i = 0; i < k; i++)
            {
                temp = numbe[i];
                numbe[i] = numbe[n - i - 1];
                numbe[n - i - 1] = temp;
            }
            foreach (int i in numbe)
            {
                Console.Write($"{i} \t");
            }
            int[] nums = [54, 7, -41, 2, 4, 2, 89, 33, -5, 12];
            int temp1;
            for (int i = 0; i < nums.Length - 1; i++)
            {
                for (int j = i + 1; j < nums.Length; j++)
                {
                    if (nums[i] > nums[j])
                    {
                        temp1 = nums[i];
                        nums[i] = nums[j];
                        nums[j] = temp1;
                    }
                }
            }
            Console.WriteLine("Вывод");
            for (int i = 0; i < nums.Length; i++)
            {
                Console.WriteLine(nums[i]);
            }
            //#7
            List<string> people = ["Denis", "aNTON"];
            List<string> people2 = new List<string> { "Denis", "aNTON" };
            Console.WriteLine(people.Count);
            foreach (var i in people)
            {
                Console.WriteLine(i);
            }
            people.Add("Bogdan");
            people.Add("Bogdan");
            people.Remove("Bogdan");
            people.RemoveAt(1);
            people.Insert(0, "Anton");
            foreach (var i in people)
            {
                Console.WriteLine(i);
            }
        }
    }
}
