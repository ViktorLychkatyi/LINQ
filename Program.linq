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

// -- Where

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

// -- Select

//public class Product
//{
//    public string Name { get; set; }
//    public decimal Price { get; set; }
//}

//class Program 
//{
//	static void Main()
//	{
//		//var nums = new List<int> {1, 2, 3};
//		//var result = nums.Select(x => x * 2);
//		//Console.WriteLine(result);
		
//		//task 1
//		//var nums = new List<int> { 1, 2, 3, 4, 5 };
//		//var result = nums.Select(x => x * 10);
//		//Console.WriteLine(result);
		
//		//task 2
//		//var names = new List<string> { "Ivan", "Anna", "Petro" };
//		//var result = names.Select(n => n.ToUpper());
//		//Console.WriteLine(result);
		
//		//task 3
//		//var products = new List<Product>
//		//{
//		//    new Product { Name = "Mouse", Price = 20 },
//		//    new Product { Name = "Keyboard", Price = 50 },
//		//    new Product { Name = "Monitor", Price = 300 },
//		//    new Product { Name = "USB Cable", Price = 10 }
//		//};
		
//		//foreach (var p in products.Select(p => $"{p.Name} - {p.Price}"))
//		//{
//		//	Console.WriteLine(p);
//		//}
//	}
//}

// -- Select + Where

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
//		var nums = new List<int> { 3, 10, 15, 20, 25, 30 };
		
//		var result = nums
//			.Where(x => x >= 15)
//			.Select(x => x * 2);
			
//		foreach (var n in result)
//			Console.WriteLine(n);
//	}
//}

// -- OrderBy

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

// -- OrderByDescending + ThenBy

//public class Product
//{
//    public string Name { get; set; }
//    public decimal Price { get; set; }
//}

//public class User
//{
//    public string Name { get; set; }
//    public int Age { get; set; }
//}

//class Program
//{
//	static void Main()
//	{
//		//task 1
//		//var products = new List<Product>
//		//{
//		//    new Product { Name = "Mouse", Price = 20 },
//		//    new Product { Name = "Keyboard", Price = 50 },
//		//    new Product { Name = "Monitor", Price = 300 },
//		//    new Product { Name = "USB Cable", Price = 10 }
//		//};
		
//		//var result = products
//		//	.OrderByDescending(p => p.Price)	
//		//	.Select(p => $"{p.Name} - {p.Price}");
		
//		//foreach (var p in result)
//		//	Console.WriteLine(p);
			
//		//task 2
//		//var users = new List<User>
//		//{
//		//    new User { Name = "Ivan", Age = 25 },
//		//    new User { Name = "Anna", Age = 20 },
//		//    new User { Name = "Petro", Age = 25 },
//		//    new User { Name = "Max", Age = 20 },
//		//	new User { Name = "Oleg", Age = 25 }
//		//};
		
//		//var result = users
//		//			.OrderBy(u => u.Age)
//		//			.ThenBy(u => u.Name)
//		//			.Select(u => $"{u.Name} - {u.Age}");
					
//		//foreach (var u in result)
//		//	Console.WriteLine(u);
//	}
//}

// -- First + FirstOrDefault

//public class User
//{
//    public string Name { get; set; }
//    public int Age { get; set; }
//}

//class Program
//{
//	static void Main()
//	{
//		//var nums = new List<int> {10, 20, 30, 40, 50};
//		//var first = nums.First();
//		//var first2 = nums.First(x => x > 10);
//		////var first3 = nums.First(x => x > 100); // First. InvalidOperationException
//		//var first4 = nums.FirstOrDefault(x => x > 100); // FirstOrDefault. вывод 0
//		////Console.WriteLine(first4);
		
//		//var users = new List<User>
//		//{
//		//    new User { Name = "Ivan", Age = 25 },
//		//    new User { Name = "Anna", Age = 20 },
//		//    new User { Name = "Petro", Age = 25 },
//		//    new User { Name = "Max", Age = 20 },
//		//	new User { Name = "Oleg", Age = 25 }
//		//};
		
//		//var user = users.FirstOrDefault(u => u.Name == "Max"); 
//		//Console.WriteLine(user);
		
//		//task1
//		//var nums = new List<int> { 5, 10, 15, 20, 25 };
//		//var result = nums.FirstOrDefault(x => x > 12);
//		//Console.WriteLine(result);
		
//		//task2
//		//var nums = new List<int> { 5, 10, 15, 20, 25 };
//		//var result = nums.FirstOrDefault(x => x > 100);
//		//Console.WriteLine(result);
		
//		//task3
//		//var users = new List<User>
//		//{
//		//    new User { Name = "Ivan", Age = 25 },
//		//    new User { Name = "Anna", Age = 20 }
//		//};

//		//var result = users.FirstOrDefault(u => u.Name == "Anna");
//		//Console.WriteLine($"{result.Name} - {result.Age}");
//	}
//}

// -- Any

//public class User
//{
//    public string Name { get; set; }
//    public int Age { get; set; }
//}

//class Program
//{
//	static void Main()
//	{
//		//task1
//		//var users = new List<User>
//		//{
//		//    new User { Name = "Ivan", Age = 25 },
//		//    new User { Name = "Anna", Age = 20 },
//		//    new User { Name = "Petro", Age = 30 }
//		//};
		
//		//var exists = users.Any(u => u.Name == "Petro");
//		//Console.WriteLine(exists);
		
//		//task2
//		//var users = new List<User>
//		//{
//		//    new User { Name = "Ivan", Age = 25 },
//		//    new User { Name = "Anna", Age = 20 },
//		//    new User { Name = "Petro", Age = 30 }
//		//};
		
//		//var exists = users.Any(u => u.Age > 40);
//		//Console.WriteLine(exists);
		
//		//task3
//		//var nums = new List<int> { 5, 10, 15, 20, 25 };
		
//		//var exists = nums.Any(n => n % 2 == 0);
//		//Console.WriteLine(exists);
//	}
//}

// -- All

//public class User
//{
//    public string Name { get; set; }
//    public int Age { get; set; }
//}

//class Program
//{
//	static void Main()
//	{
//		//task1
//		//var nums = new List<int> { 2, 4, 6, 8, 10 };
//		//var exists = nums.All(x => x % 2 == 0);
//		//Console.WriteLine(exists);
		
//		//task2
//		//var users = new List<User>
//		//{
//		//    new User { Name = "Ivan", Age = 25 },
//		//    new User { Name = "Anna", Age = 20 },
//		//    new User { Name = "Petro", Age = 30 }
//		//};
		
//		//var exists = users.All(u => u.Age >= 18);
//		//Console.WriteLine(exists);
		
//		//task3
//		//var users = new List<User>
//		//{
//		//    new User { Name = "Ivan", Age = 25 },
//		//    new User { Name = "Anna", Age = 17 },
//		//    new User { Name = "Petro", Age = 30 }
//		//};
		
//		//var exists = users.All(u => u.Age >= 18);
//		//Console.WriteLine(exists);
//	}
//}

// -- Count, Sum, Average, Min, Max

//public class Product
//{
//    public string Name { get; set; }
//    public decimal Price { get; set; }
//}

//class Program
//{
//	static void Main()
//	{
//		//task1
//		//var nums = new List<int> { 5, 10, 15, 20, 25 };
//		//var result = nums.Count();
//		//Console.WriteLine(result);
		
//		//task2
//		//var nums = new List<int> { 5, 10, 15, 20, 25 };
//		//var result = nums.Count(x => x > 10);
//		//Console.WriteLine(result);
		
//		//task3
//		//var products = new List<Product>
//		//{
//		//    new Product { Name = "Mouse", Price = 20 },
//		//    new Product { Name = "Keyboard", Price = 50 },
//		//    new Product { Name = "Monitor", Price = 300 },
//		//    new Product { Name = "USB Cable", Price = 10 }
//		//};
		
//		//var sum = products.Sum(u => u.Price);
//		//Console.WriteLine(sum);
		
//		//var avg = products.Average(u => u.Price);
//		//Console.WriteLine(avg);
		
//		//var min = products.Min(u => u.Price);
//		//Console.WriteLine(min);
		
//		//var max = products.Max(u => u.Price);
//		//Console.WriteLine(max);
//	}
//}

// GroupBy

//public class User
//{
//    public string Name { get; set; }
//    public int Age { get; set; }
//}

//class Program
//{
//	static void Main()
//	{
//		//var nums = new List<int> { 1, 2, 3, 4, 5, 6 };
//		//var groups = nums.GroupBy(x => x % 2);
//		//Console.WriteLine(groups);
		
//		//task1
//		//var nums = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
		
//		//var groups = nums
//		//			.GroupBy(x => x % 2 == 0);
					
//		//foreach (var group in groups)
//		//{
//		//    if (group.Key)
//		//        Console.WriteLine("Even:");
//		//    else
//		//        Console.WriteLine("Odd:");
		
//		//    foreach (var number in group)
//		//        Console.WriteLine(number);
		
//		//    Console.WriteLine();
//		//}
		
//		//task2
//		//var users = new List<User>
//		//{
//		//    new User { Name = "Ivan", Age = 25 },
//		//    new User { Name = "Anna", Age = 20 },
//		//    new User { Name = "Petro", Age = 25 },
//		//    new User { Name = "Oleg", Age = 20 }
//		//};
		
//		//var groups = users.GroupBy(u => u.Age);
		
//		//foreach (var group in groups)
//		//{
//		//    Console.WriteLine($"Age {group.Key}:");
		
//		//    foreach (var user in group)
//		//    {
//		//        Console.WriteLine(user.Name);
//		//    }
		
//		//    Console.WriteLine();
//		//}
//	}
//}

// GroupBy + Select

//public class User
//{
//    public string Name { get; set; }
//    public int Age { get; set; }
//}

//public class Product
//{
//    public string Name { get; set; }
//    public string Category { get; set; }
//    public decimal Price { get; set; }
//}

//class Program
//{
//	static void Main()
//	{
//		var users = new List<User>
//		{
//		    new User { Name = "Ivan", Age = 25 },
//		    new User { Name = "Anna", Age = 20 },
//		    new User { Name = "Petro", Age = 25 },
//		    new User { Name = "Oleg", Age = 20 },
//		    new User { Name = "Max", Age = 22 }
//		};
		
//		var products = new List<Product>
//		{
//		    new Product { Name = "Mouse", Category = "Electronics", Price = 20 },
//		    new Product { Name = "Keyboard", Category = "Electronics", Price = 50 },
//		    new Product { Name = "Monitor", Category = "Electronics", Price = 300 },
//		    new Product { Name = "Bread", Category = "Food", Price = 20 },
//		    new Product { Name = "Milk", Category = "Food", Price = 30 }
//		};
		
//		//example 1
//		//var groups = users.GroupBy(u => u.Age);
		
//		//var result = users
//		//.GroupBy(u => u.Age)
//		//.Select(g => new
//		//{
//		//	Age = g.Key,
//		//	Count = g.Count()
//		//});
		
//		//foreach (var item in result)
//		//	Console.WriteLine($"{item.Age} - {item.Count}");
		
//		//example 2
//		//var result = users
//		//	.GroupBy(u => u.Age)
//		//	.Select(g => new
//		//	{
//		//		Age = g.Key,
//		//		Names = g.Select(u => u.Name)
//		//	});
		
//		//foreach (var group in result)
//		//{
//		//	Console.WriteLine($"Age {group.Age}");
			
//		//	foreach (var name in group.Names)
//		//	{
//		//		Console.WriteLine(name);
//		//	}	
//		//}
		
//		//task 1
//		//var result = users
//		//	.GroupBy(u => u.Age)
//		//	.Select(g => new
//		//	{
//		//		Age = g.Key,
//		//		Count = g.Count()
//		//	});
		
//		//foreach (var user in result)
//		//	Console.WriteLine($"{user.Age} - {user.Count}");
		
//		//task 2
//		//var result = users
//		//	.Average(u => u.Age);
			
//		//Console.WriteLine(result);
			
//		//task 3
//		//var result = products
//		//	.GroupBy(p => p.Category)
//		//	.Select(g => new
//		//	{
//		//		Category = g.Key,
//		//		Count = g.Count(),
//		//		Price = g.Sum(p => p.Price)
//		//	});
			
//		//foreach (var product in result)
//		//	Console.WriteLine($"{product.Category}\nCount: {product.Count}\nCount: {product.Price}");
//	}
//}

// Join

//public class User
//{
//    public int Id { get; set; }
//    public string Name { get; set; }
//}

//public class Order
//{
//    public int Id { get; set; }
//    public int UserId { get; set; }
//    public decimal Total { get; set; }
//}

//class Program
//{
//	static void Main()
//	{
//		var users = new List<User>
//		{
//		    new User { Id = 1, Name = "Ivan" },
//		    new User { Id = 2, Name = "Anna" },
//		    new User { Id = 3, Name = "Petro" }
//		};
		
//		var orders = new List<Order>
//		{
//		    new Order { Id = 1, UserId = 1, Total = 150 },
//		    new Order { Id = 2, UserId = 2, Total = 300 },
//		    new Order { Id = 3, UserId = 1, Total = 500 }
//		};
		
//		//example 1
//		//var result = users.Join(
//		//	orders,
//		//	user => user.Id,
//		//	order => order.UserId,
//		//	(user, order) => new
//		//	{
//		//		user.Name,
//		//		order.Total
//		//	});
			
//		//foreach (var user in result)
//		//	Console.WriteLine(user);
		
//		//task 1
//		//var result = users.Join(
//		//	orders,
//		//	user => user.Id,
//		//	order => order.UserId,
//		//	(user, order) => new
//		//	{
//		//		user.Name,
//		//		order.Total
//		//	});
			
//		//foreach (var user in result)
//		//	Console.WriteLine($"{user.Name} - {user.Total}");
			
//		//task 2
//		//var result = users.Join(
//		//orders,
//		//user => user.Id,
//		//order => order.UserId,
//		//(user, order) => new
//		//{
//		//	user.Name,
//		//	order.Total
//		//});
	
//		//foreach (var item in result)
//		//    Console.WriteLine($"{item.Name} зробив замовлення на {item.Total}");
//	}
//}

// GroupJoin
//public class User
//{
//    public int Id { get; set; }
//    public string Name { get; set; }
//}

//public class Order
//{
//    public int Id { get; set; }
//    public int UserId { get; set; }
//    public decimal Total { get; set; }
//}

//class Program
//{
//	static void Main()
//	{
//		var users = new List<User>
//		{
//		    new User { Id = 1, Name = "Ivan" },
//		    new User { Id = 2, Name = "Anna" },
//		    new User { Id = 3, Name = "Petro" }
//		};
		
//		var orders = new List<Order>
//		{
//		    new Order { Id = 1, UserId = 1, Total = 150 },
//		    new Order { Id = 2, UserId = 1, Total = 500 },
//		    new Order { Id = 3, UserId = 2, Total = 300 }
//		};
		
//		//var result = users.GroupJoin(
//		//	orders,
//		//	user => user.Id,
//		//	order => order.UserId,
//		//	(user, userOrders) => new
//		//	{
//		//		user.Name,
//		//		Orders = userOrders
//		//	});
		
//		//foreach (var user in result)
//		//{
//		//	Console.WriteLine(user.Name);
			
//		//	foreach (var order in user.Orders)
//		//	{
//		//		Console.WriteLine($"{order.Total}");
//		//	}
//		//}
		
//		//task 1
//		//var result = users.GroupJoin(
//		//	orders,
//		//	user => user.Id,
//		//	order => order.UserId,
//		//	(user, userOrders) => new
//		//	{
//		//		user.Name,
//		//		Orders = userOrders.Count()
//		//	});
			
//		//foreach (var user in result)
//		//{
//		//	Console.WriteLine($"{user.Name}: {user.Orders}");
//		//}
		
//		//task 2
//		//var result = users.GroupJoin(
//		//	orders,
//		//	user => user.Id,
//		//	order => order.UserId,
//		//	(user, userOrders) => new
//		//	{
//		//		user.Name,
//		//		Orders = userOrders
//		//	});
			
//		//foreach (var user in result)
//		//{
//		//	Console.Write($"\n{user.Name} -> ");
		
//		//	foreach (var order in user.Orders)
//		//	{
//		//		Console.Write($"{order.Total}");
//		//		Console.Write(", ");
//		//	}
//		//}
		
//		//task 3
//		//var result = users.GroupJoin(
//		//	orders,
//		//	user => user.Id,
//		//	order => order.UserId,
//		//	(user, userOrders) => new
//		//	{
//		//		user.Name,
//		//		Orders = userOrders.Sum(u => u.Total)
//		//	});
			
//		//foreach (var user in result)
//		//{
//		//	Console.WriteLine($"{user.Name} - {user.Orders}");
//		//}
//	}
//}