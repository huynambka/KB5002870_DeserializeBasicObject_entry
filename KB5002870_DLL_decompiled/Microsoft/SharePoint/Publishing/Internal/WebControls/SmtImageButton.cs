using System.Security.Permissions;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class SmtImageButton : WebControl
{
	private HyperLink imageLink;

	private HyperLink golink;

	protected HyperLink ImageLink
	{
		get
		{
			if (imageLink == null)
			{
				imageLink = new HyperLink();
			}
			return imageLink;
		}
	}

	protected HyperLink GoLink
	{
		get
		{
			if (golink == null)
			{
				golink = new HyperLink();
			}
			return golink;
		}
	}

	public string NavigateUrl
	{
		get
		{
			return GoLink.NavigateUrl;
		}
		set
		{
			ImageLink.NavigateUrl = value;
			GoLink.NavigateUrl = value;
		}
	}

	public string Text
	{
		get
		{
			return GoLink.Text;
		}
		set
		{
			GoLink.Text = SPHttpUtility.HtmlEncode(value);
		}
	}

	public string ImageUrl
	{
		get
		{
			return ImageLink.ImageUrl;
		}
		set
		{
			ImageLink.ImageUrl = value;
		}
	}

	protected override void CreateChildControls()
	{
		ImageLink.ID = ID + "_Image";
		Controls.Add(ImageLink);
		GoLink.ID = ID + "_Text";
		Controls.Add(GoLink);
	}
}
