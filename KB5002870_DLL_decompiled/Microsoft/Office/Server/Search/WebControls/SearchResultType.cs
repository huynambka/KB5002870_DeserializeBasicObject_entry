using System.Collections.Specialized;

namespace Microsoft.Office.Server.Search.WebControls;

internal class SearchResultType
{
	private string mName;

	private string mDisplayName;

	private StringCollection mProperties;

	private string mQuery;

	public string Name
	{
		get
		{
			return mName;
		}
		set
		{
			mName = value;
		}
	}

	public string DisplayName
	{
		get
		{
			return mDisplayName;
		}
		set
		{
			mDisplayName = value;
		}
	}

	public StringCollection Properties
	{
		get
		{
			return mProperties;
		}
		set
		{
			mProperties = value;
		}
	}

	public string Query
	{
		get
		{
			return mQuery;
		}
		set
		{
			mQuery = value;
		}
	}

	public SearchResultType()
	{
	}

	public SearchResultType(string ResultTypeName, string ResultTypeDisplayName, StringCollection Properties, string query)
	{
		Name = ResultTypeName;
		DisplayName = ResultTypeDisplayName;
		this.Properties = Properties;
		Query = query;
	}
}
