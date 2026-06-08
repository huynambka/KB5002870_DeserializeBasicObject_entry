namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

public sealed class OutSaveParams
{
	private ContextHash[] m_contextHashes;

	public ContextHash[] ContextHashes
	{
		get
		{
			return m_contextHashes;
		}
		set
		{
			m_contextHashes = value;
		}
	}
}
