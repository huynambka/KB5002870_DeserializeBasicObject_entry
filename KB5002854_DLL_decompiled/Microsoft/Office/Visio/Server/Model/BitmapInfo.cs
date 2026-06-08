namespace Microsoft.Office.Visio.Server.Model;

internal struct BitmapInfo
{
	private double compressionLevel;

	private BitmapCompressionType compressionType;

	public double CompressionLevel
	{
		get
		{
			return compressionLevel;
		}
		set
		{
			compressionLevel = value;
		}
	}

	public BitmapCompressionType CompressionType
	{
		get
		{
			return compressionType;
		}
		set
		{
			compressionType = value;
		}
	}
}
