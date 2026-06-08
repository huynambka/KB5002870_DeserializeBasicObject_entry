using System;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class CopyRole : CBaseRole
{
	private string m_strRoleName;

	public string OriginalRoleName
	{
		get
		{
			if (CUtil.FValidString(m_strRoleName))
			{
				return m_strRoleName;
			}
			CUtil.GetRequiredQS((Page)(object)this, "role", out m_strRoleName);
			return m_strRoleName;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I8
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected I8, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected I8, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		if (!((UnsecuredLayoutsPageBase)this).Web.HasUniqueRoleDefinitions)
		{
			throw new SPException(SPResource.GetString("CannotCustomizeRoleDefinitionOnInheritedWeb", new object[0]));
		}
		if ((long)((UnsecuredLayoutsPageBase)this).Site.ApplicationRightsMask == 0)
		{
			throw new SPException(SPResource.GetString("GlobalPermMaskZero", new object[0]));
		}
		SPRoleDefinition val = ((UnsecuredLayoutsPageBase)this).Web.RoleDefinitions[OriginalRoleName];
		m_cp.PermsMask64 = (ulong)(long)val.BasePermissions;
		m_cp.PageMask64 = (ulong)(long)((UnsecuredLayoutsPageBase)this).Site.ApplicationRightsMask;
	}

	public void BtnSubmit_Click(object sender, EventArgs e)
	{
		ULS.SendTraceTag(3549273u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "CopyRole.BtnSubmit_Click: start");
		string text = name.Text;
		string text2 = description.Text;
		ulong rolePermMaskFromForm = base.RolePermMaskFromForm;
		AddNewRole(text, text2, rolePermMaskFromForm, fRedirect: false);
		ULS.SendTraceTag(3549274u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "CopyRole.BtnSubmit_Click: success");
		SPUtility.Redirect("role.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
	}
}
