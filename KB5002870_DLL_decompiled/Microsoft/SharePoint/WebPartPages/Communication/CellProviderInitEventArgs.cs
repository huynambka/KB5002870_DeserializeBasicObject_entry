using System;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartField instead")]
public sealed class CellProviderInitEventArgs : InitEventArgs
{
	private string fieldName;

	private string fieldDisplayName;

	public string FieldName
	{
		get
		{
			return fieldName;
		}
		set
		{
			fieldName = value;
		}
	}

	public string FieldDisplayName
	{
		get
		{
			return fieldDisplayName;
		}
		set
		{
			fieldDisplayName = value;
		}
	}

	internal override void SerializeInitEventArgs(XmlTextWriter xmlWriter, ConnectionEncoding encoding)
	{
		if (FieldName == null)
		{
			return;
		}
		if (encoding == ConnectionEncoding.HtmlEncode)
		{
			xmlWriter.WriteRaw("<CellProviderInitEventArgs");
			xmlWriter.WriteRaw(" FieldName='" + Connection.Encode(FieldName, encoding) + "' ");
			if (FieldDisplayName != null && FieldDisplayName.Length > 0)
			{
				xmlWriter.WriteRaw("FieldDisplayName='" + Connection.Encode(FieldDisplayName, encoding) + "' ");
			}
			xmlWriter.WriteRaw("></CellProviderInitEventArgs>");
		}
		else
		{
			xmlWriter.WriteStartElement("CellProviderInitEventArgs");
			xmlWriter.WriteAttributeString("FieldName", Connection.Encode(FieldName, encoding));
			if (FieldDisplayName != null && FieldDisplayName.Length > 0)
			{
				xmlWriter.WriteAttributeString("FieldDisplayName", Connection.Encode(FieldDisplayName, encoding));
			}
			xmlWriter.WriteEndElement();
		}
	}

	internal override bool DeserializeInitEventArgs(string initArgs, ConnectionEncoding decoding)
	{
		return false;
	}
}
