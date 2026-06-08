using System;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x0200156B RID: 5483
	public class SPMobileMessageContentPart
	{
		// Token: 0x170044A2 RID: 17570
		// (get) Token: 0x0600E05F RID: 57439 RVA: 0x0058A104 File Offset: 0x00588304
		// (set) Token: 0x0600E060 RID: 57440 RVA: 0x0058A10C File Offset: 0x0058830C
		public string Id
		{
			get
			{
				return this.m_Id;
			}
			set
			{
				this.m_Id = value;
			}
		}

		// Token: 0x170044A3 RID: 17571
		// (get) Token: 0x0600E061 RID: 57441 RVA: 0x0058A115 File Offset: 0x00588315
		// (set) Token: 0x0600E062 RID: 57442 RVA: 0x0058A11D File Offset: 0x0058831D
		public string Location
		{
			get
			{
				return this.m_Location;
			}
			set
			{
				this.m_Location = value;
			}
		}

		// Token: 0x170044A4 RID: 17572
		// (get) Token: 0x0600E063 RID: 57443 RVA: 0x0058A126 File Offset: 0x00588326
		// (set) Token: 0x0600E064 RID: 57444 RVA: 0x0058A12E File Offset: 0x0058832E
		public string MimeType
		{
			get
			{
				return this.m_MimeType;
			}
			set
			{
				this.m_MimeType = value;
			}
		}

		// Token: 0x170044A5 RID: 17573
		// (get) Token: 0x0600E065 RID: 57445 RVA: 0x0058A137 File Offset: 0x00588337
		// (set) Token: 0x0600E066 RID: 57446 RVA: 0x0058A13F File Offset: 0x0058833F
		public string Content
		{
			get
			{
				return this.m_Content;
			}
			set
			{
				this.m_Content = value;
			}
		}

		// Token: 0x170044A6 RID: 17574
		// (get) Token: 0x0600E067 RID: 57447 RVA: 0x0058A148 File Offset: 0x00588348
		// (set) Token: 0x0600E068 RID: 57448 RVA: 0x0058A150 File Offset: 0x00588350
		public long Size
		{
			get
			{
				return this.m_Size;
			}
			set
			{
				this.m_Size = value;
			}
		}

		// Token: 0x0600E069 RID: 57449 RVA: 0x0058A15C File Offset: 0x0058835C
		public SPMobileMessageContentPart(string mimeType, string id, string location, string content)
			: this(mimeType, id, location)
		{
			if (content == null)
			{
				throw new ArgumentException("Null content string!");
			}
			this.m_Content = content;
			this.m_Size = (long)((this.m_Id.Length + this.m_Location.Length + content.Length) * 2 + 100);
		}

		// Token: 0x0600E06A RID: 57450 RVA: 0x0058A1B4 File Offset: 0x005883B4
		public SPMobileMessageContentPart(string mimeType, string id, string location, Stream contentStream)
			: this(mimeType, id, location)
		{
			if (contentStream == null)
			{
				throw new ArgumentException("Null content stream!");
			}
			this.m_Content = this.EncodeStreamContent(contentStream);
			this.m_Size = (long)((this.m_Id.Length + this.m_Location.Length) * 2) + contentStream.Length + 100L;
		}

		// Token: 0x0600E06B RID: 57451 RVA: 0x0058A213 File Offset: 0x00588413
		public SPMobileMessageContentPart(string mimeType, string id, string location)
		{
			if (string.IsNullOrEmpty(mimeType) || string.IsNullOrEmpty(id) || string.IsNullOrEmpty(location))
			{
				throw new ArgumentException("Invalid content part param!");
			}
			this.m_MimeType = mimeType;
			this.m_Id = id;
			this.m_Location = location;
		}

		// Token: 0x0600E06C RID: 57452 RVA: 0x0058A254 File Offset: 0x00588454
		public virtual void BuildXml(XmlWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentException("Null XmlWriter object!");
			}
			writer.WriteStartElement("content");
			writer.WriteAttributeString("contentType", this.m_MimeType);
			writer.WriteAttributeString("contentId", this.m_Id);
			writer.WriteAttributeString("contentLocation", this.m_Location);
			writer.WriteString(this.m_Content);
			writer.WriteEndElement();
		}

		// Token: 0x0600E06D RID: 57453 RVA: 0x0058A2C0 File Offset: 0x005884C0
		private string EncodeStreamContent(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentException("Null content stream!");
			}
			if (stream.Length > 0L)
			{
				byte[] array = new byte[stream.Length];
				stream.Seek(0L, SeekOrigin.Begin);
				stream.Read(array, 0, array.Length);
				return Convert.ToBase64String(array);
			}
			return string.Empty;
		}

		// Token: 0x04008D26 RID: 36134
		private string m_Id;

		// Token: 0x04008D27 RID: 36135
		private string m_Location;

		// Token: 0x04008D28 RID: 36136
		private string m_MimeType;

		// Token: 0x04008D29 RID: 36137
		private string m_Content;

		// Token: 0x04008D2A RID: 36138
		private long m_Size;
	}
}
