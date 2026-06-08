using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal class SPHostWebTokenContext : SPAppTokenContext
{
	private SPWeb m_hostWeb;

	private SPAppRuntimeMetadata m_appRuntimeMetadata;

	internal SPHostWebTokenContext(SPWeb hostWeb, SPAppRuntimeMetadata appRuntimeMetadata)
	{
		m_hostWeb = hostWeb;
		m_appRuntimeMetadata = appRuntimeMetadata;
	}

	internal override string GetRemoteAppUrlTokenValue()
	{
		return LookupRuntimeMetaDataTokenValue("remoteAppUrl");
	}

	internal override string GetAppWebUrlTokenValue()
	{
		return LookupRuntimeMetaDataTokenValue("appWebUrl");
	}

	internal override string GetRedirectTokenValue()
	{
		string result = string.Empty;
		if (m_appRuntimeMetadata != null)
		{
			result = m_appRuntimeMetadata.GetOAuthAppId();
		}
		return result;
	}

	internal override string GetHostUrlTokenValue()
	{
		string result = string.Empty;
		if (m_hostWeb != null)
		{
			result = m_hostWeb.Url;
		}
		return result;
	}

	internal override string GetClientTagTokenValue()
	{
		short num = 0;
		try
		{
			if (m_hostWeb != null)
			{
				num = m_hostWeb.ClientTag;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2450210u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Unable to get the value for the CTag token.  Exception: {0}", ex.ToString());
		}
		return num.ToString(CultureInfo.InvariantCulture);
	}

	internal override string GetHostTitleTokenValue()
	{
		string result = string.Empty;
		if (m_hostWeb != null)
		{
			result = m_hostWeb.Title;
		}
		return result;
	}

	internal override string GetHostLogoUrlTokenValue()
	{
		return GetHostLogoUrlTokenValueCore(m_hostWeb);
	}

	internal bool GetIsUpgrading()
	{
		if (m_appRuntimeMetadata != null)
		{
			return m_appRuntimeMetadata.GetIsUpgrading();
		}
		return false;
	}

	internal bool GetIsInstalled()
	{
		if (m_appRuntimeMetadata != null)
		{
			return m_appRuntimeMetadata.GetIsInstalled();
		}
		return true;
	}

	internal bool GetIsKilled()
	{
		if (m_appRuntimeMetadata != null)
		{
			return m_appRuntimeMetadata.GetIsKilled();
		}
		return false;
	}

	private string LookupRuntimeMetaDataTokenValue(string tokenKey)
	{
		string value = string.Empty;
		if (m_appRuntimeMetadata != null)
		{
			m_appRuntimeMetadata.GetTokens()?.TryGetValue(tokenKey, out value);
		}
		return value;
	}
}
