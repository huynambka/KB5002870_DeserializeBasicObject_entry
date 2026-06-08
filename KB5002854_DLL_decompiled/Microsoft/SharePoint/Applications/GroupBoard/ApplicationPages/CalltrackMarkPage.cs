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
public class CalltrackMarkPage : Page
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
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Invalid comparison between Unknown and I4
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		EnsureChildControls();
		base.OnInit(e);
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		SPUtility.EnsureAuthentication(contextWeb);
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "Cmd");
		Guid value2 = SPRequestParameterUtility.GetValue<Guid?>(base.Request, "List").Value;
		int value3 = SPRequestParameterUtility.GetValue<int?>(base.Request, "ID").Value;
		string value4 = SPRequestParameterUtility.GetValue<string>(base.Request, "Source");
		SPList val = contextWeb.Lists[value2];
		if (val == null)
		{
			throw new SPException("ListGone");
		}
		if ((int)val.BaseTemplate != 404)
		{
			throw new SPException(SPResource.GetString("CTNotPhoneCallMemoList", new object[0]));
		}
		SPListItem val2 = null;
		try
		{
			val2 = val.GetItemById(value3);
		}
		catch (ArgumentException)
		{
			throw new SPException(SPResource.GetString("CTNoItemErrorMessage", new object[0]));
		}
		if (!string.IsNullOrEmpty(value))
		{
			((SPItem)val2)["Resolved"] = value == "Resolve";
			if (value == "Resolve")
			{
				((SPItem)val2)["ResolvedBy"] = contextWeb.CurrentUser;
				((SPItem)val2)["ResolvedDate"] = DateTime.Now;
			}
			else if (value == "Unresolve")
			{
				((SPItem)val2)["ResolvedBy"] = string.Empty;
				((SPItem)val2)["ResolvedDate"] = null;
			}
			((SPItem)val2).Update();
		}
		if (SPRequestParameterUtility.HasParameter(Context.Request, "IsDlg"))
		{
			Context.Response.Write("<script type='text/javascript'>window.frameElement.commitPopup();</script>");
			Context.Response.Flush();
			Context.Response.End();
		}
		else
		{
			SPUtility.Redirect(value4, (SPRedirectFlags)64, Context);
		}
	}
}
