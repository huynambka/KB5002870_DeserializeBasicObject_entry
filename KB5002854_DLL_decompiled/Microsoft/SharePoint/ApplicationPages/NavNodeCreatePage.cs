using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class NavNodeCreatePage : WebAdminPageBase
{
	private const int bufferSize = 255;

	protected InputFormSection CategorySection;

	protected TextBox txtUrl;

	protected TextBox txtTitle;

	protected DropDownList SelectList1;

	protected Button BtnOk;

	protected InputFormRequiredFieldValidator txtUrlValidatorHttp;

	protected EncodedLiteral NewLink;

	protected EncodedLiteral NewLinkInTitleArea;

	protected SPNavigationNode m_ParentNode;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)2048;

	protected override void OnLoad(EventArgs e)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		base.OnLoad(e);
		if (!((Page)(object)this).IsPostBack)
		{
			BtnOk.Enabled = !base.IsReadOnly;
		}
		if (!SPRequestParameterUtility.HasParameter(((Page)(object)this).Request, "ParentId"))
		{
			if (((Page)(object)this).IsPostBack)
			{
				return;
			}
			txtUrl.Text = "http://";
			((RequiredFieldValidator)(object)txtUrlValidatorHttp).InitialValue = "http://";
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
			SelectList1.Visible = true;
			return;
		}
		int? num = SPRequestParameterUtility.TryGetValue<int?>(((Page)(object)this).Request, "ParentId");
		if (!num.HasValue)
		{
			throw new ArgumentException();
		}
		m_ParentNode = ((UnsecuredLayoutsPageBase)this).Web.Navigation.GetNodeById(num.Value);
		if (m_ParentNode == null)
		{
			throw new ArgumentException();
		}
		if (m_ParentNode.Id != 1002 && m_ParentNode.Id != 1025)
		{
			throw new ArgumentException();
		}
		if (!((Page)(object)this).IsPostBack)
		{
			txtUrl.Text = "http://";
			((RequiredFieldValidator)(object)txtUrlValidatorHttp).InitialValue = "http://";
			SelectList1.Visible = false;
			if (m_ParentNode.Id == 1025 && SPUtility.ContextCompatibilityLevel < 15)
			{
				((Literal)(object)NewLink).Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("quiklnch_newcat", new object[0]);
				((Literal)(object)NewLinkInTitleArea).Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("quiklnch_newcat", new object[0]);
			}
			((Control)(object)CategorySection).Visible = false;
		}
	}

	protected void OnSubmit(object sender, EventArgs e)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		string text = txtUrl.Text;
		SPNavigationProvider.ValidateUrl(text);
		SPNavigationNode val = new SPNavigationNode((txtTitle.Text == string.Empty) ? txtUrl.Text : txtTitle.Text, text, true);
		if (SelectList1.Visible)
		{
			m_ParentNode = ((UnsecuredLayoutsPageBase)this).Web.Navigation.GetNodeById(int.Parse(SelectList1.SelectedValue));
			if (m_ParentNode.Parent == null || m_ParentNode.Parent.Id != 1025)
			{
				throw new ArgumentException();
			}
		}
		m_ParentNode.Children.AddAsLast(val);
		ULS.SendTraceTag(3541073u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "FeatureUsageEvent: MySite Quicklaunch nav node added. Url: {0}. Title: {1}. ParentNode: {2}.", new object[3]
		{
			val.Url,
			val.Title,
			(m_ParentNode.Title == null) ? "NO PARENT" : m_ParentNode.Title
		});
		string text2 = null;
		text2 = ((m_ParentNode.Id != 1002) ? "quiklnch.aspx" : "topnav.aspx");
		SPUtility.Redirect(text2, (SPRedirectFlags)5, ((Control)(object)this).Context);
	}
}
