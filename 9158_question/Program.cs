using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9158_question
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // VALID LIST: 2 → 3 → 2 → 1 → -4 → 1 → 0
            Node<int> valid = new Node<int>(2,
                new Node<int>(3,
                    new Node<int>(2,
                        new Node<int>(1,
                            new Node<int>(-4,
                                new Node<int>(1,
                                    new Node<int>(0)))))));

            // INVALID LIST: 2 → 6 → 2 → 1 → -4 → 1 → 0
            Node<int> invalid = new Node<int>(2,
                new Node<int>(6,
                    new Node<int>(2,
                        new Node<int>(1,
                            new Node<int>(-4,
                                new Node<int>(1,
                                    new Node<int>(0)))))));

            Console.WriteLine("Valid list: " + IsSection(valid));     // Expected: True
            Console.WriteLine("Invalid list: " + IsSection(invalid)); // Expected: False
        }

        //O(2n) = O(n) solution

        static bool IsSection(Node<int> node)
        {
            return true;
        }

    }
}
