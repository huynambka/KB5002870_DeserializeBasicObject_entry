using System.Collections;
using System.Data;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class UpgradeDetailDataSourceView : DataTableDataSourceView
{
	protected const string SessionIdColumnName = "SessionId";

	protected const string StartTimeColumnName = "StartTime";

	protected const string EndTimeColumnName = "EndTime";

	protected const string ErrorsColumnName = "Errors";

	protected const string WarningsColumnName = "Warnings";

	protected const string LogPathColumnName = "LogPath";

	protected const string PercentageColumnName = "Percentage";

	protected const string ProcessColumnName = "Process";

	protected const string ProcessIdColumnName = "ProcessId";

	protected const string ThreadIdColumnName = "ThreadId";

	protected const string CommandLineColumnName = "CommandLine";

	protected const string ModeColumnName = "Mode";

	protected const string StartingObjectColumnName = "StartingObject";

	protected const string CurrentObjectColumnName = "CurrentObject";

	protected const string CurrentDelegateColumnName = "CurrentDelegate";

	protected const string CurrentStepColumnName = "CurrentStep";

	protected const string TotalStepsColumnName = "TotalSteps";

	protected const string ElapsedTimeColumnName = "ElapsedTime";

	protected const string RemedyColumnName = "Remedy";

	private static readonly string[] s_columnNames = new string[20]
	{
		"SessionId", "Status", "Server", "StartTime", "EndTime", "Errors", "Warnings", "StartingObject", "CurrentObject", "CurrentDelegate",
		"CurrentStep", "TotalSteps", "ElapsedTime", "Percentage", "Process", "ProcessId", "ThreadId", "CommandLine", "LogPath", "Remedy"
	};

	private SPUpgradeSession m_session;

	protected override string[] ColumnNames => s_columnNames;

	public UpgradeDetailDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override void ParseParameters(IDictionary parameterValues)
	{
		m_session = AdministrationDataSourceView.GetFarmObject<SPUpgradeSession>(parameterValues, "UpgradeSessionId");
	}

	protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
	{
		if (!((SPPersistedObject)(object)m_session == (SPPersistedObject)null))
		{
			SPWeb contextWeb = SPControl.GetContextWeb(((AdministrationDataSourceView)this).Context);
			DataRow dataRow = table.NewRow();
			table.Rows.Add(dataRow);
			dataRow["SessionId"] = ((SPPersistedObject)m_session).Id;
			dataRow["Status"] = UpgradeStatusPage.UpgradeSessionStatus(m_session);
			dataRow["Server"] = m_session.Server;
			dataRow["StartTime"] = m_session.StartTime.ToString();
			dataRow["EndTime"] = m_session.LastUpdateTime.ToString();
			dataRow["Errors"] = m_session.ErrorCount.ToString();
			dataRow["Warnings"] = m_session.WarningCount.ToString();
			dataRow["LogPath"] = m_session.LogFilePath;
			dataRow["CurrentObject"] = m_session.CurrentObject;
			dataRow["CurrentDelegate"] = m_session.CurrentDelegate;
			dataRow["CurrentStep"] = m_session.CurrentStep;
			dataRow["TotalSteps"] = m_session.TotalSteps;
			dataRow["ElapsedTime"] = m_session.ElapsedTime;
			dataRow["Percentage"] = $"{m_session.Percentage:F2}%";
			dataRow["Process"] = m_session.ProcessName;
			dataRow["ProcessId"] = m_session.ProcessId;
			dataRow["ThreadId"] = m_session.ThreadId;
			dataRow["CommandLine"] = m_session.CommandLine;
			dataRow["Remedy"] = SPUtility.AutoHyperLinking(contextWeb, m_session.Remedy);
			dataRow["StartingObject"] = m_session.RootObjectName;
		}
	}
}
