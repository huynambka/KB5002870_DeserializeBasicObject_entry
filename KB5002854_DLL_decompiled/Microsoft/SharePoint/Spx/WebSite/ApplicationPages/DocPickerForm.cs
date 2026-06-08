using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Spx.WebsiteCore;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public class DocPickerForm : WebHostingDialogBase
{
	protected FileManager fileManager;

	protected SPWeb web;

	protected Repeater docRepeater;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)262144;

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
		int docCount;
		DataTable fileData = GetFileData(out docCount);
		DataView defaultView = fileData.DefaultView;
		defaultView.Sort = "Name ASC";
		docRepeater.DataSource = defaultView;
		docRepeater.DataBind();
		docRepeater.Visible = true;
	}

	private DataTable GetFileData(out int docCount)
	{
		DataTable dataTable = new DataTable("Documents");
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("URL");
		dataTable.Columns.Add("Name");
		dataTable.Columns.Add("LastModified");
		dataTable.Columns.Add("Size");
		docCount = 0;
		SPFile[] array = default(SPFile[]);
		fileManager.GetDocumentsData((FileOrderBy)0, (SortOrder)0, ref array);
		docCount = array.Length;
		for (int i = 0; i < docCount; i++)
		{
			SPFile val = array[i];
			dataTable.Rows.Add(val.ServerRelativeUrl, val.Name, val.TimeLastModified.ToString("D", CultureInfo.CurrentCulture), (val.Length < 1024) ? (val.Length.ToString(CultureInfo.CurrentCulture) + "b") : ((val.Length / 1024).ToString(CultureInfo.CurrentCulture) + "k"));
		}
		return dataTable;
	}
}
