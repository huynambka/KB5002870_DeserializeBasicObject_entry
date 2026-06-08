using System;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AddRole : CBaseRole
{
	protected override void OnLoad(EventArgs e)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected I8, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		if (!((UnsecuredLayoutsPageBase)this).Web.HasUniqueRoleDefinitions)
		{
			throw new SPException(SPResource.GetString("CannotCustomizeRoleDefinitionOnInheritedWeb", new object[0]));
		}
		m_cp.PermsMask64 = 0uL;
		m_cp.PageMask64 = (ulong)(long)((UnsecuredLayoutsPageBase)this).Site.ApplicationRightsMask;
	}

	public void BtnSubmit_Click(object sender, EventArgs e)
	{
		string text = name.Text;
		string text2 = description.Text;
		ulong rolePermMaskFromForm = base.RolePermMaskFromForm;
		AddNewRole(text, text2, rolePermMaskFromForm, fRedirect: true);
	}
}
