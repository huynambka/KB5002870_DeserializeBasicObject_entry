using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class NavNodeEditPage : WebAdminPageBase
{
	private const int bufferSize = 255;

	protected InputFormSection CategorySection;

	protected TextBox txtUrl;

	protected TextBox txtTitle;

	protected DropDownList SelectList1;

	protected Button BtnOk;

	protected EncodedLiteral EditLink;

	protected EncodedLiteral EditLinkInTitleArea;

	protected int m_iId;

	protected SPNavigationNode navNode;

	public bool CategoryMode;

	public override string PageToRedirectOnCancel
	{
		get
		{
			string text = null;
			if (navNode.Parent.Id == 1002)
			{
				return "topnav.aspx";
			}
			return "quiklnch.aspx";
		}
	}

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)2048;

	protected override void OnLoad(EventArgs e)
	{
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Expected O, but got Unknown
		base.OnLoad(e);
		int? num = SPRequestParameterUtility.TryGetValue<int?>(((Page)(object)this).Request, "Id");
		if (!num.HasValue)
		{
			throw new ArgumentNullException("Id");
		}
		m_iId = num.Value;
		navNode = ((UnsecuredLayoutsPageBase)this).Web.Navigation.GetNodeById(m_iId);
		if (navNode == null)
		{
			throw new ArgumentException();
		}
		if ((navNode.Parent == null || (navNode.Parent.Id != 1002 && navNode.Parent.Id != 1025)) && (navNode.Parent.Parent == null || navNode.Parent.Parent.Id != 1025))
		{
			throw new ArgumentException();
		}
		CategoryMode = navNode.Parent != null && navNode.Parent.Parent != null && navNode.Parent.Parent.Id == 1025;
		if (((Page)(object)this).IsPostBack)
		{
			return;
		}
		txtUrl.Text = navNode.Url;
		txtTitle.Text = navNode.Title;
		txtUrl.Enabled = navNode.IsExternal;
		if (CategoryMode)
		{
			int id = navNode.Parent.Id;
			SPNavigationNodeCollection quickLaunch = ((UnsecuredLayoutsPageBase)this).Web.Navigation.QuickLaunch;
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add(new DataColumn("Title", typeof(string)));
			dataTable.Columns.Add(new DataColumn("Id", typeof(string)));
			foreach (SPNavigationNode item in (SPBaseCollection)quickLaunch)
			{
				SPNavigationNode val = item;
				DataRow dataRow = dataTable.NewRow();
				dataRow["Title"] = val.Title;
				dataRow["Id"] = val.Id.ToString(CultureInfo.InvariantCulture);
				dataTable.Rows.Add(dataRow);
			}
			SelectList1.DataSource = dataTable;
			SelectList1.DataTextField = "Title";
			SelectList1.DataValueField = "Id";
			SelectList1.DataBind();
			SelectList1.Items.FindByValue(id.ToString(CultureInfo.InvariantCulture)).Selected = true;
			SelectList1.Visible = true;
		}
		else
		{
			SelectList1.Visible = false;
			if (navNode.Parent.Id == 1025 && SPUtility.ContextCompatibilityLevel < 15)
			{
				((Literal)(object)EditLink).Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("quiklnch_editcat", new object[0]);
				((Literal)(object)EditLinkInTitleArea).Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("quiklnch_editcat", new object[0]);
			}
			((Control)(object)CategorySection).Visible = false;
		}
	}

	protected void OnSubmit(object sender, EventArgs e)
	{
		string text = txtUrl.Text;
		SPNavigationProvider.ValidateUrl(text);
		navNode.Title = ((txtTitle.Text == string.Empty) ? txtUrl.Text : txtTitle.Text);
		navNode.Url = text;
		navNode.Update();
		if (CategoryMode && navNode.ParentId != int.Parse(SelectList1.SelectedValue))
		{
			SPNavigationNode nodeById = ((UnsecuredLayoutsPageBase)this).Web.Navigation.GetNodeById(int.Parse(SelectList1.SelectedValue));
			if (nodeById.Parent == null || nodeById.Parent.Id != 1025)
			{
				throw new ArgumentException();
			}
			navNode.MoveToLast(nodeById.Children);
		}
		ULS.SendTraceTag(3541071u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "FeatureUsageEvent: MySite Quicklaunch nav node edited (title or URL changed). Url: {0}. Title: {1}. ParentNode: {2}.", new object[3]
		{
			text,
			navNode.Title,
			(navNode.Parent == null) ? "NO PARENT" : navNode.Parent.Title
		});
		SPUserEngagement.WriteLog("MySiteQuickLaunchNavEdit", (Dictionary<string, object>)null);
		string text2 = null;
		text2 = ((navNode.Parent.Id != 1002) ? "quiklnch.aspx" : "topnav.aspx");
		SPUtility.Redirect(text2, (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	protected void OnDelete(object sender, EventArgs e)
	{
		string text = null;
		text = ((navNode.Parent.Id != 1002) ? "quiklnch.aspx" : "topnav.aspx");
		string url = navNode.Url;
		string title = navNode.Title;
		string text2 = ((navNode.Parent == null) ? "NO PARENT" : navNode.Parent.Title);
		navNode.Delete();
		ULS.SendTraceTag(3541072u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "FeatureUsageEvent: MySite Quicklaunch nav node deleted. Url: {0}. Title: {1}. ParentNode: {2}.", new object[3] { url, title, text2 });
		SPUtility.Redirect(text, (SPRedirectFlags)5, ((Control)(object)this).Context);
	}
}
