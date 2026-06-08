using System;
using System.Globalization;
using Microsoft.Azure.Storage;
using Microsoft.Azure.Storage.Auth;

namespace AbsBlobStore.Migration;

public class MigrationStorageAccountInfo
{
	private CloudStorageAccount _provAccount;

	private CloudStorageAccount _sasAccount;

	private byte[] _sasAccountKey;

	private byte[] _provAccountKey;

	public string SasAccountName { get; set; }

	public string ProvAccountName { get; set; }

	public AbsServiceType AzureServiceType { get; set; }

	public CloudStorageAccount ProvAccount
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected O, but got Unknown
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			if (_provAccount == null)
			{
				_provAccount = new CloudStorageAccount(new StorageCredentials(ProvAccountName, _provAccountKey), Utils.GetAzureEndpointSuffix(AzureServiceType), true);
			}
			return _provAccount;
		}
	}

	public CloudStorageAccount SasAccount
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected O, but got Unknown
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			if (_sasAccount == null)
			{
				_sasAccount = new CloudStorageAccount(new StorageCredentials(SasAccountName, _sasAccountKey), Utils.GetAzureEndpointSuffix(AzureServiceType), true);
			}
			return _sasAccount;
		}
	}

	public void SetSasAccountKeyB64(string b64EncodedStr)
	{
		_sasAccountKey = Convert.FromBase64String(b64EncodedStr);
	}

	public byte[] GetSasAccountKey()
	{
		return _sasAccountKey;
	}

	public void SetProvAccountKeyB64(string b64EncodedStr)
	{
		_provAccountKey = Convert.FromBase64String(b64EncodedStr);
	}

	public byte[] GetProvAccountKey()
	{
		return _provAccountKey;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "[SASAccountName: {0}; ProvAccountName: {1}]", new object[2] { SasAccountName, ProvAccountName });
	}
}
