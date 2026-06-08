using System;
using System.Collections;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartParameters instead")]
public sealed class ParametersInConsumerInitEventArgs : InitEventArgs
{
	private ParameterInProperty[] paramInProperties;

	public ParameterInProperty[] ParameterInProperties
	{
		get
		{
			return paramInProperties;
		}
		set
		{
			paramInProperties = value;
		}
	}

	internal override void SerializeInitEventArgs(XmlTextWriter xmlWriter, ConnectionEncoding encoding)
	{
		if (ParameterInProperties == null)
		{
			return;
		}
		if (encoding == ConnectionEncoding.HtmlEncode)
		{
			xmlWriter.WriteRaw("<ParametersInConsumerInitEventArgs>");
			for (int i = 0; i < ParameterInProperties.Length; i++)
			{
				xmlWriter.WriteRaw("<Parameter ");
				xmlWriter.WriteRaw("ParameterName='" + Connection.Encode(ParameterInProperties[i].ParameterName, encoding) + "' ");
				if (ParameterInProperties[i].ParameterDisplayName != string.Empty)
				{
					xmlWriter.WriteRaw("ParameterDisplayName='" + Connection.Encode(ParameterInProperties[i].ParameterDisplayName, encoding) + "' ");
				}
				xmlWriter.WriteRaw("Required='" + Connection.Encode(ParameterInProperties[i].Required.ToString(), encoding) + "' ");
				xmlWriter.WriteRaw("Description='" + Connection.Encode(ParameterInProperties[i].Description, encoding) + "' />");
			}
			xmlWriter.WriteRaw("</ParametersInConsumerInitEventArgs>");
			return;
		}
		xmlWriter.WriteStartElement("ParametersInConsumerInitEventArgs");
		for (int j = 0; j < ParameterInProperties.Length; j++)
		{
			xmlWriter.WriteStartElement("Parameter");
			xmlWriter.WriteAttributeString("ParameterName", Connection.Encode(ParameterInProperties[j].ParameterName, encoding));
			if (ParameterInProperties[j].ParameterDisplayName != string.Empty)
			{
				xmlWriter.WriteAttributeString("ParameterDisplayName", Connection.Encode(ParameterInProperties[j].ParameterDisplayName, encoding));
			}
			xmlWriter.WriteAttributeString("Required", Connection.Encode(ParameterInProperties[j].Required.ToString(), encoding));
			xmlWriter.WriteAttributeString("Description", Connection.Encode(ParameterInProperties[j].Description, encoding));
			xmlWriter.WriteEndElement();
		}
		xmlWriter.WriteEndElement();
	}

	internal override bool DeserializeInitEventArgs(string initArgs, ConnectionEncoding decoding)
	{
		ParameterInProperties = null;
		ArrayList arrayList = new ArrayList();
		if (initArgs != null && initArgs != string.Empty)
		{
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(Connection.Decode(initArgs, decoding)));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			if (xmlTextReader.Read() && xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.LocalName == "ParametersInConsumerInitEventArgs")
			{
				while (xmlTextReader.Read() && xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.LocalName == "Parameter")
				{
					ParameterInProperty parameterInProperty = new ParameterInProperty();
					if (xmlTextReader.MoveToAttribute("ParameterName"))
					{
						parameterInProperty.ParameterName = xmlTextReader.Value;
						if (xmlTextReader.MoveToAttribute("ParameterDisplayName"))
						{
							parameterInProperty.ParameterDisplayName = xmlTextReader.Value;
						}
						if (xmlTextReader.MoveToAttribute("Required"))
						{
							parameterInProperty.Required = xmlTextReader.Value == bool.TrueString;
							if (xmlTextReader.MoveToAttribute("Description"))
							{
								parameterInProperty.Description = xmlTextReader.Value;
								arrayList.Add(parameterInProperty);
								xmlTextReader.MoveToElement();
								continue;
							}
							return false;
						}
						return false;
					}
					return false;
				}
				if (arrayList.Count > 0)
				{
					ParameterInProperties = new ParameterInProperty[arrayList.Count];
					for (int i = 0; i < arrayList.Count; i++)
					{
						ParameterInProperties[i] = (ParameterInProperty)arrayList[i];
					}
					return true;
				}
			}
		}
		return false;
	}
}
