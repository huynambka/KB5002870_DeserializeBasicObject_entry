using System;
using System.Globalization;
using System.Text;
using System.Web;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

internal class SPHtmlEmailWriter
{
	private StringBuilder buffer;

	public string Body => buffer.ToString();

	public SPHtmlEmailWriter(StringBuilder buffer)
	{
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		this.buffer = buffer;
	}

	public SPHtmlEmailWriter Write(string value)
	{
		return Write(value, encode: true);
	}

	public SPHtmlEmailWriter Write(string value, bool encode)
	{
		if (!string.IsNullOrEmpty(value))
		{
			if (encode)
			{
				buffer.Append(HttpUtility.HtmlEncode(value));
			}
			else
			{
				buffer.Append(value);
			}
		}
		return this;
	}

	public SPHtmlEmailWriter WriteLink(string text, string location)
	{
		if (string.IsNullOrEmpty(text))
		{
			throw new ArgumentNullException("text");
		}
		if (string.IsNullOrEmpty(location))
		{
			throw new ArgumentNullException("location");
		}
		buffer.AppendFormat(CultureInfo.InvariantCulture, "<a href=\"{0}\">{1}</a>", new object[2]
		{
			HttpUtility.HtmlAttributeEncode(location),
			HttpUtility.HtmlEncode(text)
		});
		return this;
	}

	public SPHtmlEmailWriter WriteMarkerText(string text)
	{
		if (!string.IsNullOrEmpty(text))
		{
			buffer.AppendFormat(CultureInfo.InvariantCulture, "<span style=\"background:yellow;mso-highlight:yellow\">{0}</span>", new object[1] { HttpUtility.HtmlEncode(text) });
		}
		return this;
	}

	public SPHtmlEmailWriter WriteEOL()
	{
		return WriteEOL(1);
	}

	public SPHtmlEmailWriter WriteEOL(int count)
	{
		int num = 0;
		while (num++ < count)
		{
			buffer.Append("<br/>");
		}
		return this;
	}
}
