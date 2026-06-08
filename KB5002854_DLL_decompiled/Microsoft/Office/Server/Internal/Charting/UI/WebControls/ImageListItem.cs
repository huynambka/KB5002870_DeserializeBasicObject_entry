using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ImageListItem
{
	private string _Text;

	private string _Value;

	private string _ImageUrl;

	private bool _Selected;

	private string _ParentValue;

	internal ImageListItemCollection _Children;

	public string Text
	{
		get
		{
			return _Text;
		}
		set
		{
			_Text = value;
		}
	}

	public string Value
	{
		get
		{
			return _Value;
		}
		set
		{
			_Value = value;
		}
	}

	public string ImageUrl
	{
		get
		{
			return _ImageUrl;
		}
		set
		{
			_ImageUrl = value;
		}
	}

	public bool Selected
	{
		get
		{
			return _Selected;
		}
		set
		{
			_Selected = value;
		}
	}

	public string ParentValue
	{
		get
		{
			return _ParentValue;
		}
		set
		{
			_ParentValue = value;
		}
	}

	public ImageListItem()
	{
	}

	public ImageListItem(string text)
	{
		_Text = text;
		_Value = text;
	}

	public ImageListItem(string text, string imageUrl)
	{
		_Text = text;
		_Value = text;
		_ImageUrl = imageUrl;
	}

	public ImageListItem(string text, string value, string imageUrl)
	{
		_Text = text;
		_Value = value;
		_ImageUrl = imageUrl;
	}

	public ImageListItem(string text, string value, string imageUrl, string parentValue)
	{
		_Text = text;
		_Value = value;
		_ImageUrl = imageUrl;
		_ParentValue = parentValue;
	}
}
