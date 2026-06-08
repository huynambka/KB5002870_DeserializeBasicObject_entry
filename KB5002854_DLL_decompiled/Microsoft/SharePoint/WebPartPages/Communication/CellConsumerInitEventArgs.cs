using System;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartField instead")]
public sealed class CellConsumerInitEventArgs : InitEventArgs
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
		if (encoding == ConnectionEncoding.HtmlEncode)
		{
			xmlWriter.WriteRaw("<CellConsumerInitEventArgs");
			if (FieldName != null)
			{
				xmlWriter.WriteRaw(" FieldName='" + Connection.Encode(FieldName, encoding) + "' ");
				if (FieldDisplayName != null && FieldDisplayName.Length > 0)
				{
					xmlWriter.WriteRaw("FieldDisplayName='" + Connection.Encode(FieldDisplayName, encoding) + "' ");
				}
			}
			xmlWriter.WriteRaw("></CellConsumerInitEventArgs>");
		}
		else if (FieldName != null)
		{
			xmlWriter.WriteStartElement("CellConsumerInitEventArgs");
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
