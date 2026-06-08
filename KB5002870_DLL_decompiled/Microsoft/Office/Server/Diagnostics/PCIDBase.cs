namespace Microsoft.Office.Server.Diagnostics;

internal class PCIDBase
{
	private readonly uint m_id;

	public uint Id => m_id;

	public PCIDBase(uint id)
	{
		m_id = id;
	}
}
