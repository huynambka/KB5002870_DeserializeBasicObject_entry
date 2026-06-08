using System;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.MossHost;

internal class SafeSPContext : IDisposable
{
	private readonly SPContext m_contextDontUse;

	private bool m_disposed;

	private SPContext Context => m_contextDontUse;

	internal SPRegionalSettings RegionalSettings => Context.RegionalSettings;

	internal SafeSPWeb Web => new SafeSPWeb(Context);

	internal SafeSPSite Site => new SafeSPSite(Context);

	internal static SafeSPWeb CurrentWeb => new SafeSPWeb(SPContext.Current);

	internal SafeSPContext(SPContext context)
	{
		m_contextDontUse = context;
	}

	internal static SafeSPContext GetContext(SafeSPWeb web)
	{
		return web.GetContext();
	}

	public void Dispose()
	{
		if (!m_disposed)
		{
			if (SPContext.Current == null || SPContext.Current.Web != Context.Web)
			{
				Context.Web.Dispose();
				Context.Site.Dispose();
			}
			m_disposed = true;
		}
	}
}
