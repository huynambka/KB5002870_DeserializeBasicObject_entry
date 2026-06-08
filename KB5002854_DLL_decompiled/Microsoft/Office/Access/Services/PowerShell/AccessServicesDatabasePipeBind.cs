using System;
using System.Globalization;
using System.IO;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Services.PowerShell;

internal sealed class AccessServicesDatabasePipeBind : SPCmdletPipeBind<AccessServicesDatabase>
{
	private Uri m_url;

	public AccessServicesDatabasePipeBind(AccessServicesDatabase application)
		: base(application)
	{
	}

	public AccessServicesDatabasePipeBind(Uri url)
	{
		m_url = url;
	}

	public AccessServicesDatabasePipeBind(string url)
	{
		if (Uri.TryCreate(url, UriKind.Absolute, out var result))
		{
			m_url = result;
		}
	}

	public override AccessServicesDatabase Read()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		try
		{
			using SafeSPSite safeSPSite = new SafeSPSite(m_url.AbsoluteUri);
			using SafeSPWeb web = safeSPSite.OpenWeb(SPEncode.UrlDecodeAsUrl(m_url.AbsolutePath));
			SPServiceContext context = safeSPSite.GetContext();
			SPServiceContextScope val = new SPServiceContextScope(context);
			try
			{
				RequestApplication requestApplication = MossApplicationHost.GetRequestApplication(web);
				return new AccessServicesDatabase(requestApplication);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendExceptionTag(5017604u, ULSCat.msoulscat_ACCSRV_Administration, ex);
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "There is no Web named {0}", new object[1] { m_url.AbsoluteUri }));
		}
	}

	protected override void Discover(AccessServicesDatabase instance)
	{
		m_url = instance.Url;
	}

	internal static bool IsAccessWebApplicationSite(SafeSPWeb web)
	{
		return web.IsAccessWeb;
	}
}
