using System;
using AbsBlobStore.SerializationElements;

namespace AbsBlobStore;

public class AbsStorageAccountCred : IEquatable<AbsStorageAccountCred>
{
	public Uri AccountUri { get; private set; }

	public string PrimarySAS { get; private set; }

	public string SecondarySAS { get; private set; }

	public string LongerExpirySAS { get; private set; }

	public DateTime Expiry { get; private set; }

	public bool IsUsingSecondaryKey { get; private set; }

	public AbsStorageAccountCred(Uri accountUri, string primarySAS, string secondarySAS)
	{
		if (accountUri == null)
		{
			throw new ArgumentNullException("accountUri");
		}
		if (string.IsNullOrWhiteSpace(primarySAS))
		{
			throw new ArgumentNullException("primarySAS");
		}
		if (string.IsNullOrWhiteSpace(secondarySAS))
		{
			throw new ArgumentNullException("secondarySAS");
		}
		AccountUri = accountUri;
		PrimarySAS = primarySAS.TrimStart('?');
		SecondarySAS = secondarySAS.TrimStart('?');
		DateTime sasExpiration = Utils.GetSasExpiration(PrimarySAS);
		DateTime sasExpiration2 = Utils.GetSasExpiration(SecondarySAS);
		if (sasExpiration > sasExpiration2)
		{
			Expiry = sasExpiration;
			LongerExpirySAS = PrimarySAS;
			IsUsingSecondaryKey = false;
		}
		else
		{
			Expiry = sasExpiration2;
			LongerExpirySAS = SecondarySAS;
			IsUsingSecondaryKey = true;
		}
	}

	public AbsStorageAccountCred(Uri primarySASUri, Uri secondarySASUri)
		: this(new Uri(primarySASUri.GetLeftPart(UriPartial.Path)), primarySASUri.Query, secondarySASUri.Query)
	{
	}

	public Uri GetSasUri(string containerName)
	{
		if (Expiry < DateTime.UtcNow)
		{
			return null;
		}
		UriBuilder uriBuilder = new UriBuilder(AccountUri);
		uriBuilder.Path = containerName;
		uriBuilder.Query = LongerExpirySAS;
		return uriBuilder.Uri;
	}

	internal static AbsStorageAccountCred Deserialize(AbsStorageAccountCredElement element)
	{
		return new AbsStorageAccountCred(new Uri(element.AccountUri), element.PrimarySAS, element.SecondarySAS);
	}

	internal void Serialize(SerializationWriter writer)
	{
		writer.Write(new AbsStorageAccountCredElement
		{
			AccountUri = AccountUri.AbsoluteUri,
			PrimarySAS = PrimarySAS,
			SecondarySAS = SecondarySAS
		});
	}

	public bool Equals(AbsStorageAccountCred other)
	{
		if (other != null)
		{
			return AccountUri.AbsoluteUri == other.AccountUri.AbsoluteUri;
		}
		return false;
	}
}
