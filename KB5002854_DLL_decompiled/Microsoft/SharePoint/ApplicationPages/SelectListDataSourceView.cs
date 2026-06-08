using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SelectListDataSourceView : SitesDataSourceView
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

	private Guid WebId
	{
		get
		{
			string g = ((AdministrationDataSourceView)this).Context.Request["WebId"];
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
			using (SqlCommand sqlCommand = new SqlCommand("SELECT count(1) FROM TVF_Lists_WebId(@SiteId, @WebId)"))
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = SiteId;
				sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = WebId;
				using SqlDataReader sqlDataReader = ((SPDatabase)contentDatabase).SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
				if (sqlDataReader.Read())
				{
					result = sqlDataReader.GetInt32(0);
				}
			}
			return result;
		}
	}

	public SelectListDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected O, but got Unknown
		Guid siteId = SiteId;
		if (siteId == Guid.Empty || WebId == Guid.Empty)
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
		SPContentDatabase contentDatabase = UnattachedDbSelectPage.GetContentDatabase(((AdministrationDataSourceView)this).Context.Request, SiteId);
		SPSiteAdministration val = null;
		val = ((!UnattachedDbSelectPage.UseContentDatabase(((AdministrationDataSourceView)this).Context.Request)) ? new SPSiteAdministration(siteId) : new SPSiteAdministration(contentDatabase, SPUnattachedDatabaseUtility.LookupServerRelativeUrlContentDatabase(contentDatabase, siteId)));
		int lCID = CultureInfo.CurrentUICulture.LCID;
		if (val.Exists)
		{
			SPWeb val2 = val.Site.AllWebs[WebId];
			try
			{
				ThreadCultureScope val3 = new ThreadCultureScope(val2);
				try
				{
					lCID = CultureInfo.CurrentUICulture.LCID;
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		SPSqlCommand val4 = SPStoredProceduresContent.proc_GetListSubset((Guid?)WebId, (int?)selectArguments.MaximumRows, (int?)value, (int?)lCID, text);
		using SqlDataReader sqlDataReader = ((SPDatabase)contentDatabase).SqlSession.ExecuteReader(SPSqlCommand.op_Implicit(val4), CommandBehavior.SequentialAccess | CommandBehavior.CloseConnection);
		while (sqlDataReader.Read())
		{
			DataRow dataRow = table.NewRow();
			table.Rows.Add(dataRow);
			dataRow["Id"] = SPHttpUtility.NoEncode((object)sqlDataReader.GetGuid(0));
			string text2 = sqlDataReader.GetString(1);
			if (!string.IsNullOrEmpty(text2) && text2.StartsWith("$Resources", StringComparison.OrdinalIgnoreCase))
			{
				text2 = SPUtility.GetLocalizedString(text2, (string)null, (uint)lCID);
			}
			dataRow["Url"] = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SelectSiteHelper.BreakWords(text2, 70));
		}
	}
}
