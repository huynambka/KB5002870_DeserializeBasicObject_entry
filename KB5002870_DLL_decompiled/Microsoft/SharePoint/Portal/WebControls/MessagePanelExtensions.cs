using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal static class MessagePanelExtensions
{
	public static void AddMessage(this MessagePanel _this, MessageKind kind, LocStringId stringId)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		_this.AddMessage(kind, htmlEncode: true, WCUtil.Text(htmlEncode: false, stringId), null);
	}

	public static void AddMessage(this MessagePanel _this, MessageKind kind, bool htmlEncode, LocStringId stringId)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		_this.AddMessage(kind, htmlEncode, WCUtil.Text(htmlEncode: false, stringId), null);
	}

	public static void AddMessage(this MessagePanel _this, MessageKind kind, LocStringId shortId, LocStringId longId)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		_this.AddMessage(kind, htmlEncode: true, shortId, longId);
	}

	public static void AddMessage(this MessagePanel _this, MessageKind kind, bool htmlEncode, LocStringId shortId, LocStringId longId)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		_this.AddMessage(kind, htmlEncode, WCUtil.Text(htmlEncode: false, shortId), WCUtil.Text(htmlEncode: false, longId));
	}
}
