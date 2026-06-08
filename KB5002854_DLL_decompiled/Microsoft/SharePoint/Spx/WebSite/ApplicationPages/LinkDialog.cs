using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Spx.WebsiteCore;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public class LinkDialog : WebHostingDialogBase
{
	protected Repeater pageRepeater;

	protected Repeater docRepeater;

	protected HtmlGenericControl messageNoDoc;

	protected Button chooseFile;

	protected FileManager fileManager;

	protected SPWeb web;

	protected override string ResourcePrefix => "LinkDialog";

	protected override void OnInit(EventArgs e)
	{
		InitializeComponent();
		((AdminPageBase)this).OnInit(e);
	}

	private void InitializeComponent()
	{
		((Control)(object)this).Load += Page_Load;
	}

	private void Page_Load(object sender, EventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		web = SPContext.Current.Web;
		fileManager = new FileManager(web);
		DataTable pagesData = GetPagesData();
		DataView defaultView = pagesData.DefaultView;
		pageRepeater.DataSource = defaultView;
		pageRepeater.DataBind();
		pageRepeater.Visible = true;
		DataTable documentsData = GetDocumentsData();
		DataView defaultView2 = documentsData.DefaultView;
		if (defaultView2.Count > 0)
		{
			docRepeater.DataSource = defaultView2;
			docRepeater.DataBind();
			docRepeater.Visible = true;
		}
		else
		{
			messageNoDoc.Style[HtmlTextWriterStyle.Display] = "block";
		}
	}

	private DataTable GetPagesData()
	{
		DataTable dataTable = new DataTable("Pages");
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("URL");
		dataTable.Columns.Add("Title");
		dataTable.Columns.Add("Name");
		SPFile[] array = default(SPFile[]);
		fileManager.GetOrderedArray((FileOrderBy)6, (SortOrder)0, ref array);
		string empty = string.Empty;
		foreach (SPFile val in array)
		{
			if (Path.GetExtension(val.Name).Equals(".aspx", StringComparison.OrdinalIgnoreCase))
			{
				empty = ((val.Title == null) ? string.Empty : val.Title);
				dataTable.Rows.Add(val.ServerRelativeUrl, empty, val.Name);
			}
		}
		dataTable.DefaultView.Sort = "Title";
		return dataTable;
	}

	private DataTable GetDocumentsData()
	{
		DataTable dataTable = new DataTable("Documents");
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("URL");
		dataTable.Columns.Add("Name");
		SPFile[] array = default(SPFile[]);
		fileManager.GetDocumentsData((FileOrderBy)0, (SortOrder)0, ref array);
		foreach (SPFile val in array)
		{
			dataTable.Rows.Add(val.ServerRelativeUrl, val.Name);
		}
		dataTable.DefaultView.Sort = "Name";
		return dataTable;
	}
}
