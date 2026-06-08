using System;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPAppWebTokenContext : SPAppTokenContext
{
	private HttpContext m_httpContext;

	private SPWeb m_web;

	private Uri m_appEndpointUrl;

	internal SPAppWebTokenContext(HttpContext context, SPWeb web)
	{
		m_httpContext = context;
		m_web = web;
	}

	internal override string GetRemoteAppUrlTokenValue()
	{
		string result = string.Empty;
		try
		{
			if (m_web != null && m_web.IsAppWeb && null != m_web.RemoteAppUrl)
			{
				result = m_web.RemoteAppUrl.ToString();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1680150u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Unable to get the value for the RemoteAppUrl token.  Exception: {0}", ex.ToString());
		}
		return result;
	}

	internal override string GetAppWebUrlTokenValue()
	{
		string result = string.Empty;
		try
		{
			if (m_web != null && m_web.IsAppWeb)
			{
				result = m_web.Url;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1716372u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Unable to get the value for the AppWebUrl token.  Exception: {0}", ex.ToString());
		}
		return result;
	}

	internal override string GetHostUrlTokenValue()
	{
		string result = string.Empty;
		try
		{
			if (m_web != null && m_web.IsAppWeb)
			{
				result = m_web.ParentWeb.NonHostHeaderUrl;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1716373u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Unable to get the value for the HostUrl token.  Exception: {0}", ex.ToString());
		}
		return result;
	}

	internal override string GetClientTagTokenValue()
	{
		short num = 0;
		try
		{
			if (m_web != null && m_web.IsAppWeb)
			{
				num = m_web.ParentWeb.ClientTag;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2450209u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Unable to get the value for the CTag token.  Exception: {0}", ex.ToString());
		}
		return num.ToString(CultureInfo.InvariantCulture);
	}

	internal override string GetHostTitleTokenValue()
	{
		string empty = string.Empty;
		if (m_web != null && m_web.IsAppWeb)
		{
			try
			{
				empty = string.Empty;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1716374u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Unable to get the value for the HostTitle token.  Exception: {0}", ex.ToString());
			}
		}
		return empty;
	}

	internal override string GetHostLogoUrlTokenValue()
	{
		string result = string.Empty;
		if (m_web != null && m_web.IsAppWeb)
		{
			result = GetHostLogoUrlTokenValueCore(m_web.ParentWeb);
		}
		return result;
	}

	internal override string GetRedirectTokenValue()
	{
		string result = string.Empty;
		if (m_web != null && m_web.IsAppWeb)
		{
			result = m_web.OAuthAppId;
		}
		return result;
	}

	internal string GetAppContextTokenValue()
	{
		string empty = string.Empty;
		string redirectTokenValue = GetRedirectTokenValue();
		if (null == m_appEndpointUrl)
		{
			string remoteAppUrlTokenValue = GetRemoteAppUrlTokenValue();
			if (!string.IsNullOrEmpty(remoteAppUrlTokenValue))
			{
				m_appEndpointUrl = new Uri(remoteAppUrlTokenValue);
			}
		}
		return SPAppContextTokenValue.GetAppContextTokenValue(m_httpContext, redirectTokenValue, m_appEndpointUrl);
	}

	internal string GetLayoutsTokenValue()
	{
		string result = string.Empty;
		if (m_web != null)
		{
			try
			{
				result = SPUtility.GetLayoutsFolder(m_web.Site);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1680148u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Unable to get the value for the Layouts token.  Exception: {0}", ex.ToString());
			}
		}
		return result;
	}

	internal string GetControlTemplatesTokenValue()
	{
		string result = string.Empty;
		if (m_web != null)
		{
			try
			{
				result = SPUtility.GetControlTemplatesFolder(m_web.Site);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1680149u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Unable to get the value for the ControlTemplates token.  Exception: {0}", ex.ToString());
			}
		}
		return result;
	}
}
