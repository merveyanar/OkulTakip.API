	public class Ogrenci
	{
	    public int Id { get; set; }
        public string Ad { get; set; }
	    public string Soyad { get; set; }
        public DateTime DogumTarihi { get; set; }
	
	    public ICollection<OgrenciDers> OgrenciDersler { get; set; }
	}
