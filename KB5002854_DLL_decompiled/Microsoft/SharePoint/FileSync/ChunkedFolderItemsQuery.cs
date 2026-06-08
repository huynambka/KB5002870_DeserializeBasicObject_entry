using System.Text;

namespace Microsoft.SharePoint.FileSync;

internal class ChunkedFolderItemsQuery : SingleChunkQueryBase
{
	private bool m_foldersOnly;

	private SPFolder m_folder;

	private string m_camlQuery;

	public override string Query
	{
		get
		{
			if (m_camlQuery == null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (m_foldersOnly)
				{
					stringBuilder.Append("<Where><Eq><FieldRef Name='FSObjType' /><Value Type='Integer'>1</Value></Eq></Where>");
				}
				stringBuilder.Append("<OrderBy Override='TRUE'><FieldRef Name='FileDirRef' Ascending='TRUE' /><FieldRef Name='FileLeafRef' Ascending='TRUE' /></OrderBy>");
				m_camlQuery = stringBuilder.ToString();
			}
			return m_camlQuery;
		}
	}

	public override SPQuery.SPQueryOpt QueryOpt => SPQuery.SPQueryOpt.FileRef;

	public override SPFolder Folder => m_folder;

	public ChunkedFolderItemsQuery(SPFolder folder, bool foldersOnly)
	{
		m_folder = folder;
		m_foldersOnly = foldersOnly;
	}
}
