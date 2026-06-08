using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.WebControls.FieldTypes;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.Audience.AdminUI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ListEnableTargetingPage : LayoutsPageBase
{
	private const string ReferrerViewstateKey = "__REFERER__";

	protected InputFormCheckBox enableTargeting;

	protected Button BtnCancel;

	protected Button BtnSave;

	protected override void OnLoad(EventArgs e)
	{
		if (!((Control)(object)this).Page.IsPostBack)
		{
			SPField targetingField = GetTargetingField();
			((CheckBox)(object)enableTargeting).Checked = targetingField != null;
			((WebControl)(object)enableTargeting).Enabled = targetingField == null || targetingField.CanBeDeleted;
			((Control)(object)this).ViewState["__REFERER__"] = ResourceFilePath.LayoutsPageUrlWithSubWeb("listedit.aspx") + "?List=" + SPContext.Current.List.ID.ToString("B");
		}
	}

	private static SPField GetTargetingField()
	{
		SPList list = SPContext.Current.List;
		SPField result = null;
		try
		{
			result = list.Fields[new Guid("61cbb965-1e04-4273-b658-eedaa662f48d")];
		}
		catch (ArgumentException)
		{
		}
		return result;
	}

	protected void BtnSave_Click(object sender, EventArgs e)
	{
		SPField targetingField = GetTargetingField();
		if (((CheckBox)(object)enableTargeting).Checked && targetingField == null)
		{
			string createFieldAsXml = SPFieldTargetTo.GetCreateFieldAsXml();
			SPList list = SPContext.Current.List;
			list.Fields.AddFieldAsXml(createFieldAsXml);
			list.Update();
		}
		else if (!((CheckBox)(object)enableTargeting).Checked && targetingField != null)
		{
			SPList list2 = SPContext.Current.List;
			list2.Fields.Delete(targetingField.InternalName);
			list2.Update();
		}
		Redirect();
	}

	protected void BtnCancel_Click(object sender, EventArgs e)
	{
		Redirect();
	}

	private void Redirect()
	{
		string text = (string)((Control)(object)this).ViewState["__REFERER__"];
		if (string.IsNullOrEmpty(text))
		{
			text = SPContext.Current.List.DefaultViewUrl;
		}
		SPUtility.Redirect(text, (SPRedirectFlags)64, HttpContext.Current);
	}
}
