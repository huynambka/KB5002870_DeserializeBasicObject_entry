using System;
using System.Collections;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002E4C RID: 11852
	[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartParameters instead")]
	public sealed class ParametersInConsumerInitEventArgs : InitEventArgs
	{
		// Token: 0x170094D0 RID: 38096
		// (get) Token: 0x0601CA96 RID: 117398 RVA: 0x009C874A File Offset: 0x009C694A
		// (set) Token: 0x0601CA97 RID: 117399 RVA: 0x009C8752 File Offset: 0x009C6952
		public ParameterInProperty[] ParameterInProperties
		{
			get
			{
				return this.paramInProperties;
			}
			set
			{
				this.paramInProperties = value;
			}
		}

		// Token: 0x0601CA98 RID: 117400 RVA: 0x009C875C File Offset: 0x009C695C
		internal override void SerializeInitEventArgs(XmlTextWriter xmlWriter, ConnectionEncoding encoding)
		{
			if (this.ParameterInProperties != null)
			{
				if (encoding == ConnectionEncoding.HtmlEncode)
				{
					xmlWriter.WriteRaw("<ParametersInConsumerInitEventArgs>");
					for (int i = 0; i < this.ParameterInProperties.Length; i++)
					{
						xmlWriter.WriteRaw("<Parameter ");
						xmlWriter.WriteRaw("ParameterName='" + Connection.Encode(this.ParameterInProperties[i].ParameterName, encoding) + "' ");
						if (this.ParameterInProperties[i].ParameterDisplayName != string.Empty)
						{
							xmlWriter.WriteRaw("ParameterDisplayName='" + Connection.Encode(this.ParameterInProperties[i].ParameterDisplayName, encoding) + "' ");
						}
						xmlWriter.WriteRaw("Required='" + Connection.Encode(this.ParameterInProperties[i].Required.ToString(), encoding) + "' ");
						xmlWriter.WriteRaw("Description='" + Connection.Encode(this.ParameterInProperties[i].Description, encoding) + "' />");
					}
					xmlWriter.WriteRaw("</ParametersInConsumerInitEventArgs>");
					return;
				}
				xmlWriter.WriteStartElement("ParametersInConsumerInitEventArgs");
				for (int j = 0; j < this.ParameterInProperties.Length; j++)
				{
					xmlWriter.WriteStartElement("Parameter");
					xmlWriter.WriteAttributeString("ParameterName", Connection.Encode(this.ParameterInProperties[j].ParameterName, encoding));
					if (this.ParameterInProperties[j].ParameterDisplayName != string.Empty)
					{
						xmlWriter.WriteAttributeString("ParameterDisplayName", Connection.Encode(this.ParameterInProperties[j].ParameterDisplayName, encoding));
					}
					xmlWriter.WriteAttributeString("Required", Connection.Encode(this.ParameterInProperties[j].Required.ToString(), encoding));
					xmlWriter.WriteAttributeString("Description", Connection.Encode(this.ParameterInProperties[j].Description, encoding));
					xmlWriter.WriteEndElement();
				}
				xmlWriter.WriteEndElement();
			}
		}

		// Token: 0x0601CA99 RID: 117401 RVA: 0x009C894C File Offset: 0x009C6B4C
		internal override bool DeserializeInitEventArgs(string initArgs, ConnectionEncoding decoding)
		{
			this.ParameterInProperties = null;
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
						if (!xmlTextReader.MoveToAttribute("ParameterName"))
						{
							return false;
						}
						parameterInProperty.ParameterName = xmlTextReader.Value;
						if (xmlTextReader.MoveToAttribute("ParameterDisplayName"))
						{
							parameterInProperty.ParameterDisplayName = xmlTextReader.Value;
						}
						if (!xmlTextReader.MoveToAttribute("Required"))
						{
							return false;
						}
						parameterInProperty.Required = xmlTextReader.Value == bool.TrueString;
						if (!xmlTextReader.MoveToAttribute("Description"))
						{
							return false;
						}
						parameterInProperty.Description = xmlTextReader.Value;
						arrayList.Add(parameterInProperty);
						xmlTextReader.MoveToElement();
					}
					if (arrayList.Count > 0)
					{
						this.ParameterInProperties = new ParameterInProperty[arrayList.Count];
						for (int i = 0; i < arrayList.Count; i++)
						{
							this.ParameterInProperties[i] = (ParameterInProperty)arrayList[i];
						}
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x04017ED9 RID: 98009
		private ParameterInProperty[] paramInProperties;
	}
}
