using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_82
{
    internal class Program
    {
        static void ReverseList(List<int> numbers, int size)
        {
            int left = 0;
            int right = size - 1;

            while (left < right)
            {
                int helper = numbers[left];
                numbers[left] = numbers[right];
                numbers[right] = helper;

                left++;
                right--;
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Enter how many numbers you want to add: ");
            int size = int.Parse(Console.ReadLine());

            List<int> nums = new List<int>();

            Console.WriteLine("Enter the numbers: ");
            for (int i = 0; i < size; i++)
            {
                nums.Add(int.Parse(Console.ReadLine()));
            }

            ReverseList(nums, size);

            Console.WriteLine("Reversed list:");
            for (int i = 0; i < size; i++)
            {
                Console.WriteLine(nums[i]);
            }
        }
    }
}