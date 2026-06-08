using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SiteDirectoryCategoryNode
{
	private string DisplayTitle;

	private string RenderUrl;

	private Guid NodeID;

	private Guid ParentNodeID;

	private string NodeKey;

	public string Title
	{
		get
		{
			return DisplayTitle;
		}
		set
		{
			DisplayTitle = value;
		}
	}

	public string Url
	{
		get
		{
			return RenderUrl;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value.Length > 0)
			{
				new Uri(value);
			}
			RenderUrl = value;
		}
	}

	public string ID
	{
		get
		{
			return NodeID.ToString();
		}
		set
		{
			if (value == null || value.Length <= 0)
			{
				throw new ArgumentNullException("value");
			}
			NodeID = new Guid(value);
		}
	}

	public string ParentID
	{
		get
		{
			return ParentNodeID.ToString();
		}
		set
		{
			if (value == null || value.Length <= 0)
			{
				throw new ArgumentNullException("value");
			}
			ParentNodeID = new Guid(value);
		}
	}

	public string Key
	{
		get
		{
			if (NodeKey == null || NodeKey.Length <= 0)
			{
				NodeKey = ID.ToString() + "_" + ParentID.ToString();
			}
			return NodeKey;
		}
	}

	public SiteDirectoryCategoryNode(string Title, string Url, string ID, string ParentID)
	{
		this.Title = Title;
		this.ParentID = ParentID;
		if (ParentNodeID != Guid.Empty)
		{
			this.Url = Url;
		}
		else
		{
			RenderUrl = string.Empty;
		}
		this.ID = ID;
	}
}
