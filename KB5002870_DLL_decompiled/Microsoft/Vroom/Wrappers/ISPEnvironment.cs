namespace Microsoft.Vroom.Wrappers;

internal interface ISPEnvironment
{
	bool IsSpo { get; }

	string SubstrateEndpointHost { get; }
}
