namespace Microsoft.Office.Project.Reporting.ReportingDataClasses;

internal class DBRevision
{
	private int m_revisionRank;

	private int m_summaryRevisionCounter;

	private int m_revisionCounter;

	public int RevisionRank => m_revisionRank;

	public int RevisionCounter => m_revisionCounter;

	public int SummaryRevisionCounter => m_summaryRevisionCounter;

	public DBRevision(int revisionRank, int revisionCounter, int summaryRevisionCounter)
	{
		m_revisionRank = revisionRank;
		m_revisionCounter = revisionCounter;
		m_summaryRevisionCounter = summaryRevisionCounter;
	}

	public override string ToString()
	{
		return "Rank=" + m_revisionRank + ", Counter=" + m_revisionCounter + ", SummaryCounter=" + m_summaryRevisionCounter;
	}
}
