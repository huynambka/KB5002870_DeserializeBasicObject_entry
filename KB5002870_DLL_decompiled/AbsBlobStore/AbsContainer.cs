using System;
using System.Globalization;
using AbsBlobStore.SerializationElements;

namespace AbsBlobStore;

public class AbsContainer : IEquatable<AbsContainer>
{
	private DateTime? _readExpiration;

	private string _readCred;

	private DateTime? _writeExpiration;

	private string _writeCred;

	private DateTime? _listExpiration;

	private string _listCred;

	private DateTime? _deleteExpiration;

	private string _deleteCred;

	private readonly bool _usingSecondaryKey;

	private object _logObject;

	public Uri Uri { get; private set; }

	public DateTime ReadExpiration => GetExpiration(ref _readExpiration, ReadCred);

	internal string PrimaryReadCred { get; private set; }

	internal string SecondaryReadCred { get; private set; }

	public string ReadCred => GetLongerExpiryCred(ref _readCred, PrimaryReadCred, SecondaryReadCred);

	public DateTime WriteExpiration => GetExpiration(ref _writeExpiration, WriteCred);

	internal string PrimaryWriteCred { get; private set; }

	internal string SecondaryWriteCred { get; private set; }

	public string WriteCred => GetLongerExpiryCred(ref _writeCred, PrimaryWriteCred, SecondaryWriteCred);

	public DateTime ListExpiration => GetExpiration(ref _listExpiration, ListCred);

	internal string PrimaryListCred { get; private set; }

	internal string SecondaryListCred { get; private set; }

	public string ListCred => GetLongerExpiryCred(ref _listCred, PrimaryListCred, SecondaryListCred);

	public DateTime DeleteExpiration => GetExpiration(ref _deleteExpiration, DeleteCred);

	internal string PrimaryDeleteCred { get; private set; }

	internal string SecondaryDeleteCred { get; private set; }

	public string DeleteCred => GetLongerExpiryCred(ref _deleteCred, PrimaryDeleteCred, SecondaryDeleteCred);

	public bool UsingSecondaryKeyForSas => _usingSecondaryKey;

	internal object LogObject => _logObject ?? (_logObject = new
	{
		Container = Uri.ForLog(),
		ReadSASExpirations = new
		{
			Cred1 = Utils.GetSasExpiration(PrimaryReadCred),
			Cred2 = Utils.GetSasExpiration(SecondaryReadCred)
		},
		WriteSASExpirations = new
		{
			Cred1 = Utils.GetSasExpiration(PrimaryWriteCred),
			Cred2 = Utils.GetSasExpiration(SecondaryWriteCred)
		}
	});

	public AbsContainer(Uri uri, string primaryReadCredential, string secondaryReadCredential)
		: this(uri, primaryReadCredential, secondaryReadCredential, null, null, null, null, null, null)
	{
	}

	public AbsContainer(Uri uri, string primaryReadCredential, string secondaryReadCredential, string primaryWriteCredential, string secondaryWriteCredential)
		: this(uri, primaryReadCredential, secondaryReadCredential, primaryWriteCredential, secondaryWriteCredential, null, null, null, null)
	{
	}

	public AbsContainer(Uri uri, string primaryReadCredential, string secondaryReadCredential, string primaryWriteCredential, string secondaryWriteCredential, string primaryListCredential, string secondaryListCredential, string primaryDeleteCredential, string secondaryDeleteCredential)
	{
		Uri = uri;
		if (string.IsNullOrWhiteSpace(primaryReadCredential))
		{
			throw new ArgumentNullException("primaryReadCredential");
		}
		if (string.IsNullOrWhiteSpace(secondaryReadCredential))
		{
			throw new ArgumentNullException("secondaryReadCredential");
		}
		PrimaryReadCred = primaryReadCredential;
		SecondaryReadCred = secondaryReadCredential;
		ValidateCreds(primaryWriteCredential, secondaryWriteCredential, "Write");
		PrimaryWriteCred = primaryWriteCredential;
		SecondaryWriteCred = secondaryWriteCredential;
		ValidateCreds(primaryListCredential, secondaryListCredential, "List");
		PrimaryListCred = primaryListCredential;
		SecondaryListCred = secondaryListCredential;
		ValidateCreds(primaryDeleteCredential, secondaryDeleteCredential, "Delete");
		PrimaryDeleteCred = primaryDeleteCredential;
		SecondaryDeleteCred = secondaryDeleteCredential;
		bool flag = ReadCred == SecondaryReadCred;
		bool? flag2 = ((primaryWriteCredential == null) ? ((bool?)null) : new bool?(WriteCred == SecondaryWriteCred));
		bool? flag3 = ((primaryListCredential == null) ? ((bool?)null) : new bool?(ListCred == SecondaryListCred));
		bool? flag4 = ((primaryDeleteCredential == null) ? ((bool?)null) : new bool?(DeleteCred == SecondaryDeleteCred));
		if (flag && (!flag2.HasValue || flag2.Value) && (!flag3.HasValue || flag3.Value) && (!flag4.HasValue || flag4.Value))
		{
			_usingSecondaryKey = true;
			return;
		}
		if (!flag && (!flag2.HasValue || !flag2.Value) && (!flag3.HasValue || !flag3.Value) && (!flag4.HasValue || !flag4.Value))
		{
			_usingSecondaryKey = false;
			return;
		}
		throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "All credentials should have either PrimaryCred or SecondaryCred as longer expiry.\r\n                                [PrimaryRead={0}] [SecondaryRead={1}]\r\n                                [PrimaryWrite={2}] [SecondaryWrite={3}]\r\n                                [PrimaryList={4}] [SecondaryList={5}]\r\n                                [PrimaryDelete={6}] [SecondaryDelete={7}]", Utils.GetSasExpiration(PrimaryReadCred), Utils.GetSasExpiration(SecondaryReadCred), (PrimaryWriteCred == null) ? DateTime.MinValue : Utils.GetSasExpiration(PrimaryWriteCred), (SecondaryWriteCred == null) ? DateTime.MinValue : Utils.GetSasExpiration(SecondaryWriteCred), (PrimaryListCred == null) ? DateTime.MinValue : Utils.GetSasExpiration(PrimaryListCred), (SecondaryListCred == null) ? DateTime.MinValue : Utils.GetSasExpiration(SecondaryListCred), (PrimaryDeleteCred == null) ? DateTime.MinValue : Utils.GetSasExpiration(PrimaryDeleteCred), (SecondaryDeleteCred == null) ? DateTime.MinValue : Utils.GetSasExpiration(SecondaryDeleteCred)));
	}

	public AbsContainer GetReadWriteOnlyContainer()
	{
		return new AbsContainer(Uri, PrimaryReadCred, SecondaryReadCred, PrimaryWriteCred, SecondaryWriteCred);
	}

	private static string GetLongerExpiryCred(ref string cachedCred, string primaryCred, string secondaryCred)
	{
		if (cachedCred == null && !string.IsNullOrWhiteSpace(primaryCred) && !string.IsNullOrWhiteSpace(secondaryCred))
		{
			cachedCred = Utils.GetLongestExpiringSas(new Tuple<string, string>(primaryCred, secondaryCred));
		}
		return cachedCred;
	}

	private static DateTime GetExpiration(ref DateTime? cachedExpiration, string cred)
	{
		if (!cachedExpiration.HasValue)
		{
			if (string.IsNullOrWhiteSpace(cred))
			{
				cachedExpiration = DateTime.MinValue;
			}
			else
			{
				cachedExpiration = Utils.GetSasExpiration(cred);
			}
		}
		return cachedExpiration.Value;
	}

	private void ValidateCreds(string primaryCredential, string secondaryCredential, string operation)
	{
		if (string.IsNullOrWhiteSpace(primaryCredential) && !string.IsNullOrWhiteSpace(secondaryCredential))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "No primaryCredential for [Operation={0}] was provided", new object[1] { operation }), "primaryCredential");
		}
		if (!string.IsNullOrWhiteSpace(primaryCredential) && string.IsNullOrWhiteSpace(secondaryCredential))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "No secondaryCredential for [Operation={0}] was provided", new object[1] { operation }), "secondaryCredential");
		}
	}

	internal static AbsContainer Deserialize(AbsContainerElement element)
	{
		return new AbsContainer(new Uri(element.Uri), string.IsNullOrWhiteSpace(element.PrimaryReadCred) ? null : element.PrimaryReadCred, string.IsNullOrWhiteSpace(element.SecondaryReadCred) ? null : element.SecondaryReadCred, string.IsNullOrWhiteSpace(element.PrimaryWriteCred) ? null : element.PrimaryWriteCred, string.IsNullOrWhiteSpace(element.SecondaryWriteCred) ? null : element.SecondaryWriteCred, string.IsNullOrWhiteSpace(element.PrimaryListCred) ? null : element.PrimaryListCred, string.IsNullOrWhiteSpace(element.SecondaryListCred) ? null : element.SecondaryListCred, string.IsNullOrWhiteSpace(element.PrimaryDeleteCred) ? null : element.PrimaryDeleteCred, string.IsNullOrWhiteSpace(element.SecondaryDeleteCred) ? null : element.SecondaryDeleteCred);
	}

	internal void Serialize(SerializationWriter writer)
	{
		writer.Write(new AbsContainerElement
		{
			Uri = Uri.AbsoluteUri,
			PrimaryReadCred = PrimaryReadCred,
			SecondaryReadCred = SecondaryReadCred,
			PrimaryWriteCred = PrimaryWriteCred,
			SecondaryWriteCred = SecondaryWriteCred,
			PrimaryListCred = PrimaryListCred,
			SecondaryListCred = SecondaryListCred,
			PrimaryDeleteCred = PrimaryDeleteCred,
			SecondaryDeleteCred = SecondaryDeleteCred
		});
	}

	public bool Equals(AbsContainer other)
	{
		if (other != null && Uri == other.Uri && PrimaryReadCred == other.PrimaryReadCred && SecondaryReadCred == other.SecondaryReadCred && PrimaryWriteCred == other.PrimaryWriteCred && SecondaryWriteCred == other.SecondaryWriteCred && PrimaryListCred == other.PrimaryListCred && SecondaryListCred == other.SecondaryListCred && PrimaryDeleteCred == other.PrimaryDeleteCred)
		{
			return SecondaryDeleteCred == other.SecondaryDeleteCred;
		}
		return false;
	}
}
