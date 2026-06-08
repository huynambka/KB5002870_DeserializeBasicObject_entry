using System.Runtime.Serialization;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

[DataContract]
public class HighContrastSettings
{
	private bool isHighContrast;

	private string foregroundColor;

	private string backgroundColor;

	[DataMember]
	public bool IsHighContrast
	{
		get
		{
			return isHighContrast;
		}
		set
		{
			isHighContrast = value;
		}
	}

	[DataMember]
	public string ForegroundColor
	{
		get
		{
			return foregroundColor;
		}
		set
		{
			foregroundColor = value;
		}
	}

	[DataMember]
	public string BackgroundColor
	{
		get
		{
			return backgroundColor;
		}
		set
		{
			backgroundColor = value;
		}
	}

	public HighContrastSettings(bool isHc, string bgColor, string fgColor)
	{
		isHighContrast = isHc;
		backgroundColor = bgColor;
		foregroundColor = fgColor;
	}

	private HighContrastSettings()
	{
		isHighContrast = false;
		foregroundColor = "";
		backgroundColor = "";
	}
}
