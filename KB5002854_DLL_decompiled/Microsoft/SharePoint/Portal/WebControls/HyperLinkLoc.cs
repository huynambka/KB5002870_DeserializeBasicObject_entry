using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class HyperLinkLoc : HyperLink
{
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
			Text = StringResourceManager.GetString(value);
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

	public LocStringId AccessKeyLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["AccessKeyLocId"];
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
			ViewState["AccessKeyLocId"] = value;
			AccessKey = StringResourceManager.GetString(value);
		}
	}

	public int AccessKeyLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)AccessKeyLocId;
		}
		set
		{
			AccessKeyLocId = (LocStringId)value;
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

	public string ImageUrlFileName
	{
		get
		{
			object obj = ViewState["ImageUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["ImageUrlFileName"] = value;
			ImageUrlFileContext = ImageUrlFileContext;
		}
	}

	public ResourceFileContext ImageUrlFileContext
	{
		get
		{
			object obj = ViewState["ImageUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["ImageUrlFileContext"] = value;
			if (ImageUrlFileName != null && ImageUrlFileName.Length > 0)
			{
				ImageUrl = ResourceFilePath.GetResourceFileUrl(value, ImageUrlFileName);
			}
			else
			{
				ImageUrl = string.Empty;
			}
		}
	}

	public bool AllowScriptInUrl
	{
		get
		{
			object obj = ViewState["AllowScriptInUrl"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["AllowScriptInUrl"] = value;
		}
	}

	public string ClientOnClickScript
	{
		get
		{
			object obj = ViewState["ClientOnClickScript"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["ClientOnClickScript"] = value;
		}
	}

	public new string NavigateUrl
	{
		get
		{
			object objValue = ViewState["NavigateUrl"];
			return LocControlsHelper.NavUrlGet(objValue);
		}
		set
		{
			ViewState["NavigateUrl"] = LocControlsHelper.GetValidUrl(value, AllowScriptInUrl);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		if (ClientOnClickScript != null && ClientOnClickScript.Length > 0)
		{
			base.Attributes.Add("onclick", ClientOnClickScript);
		}
		base.OnLoad(e);
	}

	protected override void RenderContents(HtmlTextWriter writer)
	{
		if ((ImageUrl != null && ImageUrl.Length > 0) || HasControls())
		{
			base.RenderContents(writer);
		}
		else
		{
			SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(Text, (TextWriter)writer);
		}
	}
}
