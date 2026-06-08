using System;

namespace Microsoft.Office.Server.Search.Extended.Administration.Internal.UI;

public struct ContextualKeyword
{
	private string _keyword;

	private string _keywordEncoded;

	private string _keywordEcmaEncoded;

	private string _synonyms;

	private string _userContexts;

	private int _featuredContent;

	private int _bestBets;

	private int _rankPromotion;

	private int _demotions;

	private DateTime _modified;

	public string Keyword
	{
		get
		{
			return _keyword;
		}
		set
		{
			_keyword = value;
		}
	}

	public string Synonyms
	{
		get
		{
			return _synonyms;
		}
		set
		{
			_synonyms = value;
		}
	}

	public int FeaturedContent
	{
		get
		{
			return _featuredContent;
		}
		set
		{
			_featuredContent = value;
		}
	}

	public int BestBets
	{
		get
		{
			return _bestBets;
		}
		set
		{
			_bestBets = value;
		}
	}

	public int RankPromotion
	{
		get
		{
			return _rankPromotion;
		}
		set
		{
			_rankPromotion = value;
		}
	}

	public int Demotions
	{
		get
		{
			return _demotions;
		}
		set
		{
			_demotions = value;
		}
	}

	public DateTime Modified
	{
		get
		{
			return _modified;
		}
		set
		{
			_modified = value;
		}
	}

	public string KeywordEncoded
	{
		get
		{
			return _keywordEncoded;
		}
		set
		{
			_keywordEncoded = value;
		}
	}

	public string KeywordEcmaEncoded
	{
		get
		{
			return _keywordEcmaEncoded;
		}
		set
		{
			_keywordEcmaEncoded = value;
		}
	}

	public string UserContexts
	{
		get
		{
			return _userContexts;
		}
		set
		{
			_userContexts = value;
		}
	}

	public object GetProperty(string propertyName)
	{
		object obj = null;
		return propertyName.ToUpperInvariant() switch
		{
			"KEYWORD" => Keyword, 
			"SYNONYMS" => Synonyms, 
			"FEATUREDCONTENT" => FeaturedContent, 
			"BESTBETS" => BestBets, 
			"RANKPROMOTION" => RankPromotion, 
			"MODIFIED" => Modified, 
			_ => null, 
		};
	}

	public ContextualKeyword(string keywordTruncated, string synonyms, int featuredContent, int bestBets, int rankPromotion, int demotions, DateTime modified, string keyword, string userContexts, string keywordEcmaEncoded)
	{
		_keyword = keywordTruncated;
		_synonyms = synonyms;
		_featuredContent = featuredContent;
		_bestBets = bestBets;
		_rankPromotion = rankPromotion;
		_demotions = demotions;
		_modified = modified;
		_keywordEncoded = keyword;
		_userContexts = userContexts;
		_keywordEcmaEncoded = keywordEcmaEncoded;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is ContextualKeyword))
		{
			return false;
		}
		return Equals((ContextualKeyword)obj);
	}

	public bool Equals(ContextualKeyword other)
	{
		if (Keyword != other.Keyword)
		{
			return false;
		}
		return Keyword == other.Keyword;
	}

	public static bool operator ==(ContextualKeyword point1, ContextualKeyword point2)
	{
		return point1.Equals(point2);
	}

	public static bool operator !=(ContextualKeyword point1, ContextualKeyword point2)
	{
		return !point1.Equals(point2);
	}
}
