using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class ManageCatalogSourcesPage : BasePublishingPage, IPostBackEventHandler
{
	private const string Name = "Name";

	private const string Url = "URL";

	private const string EncodedId = "EncodedId";

	private const string NavigateUrl = "NavigateUrl";

	private const string PostBackCommandDelete = "delete";

	private const string PostBackCommandSetDefault = "default";

	protected ToolBar siteToolBar;

	protected HyperLink addCatalogSourceButton;

	protected SPGridViewPager catalogPager;

	protected SPGridView catalogSourcesGridView;

	protected SPPageStatusSetter pageStatus;

	private CatalogConnectionManager catalogConfig;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)1107296256;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		catalogConfig = new CatalogConnectionManager(SPContext.Current.Site);
		if (!((Page)(object)this).IsPostBack)
		{
			addCatalogSourceButton.NavigateUrl = "AddCatalogSource.aspx";
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		InitializeGridView();
		string postBackEventReference = ((Page)(object)this).ClientScript.GetPostBackEventReference((Control)(object)this, "catalogId");
		string text = "function OnDeleteCatalogClick(catalogId)\r\n                {\r\n                    var callback = function(result, resultValue)\r\n                    {\r\n                        if (resultValue == true && result != 0)\r\n                        {\r\n                            " + postBackEventReference.Replace("'catalogId'", "'delete,' + catalogId") + "\r\n                        }\r\n                    };\r\n                    LaunchDeleteConfirmation(callback, catalogId);\r\n                    return false;\r\n                }";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(ManageCatalogSourcesPage), "launchDeleteDialog", text);
	}

	private void InitializeGridView()
	{
		((GridView)(object)catalogSourcesGridView).PageIndexChanging += GridViewPageIndexChanging;
		DataTable dataTableFromCatalogConfig = GetDataTableFromCatalogConfig();
		((GridView)(object)catalogSourcesGridView).RowDataBound += GridViewRowDataBound;
		((BaseDataBoundControl)(object)catalogSourcesGridView).DataSource = dataTableFromCatalogConfig;
		((Control)(object)catalogSourcesGridView).DataBind();
	}

	private DataTable GetDataTableFromCatalogConfig()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		DataTable dataTable2 = dataTable;
		dataTable2.Columns.Add(new DataColumn("Name"));
		dataTable2.Columns.Add(new DataColumn("URL"));
		dataTable2.Columns.Add(new DataColumn("NavigateUrl"));
		dataTable2.Columns.Add(new DataColumn("EncodedId"));
		IEnumerable<CatalogConnectionSettings> allSources = catalogConfig.AllSources;
		if (allSources != null)
		{
			allSources = allSources.OrderBy((CatalogConnectionSettings info) => !info.IsSite).ThenBy((CatalogConnectionSettings info) => info.CatalogName, StringComparer.CurrentCultureIgnoreCase);
			foreach (CatalogConnectionSettings item in allSources)
			{
				if (string.Compare(((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl, item.ConnectedWebServerRelativeUrl, StringComparison.OrdinalIgnoreCase) == 0 || ((UnsecuredLayoutsPageBase)this).Web.ID == item.ConnectedWebId)
				{
					DataRow dataRow = dataTable2.NewRow();
					dataRow["Name"] = SPHttpUtility.HtmlEncode(item.CatalogName);
					dataRow["URL"] = SPHttpUtility.HtmlEncode(item.CatalogUrl);
					dataRow["NavigateUrl"] = SPUtility.ConcatUrls(SPUtility.GetWebLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web), string.Format(CultureInfo.InvariantCulture, "CatalogSource.aspx?id={0}&name={1}", new object[2]
					{
						SPHttpUtility.UrlKeyValueEncode(item.CatalogId),
						SPHttpUtility.UrlKeyValueEncode(item.CatalogUrl)
					}));
					dataRow["EncodedId"] = SPHttpUtility.EcmaScriptStringLiteralEncode(item.CatalogId);
					dataTable2.Rows.Add(dataRow);
				}
			}
		}
		return dataTable2;
	}

	private void GridViewRowDataBound(object sender, GridViewRowEventArgs e)
	{
		if (e.Row.RowType == DataControlRowType.DataRow)
		{
			DataRowView dataRowView = (DataRowView)e.Row.DataItem;
			HtmlAnchor htmlAnchor = (HtmlAnchor)e.Row.FindControl("disconnectLink");
			if (htmlAnchor != null)
			{
				string text = dataRowView["URL"].ToString();
				htmlAnchor.Attributes.Add("onclick", "OnDeleteCatalogClick('" + text + "');");
			}
		}
	}

	private void GridViewPageIndexChanging(object sender, GridViewPageEventArgs e)
	{
		((GridView)(object)catalogSourcesGridView).PageIndex = e.NewPageIndex;
		((Control)(object)catalogSourcesGridView).DataBind();
		((GridView)(object)catalogSourcesGridView).PageIndex = e.NewPageIndex;
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest() || !((Control)(object)this).Page.IsPostBack)
		{
			throw new SPException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		CommonUtilities.ConfirmNotNull(eventArgument, "eventArgument");
		string[] array = eventArgument.Split(',');
		if (array.Length == 2)
		{
			string text = array[0];
			string catalogPath = SPHttpUtility.HtmlDecode(array[1]);
			string text2;
			if ((text2 = text) != null && text2 == "delete")
			{
				catalogConfig.DeleteCatalogConnection(catalogPath);
				catalogConfig.Update();
				((Control)(object)catalogSourcesGridView).DataBind();
			}
		}
	}
}
