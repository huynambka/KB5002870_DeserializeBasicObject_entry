namespace Microsoft.AnalysisServices.AdomdServer;

internal sealed class PXMGDOMEventInfo
{
	private int m_ServerEventCode;

	private string m_mpAssemblyName;

	public string AssemblyName => m_mpAssemblyName;

	public int ServerEventCode => m_ServerEventCode;

	public PXMGDOMEventInfo(int in_ServerEventCode, string in_mpAssemblyName)
	{
		m_ServerEventCode = in_ServerEventCode;
		m_mpAssemblyName = in_mpAssemblyName;
	}
}
