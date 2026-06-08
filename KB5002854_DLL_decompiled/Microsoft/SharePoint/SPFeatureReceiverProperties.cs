using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFeatureReceiverProperties : IDisposable
{
	private SPFeature m_feat;

	private SPFeatureDefinition m_featdef;

	private Guid? m_siteId;

	private SPSite m_site;

	public SPFeature Feature => m_feat;

	public SPFeatureDefinition Definition
	{
		get
		{
			return m_featdef;
		}
		internal set
		{
			m_featdef = value;
		}
	}

	public SPSite UserCodeSite
	{
		get
		{
			if (m_site == null && m_siteId.HasValue)
			{
				m_site = new SPSite(m_siteId.Value);
			}
			return m_site;
		}
	}

	internal void SetFeature(SPFeature feature)
	{
		m_feat = feature;
		m_featdef = feature.Definition;
	}

	internal void SetUserCodeSiteId(Guid siteId)
	{
		DisposeSite();
		m_siteId = siteId;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
		DisposeSite();
	}

	private void DisposeSite()
	{
		if (m_site != null)
		{
			m_site.Dispose();
			m_site = null;
		}
	}
}
