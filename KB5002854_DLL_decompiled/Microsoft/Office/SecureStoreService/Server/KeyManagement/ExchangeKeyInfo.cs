using System;

namespace Microsoft.Office.SecureStoreService.Server.KeyManagement;

internal class ExchangeKeyInfo
{
	public struct MasterKeyInfo
	{
		public int Version;

		public byte[] Checksum;

		public byte[] IV;
	}

	private Guid serverId;

	private byte[] publicKey;

	private int exchangeKeyVersion;

	private byte[] encryptedMasterKey;

	private MasterKeyInfo masterKey;

	private DateTime storeTime;

	public Guid ServerId => serverId;

	public byte[] PublicKey => publicKey;

	public int ExchangeKeyVersion
	{
		get
		{
			return exchangeKeyVersion;
		}
		set
		{
			exchangeKeyVersion = value;
		}
	}

	public byte[] EncryptedMasterKey
	{
		get
		{
			return encryptedMasterKey;
		}
		set
		{
			encryptedMasterKey = value;
		}
	}

	public MasterKeyInfo MasterKey => masterKey;

	public DateTime StoreTime
	{
		get
		{
			return storeTime;
		}
		set
		{
			storeTime = value;
		}
	}

	public ExchangeKeyInfo(Guid serverId, byte[] publicKey, int exchangeKeyVersion, int latestKeyVersion, byte[] encryptedMasterKey, byte[] iv, byte[] checksum)
	{
		ArgumentValidator.Validate(serverId, "serverId");
		ArgumentValidator.Validate(publicKey, "publicKey");
		this.serverId = serverId;
		this.publicKey = publicKey;
		this.exchangeKeyVersion = exchangeKeyVersion;
		this.encryptedMasterKey = encryptedMasterKey;
		masterKey = default(MasterKeyInfo);
		masterKey.Checksum = checksum;
		masterKey.Version = latestKeyVersion;
		masterKey.IV = iv;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is ExchangeKeyInfo exchangeKeyInfo))
		{
			return false;
		}
		if (ServerId != exchangeKeyInfo.ServerId)
		{
			return false;
		}
		if (ExchangeKeyVersion != exchangeKeyInfo.ExchangeKeyVersion)
		{
			return false;
		}
		if (MasterKey.Version != exchangeKeyInfo.MasterKey.Version)
		{
			return false;
		}
		if (!Helper.EqualsByteArray(PublicKey, exchangeKeyInfo.PublicKey))
		{
			return false;
		}
		if (!Helper.EqualsByteArray(EncryptedMasterKey, exchangeKeyInfo.EncryptedMasterKey))
		{
			return false;
		}
		if (!Helper.EqualsByteArray(MasterKey.IV, exchangeKeyInfo.MasterKey.IV))
		{
			return false;
		}
		if (!Helper.EqualsByteArray(MasterKey.Checksum, exchangeKeyInfo.MasterKey.Checksum))
		{
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return ServerId.GetHashCode() ^ ExchangeKeyVersion.GetHashCode() ^ MasterKey.Version.GetHashCode();
	}
}
