using System;
using System.ComponentModel;
using System.Globalization;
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
public class CirculationConfirmPage : Page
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
		if ((int)val.BaseTemplate != 405)
		{
			throw new SPException(SPResource.GetString("CLNotCirculationList", new object[0]));
		}
		SPListItem val2 = null;
		try
		{
			val2 = val.GetItemById(value3);
		}
		catch (ArgumentException)
		{
			throw new SPException(SPResource.GetString("CLNoCirculationErrorMessage", new object[0]));
		}
		if (value == "CopyCirculation")
		{
			CopyCirculation(val, val2);
		}
		else
		{
			UpdateConfirmedField(contextWeb, val2, value);
			val2.SystemUpdate();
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

	private void UpdateConfirmedField(SPWeb spWeb, SPListItem spListItem, string stCmd)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		CirculationConfirmFields val = new CirculationConfirmFields(spListItem);
		if (stCmd == "Confirm")
		{
			val.Confirm(spWeb.CurrentUser);
		}
		else if (stCmd == "Disconfirm")
		{
			val.Disconfirm(spWeb.CurrentUser);
		}
	}

	private SPListItem CopyCirculation(SPList spList, SPListItem spListItem)
	{
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected O, but got Unknown
		int num = 255;
		SPField fieldByInternalName = ((SPItem)spListItem).Fields.GetFieldByInternalName("Title");
		SPFieldText val = (SPFieldText)(object)((fieldByInternalName is SPFieldText) ? fieldByInternalName : null);
		if (val != null)
		{
			num = val.MaxLength;
		}
		string text = ((((SPItem)spListItem)["Title"] != null) ? ((SPItem)spListItem)["Title"].ToString() : string.Empty);
		text = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("CLCopiedTitleFormat", new object[0]), new object[1] { text });
		if (text.Length > num)
		{
			text = text.Substring(0, num);
		}
		SPListItem val2 = spList.AddItem();
		((SPItem)val2)["Title"] = text;
		((SPItem)val2)["Body"] = ((SPItem)spListItem)["Body"];
		((SPItem)val2)["DueDate"] = ((SPItem)spListItem)["DueDate"];
		((SPItem)val2)["Confidential"] = ((SPItem)spListItem)["Confidential"];
		((SPItem)val2)["AllowEditing"] = ((SPItem)spListItem)["AllowEditing"];
		((SPItem)val2)["V4SendTo"] = ((SPItem)spListItem)["V4SendTo"];
		CirculationConfirmFields val3 = new CirculationConfirmFields(val2);
		((ConfirmFields)val3).ComputeFields(((SPItem)spListItem)["V4SendTo"].ToString());
		((SPItem)val2).Update();
		return val2;
	}
}
