using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using Microsoft.Azure.Storage;
using Microsoft.Azure.Storage.Auth;
using Microsoft.Azure.Storage.Blob;
using Microsoft.Azure.Storage.Queue;
using Microsoft.Internal.Diagnostics;

namespace AbsBlobStore;

public static class Utils
{
	public const ulong MaxStorageAccountCapacity = 527765581332480uL;

	public const string TestBlobPartition = "F1D688BA-DC0C-4B2B-A801-D5530CB6F0E7";

	public const string TestBlobId = "F1D688BA-DC0C-4B2B-A801-D5530CB6F0E7";

	public const string TestBlobLocation = "F1D688BA-DC0C-4B2B-A801-D5530CB6F0E7/F1D688BA-DC0C-4B2B-A801-D5530CB6F0E7";

	public const string TestBlobMD5 = "z1A2s9Rd/US7zb+JM9ZSTw==";

	public const string FastWriteQueueNamePrefix = "br";

	public const string FastWriteQueueName = "br01";

	internal const int AlternateCredsExpiryDaysThreshold = 10;

	private const string SignatureQueryField = "sig=";

	public const string ConfigLocatorRegValueName = "AzureBlobRuntimeConfigLocatorEx";

	public static readonly Guid KillSwitchBlobCacheMetrics;

	private static readonly Dictionary<string, AbsServiceType> AzureEndpointAbsServiceMapping;

	private static readonly Dictionary<AbsServiceType, string> AbsServiceAzureEndpointMapping;

	public static readonly ReadOnlyCollection<string> SupportedAzureEndpoints;

	private static readonly Dictionary<AbsServiceType, string> AbsServiceAzureVaultEndpointMapping;

	private static readonly Regex KeyVaultNameRegex;

	private static readonly Regex KeyVaultKeyNameRegex;

	private static readonly char[] InvalidSignatureChars;

	static Utils()
	{
		KillSwitchBlobCacheMetrics = new Guid("A90E44B3-9D97-4553-BAA2-B86CBD5DB358");
		KeyVaultNameRegex = new Regex("^[a-zA-Z0-9-]{3,24}$");
		KeyVaultKeyNameRegex = new Regex("^[a-zA-Z0-9-]{1,127}$");
		InvalidSignatureChars = new char[3] { '/', '+', '=' };
		AzureEndpointAbsServiceMapping = new Dictionary<string, AbsServiceType>
		{
			{
				"CORE.WINDOWS.NET",
				AbsServiceType.PublicService
			},
			{
				"CORE.USGOVCLOUDAPI.NET",
				AbsServiceType.UsGovernmentService
			},
			{
				"CORE.CHINACLOUDAPI.CN",
				AbsServiceType.ChinaService
			},
			{
				"CORE.CLOUDAPI.DE",
				AbsServiceType.GermanyService
			}
		};
		SupportedAzureEndpoints = new ReadOnlyCollection<string>(AzureEndpointAbsServiceMapping.Keys.ToList());
		AbsServiceAzureEndpointMapping = AzureEndpointAbsServiceMapping.ToDictionary((KeyValuePair<string, AbsServiceType> kp) => kp.Value, (KeyValuePair<string, AbsServiceType> kp) => kp.Key);
		AbsServiceAzureEndpointMapping.Add(AbsServiceType.Dogfood, "CORE.WINDOWS.NET");
		AbsServiceAzureVaultEndpointMapping = new Dictionary<AbsServiceType, string>
		{
			{
				AbsServiceType.PublicService,
				"vault.azure.net"
			},
			{
				AbsServiceType.UsGovernmentService,
				"vault.usgovcloudapi.net"
			},
			{
				AbsServiceType.ChinaService,
				"vault.azure.cn"
			},
			{
				AbsServiceType.GermanyService,
				"vault.microsoftazure.de"
			},
			{
				AbsServiceType.Dogfood,
				"vault-int.azure-int.net"
			}
		};
	}

	internal static Log.Level GetLogLevelForError(ErrorCodes errorCode)
	{
		if (errorCode != ErrorCodes.OperationCancelled)
		{
			return Log.Level.Warning;
		}
		return Log.Level.Verbose;
	}

	internal static BlobContainer CreateBlobContainer(int index, AbsContainer container, ContainerGroupMemberType containerType)
	{
		return new AbsBlobContainer(container.Uri, container.ReadCred, container.WriteCred, index, containerType);
	}

	public static bool IsOffPeakTime(DateTimeOffset now, TimeSpan offPeakStart, TimeSpan offPeakEnd, bool includeWeekends)
	{
		if (includeWeekends && (now.DayOfWeek == DayOfWeek.Saturday || now.DayOfWeek == DayOfWeek.Sunday))
		{
			return true;
		}
		TimeSpan timeOfDay = now.TimeOfDay;
		if (offPeakStart >= offPeakEnd)
		{
			if (!(timeOfDay >= offPeakStart))
			{
				return timeOfDay <= offPeakEnd;
			}
			return true;
		}
		if (timeOfDay >= offPeakStart)
		{
			return timeOfDay <= offPeakEnd;
		}
		return false;
	}

	public static IEnumerable<string> GetContainerLocators(string absLocatorId)
	{
		string[] array = ((absLocatorId == null) ? new string[0] : absLocatorId.Split(new string[1] { ";" }, StringSplitOptions.RemoveEmptyEntries));
		if (array.Length < 3)
		{
			return new string[1] { string.Empty };
		}
		return new string[2]
		{
			array[1],
			array[2]
		};
	}

	public static string GenerateContainerLocator(IList<Uri> alternateReadCreds)
	{
		if (alternateReadCreds == null || alternateReadCreds.Count == 0)
		{
			throw new ArgumentNullException("alternateReadCreds");
		}
		AbsContainer hostContainer = GetHostContainer(alternateReadCreds[0]);
		BlobContainer blobContainer = CreateBlobContainer(0, hostContainer, ContainerGroupMemberType.FarContainer);
		return blobContainer.Locator;
	}

	internal static BlobContainer GetAlternatePrimaryContainer(AbsBlobInfo blobInfo)
	{
		return GetAlternateContainer(blobInfo, ContainerGroupMemberType.NearContainer);
	}

	internal static BlobContainer GetAlternateDRContainer(AbsBlobInfo blobInfo)
	{
		return GetAlternateContainer(blobInfo, ContainerGroupMemberType.FarContainer);
	}

	private static BlobContainer GetAlternateContainer(AbsBlobInfo blobInfo, ContainerGroupMemberType altCredsType)
	{
		List<Uri> list = ((altCredsType == ContainerGroupMemberType.NearContainer) ? blobInfo.AlternatePrimaryReadCredentials : blobInfo.AlternateDRReadCredentials);
		if (list == null)
		{
			return null;
		}
		if (blobInfo.AbsInfo.ContainerIndex >= list.Count)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Alternate read credentials do not match with current account pool. [AltCredPoolSize={0}], Trying to access [Blob={1}]", new object[2] { list.Count, blobInfo.ExtendedInfoForLog });
			uint tagId = ((altCredsType == ContainerGroupMemberType.NearContainer) ? TaggingUtilities.ReserveTag(24991181u) : TaggingUtilities.ReserveTag(24991182u));
			Log.WriteTag(tagId, Log.Tag.BlobStore, Log.Level.Critical, text);
			HostServices.Singleton.RaiseEscalation("AbsAlternateCredsNotMaching", "Alternate creds do not match", text, new Dictionary<string, string>
			{
				{ "BlobInfo", blobInfo.ExtendedInfoForLog },
				{
					"SiteId",
					blobInfo.AbsInfo.Partition
				}
			});
			return null;
		}
		return CreateAltCredContainerUsingUri(blobInfo, altCredsType, list[blobInfo.AbsInfo.ContainerIndex]);
	}

	internal static BlobContainer CreateAltCredContainerUsingUri(AbsBlobInfo blobInfo, ContainerGroupMemberType altCredsType, Uri altCredUri)
	{
		AbsContainer hostContainer = GetHostContainer(altCredUri);
		BlobContainer result = CreateBlobContainer(blobInfo.AbsInfo.ContainerIndex, hostContainer, altCredsType);
		uint tagId = ((altCredsType == ContainerGroupMemberType.NearContainer) ? TaggingUtilities.ReserveTag(24991183u) : TaggingUtilities.ReserveTag(24991184u));
		Log.WriteTag(tagId, Log.Tag.BlobStore, Log.Level.Verbose, "Using alternate read credentials to fetch [Blob={0}] from [{1}] [Container={2}]", blobInfo.AbsInfo.ExtendedInfoForLog, altCredsType, altCredUri.ForLog());
		return result;
	}

	internal static void ValidateAlternateCredContainer(AbsInfo absInfo, BlobContainer container, bool throwException)
	{
		Uri readSasUri = container.GetReadSasUri();
		DateTime sasExpiration = GetSasExpiration(readSasUri.Query);
		if (sasExpiration < DateTime.UtcNow.AddDays(HostServices.Singleton.AlternateCredsExpiryDaysThreshold))
		{
			string alertDescription = string.Format(CultureInfo.InvariantCulture, "Alternate creds are expiring soon [Expiry={0:F}]. Please make sure all blobs are copied over.", new object[1] { sasExpiration });
			string value = string.Format(CultureInfo.InvariantCulture, "[Container={0}] [ShortAbsId={1}]", new object[2]
			{
				readSasUri.ForLog(),
				GetShortIdForLog(absInfo.AbsId)
			});
			HostServices.Singleton.RaiseEscalation("AbsAlternateCredsExpiring", "Alternate creds expiring", alertDescription, new Dictionary<string, string>
			{
				{ "AlternateCredInfo", value },
				{ "SiteId", absInfo.Partition },
				{
					"AlternateCredExpiry",
					sasExpiration.ToString("F")
				}
			}, throwException);
		}
	}

	public static string GetLongestExpiringSas(Tuple<string, string> cred)
	{
		DateTime sasExpiration = GetSasExpiration(cred.Item1);
		DateTime sasExpiration2 = GetSasExpiration(cred.Item2);
		string cred2 = ((sasExpiration > sasExpiration2) ? cred.Item1 : cred.Item2);
		return UrlEncodeSignature(cred2);
	}

	private static string UrlEncodeSignature(string cred)
	{
		string text = cred.Substring(checked(cred.IndexOf("sig=", StringComparison.OrdinalIgnoreCase) + "sig=".Length));
		int num = text.IndexOf("&", StringComparison.OrdinalIgnoreCase);
		if (num > 0)
		{
			text = text.Substring(0, num);
		}
		if (text.IndexOfAny(InvalidSignatureChars) < 0)
		{
			return cred;
		}
		string oldValue = "sig=" + text;
		string newValue = "sig=" + Uri.EscapeDataString(text);
		return cred.Replace(oldValue, newValue);
	}

	internal static Uri AddKeyVaultApiVersion(Uri uri, string operation, string version)
	{
		string newValue = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2]
		{
			uri.AbsolutePath.TrimEnd('/'),
			operation
		});
		UriBuilder uriBuilder = new UriBuilder(uri.AbsoluteUri.Replace(uri.AbsolutePath, newValue));
		if (string.IsNullOrEmpty(HttpUtility.ParseQueryString(uriBuilder.Query).Get("api-version")))
		{
			string text = (string.IsNullOrWhiteSpace(uriBuilder.Query.TrimStart('?')) ? string.Empty : "&");
			uriBuilder.Query = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}={3}", uriBuilder.Query.TrimStart('?'), text, "api-version", version);
		}
		return uriBuilder.Uri;
	}

	public static string GetSasServiceVersion(string sas)
	{
		if (string.IsNullOrWhiteSpace(sas))
		{
			throw new ArgumentNullException("sas", "Invalid sas provided");
		}
		return HttpUtility.ParseQueryString(sas).Get("sv");
	}

	public static DateTime GetSasExpiration(string sas)
	{
		if (string.IsNullOrWhiteSpace(sas))
		{
			throw new ArgumentNullException("sas", "Invalid sas provided");
		}
		string text = HttpUtility.ParseQueryString(sas).Get("se");
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new ArgumentException("Invalid sas provided", "sas");
		}
		if (!DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
		{
			throw new ArgumentException("Invalid sas provided", "sas");
		}
		return result;
	}

	public static SharedAccessBlobPermissions GetBlobSasPermissions(string sas)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<char, SharedAccessBlobPermissions> dictionary = new Dictionary<char, SharedAccessBlobPermissions>();
		dictionary.Add('d', (SharedAccessBlobPermissions)4);
		dictionary.Add('l', (SharedAccessBlobPermissions)8);
		dictionary.Add('r', (SharedAccessBlobPermissions)1);
		dictionary.Add('w', (SharedAccessBlobPermissions)2);
		Dictionary<char, SharedAccessBlobPermissions> dictionary2 = dictionary;
		SharedAccessBlobPermissions val = (SharedAccessBlobPermissions)0;
		string text = HttpUtility.ParseQueryString(sas).Get("sp");
		string text2 = text;
		foreach (char key in text2)
		{
			if (!dictionary2.TryGetValue(key, out var value))
			{
				throw new ArgumentException("Invalid sas string provided", "sas");
			}
			val |= value;
		}
		return val;
	}

	public static string GenerateFastWriteQueueCredential(CloudStorageAccount cloudStorageAccount, string queueName, DateTimeOffset? expiry, bool forRead)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		CloudQueueClient val = QueueAccountExtensions.CreateCloudQueueClient(cloudStorageAccount);
		CloudQueue queueReference = val.GetQueueReference(queueName);
		SharedAccessQueuePolicy val2 = new SharedAccessQueuePolicy();
		val2.SharedAccessExpiryTime = expiry;
		val2.Permissions = (SharedAccessQueuePermissions)(forRead ? 9 : 3);
		SharedAccessQueuePolicy val3 = val2;
		return queueReference.GetSharedAccessSignature(val3).TrimStart('?');
	}

	public static SharedAccessQueuePermissions GetQueueSasPermissions(string sas)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<char, SharedAccessQueuePermissions> dictionary = new Dictionary<char, SharedAccessQueuePermissions>();
		dictionary.Add('a', (SharedAccessQueuePermissions)2);
		dictionary.Add('p', (SharedAccessQueuePermissions)8);
		dictionary.Add('r', (SharedAccessQueuePermissions)1);
		dictionary.Add('u', (SharedAccessQueuePermissions)4);
		Dictionary<char, SharedAccessQueuePermissions> dictionary2 = dictionary;
		SharedAccessQueuePermissions val = (SharedAccessQueuePermissions)0;
		string text = HttpUtility.ParseQueryString(sas).Get("sp");
		string text2 = text;
		foreach (char key in text2)
		{
			if (!dictionary2.TryGetValue(key, out var value))
			{
				throw new ArgumentException("Invalid sas string provided", "sas");
			}
			val |= value;
		}
		return val;
	}

	internal static IList<BlobStorageAccountGroup> GetStorageAccountGroups(IList<BlobContainerGroup> containerGroups)
	{
		return (from bg in containerGroups
			orderby bg.ContainerIndex
			select new BlobStorageAccountGroup
			{
				StorageAccounts = bg.Containers.Select((BlobContainer c) => c.ContainerAccountName).ToList()
			}).ToList();
	}

	public static byte[] GetDecryptedHostRuntimeConfigLocatorBytesForODB(byte[] locatorBytes)
	{
		try
		{
			return AbsCrypto.Unprotect(locatorBytes);
		}
		catch (Exception ex)
		{
			Log.WriteTag(18956993u, Log.Tag.BlobStoreUtils, Log.Level.Error, "Unable to fetch host runtime config for ABS. {0}", ex);
		}
		return null;
	}

	public static IEnumerable<Tuple<string, string>> GenerateAbsFastWriteQueueCredentials(IList<Tuple<AbsFastWriteStorageAccountInfo, AbsFastWriteStorageAccountInfo>> storageAccounts, DateTimeOffset expiry, bool forConsumer)
	{
		//IL_01a6: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		List<Tuple<string, string>> list = new List<Tuple<string, string>>();
		foreach (Tuple<AbsFastWriteStorageAccountInfo, AbsFastWriteStorageAccountInfo> storageAccount in storageAccounts)
		{
			try
			{
				CloudStorageAccount cloudStorageAccount = new CloudStorageAccount(new StorageCredentials(storageAccount.Item1.Name, storageAccount.Item1.Key), true);
				CloudStorageAccount val = new CloudStorageAccount(new StorageCredentials(storageAccount.Item1.Name, storageAccount.Item2.Key), true);
				Uri uri = GetFastWriteQueues(cloudStorageAccount, usePrimary: true).FirstOrDefault((Uri q) => q.LocalPath.TrimStart('/') == "br01");
				if (uri != null)
				{
					UriBuilder uriBuilder = new UriBuilder(uri);
					uriBuilder.Query = GenerateFastWriteQueueCredential(cloudStorageAccount, "br01", expiry, forConsumer).TrimStart('?');
					UriBuilder uriBuilder2 = uriBuilder;
					UriBuilder uriBuilder3 = null;
					if (val.QueueStorageUri.SecondaryUri != null)
					{
						uri = GetFastWriteQueues(val, usePrimary: false).FirstOrDefault((Uri q) => q.LocalPath.TrimStart('/') == "br01");
						if (uri != null)
						{
							UriBuilder uriBuilder4 = new UriBuilder(uri);
							uriBuilder4.Query = GenerateFastWriteQueueCredential(val, "br01", expiry, forConsumer).TrimStart('?');
							uriBuilder3 = uriBuilder4;
						}
					}
					list.Add(new Tuple<string, string>(uriBuilder2.Uri.AbsoluteUri, uriBuilder3.Uri.AbsoluteUri));
				}
				else
				{
					Log.WriteTag(20760519u, Log.Tag.Config, Log.Level.Error, "No fast queues have been created for storage account {0}", storageAccount.Item1);
				}
			}
			catch (StorageException ex)
			{
				StorageException ex2 = ex;
				Log.WriteTag(20760520u, Log.Tag.Config, Log.Level.Error, "Unable to generate AbsFastWrite queue write credentials. {0}", ex2);
			}
		}
		return list;
	}

	public static IEnumerable<Uri> GetFastWriteQueues(CloudStorageAccount cloudStorageAccount, bool usePrimary)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		QueueContinuationToken val = new QueueContinuationToken();
		List<Uri> list = new List<Uri>();
		do
		{
			CloudQueueClient val2 = QueueAccountExtensions.CreateCloudQueueClient(cloudStorageAccount);
			QueueResultSegment val3 = val2.ListQueuesSegmented("br", val);
			list.AddRange(val3.Results.Select((CloudQueue q) => q.Uri));
			val = val3.ContinuationToken;
		}
		while (val != null);
		return list;
	}

	public static string GetLocatorStringForUri(Uri sasUri)
	{
		if (sasUri == null)
		{
			throw new ArgumentNullException("sasUri is null");
		}
		return GetLocatorString(sasUri.GetAccountName(), sasUri.GetResourceName());
	}

	internal static string GetAccountLocatorPrefix(string accountName)
	{
		if (accountName.Length < 13)
		{
			throw new ArgumentOutOfRangeException("Account Name is not long enough to be valid SasUri for ABS");
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2]
		{
			accountName.Substring(3, 7),
			accountName.Substring(13)
		});
	}

	public static string GetLocatorString(string accountName, string containerName)
	{
		string accountLocatorPrefix = GetAccountLocatorPrefix(accountName);
		string text = containerName.Substring(2);
		return string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2] { accountLocatorPrefix, text });
	}

	public static string GetShortIdForLog(string absId)
	{
		if (string.IsNullOrWhiteSpace(absId))
		{
			return null;
		}
		if (absId.Length < 13)
		{
			return null;
		}
		return absId.Substring(0, 13);
	}

	internal static byte[] GetEncryptedKey(byte[] input, DecryptionInfo decryptionInfo)
	{
		using MemoryStream clearStream = new MemoryStream(input);
		using MemoryStream memoryStream = new MemoryStream();
		AbsCrypto.EncryptAsync(clearStream, memoryStream, decryptionInfo).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter()
			.GetResult();
		return memoryStream.ToArray();
	}

	internal static byte[] GetDecryptedKey(byte[] input, DecryptionInfo decryptionInfo)
	{
		using MemoryStream encryptedStream = new MemoryStream(input);
		using MemoryStream memoryStream = new MemoryStream();
		AbsCrypto.DecryptAsync(encryptedStream, decryptionInfo, memoryStream).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter()
			.GetResult();
		return memoryStream.ToArray();
	}

	public static uint GenerateGetBlobExceptionTag(ErrorCodes errorCode)
	{
		return errorCode switch
		{
			ErrorCodes.Unknown => TaggingUtilities.ReserveTag(18220249u), 
			ErrorCodes.BlobNotFound => TaggingUtilities.ReserveTag(18220250u), 
			ErrorCodes.NearBlobNotFound => TaggingUtilities.ReserveTag(21857222u), 
			ErrorCodes.FarBlobNotFound => TaggingUtilities.ReserveTag(21857223u), 
			ErrorCodes.GenericBlobDownloadError => TaggingUtilities.ReserveTag(18220251u), 
			ErrorCodes.BlobDecryptionError => TaggingUtilities.ReserveTag(18220252u), 
			ErrorCodes.ContentMD5Mismatch => TaggingUtilities.ReserveTag(18220253u), 
			ErrorCodes.OperationCancelled => TaggingUtilities.ReserveTag(18220254u), 
			ErrorCodes.GenericPreExecuteError => TaggingUtilities.ReserveTag(18220255u), 
			ErrorCodes.GenericPostExecuteError => TaggingUtilities.ReserveTag(18220256u), 
			ErrorCodes.CannotCopyFarData => TaggingUtilities.ReserveTag(18220257u), 
			ErrorCodes.ReadAlreadyDeletedBlob => TaggingUtilities.ReserveTag(18220258u), 
			ErrorCodes.OperationTimedOut => TaggingUtilities.ReserveTag(18220259u), 
			ErrorCodes.OperationPending => TaggingUtilities.ReserveTag(18220288u), 
			ErrorCodes.ValueInaccessibleBecauseOperationFailed => TaggingUtilities.ReserveTag(18220289u), 
			ErrorCodes.ConnectionError => TaggingUtilities.ReserveTag(18220290u), 
			ErrorCodes.GenericWebException => TaggingUtilities.ReserveTag(18220291u), 
			ErrorCodes.Forbidden => TaggingUtilities.ReserveTag(19801603u), 
			ErrorCodes.ReadIncrementallyDeletedBlob => TaggingUtilities.ReserveTag(36549539u), 
			ErrorCodes.NearAzureStorageServiceGenericError => TaggingUtilities.ReserveTag(36718110u), 
			ErrorCodes.FarAzureStorageServiceGenericError => TaggingUtilities.ReserveTag(36718111u), 
			ErrorCodes.NearBlobRequestThrottle => TaggingUtilities.ReserveTag(36737825u), 
			ErrorCodes.FarBlobRequestThrottle => TaggingUtilities.ReserveTag(36737826u), 
			_ => TaggingUtilities.ReserveTag(18220292u), 
		};
	}

	public static uint GenerateWriteBlobExceptionTag(ErrorCodes errorCode)
	{
		return errorCode switch
		{
			ErrorCodes.Unknown => TaggingUtilities.ReserveTag(18220293u), 
			ErrorCodes.AttemptToOverwriteExistingBlob => TaggingUtilities.ReserveTag(18220294u), 
			ErrorCodes.GenericBlobUploadError => TaggingUtilities.ReserveTag(18220295u), 
			ErrorCodes.BlobEncryptionError => TaggingUtilities.ReserveTag(18220296u), 
			ErrorCodes.ContentMD5Mismatch => TaggingUtilities.ReserveTag(18220297u), 
			ErrorCodes.OperationCancelled => TaggingUtilities.ReserveTag(18220298u), 
			ErrorCodes.GenericPreExecuteError => TaggingUtilities.ReserveTag(18220299u), 
			ErrorCodes.GenericPostExecuteError => TaggingUtilities.ReserveTag(18220300u), 
			ErrorCodes.FailedUploadConsistencyCheck => TaggingUtilities.ReserveTag(18220301u), 
			ErrorCodes.OperationTimedOut => TaggingUtilities.ReserveTag(18220302u), 
			ErrorCodes.DidnotComplete => TaggingUtilities.ReserveTag(18220303u), 
			ErrorCodes.OperationPending => TaggingUtilities.ReserveTag(18220304u), 
			ErrorCodes.ValueInaccessibleBecauseOperationFailed => TaggingUtilities.ReserveTag(18220305u), 
			ErrorCodes.ConnectionError => TaggingUtilities.ReserveTag(18220306u), 
			ErrorCodes.GenericWebException => TaggingUtilities.ReserveTag(18220307u), 
			ErrorCodes.NearAzureStorageServiceGenericError => TaggingUtilities.ReserveTag(36718112u), 
			ErrorCodes.FarAzureStorageServiceGenericError => TaggingUtilities.ReserveTag(36718113u), 
			ErrorCodes.NearBlobRequestThrottle => TaggingUtilities.ReserveTag(36737827u), 
			ErrorCodes.FarBlobRequestThrottle => TaggingUtilities.ReserveTag(36737856u), 
			_ => TaggingUtilities.ReserveTag(18220308u), 
		};
	}

	public static uint GenerateDeleteBlobExceptionTag(ErrorCodes errorCode)
	{
		return errorCode switch
		{
			ErrorCodes.Unknown => TaggingUtilities.ReserveTag(18220309u), 
			ErrorCodes.BlobNotFound => TaggingUtilities.ReserveTag(18220310u), 
			ErrorCodes.PartitionNotFound => TaggingUtilities.ReserveTag(18220311u), 
			ErrorCodes.OperationCancelled => TaggingUtilities.ReserveTag(18220312u), 
			ErrorCodes.GenericPreExecuteError => TaggingUtilities.ReserveTag(18220313u), 
			ErrorCodes.GenericPostExecuteError => TaggingUtilities.ReserveTag(18220314u), 
			ErrorCodes.GenericBlobDeletionError => TaggingUtilities.ReserveTag(18220315u), 
			ErrorCodes.AttemptToDeleteAlreadyDeletedBlob => TaggingUtilities.ReserveTag(18220316u), 
			ErrorCodes.OperationTimedOut => TaggingUtilities.ReserveTag(18220317u), 
			ErrorCodes.OperationPending => TaggingUtilities.ReserveTag(18220318u), 
			ErrorCodes.ValueInaccessibleBecauseOperationFailed => TaggingUtilities.ReserveTag(18220319u), 
			ErrorCodes.ConnectionError => TaggingUtilities.ReserveTag(18220320u), 
			ErrorCodes.GenericWebException => TaggingUtilities.ReserveTag(18220321u), 
			_ => TaggingUtilities.ReserveTag(18220322u), 
		};
	}

	public static uint GenerateCopyBlobExceptionTag(ErrorCodes errorCode)
	{
		return errorCode switch
		{
			ErrorCodes.BlobNotFound => TaggingUtilities.ReserveTag(21241882u), 
			ErrorCodes.OperationTimedOut => TaggingUtilities.ReserveTag(21241883u), 
			ErrorCodes.Forbidden => TaggingUtilities.ReserveTag(21241884u), 
			ErrorCodes.AttemptToOverwriteExistingBlob => TaggingUtilities.ReserveTag(21241885u), 
			ErrorCodes.CopyPending => TaggingUtilities.ReserveTag(21241886u), 
			ErrorCodes.GenericBlobCopyError => TaggingUtilities.ReserveTag(21241887u), 
			_ => TaggingUtilities.ReserveTag(21241888u), 
		};
	}

	internal static string GetAzureBlobEndpointSuffix(AbsServiceType serviceType)
	{
		return string.Format(CultureInfo.InvariantCulture, "blob.{0}", new object[1] { GetAzureEndpointSuffix(serviceType) });
	}

	internal static string GetAzureQueueEndpointSuffix(AbsServiceType serviceType)
	{
		return string.Format(CultureInfo.InvariantCulture, "queue.{0}", new object[1] { GetAzureEndpointSuffix(serviceType) });
	}

	public static string GetAzureEndpointSuffix(AbsServiceType serviceType)
	{
		string value = null;
		AbsServiceAzureEndpointMapping.TryGetValue(serviceType, out value);
		if (value == null)
		{
			throw new ArgumentOutOfRangeException("serviceType");
		}
		return value.ToLowerInvariant();
	}

	internal static AbsContainer GetHostContainer(Uri alternateReadUri)
	{
		return new AbsContainer(new Uri(alternateReadUri.GetLeftPart(UriPartial.Path)), alternateReadUri.Query, alternateReadUri.Query);
	}

	public static void ParseUriSignature(string strVal, out Uri uri, out string signature)
	{
		Uri uri2 = new Uri(strVal);
		uri = new Uri(uri2.GetComponents(UriComponents.SchemeAndServer | UriComponents.Path, UriFormat.UriEscaped));
		signature = uri2.GetComponents(UriComponents.Query, UriFormat.UriEscaped);
	}

	public static AbsServiceType GetAbsServiceTypeFromUri(Uri uri)
	{
		if (uri == null)
		{
			throw new ArgumentNullException("uri");
		}
		string host = uri.Host;
		int num = host.LastIndexOf(".core.");
		if (num == -1)
		{
			return AbsServiceType.Unknown;
		}
		string key = host.Substring(checked(num + 1)).ToUpperInvariant();
		AbsServiceType value = AbsServiceType.Unknown;
		AzureEndpointAbsServiceMapping.TryGetValue(key, out value);
		return value;
	}

	public static Uri GetAzureKeyVaultUri(AbsServiceType serviceType, string vaultName, string keyName, Guid keyVersion)
	{
		if (string.IsNullOrWhiteSpace(vaultName))
		{
			throw new ArgumentNullException("vaultName", "vaultName can not be empty or null");
		}
		if (string.IsNullOrWhiteSpace(keyName))
		{
			throw new ArgumentNullException("keyName", "keyName can not be empty or null");
		}
		if (keyVersion == Guid.Empty)
		{
			throw new ArgumentException("keyVersion can not be empty", "keyVersion");
		}
		ValidateKeyVaultParameter("vaultName", vaultName, KeyVaultNameRegex);
		ValidateKeyVaultParameter("keyName", keyName, KeyVaultKeyNameRegex);
		string value = null;
		if (!AbsServiceAzureVaultEndpointMapping.TryGetValue(serviceType, out value) || string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentOutOfRangeException("serviceType", serviceType, string.Format(CultureInfo.InvariantCulture, "No KeyVault mapping defined for [ServiceType={0}]", new object[1] { serviceType }));
		}
		UriBuilder uriBuilder = new UriBuilder();
		uriBuilder.Scheme = Uri.UriSchemeHttps;
		uriBuilder.Host = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { vaultName, value });
		uriBuilder.Path = string.Format(CultureInfo.InvariantCulture, "keys/{0}/{1:N}", new object[2] { keyName, keyVersion });
		return uriBuilder.Uri;
	}

	private static void ValidateKeyVaultParameter(string paramName, string value, Regex validRegex)
	{
		if (!validRegex.IsMatch(value))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "{0} has invalid characters. ValidPattern is {1}", new object[2] { paramName, validRegex }), paramName);
		}
	}

	public static void NoThrowSemaphoreRelease(SemaphoreSlim semaphore, string name)
	{
		try
		{
			semaphore.Release();
		}
		catch (Exception ex)
		{
			Log.WriteTag(9193478u, Log.Tag.BlobStoreUtils, Log.Level.Info, "Semaphore {0} release threw {1}", name, ex);
		}
	}

	public static ulong MaxValueForBitCount(int bitCount)
	{
		if (bitCount == 64)
		{
			return ulong.MaxValue;
		}
		checked
		{
			return unchecked((ulong)(1L << bitCount)) - 1uL;
		}
	}

	public static Type IsListType(Type type)
	{
		if (!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(List<>))
		{
			return null;
		}
		Type[] genericArguments = type.GetGenericArguments();
		if (genericArguments.Length != 1)
		{
			throw new InvalidProgramException("List<> with more than one generic argument");
		}
		return genericArguments[0];
	}

	public static bool CompareObjects(object obj1, object obj2, bool matchNullAndEmptyCollections = true)
	{
		if (object.ReferenceEquals(obj1, obj2))
		{
			return true;
		}
		if (obj1 is byte[] && obj2 is byte[])
		{
			byte[] first = (byte[])obj1;
			byte[] second = (byte[])obj2;
			return first.SequenceEqual(second);
		}
		if (obj1 != null && obj2 != null)
		{
			Type equatableForObj1 = typeof(IEquatable<>).MakeGenericType(obj2.GetType());
			if (obj1.GetType().FindInterfaces((Type filter, object filterCriteria) => filter == equatableForObj1, null).Count() > 0)
			{
				return (bool)obj1.GetType().InvokeMember("Equals", BindingFlags.InvokeMethod, null, obj1, new object[1] { obj2 });
			}
			Type equatableForObj2 = typeof(IEquatable<>).MakeGenericType(obj1.GetType());
			if (obj2.GetType().FindInterfaces((Type filter, object filterCriteria) => filter == equatableForObj2, null).Count() > 0)
			{
				return (bool)obj2.GetType().InvokeMember("Equals", BindingFlags.InvokeMethod, null, obj2, new object[1] { obj1 });
			}
		}
		if (matchNullAndEmptyCollections)
		{
			if ((obj1 == null && obj2 is ICollection && ((ICollection)obj2).Count == 0) || (obj2 == null && obj1 is ICollection && ((ICollection)obj1).Count == 0))
			{
				return true;
			}
			if ((obj1 == null && obj2 is Stream && ((Stream)obj2).Length == 0) || (obj2 == null && obj1 is Stream && ((Stream)obj1).Length == 0))
			{
				return true;
			}
		}
		if (obj1 is IEnumerable && obj2 is IEnumerable)
		{
			IEnumerator enumerator = ((IEnumerable)obj1).GetEnumerator();
			IEnumerator enumerator2 = ((IEnumerable)obj2).GetEnumerator();
			ICollection collection = obj1 as ICollection;
			ICollection collection2 = obj2 as ICollection;
			if (collection != null && collection2 != null && collection.Count != collection2.Count)
			{
				return false;
			}
			int num = 0;
			while (true)
			{
				num = checked(num + 1);
				bool flag = enumerator.MoveNext();
				bool flag2 = enumerator2.MoveNext();
				if (flag != flag2)
				{
					return false;
				}
				if (!flag)
				{
					break;
				}
				if (!CompareObjects(enumerator.Current, enumerator2.Current, matchNullAndEmptyCollections))
				{
					return false;
				}
			}
			return true;
		}
		if (obj1 is Stream && obj2 is Stream)
		{
			return false;
		}
		if (obj1 == null || obj2 == null || obj1.GetType() != obj2.GetType())
		{
			return false;
		}
		Type type = obj1.GetType();
		if (type.IsPrimitive)
		{
			return obj1.Equals(obj2);
		}
		if (type == typeof(DateTime))
		{
			return ((DateTime)obj1).CompareTo((DateTime)obj2) == 0;
		}
		if (type == typeof(AbsContainer))
		{
			return ((AbsContainer)obj1).Uri == ((AbsContainer)obj2).Uri;
		}
		while (type != null)
		{
			FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			FieldInfo[] array = fields;
			foreach (FieldInfo fieldInfo in array)
			{
				if (!CompareObjects(fieldInfo.GetValue(obj1), fieldInfo.GetValue(obj2), matchNullAndEmptyCollections))
				{
					return false;
				}
			}
			type = type.BaseType;
		}
		return true;
	}

	public static bool AreEqualStreams(Stream stream1, Stream stream2)
	{
		if (stream1 == null && stream2 == null)
		{
			return true;
		}
		if (stream1 == null || stream2 == null)
		{
			return false;
		}
		if (object.ReferenceEquals(stream1, stream2))
		{
			return true;
		}
		if (stream1.Length != stream2.Length)
		{
			return false;
		}
		ResetStream(stream1);
		ResetStream(stream2);
		byte[] array = new byte[4096];
		byte[] array2 = new byte[4096];
		while (true)
		{
			int num = stream1.ReadIfPossible(array, 0, 4096);
			int num2 = stream2.ReadIfPossible(array2, 0, 4096);
			if (num != num2)
			{
				return false;
			}
			if (num == 0)
			{
				break;
			}
			for (int i = 0; i < num; i = checked(i + 1))
			{
				if (array[i] != array2[i])
				{
					return false;
				}
			}
		}
		return true;
	}

	internal static void ResetStream(Stream stream)
	{
		if (stream != null && stream.CanSeek && stream.Position != 0)
		{
			stream.Seek(0L, SeekOrigin.Begin);
		}
	}

	public static TAttribute GetSingleCustomAttribute<TAttribute>(Type type, bool inherit = false) where TAttribute : Attribute
	{
		TAttribute result = null;
		object[] customAttributes = type.GetCustomAttributes(typeof(TAttribute), inherit);
		if (customAttributes.Length == 1)
		{
			return customAttributes[0] as TAttribute;
		}
		return result;
	}

	public static TAttribute GetSingleCustomAttribute<TAttribute>(MethodInfo methodInfo, bool inherit = false) where TAttribute : Attribute
	{
		TAttribute result = null;
		object[] customAttributes = methodInfo.GetCustomAttributes(typeof(TAttribute), inherit);
		if (customAttributes.Length == 1)
		{
			return customAttributes[0] as TAttribute;
		}
		return result;
	}

	public static TAttribute GetSingleCustomAttribute<TAttribute>(MemberInfo memberInfo, bool inherit = false) where TAttribute : Attribute
	{
		TAttribute result = null;
		object[] customAttributes = memberInfo.GetCustomAttributes(typeof(TAttribute), inherit);
		if (customAttributes.Length == 1)
		{
			return customAttributes[0] as TAttribute;
		}
		return result;
	}

	public static TAttribute GetSingleCustomAttribute<TAttribute>(PropertyInfo propertyInfo, bool inherit = false) where TAttribute : Attribute
	{
		TAttribute result = null;
		object[] customAttributes = propertyInfo.GetCustomAttributes(typeof(TAttribute), inherit);
		if (customAttributes.Length == 1)
		{
			return customAttributes[0] as TAttribute;
		}
		return result;
	}

	public static TAttribute GetSingleCustomAttribute<TAttribute>(FieldInfo fieldInfo, bool inherit = false) where TAttribute : Attribute
	{
		TAttribute result = null;
		object[] customAttributes = fieldInfo.GetCustomAttributes(typeof(TAttribute), inherit);
		if (customAttributes.Length == 1)
		{
			return customAttributes[0] as TAttribute;
		}
		return result;
	}

	public static TAttribute GetSingleCustomAttribute<TAttribute>(ConstructorInfo constructorInfo, bool inherit = false) where TAttribute : Attribute
	{
		TAttribute result = null;
		object[] customAttributes = constructorInfo.GetCustomAttributes(typeof(TAttribute), inherit);
		if (customAttributes.Length == 1)
		{
			return customAttributes[0] as TAttribute;
		}
		return result;
	}

	public static TAttribute GetSingleCustomAttribute<TAttribute>(ParameterInfo parameterInfo, bool inherit = false) where TAttribute : Attribute
	{
		TAttribute result = null;
		object[] customAttributes = parameterInfo.GetCustomAttributes(typeof(TAttribute), inherit);
		if (customAttributes.Length == 1)
		{
			return customAttributes[0] as TAttribute;
		}
		return result;
	}
}
