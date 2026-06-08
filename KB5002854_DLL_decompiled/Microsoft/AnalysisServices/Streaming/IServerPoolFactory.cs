namespace Microsoft.AnalysisServices.Streaming;

internal interface IServerPoolFactory
{
	IBaseServerPool CreateServerPool();

	bool IsServerPoolCompatible(IBaseServerPool other);
}
