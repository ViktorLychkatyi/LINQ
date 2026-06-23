<Query Kind="Program" />

//--- simple practice ---
//var numbers = new List<int> {1, 2, 3, 4, 5, 6};
//numbers.Reverse();
//var numMax = numbers.Max();
//var numWhere = numbers.Where(x => x % 2 == 0);
//var numWhere2 = numbers.Where(x => x > 2);

//Console.WriteLine(numbers);
//Console.WriteLine(numWhere);
//Console.WriteLine(numWhere);
//Console.WriteLine(numWhere2);

//--- with classes ---
//public class User 
//{
//	public string Name {get; set;}
//	public int Age {get; set;}
//}

//class Program
//{
//	static void Main() 
// 	{
//		var users = new List<User>
//		{
//			new User {Name = "Alex", Age = 35},
//			new User {Name = "Bob", Age = 30},
//			new User {Name = "Tom", Age = 25},
//		};
		
//		var adults = users.Where(u => u.Age >= 18);
//		Console.WriteLine(adults);
//	}
//}


//--- TASKS ---

// Where

//public class Product
//{
//    public string Name { get; set; }
//    public decimal Price { get; set; }
//}

//class Program
//{
//	static void Main()
//	{
//		//task 1
//		//var numbers = new List<int>
//		//{
//		//    5, 12, 7, 20, 3, 18, 25
//		//};
		
//		//var result = numbers.Where(x => x >= 10);
		
//		//foreach (var n in result)
//		//{
//		//    Console.WriteLine(n);
//		//}

//		//Console.WriteLine(result);
		
//		//task 2
//		//var names = new List<string>
//		//{
//		//    "Ivan",
//		//    "Anna",
//		//    "Petro",
//		//    "Olga",
//		//    "Max"
//		//};

//		//var result = names.Where(n => n.Length > 4);
		
//		//foreach (var n in result)
//		//{
//		//    Console.WriteLine(n);
//		//}
		
//		//Console.WriteLine(result);
		
//		//task 3
//		//var products = new List<Product>
//		//{
//		//    new Product { Name = "Mouse", Price = 20 },
//		//    new Product { Name = "Keyboard", Price = 50 },
//		//    new Product { Name = "Monitor", Price = 300 },
//		//    new Product { Name = "USB Cable", Price = 10 }
//		//};
		
//		//var result = products.Where(p => p.Price > 30);
		
//		//foreach (var p in result)
//		//{
//		//    Console.WriteLine($"{p.Name} - {p.Price}");
//		//}
		
//		//Console.WriteLine(result);
		
//		//task 4
//		//var nums = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
//		//var result = nums.Where(x => x % 2 == 0);
		
//		//foreach (var n in result)
//		//{
//		//    Console.WriteLine(n);
//		//}
//	}
//}

// Select

public class Product
{
    public string Name { get; set; }
    public decimal Price { get; set; }
}

class Program 
{
	static void Main()
	{
		//var nums = new List<int> {1, 2, 3};
		//var result = nums.Select(x => x * 2);
		//Console.WriteLine(result);
		
		//task 1
		//var nums = new List<int> { 1, 2, 3, 4, 5 };
		//var result = nums.Select(x => x * 10);
		//Console.WriteLine(result);
		
		//task 2
		//var names = new List<string> { "Ivan", "Anna", "Petro" };
		//var result = names.Select(n => n.ToUpper());
		//Console.WriteLine(result);
		
		//task 3
		//var products = new List<Product>
		//{
		//    new Product { Name = "Mouse", Price = 20 },
		//    new Product { Name = "Keyboard", Price = 50 },
		//    new Product { Name = "Monitor", Price = 300 },
		//    new Product { Name = "USB Cable", Price = 10 }
		//};
		
		//foreach (var p in products.Select(p => $"{p.Name} - {p.Price}"))
		//{
		//	Console.WriteLine(p);
		//}
	}
}

// Select + Where

//class Program 
//{
//	static void Main()
//	{
//		//var nums = new List<int> {1, 2, 3, 4, 5, 6, 7, 8};
		
//		//var result = nums
//		//	.Where(x => x % 2 == 0)
//		//	.Select(x => x * 100);
			
//		//foreach (var n in result)
//		//	Console.WriteLine(n);
		
//		//task 1
//		//var nums = new List<int> { 3, 10, 15, 20, 25, 30 };
		
//		//var result = nums
//		//	.Where(x => x >= 15)
//		//	.Select(x => x * 2);
			
//		//foreach (var n in result)
//		//	Console.WriteLine(n);
//	}
//}

// OrderBy

//class Program
//{
//	public class Product
//	{
//	    public string Name { get; set; }
//	    public decimal Price { get; set; }
//	}
	
//	static void Main()
//	{
//		//var nums = new List<int> {5, 1, 10, 3};
//		//var result = nums.OrderBy(x => x);
//		//var resultReverse = nums.OrderByDescending(x => x);
		
//		//foreach (var n in resultReverse)
//		//{
//		//	Console.WriteLine(n);
//		//}
		
//		//task 1
//		//var nums = new List<int> { 7, 2, 9, 1, 5, 3 }.OrderBy(x => x); 	
		
//		//foreach (var n in nums) 
//		//{ 
//		//	Console.WriteLine(n); 
//		//}
		
//		//task 2
//		//var products = new List<Product>
//		//{
//		//    new Product { Name = "Mouse", Price = 20 },
//		//    new Product { Name = "Keyboard", Price = 50 },
//		//    new Product { Name = "Monitor", Price = 300 },
//		//    new Product { Name = "USB Cable", Price = 10 }
//		//};
		
//		//var result = products
//		//			.OrderBy(p => p.Price)
//		//			.Select(p => $"{p.Name} - {p.Price}");
					
//		//foreach (var p in result)
//		//	Console.WriteLine(p);
//	}
//}
