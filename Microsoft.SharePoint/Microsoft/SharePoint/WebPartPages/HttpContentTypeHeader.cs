using System;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F87 RID: 12167
	internal class HttpContentTypeHeader
	{
		// Token: 0x0601D7E3 RID: 120803 RVA: 0x00A27A5D File Offset: 0x00A25C5D
		internal HttpContentTypeHeader(string contentType)
		{
			this.ParseContentType(contentType);
		}

		// Token: 0x170097C9 RID: 38857
		// (get) Token: 0x0601D7E4 RID: 120804 RVA: 0x00A27A6C File Offset: 0x00A25C6C
		internal string MimeType
		{
			get
			{
				return this._mimeType;
			}
		}

		// Token: 0x170097CA RID: 38858
		// (get) Token: 0x0601D7E5 RID: 120805 RVA: 0x00A27A74 File Offset: 0x00A25C74
		internal Encoding ContentEncoding
		{
			get
			{
				Encoding encoding = null;
				if (this._encodingName != null && this._encodingName.Length > 0)
				{
					try
					{
						encoding = Encoding.GetEncoding(this._encodingName);
					}
					catch
					{
						encoding = null;
					}
				}
				return encoding;
			}
		}

		// Token: 0x0601D7E6 RID: 120806 RVA: 0x00A27AC0 File Offset: 0x00A25CC0
		private void ParseContentType(string contentType)
		{
			HttpHeaderParser httpHeaderParser = new HttpHeaderParser(contentType);
			if (httpHeaderParser.Next())
			{
				string name = httpHeaderParser.Name;
				if (name != null && httpHeaderParser.Value == null)
				{
					this._mimeType = name.ToLower(CultureInfo.InvariantCulture);
					int num = 0;
					while (httpHeaderParser.Next() && num < 100)
					{
						string name2 = httpHeaderParser.Name;
						if (name2 != null && "charset" == name2.ToLower(CultureInfo.InvariantCulture))
						{
							this._encodingName = httpHeaderParser.Value;
						}
						num++;
					}
				}
			}
		}

		// Token: 0x04018B2A RID: 101162
		private string _mimeType;

		// Token: 0x04018B2B RID: 101163
		private string _encodingName;
	}
}
