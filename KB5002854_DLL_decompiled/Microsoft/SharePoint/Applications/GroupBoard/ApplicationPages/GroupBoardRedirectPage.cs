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
public class GroupBoardRedirectPage : Page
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
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		EnsureChildControls();
		base.OnInit(e);
		string valueCheckType = SPRequestParameterUtility.GetValueCheckType<Guid>(base.Request, "List");
		string valueCheckType2 = SPRequestParameterUtility.GetValueCheckType<int>(base.Request, "Template");
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "ID");
		string value2 = SPRequestParameterUtility.GetValue(base.Request, "Form", new string[3] { "DisplayForm", "EditForm", "NewForm" }, StringComparison.Ordinal);
		string value3 = SPRequestParameterUtility.GetValue<string>(base.Request, "View");
		string value4 = SPRequestParameterUtility.GetValue<string>(base.Request, "Param");
		string empty = string.Empty;
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		SPList val = null;
		if (valueCheckType2 != null)
		{
			val = GetListByTemplate(contextWeb, valueCheckType2);
		}
		if (val == null && valueCheckType != null)
		{
			val = GetList(contextWeb, valueCheckType);
		}
		if (val == null)
		{
			throw new SPException("ListGone");
		}
		empty = ((value2 == null) ? GetViewUrl(contextWeb, val, value3) : (value2 switch
		{
			"DisplayForm" => GetDisplayFormUrl(contextWeb, val, value), 
			"EditForm" => GetEditFormUrl(contextWeb, val, value), 
			"NewForm" => GetNewFormUrl(contextWeb, val), 
			_ => GetDisplayFormUrl(contextWeb, val, value), 
		}));
		if (string.IsNullOrEmpty(empty))
		{
			throw new SPException(SPResource.GetString("InvalidUrl", new object[1] { empty }));
		}
		if (value4 != null)
		{
			empty = ((0 >= empty.IndexOf("?")) ? (empty + "?" + value4) : (empty + "&" + value4));
		}
		base.Response.Redirect(empty);
	}

	private SPList GetList(SPWeb spWeb, string stList)
	{
		return spWeb.Lists[new Guid(stList)];
	}

	private SPList GetListByTemplate(SPWeb spWeb, string stTemplate)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (spWeb == null || string.IsNullOrEmpty(stTemplate))
		{
			return null;
		}
		int num = Convert.ToInt32(stTemplate, CultureInfo.InvariantCulture);
		SPListTemplateType val = (SPListTemplateType)num;
		foreach (SPList item in (SPBaseCollection)spWeb.Lists)
		{
			SPList val2 = item;
			if (val2.BaseTemplate == val)
			{
				return val2;
			}
		}
		return null;
	}

	private string GetViewUrl(SPWeb spWeb, SPList spList, string stView)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		if (stView == null)
		{
			SPView defaultView = spList.DefaultView;
			return spWeb.Url + "/" + defaultView.Url;
		}
		foreach (SPView item in (SPBaseCollection)spList.Views)
		{
			SPView val = item;
			if (val.BaseViewID == stView)
			{
				return spWeb.Url + "/" + val.Url;
			}
		}
		return null;
	}

	private string GetEditFormUrl(SPWeb spWeb, SPList spList, string stID)
	{
		SPForm val = spList.Forms[(PAGETYPE)6];
		return spWeb.Url + "/" + val.Url + "?ID=" + stID;
	}

	private string GetDisplayFormUrl(SPWeb spWeb, SPList spList, string stID)
	{
		SPForm val = spList.Forms[(PAGETYPE)4];
		return spWeb.Url + "/" + val.Url + "?ID=" + stID;
	}

	private string GetNewFormUrl(SPWeb spWeb, SPList spList)
	{
		SPForm val = spList.Forms[(PAGETYPE)8];
		return spWeb.Url + "/" + val.Url;
	}
}
