using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This control is obsolete.  Please use Microsoft.Office.Server.Search.WebControls.PeopleRefinementWebPart instead.")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class RefineSearchResults : Control, INamingContainer
{
	private QueryId _QueryId;

	private string _SearchProperty = string.Empty;

	private string _Title = string.Empty;

	private uint _ValuesCount = 5u;

	private string _MoreOptionsText = string.Empty;

	private string _HideOptionsText = string.Empty;

	public QueryId QueryID
	{
		get
		{
			return _QueryId;
		}
		set
		{
			_QueryId = value;
		}
	}

	public string SearchProperty
	{
		get
		{
			return _SearchProperty;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				_SearchProperty = value.ToLower();
			}
		}
	}

	public string Title
	{
		get
		{
			return _Title;
		}
		set
		{
			_Title = value;
		}
	}

	public uint ValuesCount
	{
		get
		{
			return _ValuesCount;
		}
		set
		{
			_ValuesCount = value;
		}
	}

	public string MoreOptionsText
	{
		get
		{
			return _MoreOptionsText;
		}
		set
		{
			_MoreOptionsText = value;
		}
	}

	public string HideOptionsText
	{
		get
		{
			return _HideOptionsText;
		}
		set
		{
			_HideOptionsText = value;
		}
	}

	public RefineSearchResults()
	{
		_Title = WebPartPlatform.Current.GetLocResourceString(LocStringId.RefineSearchResults_Title);
		_MoreOptionsText = WebPartPlatform.Current.GetLocResourceString(LocStringId.RefineSearchResults_MoreOptions);
		_HideOptionsText = WebPartPlatform.Current.GetLocResourceString(LocStringId.RefineSearchResults_HideOptions);
	}
}
