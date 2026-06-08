using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPLink
{
	private char m_cStatus;

	private string m_sAbsoluteUrl;

	private string m_sServerRelativeUrl;

	private string m_sUrlParameter;

	private Guid m_gWebId;

	private Guid m_gFieldId;

	[PoundPercentUnsafe(ID = "e3589687-f3ba-4e67-b45f-66f99211923d", AlternateNotImplemented = true)]
	public string ServerRelativeUrl => m_sServerRelativeUrl;

	[PoundPercentUnsafe(ID = "d1db81ba-8316-4634-b338-b22d67db965f", AlternateNotImplemented = true)]
	public string Url => m_sAbsoluteUrl;

	public bool IsInternal => m_cStatus != 'U';

	public bool IsBroken => m_cStatus == 'N';

	public bool IsToFolder
	{
		get
		{
			if (m_cStatus != 'W')
			{
				return m_cStatus == 'D';
			}
			return true;
		}
	}

	[PoundPercentUnsafe(ID = "7e5e4448-19ec-42d8-9e52-87ff8bf65db0", AlternateNotImplemented = true)]
	public string UrlParameter => m_sUrlParameter;

	public Guid WebId => m_gWebId;

	internal Guid FieldId => m_gFieldId;

	internal SPLink(SPWeb web, char cStatus, string sUrl, string sUrlParameter, Guid gWebId, Guid gFieldId)
	{
		m_cStatus = cStatus;
		if (sUrl.Length > 0 && sUrl[0] == '/')
		{
			m_sServerRelativeUrl = sUrl;
		}
		else if (SPUtility.IsAbsoluteUrl(sUrl))
		{
			m_sServerRelativeUrl = null;
			m_sAbsoluteUrl = sUrl;
		}
		else
		{
			m_sServerRelativeUrl = web.GetServerRelativeUrlFromUrl(sUrl, includeQueryString: true, canonicalizeUrl: false);
		}
		if (m_sAbsoluteUrl == null)
		{
			m_sAbsoluteUrl = web.Site.MakeFullUrl(m_sServerRelativeUrl);
		}
		m_sUrlParameter = sUrlParameter;
		m_gWebId = gWebId;
		m_gFieldId = gFieldId;
	}
}
