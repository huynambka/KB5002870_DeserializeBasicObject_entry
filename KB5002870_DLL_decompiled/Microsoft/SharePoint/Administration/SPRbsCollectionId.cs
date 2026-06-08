namespace Microsoft.SharePoint.Administration;

internal struct SPRbsCollectionId
{
	private int m_id;

	internal int Id => m_id;

	internal static SPRbsCollectionId Invalid => new SPRbsCollectionId(0);

	internal bool Valid => Id != 0;

	internal SPRbsCollectionId(int id)
	{
		m_id = id;
	}
}
