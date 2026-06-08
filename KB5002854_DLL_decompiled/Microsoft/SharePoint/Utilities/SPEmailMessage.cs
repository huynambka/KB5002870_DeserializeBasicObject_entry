using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Exchange.Data.Mime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPEmailMessage
{
	private enum BodyStringFormat
	{
		PlainText,
		Html
	}

	private static readonly Regex CidRegex = new Regex("(?<=\")cid:[^\"]*(?=\")");

	private MimePart m_MimeMessage;

	private MimePart m_MimeBodyEntity;

	private MimePart m_PlainTextBodyEntity;

	private bool m_BodyFound;

	private string m_EnvelopeSender;

	private Stream m_RawStream;

	internal Stream MessageStream => m_RawStream;

	public string HtmlBody => GetHtmlBodyAndInlineImageCids(null);

	public string PlainTextBody
	{
		get
		{
			if (m_PlainTextBodyEntity != null)
			{
				return GetBodyString(m_PlainTextBodyEntity, BodyStringFormat.PlainText, null);
			}
			return null;
		}
	}

	public SPEmailAttachmentCollection Attachments => new SPEmailAttachmentCollection(m_MimeMessage, null, m_BodyFound);

	public SPEmailHeaderCollection Headers => new SPEmailHeaderCollection(m_MimeMessage);

	public string EnvelopeSender => m_EnvelopeSender;

	public string Sender
	{
		get
		{
			if (m_EnvelopeSender != null)
			{
				return m_EnvelopeSender;
			}
			Header val = m_MimeMessage.Headers.FindFirst("From");
			if (val == null || !(val is AddressHeader))
			{
				return null;
			}
			MimeNode firstChild = ((MimeNode)((val is AddressHeader) ? val : null)).FirstChild;
			MimeRecipient val2 = (MimeRecipient)(object)((firstChild is MimeRecipient) ? firstChild : null);
			if (val2 == null)
			{
				return null;
			}
			return val2.Email;
		}
	}

	internal DateTime? Date
	{
		get
		{
			Header obj = m_MimeMessage.Headers.FindFirst("Date");
			DateHeader val = (DateHeader)(object)((obj is DateHeader) ? obj : null);
			if (val == null)
			{
				return null;
			}
			return val.DateTime;
		}
	}

	internal string GetHtmlBodyAndInlineImageCids(Dictionary<string, string> cidMap)
	{
		if (m_MimeBodyEntity != null)
		{
			return GetBodyString(m_MimeBodyEntity, BodyStringFormat.Html, cidMap);
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<div>");
		stringBuilder.AppendLine(SPEncode.HtmlEncodePreserveSpaces(PlainTextBody));
		stringBuilder.AppendLine("</div>");
		return stringBuilder.ToString();
	}

	public SPEmailMessage(Stream stream, string envelopeSender)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		m_MimeMessage = new MimeDocument().Load(stream, (CachingMode)1);
		stream.Seek(0L, SeekOrigin.Begin);
		m_RawStream = stream;
		m_MimeBodyEntity = FindBody(m_MimeMessage, "text/html", canRecurse: true);
		m_PlainTextBodyEntity = FindBody(m_MimeMessage, "text/plain", canRecurse: true);
		m_BodyFound = m_MimeBodyEntity != null || m_PlainTextBodyEntity != null;
		if (string.IsNullOrEmpty(envelopeSender) || envelopeSender == "<>")
		{
			m_EnvelopeSender = null;
		}
		else
		{
			m_EnvelopeSender = envelopeSender;
		}
	}

	internal Stream GetBodyWithContentType(string mimeType)
	{
		MimePart val = FindBody(m_MimeMessage, mimeType, canRecurse: true);
		if (val == null)
		{
			return null;
		}
		m_BodyFound = true;
		return val.GetContentReadStream();
	}

	private MimePart FindBody(MimePart e, string targetContentType, bool canRecurse)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		Header val = e.Headers.FindFirst((HeaderId)66);
		if (val != null)
		{
			string text = val.Value.ToLowerInvariant();
			if (text == targetContentType && string.IsNullOrEmpty(new SPEmailAttachment(e).FileNameNotDescription))
			{
				return e;
			}
			if (canRecurse && text.StartsWith("multipart/"))
			{
				bool canRecurse2 = true;
				for (MimeNode val2 = ((MimeNode)e).FirstChild; val2 != null; val2 = val2.NextSibling)
				{
					if (val2 is MimePart)
					{
						MimePart val3 = FindBody((MimePart)val2, targetContentType, canRecurse2);
						if (val3 != null)
						{
							return val3;
						}
					}
					canRecurse2 = false;
				}
				return null;
			}
			return null;
		}
		return null;
	}

	private string GetBodyString(MimePart bodyEntity, BodyStringFormat format, Dictionary<string, string> cidMap)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (format == BodyStringFormat.Html)
		{
			stringBuilder.AppendLine("<div>");
		}
		Stream contentReadStream = bodyEntity.GetContentReadStream();
		Encoding encoding = null;
		Header val = bodyEntity.Headers.FindFirst((HeaderId)66);
		if (val != null)
		{
			string text = null;
			for (MimeNode val2 = ((MimeNode)val).FirstChild; val2 != null; val2 = val2.NextSibling)
			{
				MimeParameter val3 = (MimeParameter)(object)((val2 is MimeParameter) ? val2 : null);
				if (val3 != null && val3.Name == "charset")
				{
					text = val3.Value;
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
				if (format == BodyStringFormat.Html && cidMap != null)
				{
					FindCids(text2, cidMap);
				}
				stringBuilder.AppendLine(text2);
			}
		}
		if (format == BodyStringFormat.Html)
		{
			stringBuilder.AppendLine("</div>");
		}
		return stringBuilder.ToString();
	}

	private static void FindCids(string line, Dictionary<string, string> cidMap)
	{
		foreach (Match item in CidRegex.Matches(line))
		{
			string key = "<" + item.Value.Substring("cid".Length + 1).ToLower(CultureInfo.InvariantCulture) + ">";
			cidMap[key] = null;
		}
	}

	public Stream GetMessageStream()
	{
		MemoryStream memoryStream = new MemoryStream();
		m_RawStream.Seek(0L, SeekOrigin.Begin);
		byte[] buffer = new byte[1024];
		int count;
		while ((count = m_RawStream.Read(buffer, 0, 1024)) > 0)
		{
			memoryStream.Write(buffer, 0, count);
		}
		memoryStream.Seek(0L, SeekOrigin.Begin);
		return memoryStream;
	}

	internal SPEmailAttachmentCollection GetComponentsByCid(Dictionary<string, string> cidMap)
	{
		return new SPEmailAttachmentCollection(m_MimeMessage, cidMap, m_BodyFound);
	}

	internal string GetHeaderBlock()
	{
		string text = null;
		using MemoryStream memoryStream = new MemoryStream(4096);
		((MimeNode)m_MimeMessage.Headers).WriteTo((Stream)memoryStream);
		byte[] buffer = memoryStream.GetBuffer();
		StringBuilder stringBuilder = new StringBuilder(buffer.Length);
		for (int i = 0; i < buffer.Length && buffer[i] != 0; i++)
		{
			stringBuilder.Append((char)buffer[i]);
		}
		return stringBuilder.ToString();
	}

	internal static string FormatMailToLink(string address)
	{
		StringBuilder stringBuilder = new StringBuilder("<a href=\"mailto:");
		stringBuilder.Append(SPHttpUtility.HtmlUrlAttributeEncode(address));
		stringBuilder.Append("\">");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(address));
		stringBuilder.Append("</a>");
		return stringBuilder.ToString();
	}
}
