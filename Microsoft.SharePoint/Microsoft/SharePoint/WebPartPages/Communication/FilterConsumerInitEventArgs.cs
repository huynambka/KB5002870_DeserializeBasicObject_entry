using System;
using System.Collections;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002E10 RID: 11792
	[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartParameters instead")]
	public sealed class FilterConsumerInitEventArgs : InitEventArgs
	{
		// Token: 0x1700945A RID: 37978
		// (get) Token: 0x0601C8DF RID: 116959 RVA: 0x009BFC09 File Offset: 0x009BDE09
		// (set) Token: 0x0601C8E0 RID: 116960 RVA: 0x009BFC11 File Offset: 0x009BDE11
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

		// Token: 0x1700945B RID: 37979
		// (get) Token: 0x0601C8E1 RID: 116961 RVA: 0x009BFC1A File Offset: 0x009BDE1A
		// (set) Token: 0x0601C8E2 RID: 116962 RVA: 0x009BFC22 File Offset: 0x009BDE22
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

		// Token: 0x0601C8E3 RID: 116963 RVA: 0x009BFC2C File Offset: 0x009BDE2C
		internal override void SerializeInitEventArgs(XmlTextWriter xmlWriter, ConnectionEncoding encoding)
		{
			if (encoding == ConnectionEncoding.HtmlEncode)
			{
				xmlWriter.WriteRaw("<FilterConsumerInitEventArgs>");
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
				xmlWriter.WriteRaw("</FilterConsumerInitEventArgs>");
				return;
			}
			if (this.FieldList != null)
			{
				if (this.FieldDisplayList != null && this.FieldList.Length != this.FieldDisplayList.Length)
				{
					throw new ConnectionFailedException();
				}
				xmlWriter.WriteStartElement("FilterConsumerInitEventArgs");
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

		// Token: 0x0601C8E4 RID: 116964 RVA: 0x009BFD94 File Offset: 0x009BDF94
		internal override bool DeserializeInitEventArgs(string initArgs, ConnectionEncoding decoding)
		{
			this.FieldList = null;
			this.FieldDisplayList = null;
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
						if (!xmlTextReader.MoveToAttribute("FieldName"))
						{
							return false;
						}
						arrayList.Add(xmlTextReader.Value);
						if (xmlTextReader.MoveToAttribute("FieldDisplayName"))
						{
							arrayList2.Add(xmlTextReader.Value);
						}
						xmlTextReader.MoveToElement();
					}
					if (arrayList.Count > 0)
					{
						this.FieldList = new string[arrayList.Count];
						for (int i = 0; i < arrayList.Count; i++)
						{
							this.FieldList[i] = (string)arrayList[i];
						}
						if (arrayList2.Count > 0)
						{
							if (arrayList2.Count != arrayList.Count)
							{
								throw new ConnectionFailedException();
							}
							this.FieldDisplayList = new string[arrayList2.Count];
							for (int j = 0; j < arrayList2.Count; j++)
							{
								this.FieldDisplayList[j] = (string)arrayList2[j];
							}
						}
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x04017CB6 RID: 97462
		private string[] fieldList;

		// Token: 0x04017CB7 RID: 97463
		private string[] fieldDisplayList;
	}
}
