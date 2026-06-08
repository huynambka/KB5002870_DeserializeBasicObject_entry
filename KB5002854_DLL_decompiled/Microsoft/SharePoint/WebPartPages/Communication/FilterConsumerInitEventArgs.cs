using System;
using System.Collections;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartParameters instead")]
public sealed class FilterConsumerInitEventArgs : InitEventArgs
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
			xmlWriter.WriteRaw("<FilterConsumerInitEventArgs>");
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
			xmlWriter.WriteRaw("</FilterConsumerInitEventArgs>");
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
			xmlWriter.WriteStartElement("FilterConsumerInitEventArgs");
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
		FieldList = null;
		FieldDisplayList = null;
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		if (initArgs != null && initArgs != string.Empty)
		{
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(Connection.Decode(initArgs, decoding)));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			if (xmlTextReader.Read() && xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.LocalName == "FilterConsumerInitEventArgs")
			{
				while (xmlTextReader.Read() && xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.LocalName == "Field")
				{
					if (xmlTextReader.MoveToAttribute("FieldName"))
					{
						arrayList.Add(xmlTextReader.Value);
						if (xmlTextReader.MoveToAttribute("FieldDisplayName"))
						{
							arrayList2.Add(xmlTextReader.Value);
						}
						xmlTextReader.MoveToElement();
						continue;
					}
					return false;
				}
				if (arrayList.Count > 0)
				{
					FieldList = new string[arrayList.Count];
					for (int i = 0; i < arrayList.Count; i++)
					{
						FieldList[i] = (string)arrayList[i];
					}
					if (arrayList2.Count > 0)
					{
						if (arrayList2.Count != arrayList.Count)
						{
							throw new ConnectionFailedException();
						}
						FieldDisplayList = new string[arrayList2.Count];
						for (int j = 0; j < arrayList2.Count; j++)
						{
							FieldDisplayList[j] = (string)arrayList2[j];
						}
					}
					return true;
				}
			}
		}
		return false;
	}
}
