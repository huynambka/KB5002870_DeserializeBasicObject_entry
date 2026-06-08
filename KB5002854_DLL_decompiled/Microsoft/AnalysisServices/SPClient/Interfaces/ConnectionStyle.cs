using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.SPClient.Interfaces;

[ComVisible(true)]
public enum ConnectionStyle
{
	Direct,
	ProxyStream
}
