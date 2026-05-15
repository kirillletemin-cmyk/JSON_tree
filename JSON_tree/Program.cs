using JSON;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;

namespace program
{
    public class program
    {
        static void Main(string[] args)
        {
            string jsonInput = File.ReadAllText("data.json");
            var input = JsonSerializer.Deserialize<List<Input>>(jsonInput);

            var sorted = input.GroupBy(i => i.ParenId).Select(group => new Sorted
            {
                ParenId = group.Key,
                Parents = group.Select(inItems => new Parent
                {
                    Id = inItems.Id,
                    ParentsEl = new ParentEl
                    {
                        Name = inItems.Name,
                        Type = new TypeEl
                        {
                            ElType = inItems.ElType
                        }
                    }
                }).ToList()
            }).ToList();

            var jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
            };

            Console.WriteLine("Введите -1 для выхода");
            var inp = int.Parse(Console.ReadLine());
            while (inp != -1)
            {
                foreach (var item in sorted)
                {
                    if (inp == item.ParenId)
                    {
                        foreach (var item2 in item.Parents)
                        {
                            Console.WriteLine($"ParenId:{item.ParenId}, Id:{item2.Id}, ElType:{item2.ParentsEl.Type.ElType}, Name:{item2.ParentsEl.Name}");
                        }
                    }
                }
                inp = int.Parse(Console.ReadLine());
            } 
            

            File.WriteAllText("output.json", JsonSerializer.Serialize(sorted, jsonOptions));
        }
    }
}