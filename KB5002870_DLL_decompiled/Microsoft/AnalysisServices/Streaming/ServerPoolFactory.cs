namespace Microsoft.AnalysisServices.Streaming;

internal class ServerPoolFactory<TClass, TInterface> : IServerPoolFactory where TClass : TInterface, new() where TInterface : IBaseServerPool
{
	public IBaseServerPool CreateServerPool()
	{
		return new TClass();
	}

	public bool IsServerPoolCompatible(IBaseServerPool other)
	{
		return other is TInterface;
	}
}
