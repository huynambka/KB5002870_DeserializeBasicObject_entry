using System;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartTable instead")]
public sealed class ListProviderInitEventArgs : InitEventArgs
{
	private string[] fieldList;

	private string[] fieldDisplayList;

	public string[] FieldList
	{
		get
		{
			return fieldList;
		}
		set
		{
			fieldList = value;
		}
	}

	public string[] FieldDisplayList
	{
		get
		{
			return fieldDisplayList;
		}
		set
		{
			fieldDisplayList = value;
		}
	}

	internal override void SerializeInitEventArgs(XmlTextWriter xmlWriter, ConnectionEncoding encoding)
	{
		if (FieldList == null)
		{
			return;
		}
		if (FieldDisplayList != null && FieldList.Length != FieldDisplayList.Length)
		{
			throw new ConnectionFailedException();
		}
		if (encoding == ConnectionEncoding.HtmlEncode)
		{
			xmlWriter.WriteRaw("<ListProviderInitEventArgs>");
			for (int i = 0; i < FieldList.Length; i++)
			{
				xmlWriter.WriteRaw("<Field ");
				xmlWriter.WriteRaw("FieldName='" + Connection.Encode(FieldList[i], encoding) + "' ");
				if (FieldDisplayList != null)
				{
					xmlWriter.WriteRaw("FieldDisplayName='" + Connection.Encode(FieldDisplayList[i], encoding) + "' ");
				}
				xmlWriter.WriteRaw("></Field>");
			}
			xmlWriter.WriteRaw("</ListProviderInitEventArgs>");
			return;
		}
		xmlWriter.WriteStartElement("ListProviderInitEventArgs");
		for (int j = 0; j < FieldList.Length; j++)
		{
			xmlWriter.WriteStartElement("Field");
			xmlWriter.WriteAttributeString("FieldName", Connection.Encode(FieldList[j], encoding));
			if (FieldDisplayList != null)
			{
				xmlWriter.WriteAttributeString("FieldDisplayName", Connection.Encode(FieldDisplayList[j], encoding));
			}
			xmlWriter.WriteEndElement();
		}
		xmlWriter.WriteEndElement();
	}

	internal override bool DeserializeInitEventArgs(string initArgs, ConnectionEncoding decoding)
	{
		return false;
	}
}
