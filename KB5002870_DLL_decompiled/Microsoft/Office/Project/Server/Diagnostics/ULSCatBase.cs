namespace Microsoft.Office.Project.Server.Diagnostics;

internal class ULSCatBase
{
	private uint m_id;

	private static ULSCatBase __msoulscat_Unknown;

	public uint Id => m_id;

	public static ULSCatBase msoulscat_Unknown
	{
		get
		{
			if (__msoulscat_Unknown == null)
			{
				__msoulscat_Unknown = new ULSCatBase(0u);
			}
			return __msoulscat_Unknown;
		}
	}

	public ULSCatBase(uint id)
	{
		m_id = id;
	}
}
