using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public sealed class JobHistoryDetailDataSourceView : DataTableDataSourceView
{
	private const string ErrorMessageColumnName = "ErrorMessage";

	private const string ContentDatabaseColumnName = "ContentDatabase";

	private long m_entryId = -1L;

	private static readonly string[] s_columnNames = new string[8] { "ItemName", "Server", "WebApplication", "Status", "EndTimeString", "DurationString", "ErrorMessage", "ContentDatabase" };

	protected override string[] ColumnNames => s_columnNames;

	public JobHistoryDetailDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override void ParseParameters(IDictionary parameterValues)
	{
		if (!long.TryParse((string)parameterValues["HistoryEntryId"], out m_entryId))
		{
			m_entryId = -1L;
		}
		((AdministrationDataSourceView)this).ParseParameters(parameterValues);
	}

	protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		if (m_entryId < 0)
		{
			return;
		}
		using IEnumerator<SPJobHistory> enumerator = new SPJobHistoryEnumerator(SPFarm.Local, (HistoryScope)4, ((SPPersistedObject)SPFarm.Local).Id, m_entryId, m_entryId, 1u);
		if (enumerator.MoveNext())
		{
			DataRow dataRow = table.NewRow();
			SPJobHistory current = enumerator.Current;
			JobHistoryDataSourceView.FillRow(dataRow, current, addDateTimeColumns: false);
			dataRow["ContentDatabase"] = SPHttpUtility.NoEncode(current.DatabaseName);
			dataRow["ErrorMessage"] = SPHttpUtility.NoEncode(current.ErrorMessage);
			table.Rows.Add(dataRow);
		}
	}
}
