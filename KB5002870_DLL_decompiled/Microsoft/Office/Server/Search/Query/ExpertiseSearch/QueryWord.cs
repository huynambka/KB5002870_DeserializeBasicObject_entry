using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Server.Search.Query.ExpertiseSearch;

public sealed class QueryWord
{
	private sealed class ExpertiseParameters
	{
		public string Authors { get; private set; }

		public string Title { get; private set; }

		public string Path { get; private set; }

		public double Rank { get; private set; }

		public ExpertiseParameters(string authors, string title, string path, double rank)
		{
			Authors = authors.ToLowerInvariant().Trim();
			Title = (string.IsNullOrEmpty(title) ? null : title.ToLowerInvariant().Trim());
			Path = (string.IsNullOrEmpty(path) ? null : path.ToLowerInvariant().Trim());
			Rank = ((rank > 0.0) ? (1.0 / rank) : 0.0);
		}
	}

	private string m_queryString;

	private List<ExpertiseParameters> m_queryWordContainer;

	public string QueryString
	{
		get
		{
			return m_queryString;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				m_queryString = value.Trim().ToLower(new CultureInfo(QueryLanguage));
			}
		}
	}

	public string QueryLanguage { get; private set; }

	public bool IsSubstrateQuery { get; private set; }

	public long Start { get; private set; }

	public long End { get; private set; }

	public int Count => m_queryWordContainer.Count;

	public QueryWord(string query, long start, long end, string language, bool isSubstrateQuery)
	{
		m_queryWordContainer = new List<ExpertiseParameters>();
		QueryLanguage = language;
		QueryString = query;
		IsSubstrateQuery = isSubstrateQuery;
		Start = start;
		End = end;
	}

	public void AddItem(string authors, string title, string path, double rank)
	{
		if (!string.IsNullOrEmpty(authors))
		{
			ExpertiseParameters item = new ExpertiseParameters(authors, title, path, rank);
			m_queryWordContainer.Add(item);
		}
	}

	public IEnumerable<string> GetAuthors()
	{
		foreach (ExpertiseParameters param in m_queryWordContainer)
		{
			yield return param.Authors;
		}
	}

	public IEnumerable<string> GetTitles()
	{
		foreach (ExpertiseParameters param in m_queryWordContainer)
		{
			yield return param.Title;
		}
	}

	public IEnumerable<string> GetUrls()
	{
		foreach (ExpertiseParameters param in m_queryWordContainer)
		{
			yield return param.Path;
		}
	}

	public IEnumerable<double> GetRanks()
	{
		foreach (ExpertiseParameters param in m_queryWordContainer)
		{
			yield return param.Rank;
		}
	}

	public double GetRank(int index)
	{
		if (index < 0 || index > Count)
		{
			return 0.0;
		}
		return m_queryWordContainer[index].Rank;
	}
}
