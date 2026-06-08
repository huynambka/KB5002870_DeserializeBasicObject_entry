using System;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002E52 RID: 11858
	[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartParameters instead")]
	public sealed class ParametersOutProviderInitEventArgs : InitEventArgs
	{
		// Token: 0x170094D5 RID: 38101
		// (get) Token: 0x0601CAB1 RID: 117425 RVA: 0x009C8B19 File Offset: 0x009C6D19
		// (set) Token: 0x0601CAB2 RID: 117426 RVA: 0x009C8B21 File Offset: 0x009C6D21
		public ParameterOutProperty[] ParameterOutProperties
		{
			get
			{
				return this.paramOutProperties;
			}
			set
			{
				this.paramOutProperties = value;
			}
		}

		// Token: 0x0601CAB3 RID: 117427 RVA: 0x009C8B2C File Offset: 0x009C6D2C
		internal override void SerializeInitEventArgs(XmlTextWriter xmlWriter, ConnectionEncoding encoding)
		{
			if (this.ParameterOutProperties != null)
			{
				if (encoding == ConnectionEncoding.HtmlEncode)
				{
					xmlWriter.WriteRaw("<ParametersOutProviderInitEventArgs>");
					for (int i = 0; i < this.ParameterOutProperties.Length; i++)
					{
						xmlWriter.WriteRaw("<Parameter ");
						xmlWriter.WriteRaw("ParameterName='" + Connection.Encode(this.ParameterOutProperties[i].ParameterName, encoding) + "' ");
						if (this.ParameterOutProperties[i].ParameterDisplayName != string.Empty)
						{
							xmlWriter.WriteRaw("ParameterDisplayName='" + Connection.Encode(this.ParameterOutProperties[i].ParameterDisplayName, encoding) + "' ");
						}
						xmlWriter.WriteRaw("Description='" + Connection.Encode(this.ParameterOutProperties[i].Description, encoding) + "' />");
					}
					xmlWriter.WriteRaw("</ParametersOutProviderInitEventArgs>");
					return;
				}
				xmlWriter.WriteStartElement("ParametersOutProviderInitEventArgs");
				for (int j = 0; j < this.ParameterOutProperties.Length; j++)
				{
					xmlWriter.WriteStartElement("Parameter");
					xmlWriter.WriteAttributeString("ParameterName", Connection.Encode(this.ParameterOutProperties[j].ParameterName, encoding));
					if (this.ParameterOutProperties[j].ParameterDisplayName != string.Empty)
					{
						xmlWriter.WriteAttributeString("ParameterDisplayName", Connection.Encode(this.ParameterOutProperties[j].ParameterDisplayName, encoding));
					}
					xmlWriter.WriteAttributeString("Description", Connection.Encode(this.ParameterOutProperties[j].Description, encoding));
					xmlWriter.WriteEndElement();
				}
				xmlWriter.WriteEndElement();
			}
		}

		// Token: 0x0601CAB4 RID: 117428 RVA: 0x009C8CC4 File Offset: 0x009C6EC4
		internal override bool DeserializeInitEventArgs(string initArgs, ConnectionEncoding decoding)
		{
			return false;
		}

		// Token: 0x04017EDE RID: 98014
		private ParameterOutProperty[] paramOutProperties;
	}
}
