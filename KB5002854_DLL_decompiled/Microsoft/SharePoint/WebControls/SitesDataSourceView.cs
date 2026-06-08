using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationPages;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

public abstract class SitesDataSourceView : DataTableDataSourceView
{
	private static readonly string[] s_columnNames = new string[2] { "Id", "Url" };

	internal virtual CollectionType SiteCollectionType => (CollectionType)0;

	protected virtual Guid DatabaseId => Guid.Empty;

	protected virtual Guid WebApplicationId => Guid.Empty;

	public override bool CanSort => true;

	public override bool CanPage => true;

	public override bool CanRetrieveTotalRowCount => true;

	protected override string[] ColumnNames => s_columnNames;

	public SitesDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected I4, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected I4, but got Unknown
		string text = "ASC";
		string[] array = selectArguments.SortExpression.Split(' ');
		if (array.Length > 1)
		{
			text = array[1];
		}
		int value = selectArguments.StartRowIndex + 1;
		SPDatabase val = null;
		SPSqlCommand val2;
		if (UnattachedDbSelectPage.UseContentDatabase(((AdministrationDataSourceView)this).Context.Request))
		{
			val = (SPDatabase)(object)UnattachedDbSelectPage.UnattachedContentDatabase;
			if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
			{
				throw new SPException(SPResource.GetString("UnattachedDBNotFound", new object[0]));
			}
			val2 = SPStoredProceduresContent.proc_GetSiteCollectionSubset((int?)selectArguments.MaximumRows, (int?)value, text);
		}
		else
		{
			val = SPWebService.ContentService.InternalSiteMapProviderDatabase;
			SPSiteMapDatabase val3 = (SPSiteMapDatabase)(object)((val is SPSiteMapDatabase) ? val : null);
			if ((SPPersistedObject)null != (SPPersistedObject)(object)val3)
			{
				Guid? obj = ((DatabaseId != Guid.Empty) ? new Guid?(DatabaseId) : ((Guid?)null));
				Guid? obj2 = ((WebApplicationId != Guid.Empty) ? new Guid?(WebApplicationId) : ((Guid?)null));
				int? num = (int)SiteCollectionType;
				val2 = SPStoredProceduresSiteMap.proc_getSiteSubset(obj, obj2, (int?)selectArguments.MaximumRows, (int?)value, text, num, (Guid?)((SPPersistedObject)SPFarm.Local).Id);
				if (!val3.SupportFarmIdFilterForDualMount)
				{
					val2.Parameters.RemoveAt("@FarmId");
				}
			}
			else
			{
				Guid? obj3 = ((DatabaseId != Guid.Empty) ? new Guid?(DatabaseId) : ((Guid?)null));
				Guid? obj4 = ((WebApplicationId != Guid.Empty) ? new Guid?(WebApplicationId) : ((Guid?)null));
				int? num2 = (int)SiteCollectionType;
				val2 = SPStoredProceduresConfig.proc_getSiteSubset(obj3, obj4, (int?)selectArguments.MaximumRows, (int?)value, text, num2);
			}
		}
		SPSqlCommand val4 = val2;
		try
		{
			using SqlDataReader sqlDataReader = val.SqlSession.ExecuteReader(SPSqlCommand.op_Implicit(val2), CommandBehavior.SequentialAccess | CommandBehavior.CloseConnection);
			while (sqlDataReader.Read())
			{
				DataRow dataRow = table.NewRow();
				table.Rows.Add(dataRow);
				dataRow["Id"] = SPHttpUtility.NoEncode((object)sqlDataReader.GetGuid(0));
				string text2 = sqlDataReader.GetString(1);
				dataRow["Url"] = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SelectSiteHelper.BreakWords(text2, 70));
			}
		}
		finally
		{
			((IDisposable)val4)?.Dispose();
		}
	}
}
