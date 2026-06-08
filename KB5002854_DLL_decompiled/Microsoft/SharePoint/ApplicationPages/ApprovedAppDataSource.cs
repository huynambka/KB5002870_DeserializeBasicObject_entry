using System;
using System.Collections.Generic;
using System.Web.UI;
using Microsoft.SharePoint.AppManagement;

namespace Microsoft.SharePoint.ApplicationPages;

internal class ApprovedAppDataSource : DataSourceControl, IDataSource
{
	private List<ApprovedAppInfo> m_approvedApps;

	private ApprovedAppDataSourceView m_approvedAppsView;

	public ApprovedAppDataSource(List<ApprovedAppInfo> approvedApps)
	{
		m_approvedApps = approvedApps;
	}

	protected override DataSourceView GetView(string viewName)
	{
		if (m_approvedAppsView == null && string.Compare(viewName, "all", StringComparison.Ordinal) == 0)
		{
			m_approvedAppsView = new ApprovedAppDataSourceView(this, viewName, m_approvedApps);
		}
		return m_approvedAppsView;
	}
}
