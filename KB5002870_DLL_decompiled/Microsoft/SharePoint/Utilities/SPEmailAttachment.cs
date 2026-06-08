using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.Exchange.Data.Mime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPEmailAttachment
{
	private MimePart m_MimePart;

	public string ContentId => GetHeader((HeaderId)61);

	public string FileName => GetFileName(useContentDescription: true);

	internal string FileNameNotDescription => GetFileName(useContentDescription: false);

	public Stream ContentStream => m_MimePart.GetContentReadStream();

	public string ContentType => GetHeader((HeaderId)66);

	private string GetFileName(bool useContentDescription)
	{
		string text = GetHeaderParameter((HeaderId)60, "filename");
		if (string.IsNullOrEmpty(text))
		{
			text = GetHeaderParameter((HeaderId)66, "filename");
		}
		if (string.IsNullOrEmpty(text))
		{
			text = GetHeaderParameter((HeaderId)66, "name");
		}
		if (useContentDescription && string.IsNullOrEmpty(text))
		{
			text = GetHeader((HeaderId)59);
		}
		return text;
	}

	private string GetHeader(HeaderId headerType)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Header val = m_MimePart.Headers.FindFirst(headerType);
		if (val == null)
		{
			return null;
		}
		return val.Value.ToLower(CultureInfo.InvariantCulture);
	}

	private string GetHeaderParameter(HeaderId headerType, string parameterName)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Header val = m_MimePart.Headers.FindFirst(headerType);
		if (val == null)
		{
			return null;
		}
		for (MimeNode val2 = ((MimeNode)val).FirstChild; val2 != null; val2 = val2.NextSibling)
		{
			MimeParameter val3 = (MimeParameter)(object)((val2 is MimeParameter) ? val2 : null);
			if (val3 != null && val3.Name == parameterName)
			{
				return val3.Value;
			}
		}
		return null;
	}

	internal SPEmailAttachment(MimePart mimeEntity)
	{
		m_MimePart = mimeEntity;
	}
}
