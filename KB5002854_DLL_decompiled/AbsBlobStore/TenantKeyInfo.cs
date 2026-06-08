using System;
using System.Globalization;
using System.IO;
using AbsBlobStore.SerializationElements;

namespace AbsBlobStore;

public class TenantKeyInfo : IEquatable<TenantKeyInfo>
{
	private static readonly IdNamespace IdNamespace = new IdNamespace
	{
		{
			typeof(TenantKeyInfoForRecoveryElement),
			1
		},
		{
			typeof(RecoveryKeyDataElement),
			2
		}
	};

	public Guid KeyId
	{
		get
		{
			if (EncryptedTenantKeyPrimary != null)
			{
				return EncryptedTenantKeyPrimary.KeyId;
			}
			return RecoveryKeyInfo.EncryptedTenantKeyRecovery.KeyId;
		}
	}

	public Uri CustomerPrimaryKeyUri { get; private set; }

	public Uri CustomerSecondaryKeyUri { get; private set; }

	public TenantKeyData EncryptedTenantKeyPrimary { get; private set; }

	public TenantKeyData EncryptedTenantKeySecondary { get; private set; }

	public RecoveryKeyInfo RecoveryKeyInfo { get; private set; }

	public bool HasRecoveryKey => RecoveryKeyInfo != null;

	internal RecoveredTenantKeyInfo RecoveredTenantKeyInfo { get; set; }

	public bool IsInRecovery
	{
		get
		{
			if (RecoveredTenantKeyInfo != null)
			{
				return RecoveredTenantKeyInfo is UnencryptedRecoveredTenantKey;
			}
			return false;
		}
	}

	public bool IsInOnboardingAfterRecovery
	{
		get
		{
			if (RecoveredTenantKeyInfo != null)
			{
				return RecoveredTenantKeyInfo is EncryptedRecoveredTenantKey;
			}
			return false;
		}
	}

	private TenantKeyInfo(Uri customerPrimaryKeyVaultUri, Uri customerSecondaryKeyVaultUri, RecoveryKeyInfo recoveryKeyInfo)
	{
		if (customerPrimaryKeyVaultUri == null)
		{
			throw new ArgumentNullException("customerPrimaryKeyVaultUri");
		}
		if (customerSecondaryKeyVaultUri == null)
		{
			throw new ArgumentNullException("customerSecondaryKeyVaultUri");
		}
		CustomerPrimaryKeyUri = customerPrimaryKeyVaultUri;
		CustomerSecondaryKeyUri = customerSecondaryKeyVaultUri;
		RecoveryKeyInfo = recoveryKeyInfo;
	}

	public TenantKeyInfo(Uri customerPrimaryKeyVaultUri, Uri customerSecondaryKeyVaultUri, TenantKeyData encryptedTenantKeyPrimary, TenantKeyData encryptedTenantKeySecondary, RecoveryKeyInfo recoveryKeyInfo, RecoveredTenantKeyInfo recoveredOldTenantKeyInfo)
		: this(customerPrimaryKeyVaultUri, customerSecondaryKeyVaultUri, recoveryKeyInfo)
	{
		if (encryptedTenantKeyPrimary == null || encryptedTenantKeyPrimary.KeyId == Guid.Empty || encryptedTenantKeyPrimary.KeyValue == null)
		{
			throw new ArgumentException("encryptedTenantKeyPrimary");
		}
		if (encryptedTenantKeySecondary == null || encryptedTenantKeySecondary.KeyId == Guid.Empty || encryptedTenantKeySecondary.KeyValue == null)
		{
			throw new ArgumentException("encryptedTenantKeySecondary");
		}
		if (encryptedTenantKeyPrimary.KeyId != encryptedTenantKeySecondary.KeyId)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[EncryptedTenantKeyPrimary={0}] and [EncryptedTenantKeySecondary={1}] should have same Id", new object[2] { encryptedTenantKeyPrimary.KeyId, encryptedTenantKeySecondary.KeyId }));
		}
		if (recoveryKeyInfo != null && encryptedTenantKeyPrimary.KeyId != recoveryKeyInfo.EncryptedTenantKeyRecovery.KeyId)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[EncryptedTenantKeyPrimary={0}] and [EncryptedTenantKeyRecovery={1}] should have same Id", new object[2]
			{
				encryptedTenantKeyPrimary.KeyId,
				recoveryKeyInfo.EncryptedTenantKeyRecovery.KeyId
			}));
		}
		if (recoveredOldTenantKeyInfo != null && encryptedTenantKeyPrimary.KeyId == recoveredOldTenantKeyInfo.RecoveredTenantKeyId)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[EncryptedTenantKeyPrimary={0}] and [RecoveredTenantKeyId={1}] can not have same Id", new object[2] { encryptedTenantKeyPrimary.KeyId, recoveredOldTenantKeyInfo.RecoveredTenantKeyId }));
		}
		EncryptedTenantKeyPrimary = encryptedTenantKeyPrimary;
		EncryptedTenantKeySecondary = encryptedTenantKeySecondary;
		RecoveredTenantKeyInfo = recoveredOldTenantKeyInfo;
	}

	public bool Equals(TenantKeyInfo other)
	{
		if (other != null && CustomerPrimaryKeyUri == other.CustomerPrimaryKeyUri && CustomerSecondaryKeyUri == other.CustomerSecondaryKeyUri && EncryptedTenantKeyPrimary.Equals(other.EncryptedTenantKeyPrimary))
		{
			return EncryptedTenantKeySecondary.Equals(other.EncryptedTenantKeySecondary);
		}
		return false;
	}

	public string ForLog()
	{
		return string.Format(CultureInfo.InvariantCulture, "[CustomerPrimaryKeyUri={0}] [CustomerSecondaryKeyUri={1}] [EncryptedTenantKeyId={2}] [RecoveryKeyInfo={3}] [RecoveredTenantKeyInfo={4}]", CustomerPrimaryKeyUri, CustomerSecondaryKeyUri, KeyId, (RecoveryKeyInfo == null) ? string.Empty : RecoveryKeyInfo.ForLog(), (RecoveredTenantKeyInfo == null) ? string.Empty : RecoveredTenantKeyInfo.ForLog());
	}

	internal string ForRecovery()
	{
		TenantKeyInfo tenantKeyInfo = new TenantKeyInfo(CustomerPrimaryKeyUri, CustomerSecondaryKeyUri, RecoveryKeyInfo);
		return tenantKeyInfo.Serialize();
	}

	private string Serialize()
	{
		using (new PushIdNamespace(IdNamespace))
		{
			MemoryStream memoryStream = new MemoryStream();
			SerializationWriter serializationWriter = new SerializationWriter(memoryStream);
			TenantKeyInfoForRecoveryElement tenantKeyInfoForRecoveryElement = new TenantKeyInfoForRecoveryElement();
			tenantKeyInfoForRecoveryElement.CustomerKeyPrimaryUri = CustomerPrimaryKeyUri.AbsoluteUri;
			tenantKeyInfoForRecoveryElement.CustomerKeySecondaryUri = CustomerSecondaryKeyUri.AbsoluteUri;
			TenantKeyInfoForRecoveryElement element = tenantKeyInfoForRecoveryElement;
			serializationWriter.WriteStart(element);
			SiteKeyConfig.SerializeRecoveryKeyData(serializationWriter, RecoveryKeyInfo);
			serializationWriter.WriteEnd(element);
			serializationWriter.Flush();
			memoryStream.Seek(0L, SeekOrigin.Begin);
			return Convert.ToBase64String(memoryStream.ToArray());
		}
	}

	public static TenantKeyInfo DeserializeForRecovery(string serializedBase64TenantKeyInfo)
	{
		using MemoryStream stream = new MemoryStream(Convert.FromBase64String(serializedBase64TenantKeyInfo));
		using (new PushIdNamespace(IdNamespace))
		{
			TenantKeyInfoForRecoveryElement tenantKeyInfoForRecoveryElement = Serialization.ReadElement<TenantKeyInfoForRecoveryElement>(stream, 0uL);
			Uri customerPrimaryKeyVaultUri = new Uri(tenantKeyInfoForRecoveryElement.CustomerKeyPrimaryUri);
			Uri customerSecondaryKeyVaultUri = new Uri(tenantKeyInfoForRecoveryElement.CustomerKeySecondaryUri);
			RecoveryKeyInfo recoveryKeyInfo = null;
			foreach (SerializationElement child in tenantKeyInfoForRecoveryElement.Children)
			{
				if (child is RecoveryKeyDataElement recoveryKeyDataElement)
				{
					TenantKeyData encryptedTenantKeyRecovery = SiteKeyConfig.DeserializeRecoveryKeyData(recoveryKeyDataElement);
					string recoveryKeyId = recoveryKeyDataElement.RecoveryKeyId;
					recoveryKeyInfo = new RecoveryKeyInfo(recoveryKeyId, encryptedTenantKeyRecovery);
				}
			}
			return new TenantKeyInfo(customerPrimaryKeyVaultUri, customerSecondaryKeyVaultUri, recoveryKeyInfo);
		}
	}
}
