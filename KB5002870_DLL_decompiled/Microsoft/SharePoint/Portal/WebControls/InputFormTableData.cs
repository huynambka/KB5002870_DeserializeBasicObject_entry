using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InputFormTableData : Control
{
	public string Width
	{
		get
		{
			object obj = ViewState["Width"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["Width"] = value;
		}
	}

	public LocStringId WidthLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["WidthLocId"];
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
			ViewState["WidthLocId"] = value;
			Width = StringResourceManager.GetString(value);
		}
	}

	public int WidthLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)WidthLocId;
		}
		set
		{
			WidthLocId = (LocStringId)value;
		}
	}

	public string ColSpan
	{
		get
		{
			object obj = ViewState["ColSpan"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["ColSpan"] = value;
		}
	}

	public LocStringId ColSpanLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["ColSpanLocId"];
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
			ViewState["ColSpanLocId"] = value;
			ColSpan = StringResourceManager.GetString(value);
		}
	}

	public int ColSpanLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)ColSpanLocId;
		}
		set
		{
			ColSpanLocId = (LocStringId)value;
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		output.Write("<td class='ms-authoringcontrols'");
		if (ColSpan != null)
		{
			HttpEncodingUtility.HtmlAttributeEncode("colspan", ColSpan, output);
		}
		if (Width != null)
		{
			HttpEncodingUtility.HtmlAttributeEncode("width", Width, output);
		}
		output.Write("><table cellspacing='0' cellpadding='0' border='0' class='ms-authoringcontrols'");
		if (Width != null)
		{
			HttpEncodingUtility.HtmlAttributeEncode("width", Width, output);
		}
		output.Write(">");
		base.Render(output);
		output.Write("</table></td>");
	}
}
