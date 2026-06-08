using System;
using System.Drawing;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.Extensions;

[Serializable]
public class CustomFCODefinition : ICloneable
{
	[XmlAttribute]
	public CustomFCOType Type { get; set; }

	[XmlAttribute]
	public string SubType { get; set; }

	[XmlAttribute]
	public string Name { get; set; }

	[XmlAttribute]
	public string Description { get; set; }

	[XmlIgnore]
	public Bitmap TemplateIcon { get; set; }

	[XmlAttribute]
	public string RendererClass { get; set; }

	[XmlAttribute]
	public string EditorUri { get; set; }

	[XmlElement]
	public string TemplateIconSerialized
	{
		get
		{
			if (TemplateIcon != null)
			{
				return Helper.GetBase64StringForImage(TemplateIcon);
			}
			return string.Empty;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				TemplateIcon = (Bitmap)Helper.ImageFromBase64String(value);
			}
		}
	}

	public virtual object Clone()
	{
		CustomFCODefinition customFCODefinition = new CustomFCODefinition();
		customFCODefinition.CopyFrom(this);
		return customFCODefinition;
	}

	protected virtual void CopyFrom(CustomFCODefinition element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		Type = element.Type;
		SubType = element.SubType;
		Description = element.Description;
		Name = element.Name;
		RendererClass = element.RendererClass;
		TemplateIcon = element.TemplateIcon;
		EditorUri = element.EditorUri;
	}
}
