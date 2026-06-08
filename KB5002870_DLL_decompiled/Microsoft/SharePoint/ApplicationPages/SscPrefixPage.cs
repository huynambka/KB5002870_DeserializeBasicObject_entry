using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SscPrefixPage : DialogAdminPageBase
{
	protected const string InclusionColumnName = "Inclusion";

	protected const string PathNameColumnName = "PathName";

	protected const string CommentColumnName = "Comment";

	protected const string IdColumnName = "Id";

	protected Label LabelErrorMessage;

	protected LinkButton BtnDeleteInclusion;

	protected TextBox TxtPathName;

	protected DropDownList DdlInclude;

	protected Button AddPath;

	protected HtmlInputButton BtnCheckUrl;

	protected PlaceHolder PanelInclusionOptions;

	protected RequiredFieldValidator ReqValPathName;

	protected CustomValidator CusValPathName;

	protected HtmlInputHidden HidVirtualServerUrl;

	protected HtmlGenericControl DisableCheck;

	protected HtmlGenericControl EnableCheck;

	protected WebApplicationSelector Selector;

	protected SPGridView GvInclusions;

	public void OnContextChange(object sender, EventArgs e)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		HidVirtualServerUrl.Value = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentName;
		bool flag = (SPPersistedObject)(object)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem != (SPPersistedObject)null;
		AddPath.Enabled = flag;
		TxtPathName.Enabled = flag;
		DdlInclude.Enabled = flag;
		BtnDeleteInclusion.Enabled = flag;
		if (flag)
		{
			UpdatePrefixList(((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.Prefixes);
			DisableCheck.Attributes.Add("style", "display:none");
			EnableCheck.Attributes.Remove("style");
		}
		else
		{
			UpdatePrefixList(new SPPrefixCollection());
			EnableCheck.Attributes.Add("style", "display:none");
			DisableCheck.Attributes.Remove("style");
		}
	}

	private void UpdatePrefixList(SPPrefixCollection prefixes)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Invalid comparison between Unknown and I4
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Invalid comparison between Unknown and I4
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(new DataColumn("Inclusion", typeof(string)));
		dataTable.Columns.Add(new DataColumn("PathName", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Comment", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Id", typeof(string)));
		int num = 0;
		foreach (SPPrefix item in (SPBaseCollection)prefixes)
		{
			SPPrefix val = item;
			if ((int)val.PrefixType == 1 || (int)val.PrefixType == 0)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["Inclusion"] = SPHttpUtility.NoEncode(val.Name);
				if ((int)val.PrefixType == 1)
				{
					dataRow["Comment"] = SPHttpUtility.NoEncode(SPResource.GetString("WildcardInclusion", new object[0]));
				}
				else
				{
					dataRow["Comment"] = SPHttpUtility.NoEncode(SPResource.GetString("ExplicitInclusion", new object[0]));
				}
				if (val.Name == "")
				{
					dataRow["PathName"] = SPHttpUtility.NoEncode(SPResource.GetString("RootNone", new object[0]));
				}
				else
				{
					dataRow["PathName"] = SPHttpUtility.NoEncode(val.Name);
				}
				dataRow["Id"] = SPHttpUtility.NoEncode("idInclusion" + num);
				num++;
				dataTable.Rows.Add(dataRow);
			}
		}
		((BaseDataBoundControl)(object)GvInclusions).DataSource = dataTable;
		((Control)(object)GvInclusions).DataBind();
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		TxtPathName.MaxLength = 55;
		BtnDeleteInclusion.Attributes["onclick"] = "return DelInclusionClick()";
	}

	protected void BtnDeleteInclusion_Click(object sender, EventArgs e)
	{
		string[] values = base.Request.Params.GetValues("CkInclusionToDelete");
		if (values != null && values.Length != 0)
		{
			((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.Prefixes.Delete(values);
			UpdatePrefixList(((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.Prefixes);
			string text = "scprefix.aspx";
			string text2 = Selector.AppendWebApplicationIdToUrl(text);
			SPUtility.Redirect(text2, (SPRedirectFlags)1, Context);
		}
	}

	protected void BtnAdd_Click(object sender, EventArgs e)
	{
		if (base.IsValid)
		{
			string text = TxtPathName.Text;
			text = text.Trim();
			SPPrefixCollection prefixes = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.Prefixes;
			if (DdlInclude.SelectedItem.Value == "1")
			{
				prefixes.Add(text, (SPPrefixType)1);
			}
			else
			{
				prefixes.Add(text, (SPPrefixType)0);
			}
			UpdatePrefixList(prefixes);
			TxtPathName.Text = "";
			string text2 = "scprefix.aspx";
			string text3 = Selector.AppendWebApplicationIdToUrl(text2);
			SPUtility.Redirect(text3, (SPRedirectFlags)1, Context);
		}
	}

	protected void BtnDone_Click(object sender, EventArgs e)
	{
		EndOperation(0);
	}
}
