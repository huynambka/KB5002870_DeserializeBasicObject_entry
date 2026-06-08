using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.ApplicationPages;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.ApplicationPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SetWhereaboutsPage : Page
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		base.OnPreInit(e);
		base.EnableViewStateMac = true;
	}

	protected override object LoadPageStateFromPersistenceMedium()
	{
		return LoadViewStateHelper.LoadViewStateOrNull(() => base.LoadPageStateFromPersistenceMedium());
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Invalid comparison between Unknown and I4
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		EnsureChildControls();
		base.OnInit(e);
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		SPUtility.EnsureAuthentication(contextWeb);
		string value = SPRequestParameterUtility.GetValue(base.Request, "Cmd", new string[1] { "SetWhereabout" }, StringComparison.Ordinal);
		Guid? value2 = SPRequestParameterUtility.GetValue<Guid?>(base.Request, "List");
		int? value3 = SPRequestParameterUtility.GetValue<int?>(base.Request, "ID");
		string value4 = SPRequestParameterUtility.GetValue<string>(base.Request, "Whereabout");
		string value5 = SPRequestParameterUtility.GetValue<string>(base.Request, "Source");
		if (!value2.HasValue)
		{
			throw new SPException("ListGone");
		}
		SPList val = contextWeb.Lists[value2.Value];
		if (val == null)
		{
			throw new SPException("ListGone");
		}
		if ((int)val.BaseTemplate != 403)
		{
			throw new SPException(SPResource.GetString("WANotWhereaboutsList", new object[0]));
		}
		SPListItem val2 = null;
		if (!value3.HasValue)
		{
			throw new SPException(SPResource.GetString("WANoUserErrorMessage", new object[0]));
		}
		try
		{
			val2 = val.GetItemById(value3.Value);
		}
		catch (ArgumentException)
		{
			throw new SPException(SPResource.GetString("WANoUserErrorMessage", new object[0]));
		}
		try
		{
			if (value == "SetWhereabout")
			{
				((SPItem)val2)["Whereabout"] = value4;
				((SPItem)val2)["From"] = null;
				((SPItem)val2)["Until"] = null;
				((SPItem)val2)["GoFromHome"] = 0;
				((SPItem)val2)["GoingHome"] = 0;
				((SPItem)val2).Update();
			}
		}
		catch (Exception)
		{
		}
		SPUtility.Redirect(value5, (SPRedirectFlags)64, Context);
	}
}
