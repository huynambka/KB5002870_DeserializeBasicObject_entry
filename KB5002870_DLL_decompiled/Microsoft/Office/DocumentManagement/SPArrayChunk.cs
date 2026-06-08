namespace Microsoft.Office.DocumentManagement;

internal class SPArrayChunk<T> where T : new()
{
	private T[] m_arr;

	private int m_length;

	public T[] ArrayChunk => m_arr;

	public int Length => m_length;

	public SPArrayChunk(T[] array, int length)
	{
		m_arr = array;
		m_length = length;
	}
}
