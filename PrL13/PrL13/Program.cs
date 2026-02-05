using System;
using System.Xml.Linq;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using System.Text.Json;
using PrL13;

List<Fruit> fruits = new List<Fruit>();

Fruit f1 = new Fruit("apple", "green");
Citrus f2 = new Citrus("orange", "orange", 10);
Fruit f3 = new Fruit("banana", "yellow");
Fruit f4 = new Fruit("pear", "yellow");
Citrus f5 = new Citrus("lemon", "yellow", 10);

//Fruit f6 = new Fruit("","");
//f6.Input();

fruits.Add(f1);
fruits.Add(f2);
fruits.Add(f3);
fruits.Add(f4);
fruits.Add(f5);

for (int i = 0; i < fruits.Count; i++)
{
    if (fruits[i].Color == "yellow")
    {
        fruits[i].Print();
    }

}

/*
Console.WriteLine();

fruits.Sort(new FruitComparerByName());
for (int i = 0; i < fruits.Count; i++)
{    
    fruits[i].Print();
}
*/

const string fileOutPath = "file.txt";

fruits.Sort(new FruitComparerByName());
using (StreamWriter writer = new StreamWriter(fileOutPath))
{
    for (int i = 0; i < fruits.Count; i++)
    {
        writer.WriteLine(fruits[i]);
    }

}

/*
XmlSerializer xmlser = new XmlSerializer(typeof(List<Fruit>));
Stream serialStream = new FileStream("fruit.xml", FileMode.Create);
xmlser.Serialize(serialStream, fruits);
*/




//JSON
Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine();
string json = JsonSerializer.Serialize(fruits);
//Console.WriteLine(jsonString);
File.WriteAllText("fruits.json", json);


var new_fruit = JsonSerializer.Deserialize<List<Fruit>>(json);
foreach (var item in new_fruit)
{
    Console.WriteLine("{0} ", item);
}
