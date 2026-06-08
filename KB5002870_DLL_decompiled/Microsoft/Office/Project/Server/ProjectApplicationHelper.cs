using System;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server;

internal static class ProjectApplicationHelper
{
	internal static PsiServiceApplicationProxy Proxy
	{
		get
		{
			SPServiceContext current = SPServiceContext.Current;
			if (current != (SPServiceContext)null)
			{
				return current.GetDefaultProxy(typeof(PsiServiceApplicationProxy)) as PsiServiceApplicationProxy;
			}
			throw new InvalidOperationException("ServerContext.Current is null.");
		}
	}

	internal static PsiServiceApplicationProxy GetApplicationProxyForSite(Guid siteUid)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		if (Guid.Empty == siteUid)
		{
			throw new ArgumentNullException("siteUid");
		}
		SPSite val = new SPSite(siteUid);
		try
		{
			if (val != null)
			{
				SPServiceContext context = SPServiceContext.GetContext(val);
				return context.GetDefaultProxy(typeof(PsiServiceApplicationProxy)) as PsiServiceApplicationProxy;
			}
			throw new InvalidOperationException("Could not retrieve the specified site");
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
