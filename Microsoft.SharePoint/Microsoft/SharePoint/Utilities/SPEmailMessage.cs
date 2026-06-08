using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Exchange.Data.Mime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002044 RID: 8260
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPEmailMessage
	{
		// Token: 0x1700618D RID: 24973
		// (get) Token: 0x06014548 RID: 83272 RVA: 0x007DE0D5 File Offset: 0x007DC2D5
		internal Stream MessageStream
		{
			get
			{
				return this.m_RawStream;
			}
		}

		// Token: 0x1700618E RID: 24974
		// (get) Token: 0x06014549 RID: 83273 RVA: 0x007DE0DD File Offset: 0x007DC2DD
		public string HtmlBody
		{
			get
			{
				return this.GetHtmlBodyAndInlineImageCids(null);
			}
		}

		// Token: 0x0601454A RID: 83274 RVA: 0x007DE0E8 File Offset: 0x007DC2E8
		internal string GetHtmlBodyAndInlineImageCids(Dictionary<string, string> cidMap)
		{
			if (this.m_MimeBodyEntity != null)
			{
				return this.GetBodyString(this.m_MimeBodyEntity, SPEmailMessage.BodyStringFormat.Html, cidMap);
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("<div>");
			stringBuilder.AppendLine(SPEncode.HtmlEncodePreserveSpaces(this.PlainTextBody));
			stringBuilder.AppendLine("</div>");
			return stringBuilder.ToString();
		}

		// Token: 0x1700618F RID: 24975
		// (get) Token: 0x0601454B RID: 83275 RVA: 0x007DE142 File Offset: 0x007DC342
		public string PlainTextBody
		{
			get
			{
				if (this.m_PlainTextBodyEntity != null)
				{
					return this.GetBodyString(this.m_PlainTextBodyEntity, SPEmailMessage.BodyStringFormat.PlainText, null);
				}
				return null;
			}
		}

		// Token: 0x17006190 RID: 24976
		// (get) Token: 0x0601454C RID: 83276 RVA: 0x007DE15C File Offset: 0x007DC35C
		public SPEmailAttachmentCollection Attachments
		{
			get
			{
				return new SPEmailAttachmentCollection(this.m_MimeMessage, null, this.m_BodyFound);
			}
		}

		// Token: 0x17006191 RID: 24977
		// (get) Token: 0x0601454D RID: 83277 RVA: 0x007DE170 File Offset: 0x007DC370
		public SPEmailHeaderCollection Headers
		{
			get
			{
				return new SPEmailHeaderCollection(this.m_MimeMessage);
			}
		}

		// Token: 0x17006192 RID: 24978
		// (get) Token: 0x0601454E RID: 83278 RVA: 0x007DE17D File Offset: 0x007DC37D
		public string EnvelopeSender
		{
			get
			{
				return this.m_EnvelopeSender;
			}
		}

		// Token: 0x17006193 RID: 24979
		// (get) Token: 0x0601454F RID: 83279 RVA: 0x007DE188 File Offset: 0x007DC388
		public string Sender
		{
			get
			{
				if (this.m_EnvelopeSender != null)
				{
					return this.m_EnvelopeSender;
				}
				Header header = this.m_MimeMessage.Headers.FindFirst("From");
				if (header == null || !(header is AddressHeader))
				{
					return null;
				}
				MimeNode firstChild = (header as AddressHeader).FirstChild;
				MimeRecipient mimeRecipient = firstChild as MimeRecipient;
				if (mimeRecipient == null)
				{
					return null;
				}
				return mimeRecipient.Email;
			}
		}

		// Token: 0x17006194 RID: 24980
		// (get) Token: 0x06014550 RID: 83280 RVA: 0x007DE1E8 File Offset: 0x007DC3E8
		internal DateTime? Date
		{
			get
			{
				DateHeader dateHeader = this.m_MimeMessage.Headers.FindFirst("Date") as DateHeader;
				if (dateHeader == null)
				{
					return null;
				}
				return new DateTime?(dateHeader.DateTime);
			}
		}

		// Token: 0x06014551 RID: 83281 RVA: 0x007DE228 File Offset: 0x007DC428
		public SPEmailMessage(Stream stream, string envelopeSender)
		{
			this.m_MimeMessage = new MimeDocument().Load(stream, CachingMode.Source);
			stream.Seek(0L, SeekOrigin.Begin);
			this.m_RawStream = stream;
			this.m_MimeBodyEntity = this.FindBody(this.m_MimeMessage, "text/html", true);
			this.m_PlainTextBodyEntity = this.FindBody(this.m_MimeMessage, "text/plain", true);
			this.m_BodyFound = this.m_MimeBodyEntity != null || this.m_PlainTextBodyEntity != null;
			if (string.IsNullOrEmpty(envelopeSender) || envelopeSender == "<>")
			{
				this.m_EnvelopeSender = null;
				return;
			}
			this.m_EnvelopeSender = envelopeSender;
		}

		// Token: 0x06014552 RID: 83282 RVA: 0x007DE2D0 File Offset: 0x007DC4D0
		internal Stream GetBodyWithContentType(string mimeType)
		{
			MimePart mimePart = this.FindBody(this.m_MimeMessage, mimeType, true);
			if (mimePart == null)
			{
				return null;
			}
			this.m_BodyFound = true;
			return mimePart.GetContentReadStream();
		}

		// Token: 0x06014553 RID: 83283 RVA: 0x007DE300 File Offset: 0x007DC500
		private MimePart FindBody(MimePart e, string targetContentType, bool canRecurse)
		{
			Header header = e.Headers.FindFirst(HeaderId.ContentType);
			if (header == null)
			{
				return null;
			}
			string text = header.Value.ToLowerInvariant();
			if (text == targetContentType && string.IsNullOrEmpty(new SPEmailAttachment(e).FileNameNotDescription))
			{
				return e;
			}
			if (canRecurse && text.StartsWith("multipart/"))
			{
				bool flag = true;
				for (MimeNode mimeNode = e.FirstChild; mimeNode != null; mimeNode = mimeNode.NextSibling)
				{
					if (mimeNode is MimePart)
					{
						MimePart mimePart = this.FindBody((MimePart)mimeNode, targetContentType, flag);
						if (mimePart != null)
						{
							return mimePart;
						}
					}
					flag = false;
				}
				return null;
			}
			return null;
		}

		// Token: 0x06014554 RID: 83284 RVA: 0x007DE394 File Offset: 0x007DC594
		private string GetBodyString(MimePart bodyEntity, SPEmailMessage.BodyStringFormat format, Dictionary<string, string> cidMap)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (format == SPEmailMessage.BodyStringFormat.Html)
			{
				stringBuilder.AppendLine("<div>");
			}
			Stream contentReadStream = bodyEntity.GetContentReadStream();
			Encoding encoding = null;
			Header header = bodyEntity.Headers.FindFirst(HeaderId.ContentType);
			if (header != null)
			{
				string text = null;
				for (MimeNode mimeNode = header.FirstChild; mimeNode != null; mimeNode = mimeNode.NextSibling)
				{
					MimeParameter mimeParameter = mimeNode as MimeParameter;
					if (mimeParameter != null && mimeParameter.Name == "charset")
					{
						text = mimeParameter.Value;
						break;
					}
				}
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						encoding = Encoding.GetEncoding(text);
					}
					catch (ArgumentException)
					{
					}
				}
			}
			if (encoding == null)
			{
				encoding = Encoding.UTF8;
			}
			using (StreamReader streamReader = new StreamReader(contentReadStream, encoding))
			{
				for (string text2 = streamReader.ReadLine(); text2 != null; text2 = streamReader.ReadLine())
				{
					if (format == SPEmailMessage.BodyStringFormat.Html && cidMap != null)
					{
						SPEmailMessage.FindCids(text2, cidMap);
					}
					stringBuilder.AppendLine(text2);
				}
			}
			if (format == SPEmailMessage.BodyStringFormat.Html)
			{
				stringBuilder.AppendLine("</div>");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06014555 RID: 83285 RVA: 0x007DE4B0 File Offset: 0x007DC6B0
		private static void FindCids(string line, Dictionary<string, string> cidMap)
		{
			foreach (object obj in SPEmailMessage.CidRegex.Matches(line))
			{
				Match match = (Match)obj;
				string text = "<" + match.Value.Substring("cid".Length + 1).ToLower(CultureInfo.InvariantCulture) + ">";
				cidMap[text] = null;
			}
		}

		// Token: 0x06014556 RID: 83286 RVA: 0x007DE540 File Offset: 0x007DC740
		public Stream GetMessageStream()
		{
			MemoryStream memoryStream = new MemoryStream();
			this.m_RawStream.Seek(0L, SeekOrigin.Begin);
			byte[] array = new byte[1024];
			int num;
			while ((num = this.m_RawStream.Read(array, 0, 1024)) > 0)
			{
				memoryStream.Write(array, 0, num);
			}
			memoryStream.Seek(0L, SeekOrigin.Begin);
			return memoryStream;
		}

		// Token: 0x06014557 RID: 83287 RVA: 0x007DE59A File Offset: 0x007DC79A
		internal SPEmailAttachmentCollection GetComponentsByCid(Dictionary<string, string> cidMap)
		{
			return new SPEmailAttachmentCollection(this.m_MimeMessage, cidMap, this.m_BodyFound);
		}

		// Token: 0x06014558 RID: 83288 RVA: 0x007DE5B0 File Offset: 0x007DC7B0
		internal string GetHeaderBlock()
		{
			string text = null;
			using (MemoryStream memoryStream = new MemoryStream(4096))
			{
				this.m_MimeMessage.Headers.WriteTo(memoryStream);
				byte[] buffer = memoryStream.GetBuffer();
				StringBuilder stringBuilder = new StringBuilder(buffer.Length);
				int num = 0;
				while (num < buffer.Length && buffer[num] != 0)
				{
					stringBuilder.Append((char)buffer[num]);
					num++;
				}
				text = stringBuilder.ToString();
			}
			return text;
		}

		// Token: 0x06014559 RID: 83289 RVA: 0x007DE634 File Offset: 0x007DC834
		internal static string FormatMailToLink(string address)
		{
			StringBuilder stringBuilder = new StringBuilder("<a href=\"mailto:");
			stringBuilder.Append(SPHttpUtility.HtmlUrlAttributeEncode(address));
			stringBuilder.Append("\">");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(address));
			stringBuilder.Append("</a>");
			return stringBuilder.ToString();
		}

		// Token: 0x0400D4E7 RID: 54503
		private static readonly Regex CidRegex = new Regex("(?<=\")cid:[^\"]*(?=\")");

		// Token: 0x0400D4E8 RID: 54504
		private MimePart m_MimeMessage;

		// Token: 0x0400D4E9 RID: 54505
		private MimePart m_MimeBodyEntity;

		// Token: 0x0400D4EA RID: 54506
		private MimePart m_PlainTextBodyEntity;

		// Token: 0x0400D4EB RID: 54507
		private bool m_BodyFound;

		// Token: 0x0400D4EC RID: 54508
		private string m_EnvelopeSender;

		// Token: 0x0400D4ED RID: 54509
		private Stream m_RawStream;

		// Token: 0x02002045 RID: 8261
		private enum BodyStringFormat
		{
			// Token: 0x0400D4EF RID: 54511
			PlainText,
			// Token: 0x0400D4F0 RID: 54512
			Html
		}
	}
}
