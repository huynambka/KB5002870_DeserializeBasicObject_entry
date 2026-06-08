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
public class Breadcrumb : Control
{
	public string Label
	{
		get
		{
			object obj = ViewState["Label"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["Label"] = value;
		}
	}

	public LocStringId LabelLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["LabelLocId"];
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
			ViewState["LabelLocId"] = value;
			Label = StringResourceManager.GetString(value);
		}
	}

	public int LabelLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)LabelLocId;
		}
		set
		{
			LabelLocId = (LocStringId)value;
		}
	}

	public string NavigateUrlFileName
	{
		get
		{
			object obj = ViewState["NavigateUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["NavigateUrlFileName"] = value;
			NavigateUrlFileContext = NavigateUrlFileContext;
		}
	}

	public ResourceFileContext NavigateUrlFileContext
	{
		get
		{
			object obj = ViewState["NavigateUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["NavigateUrlFileContext"] = value;
			if (NavigateUrlFileName != null && NavigateUrlFileName.Length > 0)
			{
				NavigateUrl = ResourceFilePath.GetResourceFileUrl(value, NavigateUrlFileName);
			}
			else
			{
				NavigateUrl = string.Empty;
			}
		}
	}

	public string NavigateUrl
	{
		get
		{
			object objValue = ViewState["NavigateUrl"];
			return LocControlsHelper.NavUrlGet(objValue);
		}
		set
		{
			ViewState["NavigateUrl"] = LocControlsHelper.GetValidUrl(value, fAllowScriptInUrl: false);
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		bool flag = false;
		if (!string.IsNullOrEmpty(NavigateUrl))
		{
			flag = true;
		}
		output.Write("<span>");
		if (flag)
		{
			output.Write("<a ");
			HttpEncodingUtility.HtmlUrlAttributeEncode("href", NavigateUrl, output);
			output.Write("\">");
		}
		output.Write(Label);
		if (flag)
		{
			output.Write("</a>");
		}
	}
}
