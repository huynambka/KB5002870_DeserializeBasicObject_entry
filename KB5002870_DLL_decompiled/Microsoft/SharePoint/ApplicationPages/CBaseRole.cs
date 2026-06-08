using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public abstract class CBaseRole : WebAdminPageBase
{
	protected HtmlGenericControl spnPermissionText;

	protected TextBox name;

	protected TextBox description;

	protected InputFormCustomValidator CusValRoleNameExisted;

	protected CPerms m_cp = new CPerms();

	protected ulong RolePermMaskFromForm => SPUtility.ConvertInt32PairToULong(SPRequestParameterUtility.GetValue<int?>(((Page)(object)this).Request, "rightsmaskH32", (SPRequestParameterSource)1).Value, SPRequestParameterUtility.GetValue<int?>(((Page)(object)this).Request, "rightsmask", (SPRequestParameterSource)1).Value);

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)33554432;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		m_cp.ShowSscRight = true;
		if (!((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).HasUniqueRoleAssignments)
		{
			throw new SPException(SPResource.GetString("InheritedWeb", new object[0]));
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPRoleDefinition item in (SPBaseCollection)((UnsecuredLayoutsPageBase)this).Web.RoleDefinitions)
		{
			SPRoleDefinition val = item;
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append("\"");
			stringBuilder.Append(val.Name);
			stringBuilder.Append("\"");
		}
		SPPageContentManager.RegisterArrayDeclaration((Page)(object)this, "PermLevelNames", stringBuilder.ToString());
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	[Obsolete("Use RolePermMaskFromForm instead")]
	protected void GetRolePropertiesFromForm(ref ulong lMask)
	{
		lMask = RolePermMaskFromForm;
	}

	protected void RightsDependencyScript()
	{
		m_cp.RightsDependencyScript(((Control)(object)this).Page);
	}

	protected void AddNewRole(string strRoleName, string strRoleDesc, ulong lPermMask, bool fRedirect)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		ULS.SendTraceTag(3549269u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "CBaseRole.AddNewRole: start");
		SPRoleDefinition val = new SPRoleDefinition();
		val.Name = strRoleName;
		val.Description = strRoleDesc;
		val.BasePermissions = (SPBasePermissions)lPermMask;
		((UnsecuredLayoutsPageBase)this).Web.RoleDefinitions.Add(val);
		ULS.SendTraceTag(3549270u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "CBaseRole.AddNewRole: success");
		if (fRedirect)
		{
			SPUtility.Redirect("role.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
		}
	}
}
