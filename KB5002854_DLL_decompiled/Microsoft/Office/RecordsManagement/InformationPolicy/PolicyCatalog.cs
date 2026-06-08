using System;
using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.InformationPolicy;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PolicyCatalog
{
	private SPSite m_site;

	private PolicyCollection m_policyCollection;

	public PolicyCollection PolicyList
	{
		get
		{
			if (m_policyCollection == null)
			{
				m_policyCollection = new PolicyCollection(m_site);
			}
			return m_policyCollection;
		}
	}

	public static PolicyFeatureCollection FeatureList
	{
		get
		{
			PolicyFeatureCollection policyFeatureCollection = new PolicyFeatureCollection();
			if (policyFeatureCollection.IsProvisioned())
			{
				return policyFeatureCollection;
			}
			return null;
		}
	}

	public PolicyCatalog(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentException();
		}
		m_site = site;
	}
}
