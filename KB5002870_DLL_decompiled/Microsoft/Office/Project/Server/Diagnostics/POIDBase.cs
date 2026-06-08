namespace Microsoft.Office.Project.Server.Diagnostics;

internal class POIDBase
{
	private readonly uint m_id;

	public uint Id => m_id;

	public POIDBase(uint id)
	{
		m_id = id;
	}
}
