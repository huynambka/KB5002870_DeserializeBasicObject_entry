using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Fields;

[DataContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MediaFieldValue
{
	[DataMember]
	public string TemplateSource { get; set; }

	[DataMember]
	public string Title { get; set; }

	[DataMember]
	public string MediaSource { get; set; }

	[DataMember]
	public string PreviewImageSource { get; set; }

	[DataMember]
	public MediaDisplayMode DisplayMode { get; set; }

	[DataMember]
	public bool AutoPlay { get; set; }

	[DataMember]
	public bool Loop { get; set; }

	[DataMember]
	public string InlineHeight { get; set; }

	[DataMember]
	public string InlineWidth { get; set; }

	[DataMember]
	public bool ShowEmbedControl { get; set; }

	[DataMember]
	public bool ConfigureFromContext { get; set; }

	[DataMember]
	public string VideoSetSource { get; set; }

	[DataMember]
	internal IEnumerable<VideoRendition> Renditions { get; set; }

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.OmitXmlDeclaration = true;
		xmlWriterSettings.Indent = true;
		XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, xmlWriterSettings);
		xmlWriter.WriteStartElement("dl");
		PropertyInfo[] properties = GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.GetCustomAttributes(typeof(DataMemberAttribute), inherit: false).Length <= 0)
			{
				continue;
			}
			string value = propertyInfo.GetValue(this, null)?.ToString();
			if (!string.IsNullOrEmpty(value))
			{
				xmlWriter.WriteElementString("dt", propertyInfo.Name);
				if (propertyInfo.Name.EndsWith("Source", StringComparison.OrdinalIgnoreCase) && propertyInfo.PropertyType == typeof(string))
				{
					xmlWriter.WriteStartElement("dd");
					xmlWriter.WriteStartElement("a");
					xmlWriter.WriteAttributeString("href", value);
					xmlWriter.WriteString("link");
					xmlWriter.WriteEndElement();
					xmlWriter.WriteEndElement();
				}
				else
				{
					xmlWriter.WriteElementString("dd", value);
				}
			}
		}
		xmlWriter.WriteEndElement();
		xmlWriter.Close();
		return stringBuilder.ToString();
	}

	public static MediaFieldValue FromString(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return new MediaFieldValue();
		}
		MediaFieldValue mediaFieldValue = new MediaFieldValue();
		StringReader input = new StringReader(value);
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreWhitespace = true;
		xmlReaderSettings.IgnoreProcessingInstructions = true;
		XmlReader xmlReader = XmlReader.Create(input, xmlReaderSettings);
		try
		{
			if (xmlReader.MoveToContent() == XmlNodeType.Element && xmlReader.LocalName == "dl")
			{
				PropertyInfo propertyInfo = null;
				while (xmlReader.Read())
				{
					if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.LocalName == "dt")
					{
						propertyInfo = typeof(MediaFieldValue).GetProperty(xmlReader.ReadString());
					}
					else
					{
						if (xmlReader.NodeType != XmlNodeType.Element || !(xmlReader.LocalName == "dd") || !(propertyInfo != null))
						{
							continue;
						}
						string text = xmlReader.ReadString();
						if (!string.IsNullOrEmpty(text))
						{
							object obj = null;
							if (propertyInfo.PropertyType == typeof(string))
							{
								obj = text;
							}
							else if (propertyInfo.PropertyType == typeof(Enum))
							{
								obj = Enum.Parse(propertyInfo.PropertyType, text);
							}
							else if (propertyInfo.PropertyType == typeof(bool))
							{
								bool.TryParse(text, out var result);
								obj = result;
							}
							if (obj != null)
							{
								propertyInfo.SetValue(mediaFieldValue, obj, null);
							}
						}
						else if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.LocalName == "a" && propertyInfo.PropertyType == typeof(string))
						{
							string attribute = xmlReader.GetAttribute("href");
							if (!string.IsNullOrEmpty(attribute))
							{
								propertyInfo.SetValue(mediaFieldValue, SPHttpUtility.UrlPathDecode(attribute, false), null);
							}
						}
						propertyInfo = null;
					}
				}
			}
		}
		catch (XmlException)
		{
		}
		finally
		{
			xmlReader.Close();
		}
		return mediaFieldValue;
	}

	public static MediaFieldValue FromJsonString(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return new MediaFieldValue();
		}
		using MemoryStream stream = new MemoryStream(Encoding.Unicode.GetBytes(value));
		try
		{
			MediaFieldValue mediaFieldValue = new MediaFieldValue();
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(mediaFieldValue.GetType());
			if (!(dataContractJsonSerializer.ReadObject(stream) is MediaFieldValue mediaFieldValue2))
			{
				return new MediaFieldValue();
			}
			if (!string.IsNullOrEmpty(mediaFieldValue2.MediaSource))
			{
				mediaFieldValue2.MediaSource = SPHttpUtility.UrlPathDecode(mediaFieldValue2.MediaSource, false);
			}
			if (!string.IsNullOrEmpty(mediaFieldValue2.PreviewImageSource))
			{
				mediaFieldValue2.PreviewImageSource = SPHttpUtility.UrlPathDecode(mediaFieldValue2.PreviewImageSource, false);
			}
			if (!string.IsNullOrEmpty(mediaFieldValue2.TemplateSource))
			{
				mediaFieldValue2.TemplateSource = SPHttpUtility.UrlPathDecode(mediaFieldValue2.TemplateSource, false);
			}
			if (!string.IsNullOrEmpty(mediaFieldValue2.VideoSetSource))
			{
				mediaFieldValue2.VideoSetSource = SPHttpUtility.UrlPathDecode(mediaFieldValue2.VideoSetSource, false);
			}
			return mediaFieldValue2;
		}
		catch (SerializationException)
		{
			return new MediaFieldValue();
		}
	}

	internal static MediaFieldValue FromMediaWebPart(MediaWebPart mwp)
	{
		MediaFieldValue mediaFieldValue = new MediaFieldValue();
		mediaFieldValue.Title = mwp.Title;
		mediaFieldValue.TemplateSource = mwp.TemplateSource;
		mediaFieldValue.PreviewImageSource = mwp.PreviewImageSource;
		mediaFieldValue.MediaSource = mwp.MediaSource;
		mediaFieldValue.AutoPlay = mwp.AutoPlay;
		mediaFieldValue.Loop = mwp.Loop;
		mediaFieldValue.ShowEmbedControl = mwp.ShowEmbedControl;
		mediaFieldValue.ConfigureFromContext = mwp.ConfigureFromContext;
		mediaFieldValue.VideoSetSource = mwp.VideoSetSource;
		mediaFieldValue.Renditions = mwp.Renditions;
		mediaFieldValue.InlineWidth = mwp.Width.ToString();
		mediaFieldValue.InlineHeight = mwp.Height.ToString();
		return mediaFieldValue;
	}
}
