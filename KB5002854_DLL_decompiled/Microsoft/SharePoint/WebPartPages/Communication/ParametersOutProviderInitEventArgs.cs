using System;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartParameters instead")]
public sealed class ParametersOutProviderInitEventArgs : InitEventArgs
{
	private ParameterOutProperty[] paramOutProperties;

	public ParameterOutProperty[] ParameterOutProperties
	{
		get
		{
			return paramOutProperties;
		}
		set
		{
			paramOutProperties = value;
		}
	}

	internal override void SerializeInitEventArgs(XmlTextWriter xmlWriter, ConnectionEncoding encoding)
	{
		if (ParameterOutProperties == null)
		{
			return;
		}
		if (encoding == ConnectionEncoding.HtmlEncode)
		{
			xmlWriter.WriteRaw("<ParametersOutProviderInitEventArgs>");
			for (int i = 0; i < ParameterOutProperties.Length; i++)
			{
				xmlWriter.WriteRaw("<Parameter ");
				xmlWriter.WriteRaw("ParameterName='" + Connection.Encode(ParameterOutProperties[i].ParameterName, encoding) + "' ");
				if (ParameterOutProperties[i].ParameterDisplayName != string.Empty)
				{
					xmlWriter.WriteRaw("ParameterDisplayName='" + Connection.Encode(ParameterOutProperties[i].ParameterDisplayName, encoding) + "' ");
				}
				xmlWriter.WriteRaw("Description='" + Connection.Encode(ParameterOutProperties[i].Description, encoding) + "' />");
			}
			xmlWriter.WriteRaw("</ParametersOutProviderInitEventArgs>");
			return;
		}
		xmlWriter.WriteStartElement("ParametersOutProviderInitEventArgs");
		for (int j = 0; j < ParameterOutProperties.Length; j++)
		{
			xmlWriter.WriteStartElement("Parameter");
			xmlWriter.WriteAttributeString("ParameterName", Connection.Encode(ParameterOutProperties[j].ParameterName, encoding));
			if (ParameterOutProperties[j].ParameterDisplayName != string.Empty)
			{
				xmlWriter.WriteAttributeString("ParameterDisplayName", Connection.Encode(ParameterOutProperties[j].ParameterDisplayName, encoding));
			}
			xmlWriter.WriteAttributeString("Description", Connection.Encode(ParameterOutProperties[j].Description, encoding));
			xmlWriter.WriteEndElement();
		}
		xmlWriter.WriteEndElement();
	}

	internal override bool DeserializeInitEventArgs(string initArgs, ConnectionEncoding decoding)
	{
		return false;
	}
}
