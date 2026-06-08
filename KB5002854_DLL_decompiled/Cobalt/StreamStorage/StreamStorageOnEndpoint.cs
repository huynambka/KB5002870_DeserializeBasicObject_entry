namespace Cobalt.StreamStorage;

public class StreamStorageOnEndpoint : StreamStorageOnEndpointBase
{
	private readonly CobaltEndpoint _endpoint;

	protected override CobaltEndpoint Endpoint => _endpoint;

	public StreamStorageOnEndpoint(CobaltEndpoint endpoint)
	{
		_endpoint = endpoint;
	}
}
