using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.WebPartPages;

[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
internal sealed class WebPartXmlElementCollectionConverter : TypeConverter
{
	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		if (sourceType == typeof(string))
		{
			return true;
		}
		return base.CanConvertFrom(context, sourceType);
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		if (value is string)
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(UnknownXmlElementCollection));
			StringReader input = new StringReader((string)value);
			XmlReader xmlReader = XmlReader.Create(input, new XmlReaderSettings
			{
				XmlResolver = null
			});
			return xmlSerializer.Deserialize(xmlReader);
		}
		return base.ConvertFrom(context, culture, value);
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		if (destinationType == typeof(string) && value != null)
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			XmlSerializer xmlSerializer = new XmlSerializer(value.GetType());
			xmlSerializer.Serialize(stringWriter, value);
			return stringWriter.ToString();
		}
		return base.ConvertTo(context, culture, value, destinationType);
	}
}
