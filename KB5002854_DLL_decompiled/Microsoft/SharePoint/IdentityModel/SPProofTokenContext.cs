using System;
using System.Globalization;
using System.IdentityModel.Tokens;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.IdentityModel;

internal sealed class SPProofTokenContext
{
	private string _rawTimestamp;

	public DateTime Timestamp { get; private set; }

	public X509Certificate2 SigningCertificate { get; private set; }

	private string RawTimestamp
	{
		get
		{
			return _rawTimestamp;
		}
		set
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new FormatException("");
			}
			_rawTimestamp = value;
			Timestamp = DateTime.FromFileTimeUtc(long.Parse(_rawTimestamp, CultureInfo.InvariantCulture));
		}
	}

	private string Signature { get; set; }

	public static SPProofTokenContext FromRawToken(string proofToken, string encodedThumbprint)
	{
		if (string.IsNullOrWhiteSpace(proofToken))
		{
			throw new ArgumentException(null, "proofToken");
		}
		SPProofTokenContext result = new SPProofTokenContext();
		FillProofToken(proofToken, ref result);
		FillSigningCertificate(encodedThumbprint, ref result);
		return result;
	}

	public bool TryVerifySignature()
	{
		if (SigningCertificate.PublicKey == null || SigningCertificate.PublicKey.Key == null)
		{
			throw new InvalidOperationException("certificate");
		}
		if (!(SigningCertificate.PublicKey.Key is RSACryptoServiceProvider rSACryptoServiceProvider))
		{
			ULS.SendTraceTag(1319201u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "SPProofToken: Caller is using an unsupported asymmetric signging algorithm. AlgorithmType:{0}", new object[1] { SigningCertificate.PublicKey.Key.GetType().ToString() });
			throw new SecurityTokenException("Unsupported asymmetric signing algorithm.");
		}
		bool flag = false;
		using HashAlgorithm halg = SHA256.Create();
		return rSACryptoServiceProvider.VerifyData(Encoding.UTF8.GetBytes(RawTimestamp), halg, Convert.FromBase64String(Signature));
	}

	private static void FillSigningCertificate(string encodedThumbprint, ref SPProofTokenContext result)
	{
		if (string.IsNullOrWhiteSpace(encodedThumbprint))
		{
			throw new ArgumentException(null, "encodedThumbprint");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		byte[] array = Convert.FromBase64String(encodedThumbprint);
		SecurityKeyIdentifierClause keyIdentifierClause = new X509ThumbprintKeyIdentifierClause(array);
		if (!new SPIssuerTokenResolver().TryResolveToken(keyIdentifierClause, out var token))
		{
			ULS.SendTraceTag(1319202u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "SPProofToken: Proof key isn't recognized as a trusted key. Input:{0}", new object[1] { Convert.ToBase64String(array) });
			throw new InvalidOperationException();
		}
		if (!(token is X509SecurityToken x509SecurityToken))
		{
			ULS.SendTraceTag(1319203u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "SPProofToken: Signature isn't an X509 Security Token. Type:{0}", new object[1] { token.GetType().ToString() });
			throw new InvalidOperationException();
		}
		result.SigningCertificate = x509SecurityToken.Certificate;
	}

	private static void FillProofToken(string proofToken, ref SPProofTokenContext result)
	{
		if (string.IsNullOrWhiteSpace(proofToken))
		{
			throw new ArgumentException(null, "proofToken");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		string[] array = proofToken.Split(new char[1] { '.' }, StringSplitOptions.RemoveEmptyEntries);
		if (2 != array.Length)
		{
			ULS.SendTraceTag(1319232u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "SPProofToken: Proof token isn't in the right format. Input:{0}", new object[1] { proofToken });
			throw new FormatException("");
		}
		string text = array[0];
		string signature = array[1];
		if (!long.TryParse(text, out var result2))
		{
			ULS.SendTraceTag(1319233u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "SPProofToken: Proof token file time isn't in the right format. Input:{0}", new object[1] { text });
			throw new FormatException("");
		}
		DateTime dateTime = DateTime.FromFileTimeUtc(result2);
		ULS.SendTraceTag(1319234u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPProofToken: Constructed a proof token with timestamp:{0}, UtcNow:{1}.", new object[2]
		{
			dateTime.ToString(),
			DateTime.UtcNow.ToString()
		});
		result.Signature = signature;
		result.RawTimestamp = text;
	}
}
