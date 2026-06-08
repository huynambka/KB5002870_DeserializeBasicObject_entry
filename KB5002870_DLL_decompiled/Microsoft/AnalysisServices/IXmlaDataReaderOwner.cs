namespace Microsoft.AnalysisServices;

internal interface IXmlaDataReaderOwner
{
	void CloseConnection(bool endSession);
}
