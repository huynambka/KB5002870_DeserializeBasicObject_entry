using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration;

[DataContract]
internal class SPJsonWebKeyMetadata
{
	[DataMember(Name = "kty", EmitDefaultValue = false)]
	public string KeyType { get; set; }

	[DataMember(Name = "use", EmitDefaultValue = false)]
	public string KeyUse { get; set; }

	[DataMember(Name = "alg", EmitDefaultValue = false)]
	public string Algorithm { get; set; }

	[DataMember(Name = "kid", EmitDefaultValue = false)]
	public string KeyId { get; set; }

	[DataMember(Name = "x5u", EmitDefaultValue = false)]
	public Uri X509CertificateUrl { get; set; }

	[DataMember(Name = "x5t", EmitDefaultValue = false)]
	public string X509CertificateThumbprint { get; set; }

	[DataMember(Name = "x5c", EmitDefaultValue = false)]
	public string[] X509CertificateChain { get; set; }

	public SPJsonWebKeyUse ParseKeyUse()
	{
		SPJsonWebKeyUse result = SPJsonWebKeyUse.None;
		if (string.Equals(KeyUse, "sig", StringComparison.OrdinalIgnoreCase))
		{
			result = SPJsonWebKeyUse.Signature;
		}
		else if (string.Equals(KeyUse, "enc", StringComparison.OrdinalIgnoreCase))
		{
			result = SPJsonWebKeyUse.Encryption;
		}
		return result;
	}

	public SPJsonWebKeyType ParseKeyType()
	{
		SPJsonWebKeyType result = SPJsonWebKeyType.None;
		if (string.Equals(KeyType, "EC", StringComparison.OrdinalIgnoreCase))
		{
			result = SPJsonWebKeyType.EllipticCurve;
		}
		else if (string.Equals(KeyType, "RSA", StringComparison.OrdinalIgnoreCase))
		{
			result = SPJsonWebKeyType.RSA;
		}
		else if (string.Equals(KeyType, "oct", StringComparison.OrdinalIgnoreCase))
		{
			result = SPJsonWebKeyType.OctetSequence;
		}
		return result;
	}
}
