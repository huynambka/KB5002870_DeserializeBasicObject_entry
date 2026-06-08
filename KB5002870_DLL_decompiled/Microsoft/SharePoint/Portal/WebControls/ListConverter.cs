using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ListConverter : TypeConverter
{
	public override bool CanConvertFrom(ITypeDescriptorContext td, Type t)
	{
		if (t == typeof(string))
		{
			return true;
		}
		return base.CanConvertFrom(td, t);
	}

	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
	{
		if (destinationType == typeof(string))
		{
			return true;
		}
		return base.CanConvertTo(context, destinationType);
	}

	public override object ConvertFrom(ITypeDescriptorContext td, CultureInfo cultureInfo, object value)
	{
		if (value == null)
		{
			return null;
		}
		if (value is string s)
		{
			StringReader input = new StringReader(s);
			using XmlReader xmlReader = XmlReader.Create(input, new XmlReaderSettings
			{
				XmlResolver = null
			});
			return (List<string>)new XmlSerializer(typeof(List<string>)).Deserialize(xmlReader);
		}
		return base.ConvertFrom(td, cultureInfo, value);
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo cultureInfo, object value, Type destinationType)
	{
		if (value == null)
		{
			return null;
		}
		if (destinationType == typeof(string))
		{
			List<string> o = (List<string>)value;
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<string>));
			StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
			xmlSerializer.Serialize(stringWriter, o);
			return stringWriter.ToString();
		}
		return base.ConvertTo(context, cultureInfo, value, destinationType);
	}
}
