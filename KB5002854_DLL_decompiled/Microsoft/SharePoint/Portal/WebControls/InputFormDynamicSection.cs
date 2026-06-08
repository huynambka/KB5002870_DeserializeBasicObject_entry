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
public class InputFormDynamicSection : Control
{
	public string Id
	{
		get
		{
			object obj = ViewState["Id"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["Id"] = value;
		}
	}

	public LocStringId IdLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["IdLocId"];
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
			ViewState["IdLocId"] = value;
			Id = StringResourceManager.GetString(value);
		}
	}

	public int IdLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)IdLocId;
		}
		set
		{
			IdLocId = (LocStringId)value;
		}
	}

	public string Style
	{
		get
		{
			object obj = ViewState["Style"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["Style"] = value;
		}
	}

	public LocStringId StyleLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["StyleLocId"];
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
			ViewState["StyleLocId"] = value;
			Style = StringResourceManager.GetString(value);
		}
	}

	public int StyleLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)StyleLocId;
		}
		set
		{
			StyleLocId = (LocStringId)value;
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		output.Write("<tr width='100%'><td class='ms-authoringcontrols' width='100%' colspan='2'><span");
		HttpEncodingUtility.HtmlAttributeEncode("id", Id, output);
		if (Style != null)
		{
			HttpEncodingUtility.HtmlAttributeEncode("style", Style, output);
		}
		output.Write("><table cellspacing='0' cellpadding='0' border='0' width='100%' class='ms-authoringcontrols'>");
		base.Render(output);
		output.Write("</table></span></td></tr>");
	}
}
