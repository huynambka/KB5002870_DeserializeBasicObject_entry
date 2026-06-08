using System;
using System.Data;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

internal sealed class ListCategoriesPageHelper
{
	private const string CategoryName = "CategoryName";

	private const string CategoryUrl = "CategoryUrl";

	private const string NumberOfProperties = "NumberOfProperties";

	private const string CategoryScriptName = "CategoryScriptName";

	private readonly IListCategoriesPage page;

	private readonly Func<string, string> formatUrlDelegate;

	private readonly SearchObjectLevel? level;

	private CategoryInfoCollection allCategories;

	public ListCategoriesPageHelper(IListCategoriesPage page, Func<string, string> formatUrlDelegate, SearchObjectLevel? level)
	{
		this.page = page;
		this.formatUrlDelegate = formatUrlDelegate;
		this.level = level;
	}

	public void OnPreRender(Control control)
	{
		InitializeGridView();
		AddScriptToPage(control);
	}

	public void OnLoad()
	{
		try
		{
			allCategories = page.SchemaMgr.GetAllCategories();
		}
		catch (SchemaException ex)
		{
			DisplayError(ex.Message);
		}
		catch (Exception)
		{
			DisplayError(StringResourceManager.GetString(LocStringId.Schema_UnknownError));
		}
	}

	public void InitializeGridView()
	{
		((GridView)(object)page.ListCategoriesProperties).AutoGenerateColumns = false;
		((GridView)(object)page.ListCategoriesProperties).AllowSorting = false;
		((Control)(object)page.ListCategoriesProperties).EnableViewState = false;
		page.ListCategoriesProperties.AllowGrouping = false;
		((GridView)(object)page.ListCategoriesProperties).PagerSettings.Mode = PagerButtons.Numeric;
		((GridView)(object)page.ListCategoriesProperties).PagerSettings.PageButtonCount = 10;
		((GridView)(object)page.ListCategoriesProperties).PageIndexChanging += PageIndexChanging;
		DataTable categoriesAsDataTable = GetCategoriesAsDataTable(allCategories, formatUrlDelegate);
		((BaseDataBoundControl)(object)page.ListCategoriesProperties).DataSource = categoriesAsDataTable;
		((Control)(object)page.ListCategoriesProperties).DataBind();
		page.ListCategoriesProperties.DataBoundHasBeenRaised = true;
		if (page.LinksToolBar != null && page.Pager != null)
		{
			((Control)(object)page.Pager).Visible = page.ListCategoriesProperties != null && ((GridView)(object)page.ListCategoriesProperties).PageCount > 1;
		}
	}

	private void PageIndexChanging(object sender, GridViewPageEventArgs e)
	{
		((GridView)(object)page.ListCategoriesProperties).PageIndex = e.NewPageIndex;
		((Control)(object)page.ListCategoriesProperties).DataBind();
		((GridView)(object)page.ListCategoriesProperties).PageIndex = e.NewPageIndex;
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (eventArgument == null)
		{
			return;
		}
		int num = eventArgument.IndexOf(";", StringComparison.OrdinalIgnoreCase);
		if (-1 == num)
		{
			return;
		}
		string text = eventArgument.Substring(0, num);
		string text2 = eventArgument.Substring(num + 1);
		if (text.Equals("editcategory", StringComparison.OrdinalIgnoreCase))
		{
			SPRedirectFlags val = (SPRedirectFlags)((level == SearchObjectLevel.Ssa) ? 1 : 5);
			string text3 = ((level == SearchObjectLevel.SPSiteSubscription) ? "searchadmin/" : string.Empty);
			SPUtility.Redirect(text3 + formatUrlDelegate("category.aspx?category=" + SPHttpUtility.UrlKeyValueEncode(text2)), val, HttpContext.Current);
			return;
		}
		if (text.Equals("delete", StringComparison.OrdinalIgnoreCase) && allCategories.Contains(text2))
		{
			try
			{
				page.SchemaMgr.DeleteCategory(allCategories[text2]);
			}
			catch (SchemaException ex)
			{
				DisplayError(ex.Message);
				return;
			}
			catch (Exception)
			{
				DisplayError(StringResourceManager.GetString(LocStringId.Schema_UnknownError));
				return;
			}
		}
		SPUtility.Redirect(SPUtility.OriginalServerRelativeRequestUrl, (SPRedirectFlags)64, HttpContext.Current);
	}

	public void AddScriptToPage(Control control)
	{
		if (!SPPageContentManager.IsClientScriptBlockRegistered(control.Page, "CategoryActionHandler.DeletePrompt"))
		{
			string postBackEventReference = control.Page.ClientScript.GetPostBackEventReference(control, "%1");
			string text = StringResourceManager.GetString(LocStringId.Category_DeleteConfirm_Text);
			string text2 = "\r\n                function PerformAction(arguments)\r\n                {\r\n                    " + postBackEventReference.Replace("'%1'", "arguments") + ";\r\n                }\r\n\r\n                function ConfirmDelete(strArguments)\r\n                {\r\n                    if (confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "'))\r\n                    {\r\n                        " + postBackEventReference.Replace("'%1'", "strArguments") + ";\r\n                     }\r\n                }";
			SPPageContentManager.RegisterClientScriptBlock(control.Page, GetType(), "CategoryActionHandler.DeletePrompt", text2);
		}
	}

	internal static DataTable GetCategoriesAsDataTable(CategoryInfoCollection categories, Func<string, string> formatPageUrl)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		DataTable dataTable2 = dataTable;
		dataTable2.Columns.Add(new DataColumn("CategoryName", typeof(string)));
		dataTable2.Columns.Add(new DataColumn("CategoryUrl", typeof(string)));
		dataTable2.Columns.Add(new DataColumn("NumberOfProperties", typeof(string)));
		dataTable2.Columns.Add(new DataColumn("CategoryScriptName", typeof(string)));
		foreach (CategoryInfo category in categories)
		{
			DataRow dataRow = dataTable2.NewRow();
			dataRow["CategoryName"] = category.Name;
			dataRow["CategoryScriptName"] = SPHttpUtility.EcmaScriptStringLiteralEncode(category.Name);
			dataRow["NumberOfProperties"] = category.CrawledPropertyCount.ToString(CultureInfo.InvariantCulture);
			dataRow["CategoryUrl"] = formatPageUrl("ListCrawledProperties.aspx?category=" + SPHttpUtility.UrlKeyValueEncode(category.Name));
			dataTable2.Rows.Add(dataRow);
		}
		return dataTable2;
	}

	private void DisplayError(string message)
	{
		page.PageLevelErrorLabel.Text = SPHttpUtility.HtmlEncode(message);
	}
}
