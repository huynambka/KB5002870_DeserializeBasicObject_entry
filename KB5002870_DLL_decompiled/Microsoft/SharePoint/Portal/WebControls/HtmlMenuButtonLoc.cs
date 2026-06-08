using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class HtmlMenuButtonLoc : HtmlMenuButton
{
	public string DefaultURLFileName
	{
		get
		{
			object obj = ViewState["DefaultURLFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["DefaultURLFileName"] = value;
			DefaultURLFileContext = DefaultURLFileContext;
		}
	}

	public ResourceFileContext DefaultURLFileContext
	{
		get
		{
			object obj = ViewState["DefaultURLFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["DefaultURLFileContext"] = value;
			if (DefaultURLFileName != null && DefaultURLFileName.Length > 0)
			{
				base.DefaultURL = ResourceFilePath.GetResourceFileUrl(value, DefaultURLFileName);
			}
			else
			{
				base.DefaultURL = string.Empty;
			}
		}
	}

	public string ImageURLFileName
	{
		get
		{
			object obj = ViewState["ImageURLFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["ImageURLFileName"] = value;
			ImageURLFileContext = ImageURLFileContext;
		}
	}

	public ResourceFileContext ImageURLFileContext
	{
		get
		{
			object obj = ViewState["ImageURLFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["ImageURLFileContext"] = value;
			if (ImageURLFileName != null && ImageURLFileName.Length > 0)
			{
				base.ImageURL = ResourceFilePath.GetResourceFileUrl(value, ImageURLFileName);
			}
			else
			{
				base.ImageURL = string.Empty;
			}
		}
	}

	public LocStringId TextLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["TextLocId"];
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
			ViewState["TextLocId"] = value;
			base.Text = StringResourceManager.GetString(value);
		}
	}

	public int TextLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)TextLocId;
		}
		set
		{
			TextLocId = (LocStringId)value;
		}
	}
}
