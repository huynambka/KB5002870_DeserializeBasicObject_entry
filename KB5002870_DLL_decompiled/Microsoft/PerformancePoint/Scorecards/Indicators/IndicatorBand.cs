using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.Indicators;

[Serializable]
public class IndicatorBand : ICloneable
{
	private string backColor;

	private string color;

	private string toolTip;

	private string imageData;

	private Image image;

	[XmlAttribute]
	public string Color
	{
		get
		{
			return color;
		}
		set
		{
			color = value;
		}
	}

	[XmlAttribute]
	public string BackColor
	{
		get
		{
			return backColor;
		}
		set
		{
			backColor = value;
		}
	}

	[XmlAttribute]
	public string ToolTip
	{
		get
		{
			return toolTip;
		}
		set
		{
			toolTip = value;
		}
	}

	[XmlElement]
	public string ImageData
	{
		get
		{
			return imageData;
		}
		set
		{
			image = null;
			imageData = value;
		}
	}

	[XmlIgnore]
	public Image Image
	{
		get
		{
			if (image != null)
			{
				return image;
			}
			if (imageData == null || imageData.Length < 1)
			{
				return null;
			}
			image = Helper.ImageFromBase64String(imageData);
			return image;
		}
	}

	public virtual object Clone()
	{
		return MemberwiseClone();
	}

	public DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is IndicatorBand indicatorBand))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = new DiffCollection();
		Helper.CheckDiff(diffCollection, ClientResources.GetString("IndicatorBand_Color"), Color, indicatorBand.Color);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("IndicatorBand_BackColor"), BackColor, indicatorBand.BackColor);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("IndicatorBand_ToolTip"), ToolTip, indicatorBand.ToolTip);
		if (ImageData != indicatorBand.ImageData)
		{
			diffCollection.Add(new Diff(ClientResources.GetString("IndicatorBand_ImageData"), ClientResources.GetString("IndicatorBand_ImageDataChangedValue"), ClientResources.GetString("IndicatorBand_ImageDataChangedValue")));
		}
		return diffCollection;
	}

	public virtual void Validate()
	{
		try
		{
			if (ImageData != null)
			{
				MemoryStream memoryStream = Helper.BitmapStreamFromString(ImageData);
				Image image = Image.FromStream(memoryStream);
				if (memoryStream.Length > 512000 || image.Height > 256 || image.Width > 256)
				{
					string msg = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidIndicatorBand"), new object[2]
					{
						"ImageData",
						GetType()
					});
					throw new BpmException(msg, ErrorCode.InvalidIndicatorBand);
				}
			}
		}
		catch (Exception ex)
		{
			if (!(ex is BpmException))
			{
				string msg2 = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidSetting"), new object[2]
				{
					"ImageData",
					GetType()
				});
				throw new BpmException(msg2, ErrorCode.InvalidSetting);
			}
			throw;
		}
		try
		{
			if (Color != null)
			{
				if (Color.Trim().Length == 0 || Color.Length > Constants.TextLength)
				{
					string msg3 = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidIndicatorBand"), new object[2]
					{
						"Color",
						GetType()
					});
					throw new BpmException(msg3, ErrorCode.InvalidIndicatorBand);
				}
				_ = (Color)TypeDescriptor.GetConverter(typeof(Color)).ConvertFromString(Color);
			}
		}
		catch (Exception ex2)
		{
			if (!(ex2 is BpmException))
			{
				string msg4 = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidSetting"), new object[2]
				{
					"Color",
					GetType()
				});
				throw new BpmException(msg4, ErrorCode.InvalidSetting);
			}
			throw;
		}
		try
		{
			if (BackColor != null)
			{
				if (BackColor.Trim().Length == 0 || BackColor.Length > Constants.TextLength)
				{
					string msg5 = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidIndicatorBand"), new object[2]
					{
						"BackColor",
						GetType()
					});
					throw new BpmException(msg5, ErrorCode.InvalidIndicatorBand);
				}
				_ = (Color)TypeDescriptor.GetConverter(typeof(Color)).ConvertFromString(BackColor);
			}
		}
		catch (Exception ex3)
		{
			if (!(ex3 is BpmException))
			{
				string msg6 = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidSetting"), new object[2]
				{
					"BackColor",
					GetType()
				});
				throw new BpmException(msg6, ErrorCode.InvalidSetting);
			}
			throw;
		}
		if (ToolTip != null && ToolTip.Length > Constants.TextLength)
		{
			string msg7 = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidIndicatorBand"), new object[2]
			{
				"ToolTip",
				GetType()
			});
			throw new BpmException(msg7, ErrorCode.InvalidIndicatorBand);
		}
	}
}
