namespace Microsoft.Vroom.Helpers;

public sealed class ProviderAuthenticationData
{
	public AuthenticationType AuthType { get; set; }

	public TokenData TokenData { get; set; }

	public CertificateData CertificateData { get; set; }
}
