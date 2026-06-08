using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.PowerPoint.Conversion;

[DataContract]
public sealed class PictureSettings : ConversionSettings
{
	[DataMember]
	private PictureFormat m_pictureFormat;

	[DataMember]
	private uint m_width;

	[DataMember]
	private uint m_height;

	public PictureSettings(PictureFormat format)
		: this(format, 960u, 540u)
	{
	}

	public PictureSettings(PictureFormat format, uint width, uint height)
	{
		if (width < 96)
		{
			throw new ArgumentOutOfRangeException("width");
		}
		if (height < 96)
		{
			throw new ArgumentOutOfRangeException("height");
		}
		m_pictureFormat = format;
		m_width = width;
		m_height = height;
	}

	internal override Dictionary<string, string> ToDictionary()
	{
		return new Dictionary<string, string>
		{
			{
				"StaticImageFormat",
				checked((uint)m_pictureFormat).ToString("D", NumberFormatInfo.InvariantInfo)
			},
			{
				"StaticImagesOnly",
				true.ToString(CultureInfo.InvariantCulture)
			},
			{
				"SlideWidth",
				m_width.ToString("D", NumberFormatInfo.InvariantInfo)
			},
			{
				"SlideHeight",
				m_height.ToString("D", NumberFormatInfo.InvariantInfo)
			}
		};
	}
}
