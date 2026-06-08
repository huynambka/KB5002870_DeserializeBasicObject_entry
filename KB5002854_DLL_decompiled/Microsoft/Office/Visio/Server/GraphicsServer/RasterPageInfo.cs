using System.Runtime.Serialization;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

[DataContract]
public sealed class RasterPageInfo
{
	private const int MinImageCount = 1;

	private const int MaxImageCount = 4;

	private int[] zoomValues;

	[DataMember]
	public int[] ZoomValues
	{
		get
		{
			return zoomValues;
		}
		set
		{
			zoomValues = value;
		}
	}

	internal static RasterPageInfo CreateDefault()
	{
		RasterPageInfo rasterPageInfo = new RasterPageInfo();
		rasterPageInfo.zoomValues = new int[4] { 40, 60, 80, 120 };
		return rasterPageInfo;
	}

	internal static bool IsValid(RasterPageInfo instance)
	{
		if (instance == null)
		{
			return false;
		}
		if (instance.zoomValues == null)
		{
			return false;
		}
		int num = instance.zoomValues.Length;
		if (num < 1 || num > 4)
		{
			return false;
		}
		return true;
	}
}
