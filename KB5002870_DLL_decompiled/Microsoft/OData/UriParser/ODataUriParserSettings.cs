namespace Microsoft.OData.UriParser;

public sealed class ODataUriParserSettings
{
	internal const int DefaultFilterLimit = 800;

	internal const int DefaultOrderByLimit = 800;

	internal const int DefaultSelectExpandLimit = 800;

	internal const int DefaultPathLimit = 100;

	internal const int DefaultSearchLimit = 100;

	private int filterLimit;

	private int orderByLimit;

	private int pathLimit;

	private int selectExpandLimit;

	private int maxExpandDepth;

	private int maxExpandCount;

	private int searchLimit;

	public int MaximumExpansionDepth
	{
		get
		{
			return maxExpandDepth;
		}
		set
		{
			if (value < 0)
			{
				throw new ODataException(Strings.UriParser_NegativeLimit);
			}
			maxExpandDepth = value;
		}
	}

	public int MaximumExpansionCount
	{
		get
		{
			return maxExpandCount;
		}
		set
		{
			if (value < 0)
			{
				throw new ODataException(Strings.UriParser_NegativeLimit);
			}
			maxExpandCount = value;
		}
	}

	internal int SelectExpandLimit
	{
		get
		{
			return selectExpandLimit;
		}
		set
		{
			if (value < 0)
			{
				throw new ODataException(Strings.UriParser_NegativeLimit);
			}
			selectExpandLimit = value;
		}
	}

	internal int FilterLimit
	{
		get
		{
			return filterLimit;
		}
		set
		{
			if (value < 0)
			{
				throw new ODataException(Strings.UriParser_NegativeLimit);
			}
			filterLimit = value;
		}
	}

	internal int OrderByLimit
	{
		get
		{
			return orderByLimit;
		}
		set
		{
			if (value < 0)
			{
				throw new ODataException(Strings.UriParser_NegativeLimit);
			}
			orderByLimit = value;
		}
	}

	internal int PathLimit
	{
		get
		{
			return pathLimit;
		}
		set
		{
			if (value < 0)
			{
				throw new ODataException(Strings.UriParser_NegativeLimit);
			}
			pathLimit = value;
		}
	}

	internal int SearchLimit
	{
		get
		{
			return searchLimit;
		}
		set
		{
			if (value < 0)
			{
				throw new ODataException(Strings.UriParser_NegativeLimit);
			}
			searchLimit = value;
		}
	}

	public ODataUriParserSettings()
	{
		FilterLimit = 800;
		OrderByLimit = 800;
		PathLimit = 100;
		SelectExpandLimit = 800;
		SearchLimit = 100;
		MaximumExpansionDepth = int.MaxValue;
		MaximumExpansionCount = int.MaxValue;
	}
}
