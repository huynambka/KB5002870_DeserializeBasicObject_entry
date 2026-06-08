using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.MobileMessage;

public class SPMobileMessageMmsPresentation
{
	public class RootLayout
	{
		public int Width;

		public int Height;

		public string BackgroundColor;

		public RootLayout(int width, int height, string color)
		{
			Width = width;
			Height = height;
			BackgroundColor = color;
		}

		public virtual void BuildXml(XmlWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentException("Null XmlWriter object!");
			}
			writer.WriteStartElement("root-layout");
			writer.WriteAttributeString("width", XmlConvert.ToString(Width));
			writer.WriteAttributeString("height", XmlConvert.ToString(Height));
			if (!string.IsNullOrEmpty(BackgroundColor))
			{
				writer.WriteAttributeString("background-color", BackgroundColor);
			}
			writer.WriteEndElement();
		}
	}

	public class LayoutRegion
	{
		public string Id;

		public int Left;

		public int Top;

		public int Width;

		public int Height;

		public virtual void BuildXml(XmlWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentException("Null XmlWriter object!");
			}
			writer.WriteStartElement("region");
			writer.WriteAttributeString("id", Id);
			writer.WriteAttributeString("left", XmlConvert.ToString(Left));
			writer.WriteAttributeString("top", XmlConvert.ToString(Top));
			writer.WriteAttributeString("width", XmlConvert.ToString(Width));
			writer.WriteAttributeString("height", XmlConvert.ToString(Height));
			writer.WriteEndElement();
		}
	}

	public class Slide
	{
		public const string tagSource = "src";

		public const string tagRegion = "region";

		private int m_Duration;

		private Dictionary<string, string> m_ImageProperties = new Dictionary<string, string>();

		private Dictionary<string, string> m_TextProperties = new Dictionary<string, string>();

		private Dictionary<string, string> m_AudioProperties = new Dictionary<string, string>();

		public Dictionary<string, string> TextProperties => m_TextProperties;

		public Dictionary<string, string> ImageProperties => m_ImageProperties;

		public Dictionary<string, string> AudioProperties => m_AudioProperties;

		public Slide(int duration, string textSource, string textRegion, string imageSource, string imageRegion, string audioSource)
		{
			m_Duration = duration;
			if (!string.IsNullOrEmpty(audioSource))
			{
				m_AudioProperties.Add("src", audioSource);
			}
			if (!string.IsNullOrEmpty(imageSource) && !string.IsNullOrEmpty(imageRegion))
			{
				m_ImageProperties.Add("src", imageSource);
				m_ImageProperties.Add("region", imageRegion);
			}
			if (!string.IsNullOrEmpty(textSource) && !string.IsNullOrEmpty(textRegion))
			{
				m_TextProperties.Add("src", textSource);
				m_TextProperties.Add("region", textRegion);
			}
		}

		public virtual void BuildXml(XmlWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentException("Null XmlWriter object!");
			}
			writer.WriteStartElement("par");
			string value = string.Format(CultureInfo.InvariantCulture, "{0}s", new object[1] { XmlConvert.ToString(m_Duration) });
			writer.WriteAttributeString("dur", value);
			WriteRegionContentElement("img", m_ImageProperties, writer);
			WriteRegionContentElement("text", m_TextProperties, writer);
			WriteRegionContentElement("audio", m_AudioProperties, writer);
			writer.WriteEndElement();
		}

		private void WriteRegionContentElement(string tag, Dictionary<string, string> properties, XmlWriter writer)
		{
			if (properties.Count <= 0)
			{
				return;
			}
			writer.WriteStartElement(tag);
			foreach (KeyValuePair<string, string> property in properties)
			{
				writer.WriteAttributeString(property.Key, property.Value);
			}
			writer.WriteEndElement();
		}
	}

	internal const long FixedSize = 1000L;

	internal const long PerContentPartSize = 100L;

	private Dictionary<string, string> m_MetaData = new Dictionary<string, string>();

	private RootLayout m_RootLayout;

	private List<LayoutRegion> m_Regions = new List<LayoutRegion>();

	private List<Slide> m_Slides = new List<Slide>();

	public Dictionary<string, string> MetaData => m_MetaData;

	public RootLayout TargetScreen
	{
		get
		{
			return m_RootLayout;
		}
		set
		{
			m_RootLayout = value;
		}
	}

	public List<LayoutRegion> LayoutRegions => m_Regions;

	public List<Slide> Slides => m_Slides;

	public virtual void BuildXml(XmlWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentException("Null XmlWriter object!");
		}
		writer.WriteStartElement("mmsSlides");
		writer.WriteStartElement("head");
		WriteMetaDataSegment(writer);
		writer.WriteStartElement("layout");
		m_RootLayout.BuildXml(writer);
		foreach (LayoutRegion region in m_Regions)
		{
			region.BuildXml(writer);
		}
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteStartElement("body");
		foreach (Slide slide in m_Slides)
		{
			slide.BuildXml(writer);
		}
		writer.WriteEndElement();
		writer.WriteEndElement();
	}

	private void WriteMetaDataSegment(XmlWriter writer)
	{
		if (m_MetaData.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<string, string> metaDatum in m_MetaData)
		{
			writer.WriteStartElement("meta");
			writer.WriteAttributeString("name", metaDatum.Key);
			writer.WriteAttributeString("content", metaDatum.Value);
			writer.WriteEndElement();
		}
	}

	internal bool Validate(List<SPMobileMessageContentPart> parts)
	{
		if (m_RootLayout == null || m_Regions.Count == 0)
		{
			return false;
		}
		if (m_Slides.Count == 0)
		{
			return false;
		}
		foreach (Slide slide in m_Slides)
		{
			if (!ValidateRegionReference(slide.ImageProperties) || !ValidateContentReference(slide.ImageProperties, parts) || !ValidateRegionReference(slide.TextProperties) || !ValidateContentReference(slide.TextProperties, parts) || !ValidateContentReference(slide.AudioProperties, parts))
			{
				return false;
			}
		}
		return true;
	}

	private bool ValidateRegionReference(Dictionary<string, string> properties)
	{
		if (properties.ContainsKey("region") && m_Regions.Exists((LayoutRegion region) => region.Id == properties["region"]))
		{
			return true;
		}
		return properties.Count == 0;
	}

	private bool ValidateContentReference(Dictionary<string, string> properties, List<SPMobileMessageContentPart> parts)
	{
		if (properties.ContainsKey("src") && parts.Exists((SPMobileMessageContentPart part) => part.Id == properties["src"]))
		{
			return true;
		}
		return properties.Count == 0;
	}
}
