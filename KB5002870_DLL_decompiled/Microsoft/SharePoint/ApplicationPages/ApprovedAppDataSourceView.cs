using System.Collections;
using System.Collections.Generic;
using System.Web.UI;
using Microsoft.SharePoint.AppManagement;

namespace Microsoft.SharePoint.ApplicationPages;

internal class ApprovedAppDataSourceView : DataSourceView
{
	private List<ApprovedAppInfo> m_approvedApps;

	public ApprovedAppDataSourceView(IDataSource owner, string name, List<ApprovedAppInfo> approvedApps)
		: base(owner, name)
	{
		m_approvedApps = approvedApps;
	}

	protected override IEnumerable ExecuteSelect(DataSourceSelectArguments selectArgs)
	{
		return m_approvedApps;
	}
}
