using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.PWA;

internal class SiteMapValue : IComparable<SiteMapValue>
{
	private string _key;

	private string _url;

	private string _title;

	private bool _isWssNode;

	private List<SiteMapValue> _children;

	private SiteMapValue _parent;

	private bool _hidden;

	private string _customURL;

	private string _customTitle;

	private string _helpid;

	private int _order;

	private bool _builtin;

	private string _pwaServerRelativeUrl;

	public string Key
	{
		get
		{
			return _key;
		}
		set
		{
			_key = value;
		}
	}

	public Guid SiteMapUid { get; set; }

	public bool IsWssNode
	{
		get
		{
			return _isWssNode;
		}
		set
		{
			_isWssNode = value;
		}
	}

	public int Order
	{
		get
		{
			return _order;
		}
		set
		{
			_order = value;
		}
	}

	public bool IsHidden
	{
		get
		{
			return _hidden;
		}
		set
		{
			_hidden = value;
		}
	}

	public bool BuiltIn
	{
		get
		{
			return _builtin;
		}
		set
		{
			_builtin = value;
		}
	}

	public string HelpID
	{
		get
		{
			return _helpid;
		}
		set
		{
			_helpid = value;
		}
	}

	public string Url
	{
		get
		{
			return _url;
		}
		set
		{
			_url = value;
		}
	}

	public string Title
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(_customTitle))
			{
				return _customTitle;
			}
			return _title;
		}
		set
		{
			_title = value;
		}
	}

	public string CustomUrl
	{
		set
		{
			Regex regex = new Regex("://$");
			if (value != null && regex.IsMatch(PJUtility.PJUnescape(value)))
			{
				_customURL = "#";
			}
			else
			{
				_customURL = value;
			}
		}
	}

	public string CustomTitle
	{
		set
		{
			_customTitle = value;
		}
	}

	public List<SiteMapValue> Children => _children;

	public SiteMapValue Parent
	{
		get
		{
			return _parent;
		}
		set
		{
			_parent = value;
		}
	}

	public string PwaServerRelativeUrl
	{
		get
		{
			return _pwaServerRelativeUrl;
		}
		set
		{
			_pwaServerRelativeUrl = value;
		}
	}

	public SiteMapValue()
	{
		_children = new List<SiteMapValue>();
	}

	public bool ContainsChild(string key)
	{
		foreach (SiteMapValue child in Children)
		{
			if (child.Key == key)
			{
				return true;
			}
		}
		return false;
	}

	public void AddChild(SiteMapValue value)
	{
		string url = Url;
		if (url == null || url.Trim().Length == 0)
		{
			Url = value.Url;
			Key = value.Key + "#";
		}
		Children.Add(value);
		value.Parent = this;
	}

	public string ReadUrlForReturnToClient()
	{
		string empty = string.Empty;
		if (_customURL == null || _customURL.Trim().Length == 0)
		{
			if (_isWssNode)
			{
				empty = PJContext.Current.Web.Site.MakeFullUrl(_url);
			}
			else
			{
				if (string.IsNullOrWhiteSpace(_pwaServerRelativeUrl))
				{
					return string.Empty;
				}
				string text = ((_pwaServerRelativeUrl == "/") ? string.Empty : _pwaServerRelativeUrl);
				empty = SPAlternateUrl.ContextUri.GetLeftPart(UriPartial.Authority) + text + "/" + _url;
			}
		}
		else
		{
			empty = _customURL;
		}
		if (string.IsNullOrWhiteSpace(empty) && Children.Count > 0)
		{
			empty = Children[0].ReadUrlForReturnToClient();
		}
		return empty;
	}

	int IComparable<SiteMapValue>.CompareTo(SiteMapValue other)
	{
		if (_order < other.Order)
		{
			return -1;
		}
		if (_order > other.Order)
		{
			return 1;
		}
		return Title.CompareTo(other.Title);
	}
}
