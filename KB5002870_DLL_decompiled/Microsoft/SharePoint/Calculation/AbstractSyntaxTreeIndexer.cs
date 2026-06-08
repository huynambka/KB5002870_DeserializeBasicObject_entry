namespace Microsoft.SharePoint.Calculation;

internal class AbstractSyntaxTreeIndexer : IAbstractSyntaxTreeIndexer
{
	private ulong m_index;

	internal AbstractSyntaxTreeIndexer()
	{
		m_index = 1uL;
	}

	public ulong Next()
	{
		return m_index++;
	}
}
