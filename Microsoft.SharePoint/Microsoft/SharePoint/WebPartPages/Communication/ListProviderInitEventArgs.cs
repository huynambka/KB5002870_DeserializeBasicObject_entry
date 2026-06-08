using System;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002E41 RID: 11841
	[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartTable instead")]
	public sealed class ListProviderInitEventArgs : InitEventArgs
	{
		// Token: 0x170094BF RID: 38079
		// (get) Token: 0x0601CA60 RID: 117344 RVA: 0x009C84BC File Offset: 0x009C66BC
		// (set) Token: 0x0601CA61 RID: 117345 RVA: 0x009C84C4 File Offset: 0x009C66C4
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

		// Token: 0x170094C0 RID: 38080
		// (get) Token: 0x0601CA62 RID: 117346 RVA: 0x009C84CD File Offset: 0x009C66CD
		// (set) Token: 0x0601CA63 RID: 117347 RVA: 0x009C84D5 File Offset: 0x009C66D5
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

		// Token: 0x0601CA64 RID: 117348 RVA: 0x009C84E0 File Offset: 0x009C66E0
		internal override void SerializeInitEventArgs(XmlTextWriter xmlWriter, ConnectionEncoding encoding)
		{
			if (this.FieldList != null)
			{
				if (this.FieldDisplayList != null && this.FieldList.Length != this.FieldDisplayList.Length)
				{
					throw new ConnectionFailedException();
				}
				if (encoding == ConnectionEncoding.HtmlEncode)
				{
					xmlWriter.WriteRaw("<ListProviderInitEventArgs>");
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
					xmlWriter.WriteRaw("</ListProviderInitEventArgs>");
					return;
				}
				xmlWriter.WriteStartElement("ListProviderInitEventArgs");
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

		// Token: 0x0601CA65 RID: 117349 RVA: 0x009C861B File Offset: 0x009C681B
		internal override bool DeserializeInitEventArgs(string initArgs, ConnectionEncoding decoding)
		{
			return false;
		}

		// Token: 0x04017ECC RID: 97996
		private string[] fieldList;

		// Token: 0x04017ECD RID: 97997
		private string[] fieldDisplayList;
	}
}
