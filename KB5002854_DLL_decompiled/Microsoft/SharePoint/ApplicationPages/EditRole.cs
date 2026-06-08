using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class EditRole : CBaseRole
{
	protected HtmlInputHidden old_name;

	protected HtmlGenericControl spnSiteAdmin;

	protected Button btnSubmit;

	protected ButtonSection ButtonSection;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)4611686018427387904L;

	protected override void OnLoad(EventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I8
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected I8, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected I8, but got Unknown
		base.OnLoad(e);
		if ((long)((UnsecuredLayoutsPageBase)this).Site.ApplicationRightsMask == 0)
		{
			throw new SPException(SPResource.GetString("GlobalPermMaskZero", new object[0]));
		}
		if (!((Page)(object)this).IsPostBack)
		{
			CUtil.GetRequiredQS((Page)(object)this, "role", out var strValue);
			SPRoleDefinition val = ((UnsecuredLayoutsPageBase)this).Web.RoleDefinitions[strValue];
			old_name.Value = val.Name;
			name.Text = val.Name;
			description.Text = val.Description;
			m_cp.PermsMask64 = (ulong)(long)val.BasePermissions;
			m_cp.PageMask64 = (ulong)(long)((UnsecuredLayoutsPageBase)this).Site.ApplicationRightsMask;
			bool flag = SPUtility.IsLockedRoleDefinition(val);
			bool flag2 = ((UnsecuredLayoutsPageBase)this).Web.HasUniqueRoleDefinitions && ((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)33554432);
			bool enabled = flag2 && !flag;
			m_cp.DisableControl = !flag2 || flag;
			btnSubmit.Enabled = enabled;
			name.Enabled = enabled;
			description.Enabled = enabled;
			((Control)(object)ButtonSection).Visible = flag2;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		string text = " var oldname_id = '" + old_name.ClientID + "';";
		SPPageContentManager.RegisterStartupScript((Page)(object)this, typeof(EditRole), "oldnameid", text);
	}

	public void BtnSubmit_Click(object sender, EventArgs e)
	{
		ULS.SendTraceTag(3549271u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "EditRole.BtnSubmit_Click: start");
		ulong rolePermMaskFromForm = base.RolePermMaskFromForm;
		SPRoleDefinition val = ((UnsecuredLayoutsPageBase)this).Web.RoleDefinitions[old_name.Value];
		val.Name = name.Text;
		val.Description = description.Text;
		val.BasePermissions = (SPBasePermissions)rolePermMaskFromForm;
		val.Update();
		ULS.SendTraceTag(3549272u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "EditRole.BtnSubmit_Click: success");
		SPUtility.Redirect("role.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
	}
}
