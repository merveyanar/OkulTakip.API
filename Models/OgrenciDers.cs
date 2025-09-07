public class OgrenciDers
{
    public int OgrenciId { get; set; }
	public int DersId { get; set; }
    public double? Not { get; set; }

    public Ogrenci Ogrenci { get; set; }
	public Ders Ders { get; set; }
}