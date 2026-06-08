using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPDiagnosticsArea : SPDiagnosticsItem
{
	private IEnumerable<SPDiagnosticsCategory> m_categoriesSource;

	private SPDiagnosticsCollection<SPDiagnosticsCategory> m_categories;

	private SPDiagnosticsServiceBase m_diagnosticsService;

	public SPDiagnosticsCollection<SPDiagnosticsCategory> Categories
	{
		get
		{
			if (m_categories == null)
			{
				SPDiagnosticsCollection<SPDiagnosticsCategory> sPDiagnosticsCollection = new SPDiagnosticsCollection<SPDiagnosticsCategory>(m_categoriesSource);
				uint num = 1u;
				foreach (SPDiagnosticsCategory item in sPDiagnosticsCollection)
				{
					item.Area = this;
					if (item.Id == 0)
					{
						item.Id = num | base.Id;
						num++;
					}
				}
				if (m_diagnosticsService != null)
				{
					m_diagnosticsService.GetLocalizedNames(sPDiagnosticsCollection);
					m_diagnosticsService.GetCategoryThrottles(sPDiagnosticsCollection);
				}
				m_categories = sPDiagnosticsCollection;
			}
			return m_categories;
		}
	}

	public SPDiagnosticsServiceBase DiagnosticsService
	{
		get
		{
			return m_diagnosticsService;
		}
		internal set
		{
			m_diagnosticsService = value;
		}
	}

	public SPDiagnosticsArea(string name, IEnumerable<SPDiagnosticsCategory> categories)
		: this(name, 0u, 0u, hidden: false, categories)
	{
	}

	public SPDiagnosticsArea(string name, uint messageId, uint areaId, bool hidden, IEnumerable<SPDiagnosticsCategory> categories)
		: this(name, null, messageId, areaId, hidden, categories)
	{
	}

	public SPDiagnosticsArea(string name, string localizedName, uint messageId, uint areaId, bool hidden, IEnumerable<SPDiagnosticsCategory> categories)
		: base(name, localizedName, messageId, areaId, hidden)
	{
		m_categoriesSource = categories;
	}
}
