using System.Security.Cryptography.X509Certificates;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class TokenSigner
{
	private SigningKey m_key;

	private SignatureHashAlgorithm m_hashAlgorithm;

	public byte[] CertificateThumbprint => m_key.CertificateThumbprint;

	public string DigestMethod => m_hashAlgorithm.Name;

	public TokenSigner(X509Certificate2 certificate, SignatureHashAlgorithm hashAlgorithm)
		: this(SigningKey.CreateFromCertificate(certificate), hashAlgorithm)
	{
	}

	public TokenSigner(SigningKey key, SignatureHashAlgorithm hashAlgorithm)
	{
		m_key = key;
		m_hashAlgorithm = hashAlgorithm;
	}

	public byte[] Sign(byte[] data)
	{
		return m_key.Sign(data, m_hashAlgorithm);
	}
}
