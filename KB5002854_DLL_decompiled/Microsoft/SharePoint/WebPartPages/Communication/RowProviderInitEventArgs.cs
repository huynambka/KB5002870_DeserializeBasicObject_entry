using System;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartRow instead")]
public sealed class RowProviderInitEventArgs : InitEventArgs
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
		if (encoding == ConnectionEncoding.HtmlEncode)
		{
			xmlWriter.WriteRaw("<RowProviderInitEventArgs>");
			if (FieldList != null)
			{
				if (FieldDisplayList != null && FieldList.Length != FieldDisplayList.Length)
				{
					throw new ConnectionFailedException();
				}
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
			}
			xmlWriter.WriteRaw("</RowProviderInitEventArgs>");
		}
		else
		{
			if (FieldList == null)
			{
				return;
			}
			if (FieldDisplayList != null && FieldList.Length != FieldDisplayList.Length)
			{
				throw new ConnectionFailedException();
			}
			xmlWriter.WriteStartElement("RowProviderInitEventArgs");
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
	}

	internal override bool DeserializeInitEventArgs(string initArgs, ConnectionEncoding decoding)
	{
		return false;
	}
}
