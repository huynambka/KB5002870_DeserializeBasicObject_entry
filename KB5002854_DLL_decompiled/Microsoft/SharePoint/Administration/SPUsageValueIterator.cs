namespace Microsoft.SharePoint.Administration;

internal class SPUsageValueIterator
{
	private int m_Position;

	private object[] m_Values;

	public SPUsageValueIterator(object[] value)
	{
		m_Position = 0;
		m_Values = value;
	}

	public void Skip(int count)
	{
		m_Position += count;
	}

	public T Next<T>()
	{
		return (T)m_Values[m_Position++];
	}
}
