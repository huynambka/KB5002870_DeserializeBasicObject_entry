using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Text;
using Microsoft.Exchange.Data.Mime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPEmailHeaderCollection : IEnumerable<SPEmailHeader>, IEnumerable
{
	private MimePart m_MimeMessage;

	public string this[string name] => FormatHeader(m_MimeMessage.Headers.FindFirst(name));

	internal SPEmailHeaderCollection(MimePart mimeMessage)
	{
		m_MimeMessage = mimeMessage;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<SPEmailHeader> GetEnumerator()
	{
		Enumerator<Header> enumerator = m_MimeMessage.Headers.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				Header h = enumerator.Current;
				yield return new SPEmailHeader(h.Name, FormatHeader(h));
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		Enumerator<Header> enumerator = m_MimeMessage.Headers.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				Header h = enumerator.Current;
				yield return new SPEmailHeader(h.Name, h.Value);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
	}

	private static string FormatHeader(Header header)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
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
			Enumerator<AddressItem> enumerator = ((AddressHeader)((header is AddressHeader) ? header : null)).GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					AddressItem current = enumerator.Current;
					if (!flag)
					{
						stringBuilder.Append("; ");
					}
					string text = current.DisplayName;
					if (text != null && text.Length == 0)
					{
						text = null;
					}
					string text2 = null;
					MimeRecipient val = (MimeRecipient)(object)((current is MimeRecipient) ? current : null);
					if (val != null)
					{
						text2 = val.Email;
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
			}
			finally
			{
				((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
			return stringBuilder.ToString().Trim();
		}
		MemoryStream memoryStream = new MemoryStream();
		((MimeNode)header).WriteTo((Stream)memoryStream);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		StreamReader streamReader = new StreamReader(memoryStream);
		StringBuilder stringBuilder2 = new StringBuilder();
		string value;
		while ((value = streamReader.ReadLine()) != null)
		{
			stringBuilder2.Append(value);
		}
		string text3 = stringBuilder2.ToString();
		int num = text3.IndexOf(':') + 2;
		if (num > text3.Length)
		{
			return string.Empty;
		}
		return text3.Substring(num);
	}
}
