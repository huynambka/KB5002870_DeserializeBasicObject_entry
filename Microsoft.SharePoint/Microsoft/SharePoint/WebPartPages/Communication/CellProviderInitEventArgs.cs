using System;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002DFC RID: 11772
	[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartField instead")]
	public sealed class CellProviderInitEventArgs : InitEventArgs
	{
		// Token: 0x17009443 RID: 37955
		// (get) Token: 0x0601C890 RID: 116880 RVA: 0x009BF070 File Offset: 0x009BD270
		// (set) Token: 0x0601C891 RID: 116881 RVA: 0x009BF078 File Offset: 0x009BD278
		public string FieldName
		{
			get
			{
				return this.fieldName;
			}
			set
			{
				this.fieldName = value;
			}
		}

		// Token: 0x17009444 RID: 37956
		// (get) Token: 0x0601C892 RID: 116882 RVA: 0x009BF081 File Offset: 0x009BD281
		// (set) Token: 0x0601C893 RID: 116883 RVA: 0x009BF089 File Offset: 0x009BD289
		public string FieldDisplayName
		{
			get
			{
				return this.fieldDisplayName;
			}
			set
			{
				this.fieldDisplayName = value;
			}
		}

		// Token: 0x0601C894 RID: 116884 RVA: 0x009BF094 File Offset: 0x009BD294
		internal override void SerializeInitEventArgs(XmlTextWriter xmlWriter, ConnectionEncoding encoding)
		{
			if (this.FieldName != null)
			{
				if (encoding == ConnectionEncoding.HtmlEncode)
				{
					xmlWriter.WriteRaw("<CellProviderInitEventArgs");
					xmlWriter.WriteRaw(" FieldName='" + Connection.Encode(this.FieldName, encoding) + "' ");
					if (this.FieldDisplayName != null && this.FieldDisplayName.Length > 0)
					{
						xmlWriter.WriteRaw("FieldDisplayName='" + Connection.Encode(this.FieldDisplayName, encoding) + "' ");
					}
					xmlWriter.WriteRaw("></CellProviderInitEventArgs>");
					return;
				}
				xmlWriter.WriteStartElement("CellProviderInitEventArgs");
				xmlWriter.WriteAttributeString("FieldName", Connection.Encode(this.FieldName, encoding));
				if (this.FieldDisplayName != null && this.FieldDisplayName.Length > 0)
				{
					xmlWriter.WriteAttributeString("FieldDisplayName", Connection.Encode(this.FieldDisplayName, encoding));
				}
				xmlWriter.WriteEndElement();
			}
		}

		// Token: 0x0601C895 RID: 116885 RVA: 0x009BF173 File Offset: 0x009BD373
		internal override bool DeserializeInitEventArgs(string initArgs, ConnectionEncoding decoding)
		{
			return false;
		}

		// Token: 0x04017C80 RID: 97408
		private string fieldName;

		// Token: 0x04017C81 RID: 97409
		private string fieldDisplayName;
	}
}
