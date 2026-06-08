using System.Collections;
using System.Data;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public abstract class JobStatusDataSourceView : TimerJobDataSourceView
{
	private SPServer m_server;

	private SPJobDefinition m_jobDefinition;

	public JobStatusDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override void ParseParameters(IDictionary parameterValues)
	{
		m_server = AdministrationDataSourceView.GetFarmObject<SPServer>(parameterValues, "ServerId");
		m_jobDefinition = AdministrationDataSourceView.GetFarmObject<SPJobDefinition>(parameterValues, "JobId");
		base.ParseParameters(parameterValues);
	}

	protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected I4, but got Unknown
		TimerJobSelectionMode mode = base.Mode;
		switch (mode - 3)
		{
		case 0:
			if ((SPPersistedObject)(object)m_server != (SPPersistedObject)null)
			{
				AddServer(m_server, table, selectArguments);
			}
			break;
		case 1:
			if ((SPPersistedObject)(object)m_jobDefinition != (SPPersistedObject)null)
			{
				AddJobDefinition(m_jobDefinition, table, selectArguments);
			}
			break;
		}
		base.FillDataTable(table, selectArguments);
	}

	protected abstract void AddServer(SPServer server, DataTable table, DataSourceSelectArguments selectArguments);

	protected abstract void AddJobDefinition(SPJobDefinition jobDefinition, DataTable table, DataSourceSelectArguments selectArguments);
}
