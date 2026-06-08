using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.Query;

[ClientCallableType(Name = "PersonalResultSuggestion", ServerTypeId = "{AAFD94AF-525A-4759-8410-F571A26F04BC}", ValueObject = true)]
[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
public sealed class PersonalResultSuggestion
{
	private string _url;

	private string _title;

	private string _highlightedtitle;

	private bool _isBestBet;

	private int _clickCount;

	private DateTime _searchTime;

	internal int ClickCount => _clickCount;

	internal DateTime SearchTime => _searchTime;

	[ClientCallable]
	[DataMember]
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

	[ClientCallable]
	[DataMember]
	public string Title
	{
		get
		{
			return _title;
		}
		set
		{
			_title = value;
		}
	}

	[ClientCallable]
	[DataMember]
	public string HighlightedTitle
	{
		get
		{
			return _highlightedtitle;
		}
		set
		{
			_highlightedtitle = value;
		}
	}

	[ClientCallable]
	[DataMember]
	public bool IsBestBet
	{
		get
		{
			return _isBestBet;
		}
		set
		{
			_isBestBet = value;
		}
	}

	public PersonalResultSuggestion(string url, string title, string highlightedtitle, bool isBestBet, int clickCount, DateTime searchTime)
	{
		_url = url;
		_title = title;
		_highlightedtitle = highlightedtitle;
		_isBestBet = isBestBet;
		_clickCount = clickCount;
		_searchTime = searchTime;
	}
}
