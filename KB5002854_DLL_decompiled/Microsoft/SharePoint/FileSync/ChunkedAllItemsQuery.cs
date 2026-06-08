namespace Microsoft.SharePoint.FileSync;

internal class ChunkedAllItemsQuery : SingleChunkQueryBase
{
	private bool m_parsableFilesOnly;

	public override SPQuery.SPQueryOpt QueryOpt => SPQuery.SPQueryOpt.None;

	public override string Query
	{
		get
		{
			if (!m_parsableFilesOnly)
			{
				return "<OrderBy Override='TRUE'><FieldRef Name='ID' Ascending='TRUE' /></OrderBy>";
			}
			return "<Where><Eq><FieldRef Name='_Parsable'/><Value Type='Lookup'>4</Value></Eq></Where><OrderBy Override='TRUE'><FieldRef Name='ID' Ascending='TRUE' /></OrderBy>";
		}
	}

	public ChunkedAllItemsQuery(bool parsableFilesOnly)
	{
		m_parsableFilesOnly = parsableFilesOnly;
	}
}
