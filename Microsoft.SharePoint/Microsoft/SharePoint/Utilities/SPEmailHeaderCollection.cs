using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Text;
using Microsoft.Exchange.Data.Mime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002046 RID: 8262
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPEmailHeaderCollection : IEnumerable<SPEmailHeader>, IEnumerable
	{
		// Token: 0x17006195 RID: 24981
		public string this[string name]
		{
			get
			{
				return SPEmailHeaderCollection.FormatHeader(this.m_MimeMessage.Headers.FindFirst(name));
			}
		}

		// Token: 0x0601455C RID: 83292 RVA: 0x007DE6AD File Offset: 0x007DC8AD
		internal SPEmailHeaderCollection(MimePart mimeMessage)
		{
			this.m_MimeMessage = mimeMessage;
		}

		// Token: 0x0601455D RID: 83293 RVA: 0x007DE80C File Offset: 0x007DCA0C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public IEnumerator<SPEmailHeader> GetEnumerator()
		{
			foreach (Header h in this.m_MimeMessage.Headers)
			{
				yield return new SPEmailHeader(h.Name, SPEmailHeaderCollection.FormatHeader(h));
			}
			yield break;
		}

		// Token: 0x0601455E RID: 83294 RVA: 0x007DE978 File Offset: 0x007DCB78
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			foreach (Header h in this.m_MimeMessage.Headers)
			{
				yield return new SPEmailHeader(h.Name, h.Value);
			}
			yield break;
		}

		// Token: 0x0601455F RID: 83295 RVA: 0x007DE994 File Offset: 0x007DCB94
		private static string FormatHeader(Header header)
		{
			if (header == null)
			{
				return null;
			}
			if (header is TextHeader)
			{
				return header.Value;
			}
			if (header is AddressHeader)
			{
				StringBuilder stringBuilder = new StringBuilder();
				bool flag = true;
				foreach (AddressItem addressItem in (header as AddressHeader))
				{
					if (!flag)
					{
						stringBuilder.Append("; ");
					}
					string text = addressItem.DisplayName;
					if (text != null && text.Length == 0)
					{
						text = null;
					}
					string text2 = null;
					MimeRecipient mimeRecipient = addressItem as MimeRecipient;
					if (mimeRecipient != null)
					{
						text2 = mimeRecipient.Email;
						if (text2 != null && text2.Length == 0)
						{
							text2 = null;
						}
					}
					if (text == null)
					{
						stringBuilder.Append("<" + text2 + ">");
					}
					else
					{
						stringBuilder.Append(text);
						if (text2 != null)
						{
							stringBuilder.Append(" <" + text2 + ">");
						}
					}
					flag = false;
				}
				return stringBuilder.ToString().Trim();
			}
			MemoryStream memoryStream = new MemoryStream();
			header.WriteTo(memoryStream);
			memoryStream.Seek(0L, SeekOrigin.Begin);
			StreamReader streamReader = new StreamReader(memoryStream);
			StringBuilder stringBuilder2 = new StringBuilder();
			string text3;
			while ((text3 = streamReader.ReadLine()) != null)
			{
				stringBuilder2.Append(text3);
			}
			string text4 = stringBuilder2.ToString();
			int num = text4.IndexOf(':') + 2;
			if (num > text4.Length)
			{
				return string.Empty;
			}
			return text4.Substring(num);
		}

		// Token: 0x0400D4F1 RID: 54513
		private MimePart m_MimeMessage;
	}
}
