using System;
using System.Collections.Generic;

// 6.1.1 Hand-built single linked list where each node represents a house
// Each HouseNode stores minimal house data and a reference to the next node.
class HouseNode
{
    public int Number;
    public string Address;
    public string Type;
    public HouseNode Next;

    public HouseNode(int number, string address, string type)
    {
        Number = number;
        Address = address;
        Type = type;
        Next = null;
    }

    public override string ToString()
    {
        return $"House Number: {Number}, Address: {Address}, Type: {Type}";
    }
}

class HouseLinkedList
{
    private HouseNode head;

    public HouseLinkedList()
    {
        head = null;
    }

    // AddHouse: append a new house node to the end of the list
    // Hand-built operation that walks the list to find the tail.
    public void AddHouse(int number, string address, string type)
    {
        HouseNode node = new HouseNode(number, address, type);
        if (head == null)
        {
            head = node;
            return;
        }

        HouseNode current = head;
        while (current.Next != null)
        {
            current = current.Next;
        }

        current.Next = node;
    }

    // FindByNumber: search sequentially for a house node by its Number
    // Returns the matching HouseNode or null if not found.
    public HouseNode FindByNumber(int number)
    {
        HouseNode current = head;
        while (current != null)
        {
            if (current.Number == number)
                return current;
            current = current.Next;
        }

        return null;
    }

    // PrintAll: iterate the list and print details of every house
    // If the list is empty prints a friendly message.
    public void PrintAll()
    {
        HouseNode current = head;
        if (current == null)
        {
            Console.WriteLine("(empty list)");
            return;
        }

        while (current != null)
        {
            Console.WriteLine(current.ToString());
            current = current.Next;
        }
    }
}

// Utilities: algorithms and helpers not tied to the linked list
// MoveZeros implements the in-place two-pointer algorithm to move
// all zeros to the end while preserving the relative order of non-zero elements.
static class Utils
{
    // MoveZeros: modify the array in-place, O(n) time, O(1) extra space
    public static void MoveZeros(int[] nums)
    {
        if (nums == null)
            return;

        int lastNonZero = 0; // position to place the next non-zero
        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] != 0)
            {
                // swap only when needed
                if (i != lastNonZero)
                {
                    int temp = nums[lastNonZero];
                    nums[lastNonZero] = nums[i];
                    nums[i] = temp;
                }
                lastNonZero++;
            }
        }
    }

    // PrintArray: small helper to write array contents to the console
    public static void PrintArray(int[] arr)
    {
        if (arr == null)
        {
            Console.WriteLine("null");
            return;
        }

        for (int i = 0; i < arr.Length; i++)
        {
            if (i > 0) Console.Write(",");
            Console.Write(arr[i]);
        }
        Console.WriteLine();
    }
}

// Demonstration inside a Program class to avoid mixing top-level statements and type declarations
class Program
{
    static void Main(string[] args)
    {
        // Demo: hand-built linked list usage
        Console.WriteLine("=== Hand-built Single Linked List (Houses) ===");
        HouseLinkedList list = new HouseLinkedList();
        list.AddHouse(101, "12 Maple St", "Ranch");
        list.AddHouse(202, "34 Oak Ave", "Colonial");
        list.AddHouse(303, "56 Pine Rd", "Bungalow");

        // Print all nodes in the custom linked list
        Console.WriteLine("All houses in the linked list:");
        list.PrintAll();

        // Prompt user to search by house number
        Console.Write("Enter house number to search: ");
        string? input = Console.ReadLine();
        if (int.TryParse(input, out int query))
        {
            HouseNode? found = list.FindByNumber(query);
            if (found != null)
            {
                Console.WriteLine("Found: " + found.ToString());
            }
            else
            {
                Console.WriteLine("House not found.");
            }
        }
        else
        {
            Console.WriteLine("Invalid number input.");
        }

        // Demo: built-in LinkedList<T> for comparison
        Console.WriteLine();
        Console.WriteLine("=== Explore System.Collections.Generic.LinkedList<T> ===");
        // Using the built-in LinkedList for comparison
        LinkedList<HouseNode> builtIn = new LinkedList<HouseNode>();
        builtIn.AddLast(new HouseNode(401, "78 Birch Ln", "Townhome"));
        builtIn.AddLast(new HouseNode(502, "90 Cedar Ct", "Victorian"));

        foreach (HouseNode h in builtIn)
        {
            Console.WriteLine(h.ToString());
        }

        // Demo: MoveZeros algorithm examples
        Console.WriteLine();
        Console.WriteLine("=== Move Zeros In-Place ===");
        int[] example1 = new int[] { 0, 1, 0, 3, 12 };
        int[] example2 = new int[] { 0 };

        // Show example 1 before/after
        Console.Write("Before: "); Utils.PrintArray(example1);
        Utils.MoveZeros(example1);
        Console.Write("After : "); Utils.PrintArray(example1);

        // Show example 2 before/after
        Console.Write("Before: "); Utils.PrintArray(example2);
        Utils.MoveZeros(example2);
        Console.Write("After : "); Utils.PrintArray(example2);
    }
}
