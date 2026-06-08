using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SelectWebDataSourceView : SitesDataSourceView
{
	private Guid SiteId
	{
		get
		{
			string g = ((AdministrationDataSourceView)this).Context.Request["SiteId"];
			Guid result = Guid.Empty;
			try
			{
				result = new Guid(g);
			}
			catch
			{
			}
			return result;
		}
	}

	protected override int TotalRowCount
	{
		get
		{
			int result = 0;
			Guid siteId = SiteId;
			if (siteId == Guid.Empty)
			{
				return result;
			}
			SPContentDatabase contentDatabase = UnattachedDbSelectPage.GetContentDatabase(((AdministrationDataSourceView)this).Context.Request, SiteId);
			using (SqlCommand sqlCommand = new SqlCommand("SELECT count(*) FROM Webs WHERE SiteId=@SiteId"))
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = siteId;
				using SqlDataReader sqlDataReader = ((SPDatabase)contentDatabase).SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
				if (sqlDataReader.Read())
				{
					result = sqlDataReader.GetInt32(0);
				}
			}
			return result;
		}
	}

	public SelectWebDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
	{
		Guid siteId = SiteId;
		if (siteId == Guid.Empty)
		{
			return;
		}
		string text = "ASC";
		string[] array = selectArguments.SortExpression.Split(' ');
		if (array.Length > 1)
		{
			text = array[1];
		}
		int value = selectArguments.StartRowIndex + 1;
		SPSqlCommand val = SPStoredProceduresContent.proc_GetWebSubset((Guid?)siteId, (int?)selectArguments.MaximumRows, (int?)value, text);
		SPContentDatabase contentDatabase = UnattachedDbSelectPage.GetContentDatabase(((AdministrationDataSourceView)this).Context.Request, SiteId);
		using SqlDataReader sqlDataReader = ((SPDatabase)contentDatabase).SqlSession.ExecuteReader(SPSqlCommand.op_Implicit(val), CommandBehavior.SequentialAccess | CommandBehavior.CloseConnection);
		while (sqlDataReader.Read())
		{
			DataRow dataRow = table.NewRow();
			table.Rows.Add(dataRow);
			dataRow["Id"] = SPHttpUtility.NoEncode((object)sqlDataReader.GetGuid(0));
			string text2 = sqlDataReader.GetString(2);
			dataRow["Url"] = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SelectSiteHelper.BreakWords(text2, 70));
		}
	}
}
