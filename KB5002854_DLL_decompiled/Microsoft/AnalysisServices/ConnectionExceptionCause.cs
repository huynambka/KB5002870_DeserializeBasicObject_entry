using System;

namespace Microsoft.AnalysisServices;

[Serializable]
public enum ConnectionExceptionCause
{
	Unspecified,
	IncompatibleVersion,
	AuthenticationFailed
}
