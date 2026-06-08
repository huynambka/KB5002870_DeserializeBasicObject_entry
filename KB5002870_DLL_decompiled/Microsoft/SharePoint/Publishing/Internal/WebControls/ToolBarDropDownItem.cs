using System.Security.Permissions;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class ToolBarDropDownItem
{
	private string id;

	private string text;

	private string description;

	private string clientonclickscript;

	private string imageUrl;

	internal string ID
	{
		get
		{
			return id;
		}
		set
		{
			id = value;
		}
	}

	internal string Description
	{
		get
		{
			return description;
		}
		set
		{
			description = value;
		}
	}

	internal string ClientOnClickScript
	{
		get
		{
			return clientonclickscript;
		}
		set
		{
			clientonclickscript = value;
		}
	}

	internal string Text
	{
		get
		{
			return text;
		}
		set
		{
			text = value;
		}
	}

	internal string ImageUrl
	{
		get
		{
			return imageUrl;
		}
		set
		{
			imageUrl = value;
		}
	}
}
