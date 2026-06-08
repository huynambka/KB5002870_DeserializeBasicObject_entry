using System;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002DFD RID: 11773
	[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartField instead")]
	public sealed class CellConsumerInitEventArgs : InitEventArgs
	{
		// Token: 0x17009445 RID: 37957
		// (get) Token: 0x0601C897 RID: 116887 RVA: 0x009BF17E File Offset: 0x009BD37E
		// (set) Token: 0x0601C898 RID: 116888 RVA: 0x009BF186 File Offset: 0x009BD386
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

		// Token: 0x17009446 RID: 37958
		// (get) Token: 0x0601C899 RID: 116889 RVA: 0x009BF18F File Offset: 0x009BD38F
		// (set) Token: 0x0601C89A RID: 116890 RVA: 0x009BF197 File Offset: 0x009BD397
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

		// Token: 0x0601C89B RID: 116891 RVA: 0x009BF1A0 File Offset: 0x009BD3A0
		internal override void SerializeInitEventArgs(XmlTextWriter xmlWriter, ConnectionEncoding encoding)
		{
			if (encoding == ConnectionEncoding.HtmlEncode)
			{
				xmlWriter.WriteRaw("<CellConsumerInitEventArgs");
				if (this.FieldName != null)
				{
					xmlWriter.WriteRaw(" FieldName='" + Connection.Encode(this.FieldName, encoding) + "' ");
					if (this.FieldDisplayName != null && this.FieldDisplayName.Length > 0)
					{
						xmlWriter.WriteRaw("FieldDisplayName='" + Connection.Encode(this.FieldDisplayName, encoding) + "' ");
					}
				}
				xmlWriter.WriteRaw("></CellConsumerInitEventArgs>");
				return;
			}
			if (this.FieldName != null)
			{
				xmlWriter.WriteStartElement("CellConsumerInitEventArgs");
				xmlWriter.WriteAttributeString("FieldName", Connection.Encode(this.FieldName, encoding));
				if (this.FieldDisplayName != null && this.FieldDisplayName.Length > 0)
				{
					xmlWriter.WriteAttributeString("FieldDisplayName", Connection.Encode(this.FieldDisplayName, encoding));
				}
				xmlWriter.WriteEndElement();
			}
		}

		// Token: 0x0601C89C RID: 116892 RVA: 0x009BF284 File Offset: 0x009BD484
		internal override bool DeserializeInitEventArgs(string initArgs, ConnectionEncoding decoding)
		{
			return false;
		}

		// Token: 0x04017C82 RID: 97410
		private string fieldName;

		// Token: 0x04017C83 RID: 97411
		private string fieldDisplayName;
	}
}
