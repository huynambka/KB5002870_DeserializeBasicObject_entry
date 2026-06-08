using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InputFormConfirmButtonAtBottom : InputFormClientButtonAtBottom
{
	public string ConfirmationMessage
	{
		get
		{
			object obj = ViewState["ConfirmationMessage"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["ConfirmationMessage"] = value;
		}
	}

	public LocStringId ConfirmationMessageLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["ConfirmationMessageLocId"];
			if (obj != null)
			{
				return (LocStringId)obj;
			}
			return (LocStringId)0;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ViewState["ConfirmationMessageLocId"] = value;
			ConfirmationMessage = StringResourceManager.GetString(value);
		}
	}

	public int ConfirmationMessageLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)ConfirmationMessageLocId;
		}
		set
		{
			ConfirmationMessageLocId = (LocStringId)value;
		}
	}

	protected override void OnPreRender(EventArgs ea)
	{
		ClientOnClickScript = "if (confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ConfirmationMessage) + "')) { %POSTBACK%; } else { return false; }";
		base.OnPreRender(ea);
	}
}
