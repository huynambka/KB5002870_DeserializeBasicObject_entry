using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

internal sealed class ListCrawledPropertiesPageHelper
{
	private const int NumCrawledPropertiesPerPage = 50;

	private const string PropertyName = "PropertyName";

	private const string PropertyUrl = "PropertyUrl";

	private const string MappedTo = "MappedTo";

	private const string PropertyCode = "PropertyCode";

	private const string Implicit = "Implicit";

	private readonly IListCrawledPropertiesPage page;

	private readonly Func<string, string> formatUrlDelegate;

	private readonly SearchObjectLevel? level;

	private CategoryInfoCollection allCategories;

	internal bool RethrowExceptions { private get; set; }

	public ListCrawledPropertiesPageHelper(IListCrawledPropertiesPage page, Func<string, string> formatUrlDelegate, SearchObjectLevel? level)
	{
		this.page = page;
		this.formatUrlDelegate = formatUrlDelegate;
		this.level = level;
	}

	public void Onload(bool isPostBack)
	{
		try
		{
			allCategories = page.SchemaMgr.GetAllCategories();
		}
		catch (SchemaException ex)
		{
			DisplayError(ex.Message);
			if (RethrowExceptions)
			{
				throw Extensions.PreserveStackTrace((Exception)ex);
			}
			return;
		}
		catch (Exception ex2)
		{
			DisplayError(StringResourceManager.GetString(LocStringId.Schema_UnknownError));
			if (RethrowExceptions)
			{
				throw Extensions.PreserveStackTrace(ex2);
			}
			return;
		}
		if (!isPostBack)
		{
			page.CategoryName = HttpContext.Current.Request.QueryString["category"];
			page.SearchText = null;
			InitializeGridView(null, page.CategoryName, 0);
		}
		else
		{
			page.BtnDefaults.Click += FilterChanged;
			page.Pager.ClickNext += NextPage;
			page.Pager.ClickPrevious += PreviousPage;
		}
	}

	public void OnPreRender(Control control)
	{
		page.CrawledPropertyTextBox.Focus();
		AddScriptToPage(control);
		page.CrawledPropertyTextBox.Text = page.SearchText;
		InitializeCategoryDropDownList(page.CategoryName);
		if (page.LinksToolBar != null && page.Pager != null)
		{
			((Control)(object)page.Pager).Visible = page.ListCrawledProperties != null && ((GridView)(object)page.ListCrawledProperties).PageCount > 1;
		}
		if (CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft && page.BtnDefaults != null)
		{
			page.BtnDefaults.ImageUrl = page.BtnDefaults.ImageUrl.Replace("icongo01.gif", "icongo01rtl.gif");
		}
	}

	public void InitializeGridView(string findString, string categoryName, short pagingDirection)
	{
		SPGridView listCrawledProperties = page.ListCrawledProperties;
		((GridView)(object)listCrawledProperties).PageSize = 50;
		((GridView)(object)listCrawledProperties).AutoGenerateColumns = false;
		((GridView)(object)listCrawledProperties).AllowSorting = false;
		((Control)(object)listCrawledProperties).EnableViewState = false;
		listCrawledProperties.AllowGrouping = false;
		CategoryInfo categoryInfo = GetCategoryInfo(categoryName);
		bool flag = true;
		List<CrawledPropertyInfo> list;
		try
		{
			string lastPropertyName = null;
			Guid lastPropset = Guid.Empty;
			if (pagingDirection < 0)
			{
				lastPropertyName = page.SecondPropertyName;
				lastPropset = page.SecondPropset;
				flag = false;
			}
			else if (pagingDirection > 0)
			{
				lastPropertyName = page.LastPropertyName;
				lastPropset = page.LastPropset;
			}
			list = page.SchemaMgr.QueryCrawledProperties(categoryInfo, findString, 51, lastPropset, lastPropertyName, flag, includeManagedMappedProperties: true);
			if (!flag)
			{
				list.Reverse();
			}
			if (list.Count > 0)
			{
				page.SecondPropertyName = list[Math.Min(list.Count - 1, 1)].Name;
				page.SecondPropset = list[Math.Min(list.Count - 1, 1)].Propset;
				page.LastPropertyName = list[Math.Min(list.Count, 50) - 1].Name;
				page.LastPropset = list[Math.Min(list.Count, 50) - 1].Propset;
			}
		}
		catch (SchemaException ex)
		{
			DisplayError(ex.Message);
			if (RethrowExceptions)
			{
				throw Extensions.PreserveStackTrace((Exception)ex);
			}
			return;
		}
		catch (Exception ex2)
		{
			DisplayError(StringResourceManager.GetString(LocStringId.Schema_UnknownError));
			if (RethrowExceptions)
			{
				throw Extensions.PreserveStackTrace(ex2);
			}
			return;
		}
		DataTable crawledPropertiesAsDataTable = GetCrawledPropertiesAsDataTable(list, formatUrlDelegate, page.DisplayFullName.Checked, ((GridView)(object)listCrawledProperties).PageIndex * ((GridView)(object)listCrawledProperties).PageSize);
		((BaseDataBoundControl)(object)listCrawledProperties).DataSource = crawledPropertiesAsDataTable;
		((Control)(object)listCrawledProperties).DataBind();
	}

	private CategoryInfo GetCategoryInfo(string categoryName)
	{
		if (categoryName != null)
		{
			if (!allCategories.Contains(categoryName))
			{
				DisplayError(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.Category_Error_CategoryNotFound_FormatText), new object[1] { categoryName }));
				return null;
			}
			return allCategories[categoryName];
		}
		return null;
	}

	public void NextPage(object sender, EventArgs e)
	{
		InitializeGridView(page.SearchText, page.CategoryName, 1);
	}

	public void PreviousPage(object sender, EventArgs e)
	{
		InitializeGridView(page.SearchText, page.CategoryName, -1);
	}

	public void FilterChanged(object sender, EventArgs e)
	{
		((GridView)(object)page.ListCrawledProperties).PageIndex = 0;
		page.CategoryName = ((page.CategoryDropDownList.SelectedIndex > 0) ? page.CategoryDropDownList.SelectedValue : null);
		page.SearchText = page.CrawledPropertyTextBox.Text;
		InitializeGridView(page.SearchText, page.CategoryName, 0);
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		if (eventArgument == null)
		{
			return;
		}
		int num = eventArgument.IndexOf(";", StringComparison.OrdinalIgnoreCase);
		if (-1 != num)
		{
			string text = eventArgument.Substring(0, num);
			string text2 = eventArgument.Substring(num + 1);
			if (text.Equals("editmap", StringComparison.OrdinalIgnoreCase))
			{
				SPRedirectFlags val = (SPRedirectFlags)((level == SearchObjectLevel.Ssa) ? 1 : 5);
				string text3 = ((level == SearchObjectLevel.SPSiteSubscription) ? "searchadmin/" : string.Empty);
				SPUtility.Redirect(text3 + formatUrlDelegate("crawledproperty.aspx?" + text2), val, HttpContext.Current);
			}
			else
			{
				SPUtility.Redirect(SPUtility.OriginalServerRelativeRequestUrl, (SPRedirectFlags)64, HttpContext.Current);
			}
		}
	}

	public void AddScriptToPage(Control control)
	{
		if (!SPPageContentManager.IsClientScriptBlockRegistered(control.Page, "CrawledPropertyActionHandler.DeletePrompt"))
		{
			string postBackEventReference = control.Page.ClientScript.GetPostBackEventReference(control, "%1");
			string text = "\r\n                function PerformAction(arguments)\r\n                {\r\n                    " + postBackEventReference.Replace("'%1'", "arguments") + ";\r\n                }";
			SPPageContentManager.RegisterClientScriptBlock(control.Page, GetType(), "CrawledPropertyActionHandler.DeletePrompt", text);
		}
	}

	public void InitializeCategoryDropDownList(string selectedCategory)
	{
		page.CategoryDropDownList.Items.Clear();
		ListItem item = new ListItem(StringResourceManager.GetString(LocStringId.Admin_All_Text), "-1");
		page.CategoryDropDownList.Items.Add(item);
		page.CategoryDropDownList.SelectedIndex = 0;
		int num = 1;
		foreach (CategoryInfo allCategory in allCategories)
		{
			page.CategoryDropDownList.Items.Add(new ListItem(allCategory.Name));
			if (!string.IsNullOrEmpty(selectedCategory) && allCategory.Name.Equals(selectedCategory))
			{
				page.CategoryDropDownList.SelectedIndex = num;
			}
			num++;
		}
	}

	public static DataTable GetCrawledPropertiesAsDataTable(List<CrawledPropertyInfo> crawledProperties, Func<string, string> formatPageUrl, bool displayFullName, int padding)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		DataTable dataTable2 = dataTable;
		dataTable2.Columns.Add(new DataColumn("PropertyName", typeof(string)));
		dataTable2.Columns.Add(new DataColumn("PropertyUrl", typeof(string)));
		dataTable2.Columns.Add(new DataColumn("MappedTo", typeof(string)));
		dataTable2.Columns.Add(new DataColumn("PropertyCode", typeof(string)));
		dataTable2.Columns.Add(new DataColumn("Implicit", typeof(bool)));
		for (int i = 0; i < padding; i++)
		{
			dataTable2.Rows.Add(dataTable2.NewRow());
		}
		foreach (CrawledPropertyInfo crawledProperty in crawledProperties)
		{
			DataRow dataRow = dataTable2.NewRow();
			dataRow["PropertyName"] = SchemaUtilities.GetAsFriendlyName(crawledProperty, displayFullName);
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			foreach (ManagedPropertyInfo mappedManagedProperty in crawledProperty.MappedManagedProperties)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append("<a href=\"");
				string value = formatPageUrl("managedproperty.aspx");
				stringBuilder.Append(value);
				stringBuilder.Append("&property=");
				stringBuilder.Append(HttpEncodingUtility.HtmlAttributeEncode(SPHttpUtility.UrlKeyValueEncode(mappedManagedProperty.Name)));
				stringBuilder.Append("\">");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(mappedManagedProperty.Name));
				stringBuilder.Append("</a>");
			}
			dataRow["MappedTo"] = stringBuilder.ToString();
			string text = (string)(dataRow["PropertyCode"] = SchemaUtilities.CreateCrawledPropertyParameters(crawledProperty));
			dataRow["Implicit"] = crawledProperty.IsImplicit;
			dataRow["PropertyUrl"] = formatPageUrl("crawledproperty.aspx?" + text);
			dataTable2.Rows.Add(dataRow);
		}
		return dataTable2;
	}

	private void DisplayError(string message)
	{
		page.PageLevelErrorLabel.Text = SPHttpUtility.HtmlEncode(message);
	}
}
