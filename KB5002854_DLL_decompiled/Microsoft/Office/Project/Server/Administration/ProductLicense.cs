using System;
using System.IO;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Security.Cryptography;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Administration;

[Serializable]
internal sealed class ProductLicense : SPPersistedObject
{
	private const int TRIAL_PERIOD_IN_DAYS = 180;

	private static readonly byte[] Key = new byte[32]
	{
		39, 45, 85, 32, 137, 2, 107, 110, 182, 240,
		207, 211, 128, 129, 173, 245, 165, 106, 41, 119,
		14, 94, 101, 68, 103, 89, 106, 107, 14, 121,
		213, 133
	};

	private static readonly byte[] IV = new byte[16]
	{
		52, 53, 46, 163, 6, 113, 53, 223, 182, 233,
		26, 134, 61, 187, 250, 129
	};

	private static Func<DateTimeOffset> _getCurrentTime = GetCurrentTime;

	[Persisted]
	private string _encryptedActivationTime;

	[Persisted]
	private string _encryptedExpirationTime;

	[Persisted]
	private bool _isTrialInstalled;

	private long? _activationTime;

	private long? _expirationTime;

	internal long ExpirationTime
	{
		get
		{
			if (!_expirationTime.HasValue)
			{
				_expirationTime = DecryptToFileTime(_encryptedExpirationTime);
			}
			return _expirationTime.Value;
		}
		private set
		{
			_expirationTime = value;
			_encryptedExpirationTime = EncryptFileTime(_expirationTime.Value);
		}
	}

	internal long ActivationTime
	{
		get
		{
			if (!_activationTime.HasValue)
			{
				_activationTime = DecryptToFileTime(_encryptedActivationTime);
			}
			return _activationTime.Value;
		}
		private set
		{
			_activationTime = value;
			_encryptedActivationTime = EncryptFileTime(_activationTime.Value);
		}
	}

	internal LicenseStatus LicenseStatus
	{
		get
		{
			if (ExpirationTime == long.MaxValue)
			{
				return LicenseStatus.Active;
			}
			if (ExpirationTime == long.MinValue)
			{
				return LicenseStatus.Disabled;
			}
			long num = _getCurrentTime().ToFileTime();
			if (num < ActivationTime || num > ExpirationTime)
			{
				return LicenseStatus.Expired;
			}
			return LicenseStatus.Active;
		}
	}

	internal LicenseType Type
	{
		get
		{
			if (ExpirationTime != long.MaxValue)
			{
				if (ExpirationTime != long.MinValue)
				{
					return LicenseType.Trial;
				}
				return LicenseType.None;
			}
			return LicenseType.Full;
		}
		set
		{
			if (value == LicenseType.Trial)
			{
				if (IsTrialInstalled)
				{
					throw new InvalidOperationException(PrjAdminResourceManager.GetLocalizedString("error_TrialRetryFailure"));
				}
				IsTrialInstalled = true;
			}
			if (value != LicenseType.None)
			{
				ActivationTime = _getCurrentTime().ToFileTime();
			}
			ExpirationTime = GetExpirationTime(value);
		}
	}

	private bool IsTrialInstalled
	{
		get
		{
			return _isTrialInstalled;
		}
		set
		{
			_isTrialInstalled = value;
		}
	}

	public ProductLicense()
	{
	}

	public ProductLicense(SPPersistedObject psiService)
		: base("ProjectServer_ProductLicense", psiService)
	{
		ActivationTime = long.MinValue;
		ExpirationTime = long.MinValue;
		IsTrialInstalled = false;
	}

	internal static string EncryptFileTime(long inputFileTime)
	{
		using MemoryStream memoryStream = new MemoryStream();
		AesManaged aesManaged = new AesManaged();
		aesManaged.Padding = PaddingMode.Zeros;
		using CryptoStream cryptoStream = new CryptoStream(memoryStream, aesManaged.CreateEncryptor(Key, IV), CryptoStreamMode.Write);
		using StreamWriter streamWriter = new StreamWriter(cryptoStream);
		streamWriter.Write(inputFileTime.ToString());
		streamWriter.Flush();
		cryptoStream.FlushFinalBlock();
		byte[] value = memoryStream.ToArray();
		SoapHexBinary soapHexBinary = new SoapHexBinary(value);
		return soapHexBinary.ToString();
	}

	internal static long DecryptToFileTime(string encryptedFileTime)
	{
		SoapHexBinary soapHexBinary = SoapHexBinary.Parse(encryptedFileTime);
		using MemoryStream stream = new MemoryStream(soapHexBinary.Value);
		AesManaged aesManaged = new AesManaged();
		aesManaged.Padding = PaddingMode.Zeros;
		using CryptoStream stream2 = new CryptoStream(stream, aesManaged.CreateDecryptor(Key, IV), CryptoStreamMode.Read);
		using StreamReader streamReader = new StreamReader(stream2);
		string value = streamReader.ReadToEnd();
		return Convert.ToInt64(value);
	}

	internal static void SetDelegateForUnitTests(Func<DateTimeOffset> getCurrentTimeDelegate)
	{
		_getCurrentTime = getCurrentTimeDelegate;
	}

	private static long GetExpirationTime(LicenseType type)
	{
		long result = long.MinValue;
		switch (type)
		{
		case LicenseType.Trial:
			result = _getCurrentTime().AddDays(180.0).ToFileTime();
			break;
		case LicenseType.Full:
			result = long.MaxValue;
			break;
		case LicenseType.None:
			result = long.MinValue;
			break;
		}
		return result;
	}

	private static DateTimeOffset GetCurrentTime()
	{
		return DateTimeOffset.UtcNow;
	}
}
