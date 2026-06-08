using System;
using System.Collections;
using System.Data;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public abstract class TimerJobDataSourceView : DataTableDataSourceView
{
	protected internal const string StartTimeStringColumnName = "StartTimeString";

	protected internal const string JobIdColumnName = "JobId";

	private SPService m_service;

	private SPWebApplication m_webApp;

	private TimerJobSelectionMode m_mode;

	protected TimerJobSelectionMode Mode => m_mode;

	public TimerJobDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override void ParseParameters(IDictionary parameterValues)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		m_service = AdministrationDataSourceView.GetFarmObject<SPService>(parameterValues, "ServiceId");
		m_webApp = AdministrationDataSourceView.GetFarmObject<SPWebApplication>(parameterValues, "WebApplicationId");
		string value = (string)parameterValues["View"];
		if (!string.IsNullOrEmpty(value))
		{
			m_mode = (TimerJobSelectionMode)Enum.Parse(typeof(TimerJobSelectionMode), value);
		}
		else
		{
			m_mode = (TimerJobSelectionMode)0;
		}
	}

	protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected I4, but got Unknown
		TimerJobSelectionMode mode = Mode;
		switch ((int)mode)
		{
		case 0:
		{
			SPFarm local = SPFarm.Local;
			if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
			{
				AddFarm(local, table, selectArguments);
			}
			break;
		}
		case 1:
			if ((SPPersistedObject)(object)m_service != (SPPersistedObject)null)
			{
				AddService(m_service, table, selectArguments);
			}
			break;
		case 2:
			if ((SPPersistedObject)(object)m_webApp != (SPPersistedObject)null)
			{
				AddWebApplication(m_webApp, table, selectArguments);
			}
			break;
		}
		if (table.Rows.Count == 0)
		{
			table.Rows.Add(table.NewRow());
		}
	}

	protected abstract void AddFarm(SPFarm farm, DataTable table, DataSourceSelectArguments selectArguments);

	protected abstract void AddService(SPService service, DataTable table, DataSourceSelectArguments selectArguments);

	protected abstract void AddWebApplication(SPWebApplication webapp, DataTable table, DataSourceSelectArguments selectArguments);
}
