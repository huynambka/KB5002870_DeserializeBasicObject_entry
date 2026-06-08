using System;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002E59 RID: 11865
	[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartRow instead")]
	public sealed class RowProviderInitEventArgs : InitEventArgs
	{
		// Token: 0x170094D7 RID: 38103
		// (get) Token: 0x0601CACE RID: 117454 RVA: 0x009C8CE8 File Offset: 0x009C6EE8
		// (set) Token: 0x0601CACF RID: 117455 RVA: 0x009C8CF0 File Offset: 0x009C6EF0
		public string[] FieldList
		{
			get
			{
				return this.fieldList;
			}
			set
			{
				this.fieldList = value;
			}
		}

		// Token: 0x170094D8 RID: 38104
		// (get) Token: 0x0601CAD0 RID: 117456 RVA: 0x009C8CF9 File Offset: 0x009C6EF9
		// (set) Token: 0x0601CAD1 RID: 117457 RVA: 0x009C8D01 File Offset: 0x009C6F01
		public string[] FieldDisplayList
		{
			get
			{
				return this.fieldDisplayList;
			}
			set
			{
				this.fieldDisplayList = value;
			}
		}

		// Token: 0x0601CAD2 RID: 117458 RVA: 0x009C8D0C File Offset: 0x009C6F0C
		internal override void SerializeInitEventArgs(XmlTextWriter xmlWriter, ConnectionEncoding encoding)
		{
			if (encoding == ConnectionEncoding.HtmlEncode)
			{
				xmlWriter.WriteRaw("<RowProviderInitEventArgs>");
				if (this.FieldList != null)
				{
					if (this.FieldDisplayList != null && this.FieldList.Length != this.FieldDisplayList.Length)
					{
						throw new ConnectionFailedException();
					}
					for (int i = 0; i < this.FieldList.Length; i++)
					{
						xmlWriter.WriteRaw("<Field ");
						xmlWriter.WriteRaw("FieldName='" + Connection.Encode(this.FieldList[i], encoding) + "' ");
						if (this.FieldDisplayList != null)
						{
							xmlWriter.WriteRaw("FieldDisplayName='" + Connection.Encode(this.FieldDisplayList[i], encoding) + "' ");
						}
						xmlWriter.WriteRaw("></Field>");
					}
				}
				xmlWriter.WriteRaw("</RowProviderInitEventArgs>");
				return;
			}
			if (this.FieldList != null)
			{
				if (this.FieldDisplayList != null && this.FieldList.Length != this.FieldDisplayList.Length)
				{
					throw new ConnectionFailedException();
				}
				xmlWriter.WriteStartElement("RowProviderInitEventArgs");
				for (int j = 0; j < this.FieldList.Length; j++)
				{
					xmlWriter.WriteStartElement("Field");
					xmlWriter.WriteAttributeString("FieldName", Connection.Encode(this.FieldList[j], encoding));
					if (this.FieldDisplayList != null)
					{
						xmlWriter.WriteAttributeString("FieldDisplayName", Connection.Encode(this.FieldDisplayList[j], encoding));
					}
					xmlWriter.WriteEndElement();
				}
				xmlWriter.WriteEndElement();
			}
		}

		// Token: 0x0601CAD3 RID: 117459 RVA: 0x009C8E72 File Offset: 0x009C7072
		internal override bool DeserializeInitEventArgs(string initArgs, ConnectionEncoding decoding)
		{
			return false;
		}

		// Token: 0x04017EE0 RID: 98016
		private string[] fieldList;

		// Token: 0x04017EE1 RID: 98017
		private string[] fieldDisplayList;
	}
}
