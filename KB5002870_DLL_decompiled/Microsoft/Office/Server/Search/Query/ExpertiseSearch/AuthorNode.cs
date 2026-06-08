using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Query.ExpertiseSearch;

public sealed class AuthorNode
{
	private int m_lastUpdatedDocument;

	private List<int> m_documentIds = new List<int>();

	public List<int> DocumentsIds => m_documentIds;

	public int LastUpdatedDocument
	{
		get
		{
			return m_lastUpdatedDocument;
		}
		set
		{
			m_lastUpdatedDocument = value;
			m_documentIds.Add(value);
		}
	}

	public double NodeWeight { get; set; }

	public int DocumentsAuthored { get; set; }
}
