using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.InfoPath.Server.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ExtensionXDocumentObjectForXsltCommand
{
	internal ExtensionXDocumentObjectForXsltCommand()
	{
	}

	public static object getdom(string domName)
	{
		return GetDomInternal(domName);
	}

	public static object getnamednodeproperty(XPathNavigator[] nodeIterator, string propertyName, string defaultValue)
	{
		return GetNamedNodePropertyInternal(new XsltCommandArgumentNodeIterator(nodeIterator), propertyName, defaultValue);
	}

	public static object get_dom()
	{
		return GetMainDomInternal();
	}

	public static object get_isdirty()
	{
		return IsDirtyInternal();
	}

	public static object get_isreadonly()
	{
		return IsReadOnlyInternal();
	}

	public static object get_isdomreadonly()
	{
		return IsDOMReadOnlyInternal();
	}

	public static object get_isnew()
	{
		return IsNewInternal();
	}

	public static object get_issigned()
	{
		return IsSignedInternal();
	}

	internal static XPathNodeIterator GetDomInternal(string domName)
	{
		XmlFormHost item = GlobalStorage.GetItem<XmlFormHost>(GlobalItems.XmlForm);
		if (item == null)
		{
			return null;
		}
		if (item != null && item.MainDocument != null)
		{
			Microsoft.Office.InfoPath.Server.DocumentLifetime.DataObject dataObject = item.MainDocument.DataObjects[domName];
			if (dataObject == null)
			{
				string format = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DocumentGetDomNotFound, InfoPathResourceManager.Conversion.ConvertToManaged);
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, format, new object[1] { domName }));
			}
			return dataObject.Xml.CreateNavigator().Select(".");
		}
		throw new ArgumentException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DocumentGetDomError));
	}

	internal static XPathNodeIterator GetMainDomInternal()
	{
		XmlFormHost item = GlobalStorage.GetItem<XmlFormHost>(GlobalItems.XmlForm);
		if (item != null && item.MainDocument != null && item.MainDocument.DataObjects[0] != null && item.MainDocument.DataObjects[0].Xml != null)
		{
			return item.MainDocument.DataObjects[0].Xml.CreateNavigator().Select(".");
		}
		return null;
	}

	internal static object GetNamedNodePropertyInternal(XPathNodeIterator nodeIterator, string propertyName, string defaultValue)
	{
		string value = defaultValue;
		if (nodeIterator.MoveNext())
		{
			Dictionary<string, string> namedProperties;
			if (nodeIterator.Current is InfoPathXPathNavigator)
			{
				namedProperties = ((IInfoPathNodeMetadata)nodeIterator.Current).Metadata.NamedProperties;
			}
			else
			{
				XmlNode xmlNode = (XmlNode)nodeIterator.Current.UnderlyingObject;
				InfoPathXmlDocument infoPathXmlDocument = (InfoPathXmlDocument)xmlNode.OwnerDocument;
				namedProperties = infoPathXmlDocument.GetNodeMetadata(xmlNode).NamedProperties;
			}
			if (namedProperties != null && !namedProperties.TryGetValue(propertyName, out value))
			{
				value = defaultValue;
			}
		}
		return value;
	}

	internal static object IsDirtyInternal()
	{
		XmlFormHost item = GlobalStorage.GetItem<XmlFormHost>(GlobalItems.XmlForm);
		return ((XmlForm)item).Dirty;
	}

	internal static object IsReadOnlyInternal()
	{
		XmlFormHost item = GlobalStorage.GetItem<XmlFormHost>(GlobalItems.XmlForm);
		return ((XmlForm)item).ReadOnly;
	}

	internal static object IsDOMReadOnlyInternal()
	{
		XmlFormHost item = GlobalStorage.GetItem<XmlFormHost>(GlobalItems.XmlForm);
		return ((XmlForm)item).MainDataSource.ReadOnly;
	}

	internal static object IsNewInternal()
	{
		XmlFormHost item = GlobalStorage.GetItem<XmlFormHost>(GlobalItems.XmlForm);
		return ((XmlForm)item).New;
	}

	internal static object IsSignedInternal()
	{
		XmlFormHost item = GlobalStorage.GetItem<XmlFormHost>(GlobalItems.XmlForm);
		return ((XmlForm)item).Signed;
	}
}
