namespace Microsoft.FileServices;

internal class ProofTokenDetails
{
	internal const int DefaultExpirationHours = 24;

	internal const int DefaultReadonlyProofTokenExpirationHours = 6;

	internal string TempAuthToken { get; set; }
}
