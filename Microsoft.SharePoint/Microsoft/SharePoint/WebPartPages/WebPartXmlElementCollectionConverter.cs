using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F78 RID: 12152
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	internal sealed class WebPartXmlElementCollectionConverter : TypeConverter
	{
		// Token: 0x0601D73F RID: 120639 RVA: 0x00A236D9 File Offset: 0x00A218D9
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x0601D740 RID: 120640 RVA: 0x00A236F8 File Offset: 0x00A218F8
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value is string)
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(UnknownXmlElementCollection));
				StringReader stringReader = new StringReader((string)value);
				XmlReader xmlReader = XmlReader.Create(stringReader, new XmlReaderSettings
				{
					XmlResolver = null
				});
				return xmlSerializer.Deserialize(xmlReader);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x0601D741 RID: 120641 RVA: 0x00A23750 File Offset: 0x00A21950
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
}
