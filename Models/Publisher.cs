namespace Baiasu_David_Lab3.Models
{
    public class Publisher
    {
        public int ID { get; set; } //automat cheie primara daca se numeste ID sau PublisherID
        public string PublisherName { get; set; }
        public ICollection<Book>? Books { get; set; }
    }
}
