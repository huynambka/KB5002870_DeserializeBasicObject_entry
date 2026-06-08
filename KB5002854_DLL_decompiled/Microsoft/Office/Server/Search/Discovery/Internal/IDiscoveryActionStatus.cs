namespace Microsoft.Office.Server.Search.Discovery.Internal;

public interface IDiscoveryActionStatus : IDiscoveryActionCoreProperties
{
	DiscoveryStatus Status { get; set; }

	string ErrorMessage { get; set; }
}
