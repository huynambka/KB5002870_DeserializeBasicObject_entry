using System;
using System.Web;
using Microsoft.IdentityModel.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

public class SPIdentityReliabilityMonitorCookieBase
{
	private string m_CookieName;

	protected HttpContext m_Context;

	protected CookieHandler m_CookieHandler;

	public SPIdentityReliabilityMonitorCookieBase(HttpContext context, string cookieName)
	{
		SPArgumentHelper.LogAndThrowOnEmpty(TaggingUtilities.ReserveTag(18695435u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "name", cookieName);
		SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(18695436u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "context", context);
		m_CookieName = cookieName;
		m_Context = context;
	}

	protected virtual byte[] ReadCore()
	{
		byte[] array = null;
		try
		{
			return m_CookieHandler.Read(m_CookieName, m_Context);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18695437u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "Exception reading cookie. Exception: '{0}'", new object[1] { ex });
			return null;
		}
	}

	protected virtual void WriteCore(byte[] value, string path, string domain, DateTime expirationTime, bool requiresSsl, bool hideFromClientScript)
	{
		try
		{
			m_CookieHandler.Write(value, m_CookieName, path, domain, expirationTime, requiresSsl, hideFromClientScript, m_Context);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18695438u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "Exception writing cookie. Exception: '{0}'", new object[1] { ex });
		}
	}
}
