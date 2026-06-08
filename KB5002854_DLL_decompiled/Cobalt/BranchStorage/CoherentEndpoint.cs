namespace Cobalt.BranchStorage;

public class CoherentEndpoint
{
	public CobaltEndpoint Endpoint { get; private set; }

	public Knowledge Knowledge { get; private set; }

	public EndpointSignature Signature { get; private set; }

	public CoherentEndpoint(CobaltEndpoint endpoint, Knowledge knowledge, EndpointSignature signature)
	{
		Endpoint = endpoint;
		Knowledge = knowledge;
		Signature = signature;
	}

	public static CoherentEndpoint CreateRequireNew(CobaltEndpoint endpoint)
	{
		return new CoherentEndpoint(endpoint, null, EndpointSignature.Empty);
	}

	public static CoherentEndpoint CreateOverwriteExisting(CoherentEndpoint coherentEndpoint)
	{
		return new CoherentEndpoint(coherentEndpoint.Endpoint, coherentEndpoint.Knowledge, null);
	}
}
