
using System;

public class Program
{
    static void Main(string[] args)
    {
        HouseLinkedList houses = new HouseLinkedList();

        House house1 = new House()
        {
            HouseNumber = 100,
            Address = "Cypress Drive",
            HouseType = "Apartment"
        };

        House house2 = new House()
        {
            HouseNumber = 101,
            Address = "Maple Street",
            HouseType = "Section 8"
        };

        House house3 = new House()
        {
            HouseNumber = 102,
            Address = "Oak Avenue",
            HouseType = "Trailer Home"
        };

        houses.Add(house1);
        houses.Add(house2);
        houses.Add(house3);

        Console.WriteLine("Enter the house number:");

        int searchHouseNumber = Convert.ToInt32(Console.ReadLine());

        House? foundHouse = houses.Search(searchHouseNumber);

        if (foundHouse != null)
        {
            Console.WriteLine("House found!");
            Console.WriteLine($"House Number: {foundHouse.HouseNumber}");
            Console.WriteLine($"Address: {foundHouse.Address}");
            Console.WriteLine($"Type: {foundHouse.HouseType}");
        }
        else
        {
            Console.WriteLine($"House with number {searchHouseNumber} not found.");
        }
    }
}

public class House
{
    public int HouseNumber { get; set; }
    public string Address { get; set; } = "";
    public string HouseType { get; set; } = "";
}

public class Node
{
    public House Data { get; set; }
    public Node? Next { get; set; }

    public Node(House house)
    {
        Data = house;
        Next = null;
    }
}

public class HouseLinkedList
{
    private Node? head;

    public void Add(House house)
    {
        Node newNode = new Node(house);

        if (head == null)
        {
            head = newNode;
        }
        else
        {
            Node current = head;

            while (current.Next != null)
            {
                current = current.Next;
            }

            current.Next = newNode;
        }
    }

    public House? Search(int houseNumber)
    {
        Node? current = head;

        while (current != null)
        {
            if (current.Data.HouseNumber == houseNumber)
            {
                return current.Data;
            }

            current = current.Next;
        }

        return null;
    }
}
