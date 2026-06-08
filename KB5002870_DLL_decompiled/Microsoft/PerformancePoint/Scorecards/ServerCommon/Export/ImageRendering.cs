using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export;

[Serializable]
public class ImageRendering : GridDisplayElementRendering
{
	private byte[] imageBytes;

	private string imageFileName;

	private float imageWidth;

	private float imageHeight;

	private float paddedRowHeight;

	private float verticalPixelOffset;

	public byte[] ImageBytes
	{
		get
		{
			return imageBytes;
		}
		set
		{
			imageBytes = value;
		}
	}

	public string ImageFileName
	{
		get
		{
			return imageFileName;
		}
		set
		{
			imageFileName = value;
		}
	}

	public float ImageWidth
	{
		get
		{
			return imageWidth;
		}
		set
		{
			imageWidth = value;
		}
	}

	public float ImageHeight
	{
		get
		{
			return imageHeight;
		}
		set
		{
			imageHeight = value;
		}
	}

	public float PaddedRowHeight
	{
		get
		{
			return paddedRowHeight;
		}
		set
		{
			paddedRowHeight = value;
		}
	}

	[XmlIgnore]
	public bool IsEmpty
	{
		get
		{
			if (imageBytes == null)
			{
				return string.IsNullOrEmpty(imageFileName);
			}
			return false;
		}
	}

	[XmlIgnore]
	public float VerticalPixelOffset
	{
		get
		{
			return verticalPixelOffset;
		}
		set
		{
			verticalPixelOffset = value;
		}
	}
}
