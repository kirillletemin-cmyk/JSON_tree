namespace JSON
{
    public class Input
    {
        public int Id { get; set; }
        public int ParenId { get; set; }
        public string Name { get; set; }
        public string ElType { get; set; }
    }
    public class Sorted
    {
        public int ParenId { get; set; }
        public List<Parent> Parents { get; set; }
    }
    public class Parent
    {
        public int Id { get; set; }

        public ParentEl ParentsEl { get; set; }
    }
    public class ParentEl
    {
        public string Name { get; set; }
        public TypeEl Type { get; set; }
        
    }
    public class TypeEl
    {
        public string ElType { get; set; }
    }
}