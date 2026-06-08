using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using AbsBlobStore.AllMetrics;

namespace AbsBlobStore;

public class SiteKeyStore
{
	private static readonly Guid KeyVaultUriVerificationTenantKeyId = new Guid("7c555185-3eb3-49d2-88f3-cc091d6e723b");

	private BlobStore _blobStore;

	internal SiteKeyStore(BlobStore blobStore)
	{
		_blobStore = blobStore;
	}

	public static async Task<Tuple<TenantKeyOperationErrorCode, TenantKeyOperationErrorCode>> VerifyKeyVaultUrisAsync(Guid requestId, string siteId, Uri primaryKeyVaultUri, Uri secondaryKeyVaultUri, DecryptionInfo key)
	{
		ValidatePrimarySecondaryKeyVaultUris(primaryKeyVaultUri, secondaryKeyVaultUri);
		Task<TenantKeyOperationErrorCode>[] tasks = new Task<TenantKeyOperationErrorCode>[2];
		TenantKeyOperationErrorCode primaryResult = TenantKeyOperationErrorCode.Uninitialized;
		TenantKeyOperationErrorCode secondaryResult = TenantKeyOperationErrorCode.Uninitialized;
		try
		{
			tasks[0] = VerifyKeyVaultUriAsync(requestId, siteId, primaryKeyVaultUri, key);
			tasks[1] = VerifyKeyVaultUriAsync(requestId, siteId, secondaryKeyVaultUri, key);
			await Task.WhenAll(tasks);
			primaryResult = await tasks[0];
			secondaryResult = await tasks[1];
		}
		catch (TaskCanceledException ex)
		{
			Log.WriteTag(21839888u, Log.Tag.SiteKeyStore, Log.Level.Warning, "Could not verify [PrimaryKeyVaultUri={0}] [SecondaryKeyVaultUri={1}]. Error {2}", primaryKeyVaultUri, secondaryKeyVaultUri, ex);
		}
		return new Tuple<TenantKeyOperationErrorCode, TenantKeyOperationErrorCode>(primaryResult, secondaryResult);
	}

	public static async Task<TenantKeyOperationErrorCode> VerifyKeyVaultUriAsync(Guid requestId, string siteId, Uri keyVaultUri, DecryptionInfo key)
	{
		TenantKeyOperationResult result = new TenantKeyOperationResult(requestId);
		TenantKeyData tenantKeyData = new TenantKeyData(KeyVaultUriVerificationTenantKeyId, key);
		try
		{
			await HostServices.Singleton.VerifyKeyAttributesAsync(siteId, keyVaultUri, requestId).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception exception)
		{
			TenantKeyOperations.HandleVaultException("VerifyKeyVaultAttributes", KeyVaultUriVerificationTenantKeyId, keyVaultUri, exception, result);
			return result.ErrorCode;
		}
		try
		{
			TenantKeyData encryptedKey = await HostServices.Singleton.EncryptTenantKeyAsync(requestId, siteId, keyVaultUri, tenantKeyData, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
			result = new TenantKeyOperationResult(requestId);
			TenantKeyData decryptedKey = await HostServices.Singleton.DecryptTenantKeyAsync(requestId, siteId, keyVaultUri, encryptedKey, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
			HostServices.Singleton.StartLoggingCorrelationId(requestId);
			if (decryptedKey.Equals(tenantKeyData))
			{
				result.ErrorCode = TenantKeyOperationErrorCode.Nil;
			}
			else
			{
				Log.WriteTag(21839889u, Log.Tag.SiteKeyStore, Log.Level.Error, "Could not verify [KeyVaultUri={0}]. Sample keys do not match", keyVaultUri);
				result.ErrorCode = TenantKeyOperationErrorCode.Unknown;
			}
		}
		catch (Exception exception2)
		{
			TenantKeyOperations.HandleVaultException("VerifyKeyVaultCryptoOperations", KeyVaultUriVerificationTenantKeyId, keyVaultUri, exception2, result);
		}
		return result.ErrorCode;
	}

	public static async Task VerifyKeyAttributesAsync(Uri keyUri, ICredentials credentials, CancellationToken cancellationToken, Guid requestID)
	{
		await AzureStorageRESTApi.Instance.VerifyKeyAttributesAsync(keyUri, credentials, cancellationToken, requestID).ConfigureAwait(continueOnCapturedContext: false);
	}

	public static async Task<string> EncryptKeyUsingVaultAsync(Uri keyUri, ICredentials credentials, string key, CancellationToken cancellationToken, Guid requestID)
	{
		return await AzureStorageRESTApi.Instance.EncryptKeyUsingVaultAsync(keyUri, credentials, key, cancellationToken, requestID).ConfigureAwait(continueOnCapturedContext: false);
	}

	public static async Task<string> DecryptKeyUsingVaultAsync(Uri keyUri, ICredentials credentials, string encryptedKey, CancellationToken cancellationToken, Guid requestID)
	{
		return await AzureStorageRESTApi.Instance.DecryptKeyUsingVaultAsync(keyUri, credentials, encryptedKey, cancellationToken, requestID).ConfigureAwait(continueOnCapturedContext: false);
	}

	public TenantKeyInfo InitializeTenant(string fundamentalSiteId, Uri customerPrimaryKeyVaultUri, Uri customerSecondaryKeyVaultUri, Guid requestId)
	{
		Log.WriteTag(21082181u, Log.Tag.SiteKeyStore, Log.Level.Info, "Initializing tenant [FunSiteId={0}] [CustomerKeyPrimaryUri={1}] [CustomerKeySecondaryUri={2}] for BYOK", fundamentalSiteId, customerPrimaryKeyVaultUri, customerSecondaryKeyVaultUri);
		AbsConfigBlobLocator<SiteKeyConfig> absSiteKeyConfigLocator = HostServices.Singleton.GetAbsSiteKeyConfigLocator(fundamentalSiteId);
		if (absSiteKeyConfigLocator != null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[FunSiteId={0}] already BYOK enabled", new object[1] { fundamentalSiteId }));
		}
		SiteKeyInfo siteKeyInfo = CreateNewTenantFunSiteKeyInfo(fundamentalSiteId, customerPrimaryKeyVaultUri, customerSecondaryKeyVaultUri, null, requestId);
		AbsConfigBlobLocator<SiteKeyConfig> absConfigBlobLocator = InitializeSiteConfig(fundamentalSiteId, ref siteKeyInfo, requestId);
		if (absConfigBlobLocator == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Failed to initialize TenantKeyConfig [FunSiteId={0}] [TenantKeyId={1}] [SiteKeyId={2}]", new object[3] { fundamentalSiteId, siteKeyInfo.TenantKeyId, siteKeyInfo.SiteKeyId }));
		}
		Log.WriteTag(21082183u, Log.Tag.SiteKeyStore, Log.Level.Info, "Initialized TenantKeyConfig [AbsId={0}] [FunSiteId={1}][TenantKeyId={2}] [SiteKeyId={3}]", Utils.GetShortIdForLog(absConfigBlobLocator.AbsId), fundamentalSiteId, siteKeyInfo.TenantKeyId, siteKeyInfo.SiteKeyId);
		return siteKeyInfo.TenantKeyInfo;
	}

	public TenantKeyInfo RollTenantKey(string fundamentalSiteId, TenantKeyType keyToRoll, Uri newCustomerKeyUri, Guid requestId)
	{
		AbsConfigBlobLocator<SiteKeyConfig> absSiteKeyConfigLocator = HostServices.Singleton.GetAbsSiteKeyConfigLocator(fundamentalSiteId);
		if (absSiteKeyConfigLocator == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not get FundamentalSiteKeyConfigLocator for [FunSiteId={0}]", new object[1] { fundamentalSiteId }));
		}
		SiteKeyConfig siteKeyConfig = ValidateConfigParameters(fundamentalSiteId, absSiteKeyConfigLocator, requestId);
		SiteKeyInfo currentSiteKeyInfo = siteKeyConfig.GetCurrentSiteKeyInfo();
		Log.WriteTag(22381790u, Log.Tag.SiteKeyStore, Log.Level.Info, "Fetched TenantKeyInfo [FunSiteId={0}] [TenantKeyId={1}] [SiteKeyId={2}] for TenantKey Roll", fundamentalSiteId, currentSiteKeyInfo.TenantKeyId, currentSiteKeyInfo.SiteKeyId);
		if (currentSiteKeyInfo.TenantKeyInfo.IsInRecovery)
		{
			throw new TenantKeyOperationException(TenantKeyOperationErrorCode.InRecoveryMode, string.Format(CultureInfo.InvariantCulture, "Trying to roll [KeyType={0}] to [KeyUri={1}] during RecoveryMode", new object[2] { keyToRoll, newCustomerKeyUri }));
		}
		Uri uri = currentSiteKeyInfo.CustomerPrimaryKeyUri;
		Uri uri2 = currentSiteKeyInfo.CustomerSecondaryKeyUri;
		if (keyToRoll == TenantKeyType.Primary)
		{
			if (uri == newCustomerKeyUri)
			{
				throw new TenantKeyOperationException(TenantKeyOperationErrorCode.DuplicatePrimaryUri, "Trying to roll Primary Customer Key to same KeyUri");
			}
			uri = newCustomerKeyUri;
		}
		else
		{
			if (uri2 == newCustomerKeyUri)
			{
				throw new TenantKeyOperationException(TenantKeyOperationErrorCode.DuplicateSecondaryUri, "Trying to roll Secondary Customer Key to same KeyUri");
			}
			uri2 = newCustomerKeyUri;
		}
		SiteKeyInfo newSiteKeyInfo = CreateNewTenantFunSiteKeyInfo(fundamentalSiteId, uri, uri2, currentSiteKeyInfo.SiteKeyId, requestId);
		AbsConfigBlobLocator<SiteKeyConfig> absConfigBlobLocator = CreateNewSiteKeyConfig(fundamentalSiteId, ref newSiteKeyInfo, absSiteKeyConfigLocator, siteKeyConfig, requestId);
		if (absConfigBlobLocator == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Failed to roll TenantKeyConfig for [FundamentalSiteId={0}] [NewTenantKeyId={1}] [OldTenantKeyId={2}]", new object[3] { fundamentalSiteId, newSiteKeyInfo.TenantKeyId, currentSiteKeyInfo.TenantKeyId }));
		}
		Log.WriteTag(22381791u, Log.Tag.SiteKeyStore, Log.Level.Info, "Rolled TenantKeyConfig for [FundamentalSiteId={0}] [NewTenantKeyId={1}] [OldTenantKeyId={2}]", fundamentalSiteId, newSiteKeyInfo.TenantKeyId, currentSiteKeyInfo.TenantKeyId);
		return currentSiteKeyInfo.TenantKeyInfo;
	}

	public TenantKeyInfo GetTenantKeyStatus(string funSiteId, Guid requestId)
	{
		SiteKeyConfigCache.InvalidateSiteKeyConfigCache(funSiteId);
		return GetCurrentSiteKeyInfo(funSiteId, requestId)?.TenantKeyInfo;
	}

	public string GetTenantKeyInfoForRecovery(string funSiteId, Guid requestId)
	{
		return GetCurrentSiteKeyInfo(funSiteId, requestId)?.TenantKeyInfo.ForRecovery();
	}

	public TenantKeyInfo RecoverTenantToNewKeyVaults(string fundamentalSiteId, Uri customerNewPrimaryKeyVaultUri, Uri customerNewSecondaryKeyVaultUri, Guid requestId)
	{
		Log.WriteTag(24654557u, Log.Tag.SiteKeyStore, Log.Level.Info, "Recovering tenant [FunSiteId={0}] to [CustomerNewPrimaryKeyUri={1}] [CustomerNewSecondaryKeyUri={2}] for BYOK", fundamentalSiteId, customerNewPrimaryKeyVaultUri, customerNewSecondaryKeyVaultUri);
		AbsConfigBlobLocator<SiteKeyConfig> absSiteKeyConfigLocator = HostServices.Singleton.GetAbsSiteKeyConfigLocator(fundamentalSiteId);
		if (absSiteKeyConfigLocator == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not get FundamentalSiteKeyConfigLocator for [FunSiteId={0}]", new object[1] { fundamentalSiteId }));
		}
		SiteKeyConfig siteKeyConfig = ValidateConfigParameters(fundamentalSiteId, absSiteKeyConfigLocator, requestId);
		SiteKeyInfo currentSiteKeyInfo = siteKeyConfig.GetCurrentSiteKeyInfo();
		Log.WriteTag(24654558u, Log.Tag.SiteKeyStore, Log.Level.Info, "Fetched TenantKeyInfo [FunSiteId={0}] [TenantKeyId={1}] [SiteKeyId={2}] for TenantKeyRecovery", fundamentalSiteId, currentSiteKeyInfo.TenantKeyId, currentSiteKeyInfo.SiteKeyId);
		UnencryptedRecoveredTenantKey unencryptedRecoveredTenantKey = null;
		if (currentSiteKeyInfo.TenantKeyInfo.RecoveredTenantKeyInfo != null)
		{
			unencryptedRecoveredTenantKey = currentSiteKeyInfo.TenantKeyInfo.RecoveredTenantKeyInfo as UnencryptedRecoveredTenantKey;
		}
		if (unencryptedRecoveredTenantKey == null)
		{
			throw new TenantKeyOperationException(TenantKeyOperationErrorCode.NotInRecoveryMode, string.Format(CultureInfo.InvariantCulture, "[FunSiteId={0}] is not in recovery mode yet, not ready for recovering to new KeyVaults", new object[1] { fundamentalSiteId }));
		}
		if (currentSiteKeyInfo.CustomerPrimaryKeyUri == customerNewPrimaryKeyVaultUri || currentSiteKeyInfo.CustomerPrimaryKeyUri == customerNewSecondaryKeyVaultUri)
		{
			throw new TenantKeyOperationException(TenantKeyOperationErrorCode.DuplicatePrimaryUri, string.Format(CultureInfo.InvariantCulture, "Trying to recover Customer Key to same [KeyUri={0}]", new object[1] { currentSiteKeyInfo.CustomerPrimaryKeyUri }));
		}
		if (currentSiteKeyInfo.CustomerSecondaryKeyUri == customerNewPrimaryKeyVaultUri || currentSiteKeyInfo.CustomerSecondaryKeyUri == customerNewSecondaryKeyVaultUri)
		{
			throw new TenantKeyOperationException(TenantKeyOperationErrorCode.DuplicateSecondaryUri, string.Format(CultureInfo.InvariantCulture, "Trying to recover Customer Key to same [KeyUri={0}]", new object[1] { currentSiteKeyInfo.CustomerSecondaryKeyUri }));
		}
		SiteKeyInfo newSiteKeyInfo = CreateNewTenantFunSiteKeyInfo(fundamentalSiteId, customerNewPrimaryKeyVaultUri, customerNewSecondaryKeyVaultUri, currentSiteKeyInfo.SiteKeyId, unencryptedRecoveredTenantKey, requestId);
		AbsConfigBlobLocator<SiteKeyConfig> absConfigBlobLocator = CreateNewSiteKeyConfig(fundamentalSiteId, ref newSiteKeyInfo, absSiteKeyConfigLocator, siteKeyConfig, requestId);
		if (absConfigBlobLocator == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Failed to recover TenantKeyConfig for [FundamentalSiteId={0}] [NewTenantKeyId={1}] [OldTenantKeyId={2}]", new object[3] { fundamentalSiteId, newSiteKeyInfo.TenantKeyId, currentSiteKeyInfo.TenantKeyId }));
		}
		Log.WriteTag(24654559u, Log.Tag.SiteKeyStore, Log.Level.Info, "Recovered TenantKeyConfig for [FundamentalSiteId={0}] [NewTenantKeyId={1}] [OldTenantKeyId={2}]", fundamentalSiteId, newSiteKeyInfo.TenantKeyId, currentSiteKeyInfo.TenantKeyId);
		return newSiteKeyInfo.TenantKeyInfo;
	}

	public TenantKeyInfo RecoverTenantToOldTenantKey(string fundamentalSiteId, string serializedRecoveredOldTenantKeyInfo, Guid requestId)
	{
		UnencryptedRecoveredTenantKey unencryptedRecoveredTenantKey = UnencryptedRecoveredTenantKey.Deserialize(serializedRecoveredOldTenantKeyInfo);
		Log.WriteTag(24654560u, Log.Tag.SiteKeyStore, Log.Level.Info, "Recovering tenant [FunSiteId={0}] using [RecoveredOldTenantKeyId={1}] for BYOK", fundamentalSiteId, unencryptedRecoveredTenantKey.RecoveredTenantKeyId);
		AbsConfigBlobLocator<SiteKeyConfig> absSiteKeyConfigLocator = HostServices.Singleton.GetAbsSiteKeyConfigLocator(fundamentalSiteId);
		if (absSiteKeyConfigLocator == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not get FundamentalSiteKeyConfigLocator for [FunSiteId={0}]", new object[1] { fundamentalSiteId }));
		}
		SiteKeyConfig siteKeyConfig = ValidateConfigParameters(fundamentalSiteId, absSiteKeyConfigLocator, requestId);
		SiteKeyInfo currentSiteKeyInfo = siteKeyConfig.GetCurrentSiteKeyInfo();
		Log.WriteTag(24654561u, Log.Tag.SiteKeyStore, Log.Level.Info, "Fetched TenantKeyInfo [FunSiteId={0}] [TenantKeyId={1}] [SiteKeyId={2}] for TenantKeyRecovery", fundamentalSiteId, currentSiteKeyInfo.TenantKeyId, currentSiteKeyInfo.SiteKeyId);
		if (currentSiteKeyInfo.TenantKeyInfo.RecoveredTenantKeyInfo is UnencryptedRecoveredTenantKey)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[FunSiteId={0}] is already in recovery mode, Recovering TenantKey is not allowed until tenant is onboarded to new KeyVaults", new object[1] { fundamentalSiteId }));
		}
		if (unencryptedRecoveredTenantKey.RecoveredTenantKeyId != currentSiteKeyInfo.TenantKeyId)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Invalid [RecoveredTenantKeyId={0}] specified for [FunSiteId={1}] TenantKeyRecovery. [ExpectedTenantKeyId={2}]", new object[3] { unencryptedRecoveredTenantKey.RecoveredTenantKeyId, fundamentalSiteId, currentSiteKeyInfo.TenantKeyId }));
		}
		Guid keyId = Rand.RandomValue<Guid>(new object[0]);
		TenantKeyData encryptedTenantKeyPrimary = new TenantKeyData(keyId, currentSiteKeyInfo.EncryptedTenantKeyPrimary.KeyValue);
		TenantKeyData encryptedTenantKeySecondary = new TenantKeyData(keyId, currentSiteKeyInfo.EncryptedTenantKeySecondary.KeyValue);
		RecoveryKeyInfo recoveryKeyInfo = GetRecoveryKeyInfo(fundamentalSiteId, unencryptedRecoveredTenantKey.Key, requestId);
		RecoveryKeyInfo recoveryKeyInfo2 = new RecoveryKeyInfo(recoveryKeyInfo.RecoveryKeyId, new TenantKeyData(keyId, recoveryKeyInfo.EncryptedTenantKeyRecovery.KeyValue));
		SiteKeyInfo siteKeyInfo = new SiteKeyInfo(currentSiteKeyInfo.CustomerPrimaryKeyUri, currentSiteKeyInfo.CustomerSecondaryKeyUri, encryptedTenantKeyPrimary, encryptedTenantKeySecondary, recoveryKeyInfo2, currentSiteKeyInfo.EncryptedSiteKey, unencryptedRecoveredTenantKey);
		SiteKeyConfig newSiteConfig = new SiteKeyConfig(requestId, fundamentalSiteId, siteKeyInfo, absSiteKeyConfigLocator);
		AbsConfigBlobLocator<SiteKeyConfig> absConfigBlobLocator = CreateNewSiteKeyConfigLocator(fundamentalSiteId, ref newSiteConfig, currentSiteKeyInfo.TenantKeyId, absSiteKeyConfigLocator, requestId);
		if (absConfigBlobLocator == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Failed to recover TenantKeyConfig for [FundamentalSiteId={0}] [NewTenantKeyId={1}] [OldTenantKeyId={2}]", new object[3] { fundamentalSiteId, siteKeyInfo.TenantKeyId, currentSiteKeyInfo.TenantKeyId }));
		}
		siteKeyInfo = newSiteConfig.GetCurrentSiteKeyInfo();
		Log.WriteTag(24654562u, Log.Tag.SiteKeyStore, Log.Level.Info, "Recovered TenantKeyConfig for [FundamentalSiteId={0}] [NewTenantKeyId={1}] [OldTenantKeyId={2}]", fundamentalSiteId, siteKeyInfo.TenantKeyId, currentSiteKeyInfo.TenantKeyId);
		return siteKeyInfo.TenantKeyInfo;
	}

	private SiteKeyInfo CreateNewTenantFunSiteKeyInfo(string fundamentalSiteId, Uri customerPrimaryKeyVaultUri, Uri customerSecondaryKeyVaultUri, string oldfunSiteKeyId, Guid requestId)
	{
		return CreateNewTenantFunSiteKeyInfo(fundamentalSiteId, customerPrimaryKeyVaultUri, customerSecondaryKeyVaultUri, oldfunSiteKeyId, null, requestId);
	}

	private SiteKeyInfo CreateNewTenantFunSiteKeyInfo(string fundamentalSiteId, Uri customerPrimaryKeyVaultUri, Uri customerSecondaryKeyVaultUri, string oldfunSiteKeyId, RecoveredTenantKeyInfo recoveredTenantKeyInfo, Guid requestId)
	{
		ValidatePrimarySecondaryKeyVaultUris(customerPrimaryKeyVaultUri, customerSecondaryKeyVaultUri);
		Guid keyId = Rand.RandomValue<Guid>(new object[0]);
		TenantKeyData tenantKeyData = new TenantKeyData(keyId, new DecryptionInfo());
		Log.WriteTag(21082182u, Log.Tag.SiteKeyStore, Log.Level.Info, "Encrypting TenantKey [FunSiteId={0}] [TenantKeyId={1}] using [CustomerKeyPrimaryUri={2}] for BYOK", fundamentalSiteId, tenantKeyData.KeyIdString, customerPrimaryKeyVaultUri);
		Log.WriteTag(21839891u, Log.Tag.SiteKeyStore, Log.Level.Info, "Encrypting TenantKey [FunSiteId={0}] [TenantKeyId={1}] using [CustomerKeySecondaryUri={2}] for BYOK", fundamentalSiteId, tenantKeyData.KeyIdString, customerSecondaryKeyVaultUri);
		Tuple<TenantKeyData, TenantKeyData> result = TenantKeyOperations.GetEncryptedTenantKeyAsync(requestId, fundamentalSiteId, customerPrimaryKeyVaultUri, customerSecondaryKeyVaultUri, tenantKeyData).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter()
			.GetResult();
		TenantKeyData item = result.Item1;
		TenantKeyData item2 = result.Item2;
		RecoveryKeyInfo recoveryKeyInfo = GetRecoveryKeyInfo(fundamentalSiteId, tenantKeyData, requestId);
		if (recoveredTenantKeyInfo is UnencryptedRecoveredTenantKey unencryptedRecoveredTenantKey)
		{
			recoveredTenantKeyInfo = unencryptedRecoveredTenantKey.CreateEncryptRecoveredTenantKey(fundamentalSiteId, customerPrimaryKeyVaultUri, customerSecondaryKeyVaultUri, requestId);
		}
		SiteKeyData input = new SiteKeyData(SiteKeyData.GetNextSiteKeyId(oldfunSiteKeyId), tenantKeyData.KeyValue);
		SiteKeyData encryptedSiteKey = tenantKeyData.Encrypt(input);
		return new SiteKeyInfo(customerPrimaryKeyVaultUri, customerSecondaryKeyVaultUri, item, item2, recoveryKeyInfo, encryptedSiteKey, recoveredTenantKeyInfo);
	}

	private static RecoveryKeyInfo GetRecoveryKeyInfo(string fundamentalSiteId, TenantKeyData tenantKey, Guid requestId)
	{
		AbsHostRuntimeReadOnlyConfig absRuntimeConfig = HostServices.Singleton.GetAbsRuntimeConfig(requestId);
		if (absRuntimeConfig != null && absRuntimeConfig.RecoveryKeyConfig != null)
		{
			string keyId = absRuntimeConfig.RecoveryKeyConfig.KeyId;
			Log.WriteTag(24449929u, Log.Tag.SiteKeyStore, Log.Level.Info, "Encrypting TenantKey [FunSiteId={0}] [TenantKeyId={1}] using [RecoveryKeId={2}] for BYOK", fundamentalSiteId, tenantKey.KeyIdString, keyId);
			using RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider();
			rSACryptoServiceProvider.ImportCspBlob(absRuntimeConfig.RecoveryKeyConfig.RecoveryKey);
			byte[] key = rSACryptoServiceProvider.Encrypt(tenantKey.KeyValue.KEY, fOAEP: true);
			byte[] iv = rSACryptoServiceProvider.Encrypt(tenantKey.KeyValue.IV, fOAEP: true);
			TenantKeyData encryptedTenantKeyRecovery = new TenantKeyData(tenantKey.KeyId, new DecryptionInfo(key, iv));
			return new RecoveryKeyInfo(keyId, encryptedTenantKeyRecovery);
		}
		return null;
	}

	public AbsConfigBlobLocator<SiteKeyConfig> InitializeSite(string fundamentalSiteId, string siteId, Guid requestId)
	{
		Log.WriteTag(21082185u, Log.Tag.SiteKeyStore, Log.Level.Info, "Initializing site [SiteId={0}] having [FunSiteId={1}] for BYOK", siteId, fundamentalSiteId);
		AbsConfigBlobLocator<SiteKeyConfig> absSiteKeyConfigLocator = HostServices.Singleton.GetAbsSiteKeyConfigLocator(siteId);
		if (absSiteKeyConfigLocator != null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[SiteId={0}] already BYOK enabled", new object[1] { siteId }));
		}
		SiteKeyConfig siteKeyConfigForSiteKeyIds = SiteKeyConfigCache.GetSiteKeyConfigForSiteKeyIds(_blobStore, fundamentalSiteId, null, requestId, logCachedRetrieval: true);
		SiteKeyInfo currentSiteKeyInfo = siteKeyConfigForSiteKeyIds.GetCurrentSiteKeyInfo();
		Log.WriteTag(21082186u, Log.Tag.SiteKeyStore, Log.Level.Info, "Fetched TenantKeyInfo [FunSiteId={0}] [TenantKeyId={1}] [SiteKeyId={2}]", fundamentalSiteId, currentSiteKeyInfo.TenantKeyId, currentSiteKeyInfo.SiteKeyId);
		if (currentSiteKeyInfo.TenantKeyInfo.RecoveredTenantKeyInfo is EncryptedRecoveredTenantKey)
		{
			currentSiteKeyInfo.TenantKeyInfo.RecoveredTenantKeyInfo = null;
		}
		SiteKeyInfo siteKeyInfo = SiteKeyInfo.CreateSiteKeyInfo(requestId, siteId, currentSiteKeyInfo.TenantKeyInfo, "b");
		Log.WriteTag(21082187u, Log.Tag.SiteKeyStore, Log.Level.Info, "Created new SiteKeyInfo for [SiteId={0}] based on [TenantKeyId={1}]", siteId, currentSiteKeyInfo.TenantKeyId);
		AbsConfigBlobLocator<SiteKeyConfig> absConfigBlobLocator = InitializeSiteConfig(siteId, ref siteKeyInfo, requestId);
		if (absConfigBlobLocator == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[SiteId={0}] Failed to initialize SiteKeyConfig using [TenantKeyId={1}] [SiteKeyId={2}] having [FunSiteId={3}]", siteId, siteKeyInfo.TenantKeyId, siteKeyInfo.SiteKeyId, fundamentalSiteId));
		}
		Log.WriteTag(21082188u, Log.Tag.SiteKeyStore, Log.Level.Info, "[SiteId={0}] Initialized SiteKeyConfig [AbsId={1}] [TenantKeyId={2}] [SiteKeyId={3}] having [FundamentalSiteId={4}]", siteId, Utils.GetShortIdForLog(absConfigBlobLocator.AbsId), siteKeyInfo.TenantKeyId, siteKeyInfo.SiteKeyId, fundamentalSiteId);
		return absConfigBlobLocator;
	}

	public AbsConfigBlobLocator<SiteKeyConfig> UpdateSiteKeyConfigWithLatestTenantKey(string fundamentalSiteId, string siteId, Guid requestId)
	{
		Log.WriteTag(22614598u, Log.Tag.SiteKeyStore, Log.Level.Info, "Updating site [SiteId={0}] [FunSiteId={1}] for BYOK TenantKeyRoll ", siteId, fundamentalSiteId);
		AbsConfigBlobLocator<SiteKeyConfig> absSiteKeyConfigLocator = HostServices.Singleton.GetAbsSiteKeyConfigLocator(siteId);
		if (absSiteKeyConfigLocator == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[SiteId={0}] not enabled for BYOK", new object[1] { siteId }));
		}
		SiteKeyConfig siteKeyConfigForSiteKeyIds = SiteKeyConfigCache.GetSiteKeyConfigForSiteKeyIds(_blobStore, fundamentalSiteId, null, requestId, logCachedRetrieval: true);
		SiteKeyInfo currentSiteKeyInfo = siteKeyConfigForSiteKeyIds.GetCurrentSiteKeyInfo();
		Log.WriteTag(22614599u, Log.Tag.SiteKeyStore, Log.Level.Info, "Fetched TenantKeyInfo [FunSiteId={0}] [TenantKeyId={1}] [SiteKeyId={2}]", fundamentalSiteId, currentSiteKeyInfo.TenantKeyId, currentSiteKeyInfo.SiteKeyId);
		SiteKeyConfig siteKeyConfig = ValidateConfigParameters(siteId, absSiteKeyConfigLocator, requestId);
		SiteKeyInfo currentSiteKeyInfo2 = siteKeyConfig.GetCurrentSiteKeyInfo();
		Guid tenantKeyId = currentSiteKeyInfo2.TenantKeyId;
		string siteKeyId = currentSiteKeyInfo2.SiteKeyId;
		if (tenantKeyId == currentSiteKeyInfo.TenantKeyId)
		{
			Log.WriteTag(22614600u, Log.Tag.SiteKeyStore, Log.Level.Info, "[SiteId={0}] already updated to latest [TenantKeyId={1}] having [FunSiteId={2}] for BYOK TenantKeyRoll", siteId, currentSiteKeyInfo.TenantKeyId, fundamentalSiteId);
			return absSiteKeyConfigLocator;
		}
		SiteKeyConfig newSiteConfig = siteKeyConfig;
		newSiteConfig.UpdateTenantKey(requestId, currentSiteKeyInfo.TenantKeyInfo);
		SiteKeyInfo currentSiteKeyInfo3 = newSiteConfig.GetCurrentSiteKeyInfo();
		AbsConfigBlobLocator<SiteKeyConfig> absConfigBlobLocator = CreateNewSiteKeyConfigLocator(siteId, ref newSiteConfig, tenantKeyId, absSiteKeyConfigLocator, requestId);
		if (absConfigBlobLocator == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[SiteId={0}] Failed to roll SiteKeyConfig [OldTenantKeyId={1}] [NewTenantKeyId={2}] [OldSiteKeyId={3}] [NewSiteKeyId={4}] having [FundamentalSiteId={5}]", siteId, tenantKeyId, currentSiteKeyInfo.TenantKeyId, siteKeyId, currentSiteKeyInfo3.SiteKeyId, fundamentalSiteId));
		}
		currentSiteKeyInfo3 = newSiteConfig.GetCurrentSiteKeyInfo();
		Log.WriteTag(22614601u, Log.Tag.SiteKeyStore, Log.Level.Info, "[SiteId={0}] Rolled SiteKeyConfig [OldTenantKeyId={1}] [NewTenantKeyId={2}] [OldSiteKeyId={3}] [NewSiteKeyId={4}] having [FundamentalSiteId={5}]", siteId, tenantKeyId, currentSiteKeyInfo3.TenantKeyId, siteKeyId, currentSiteKeyInfo3.SiteKeyId, fundamentalSiteId);
		return absConfigBlobLocator;
	}

	public void ClearSiteKeyConfigCache(string siteId)
	{
		SiteKeyConfigCache.InvalidateSiteKeyConfigCache(siteId);
	}

	private AbsConfigBlobLocator<SiteKeyConfig> InitializeSiteConfig(string siteId, ref SiteKeyInfo siteKeyInfo, Guid requestId)
	{
		Log.WriteTag(21082190u, Log.Tag.SiteKeyStore, Log.Level.Info, "Initializing Site [SiteId={0}] using [SiteKeyId={1}]", siteId, siteKeyInfo.SiteKeyId);
		if (SiteKeyConfigCache.IsSiteKeyConfigCached(siteId))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "SiteKeyConfig already initialized for [Site={0}]", new object[1] { siteId }));
		}
		SiteKeyConfig siteKeyConfig = new SiteKeyConfig(requestId, siteId, siteKeyInfo);
		AbsConfigBlobLocator<SiteKeyConfig> absConfigBlobLocator = AbsConfigBlobLocator<SiteKeyConfig>.Write(_blobStore, siteKeyConfig, requestId);
		string text = string.Join(",", siteKeyConfig.SiteKeyIDs);
		if (absConfigBlobLocator == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not initialize [Site={0}] using SiteKeyConfigLocator with [SiteKeyIDs={1}]. Creating locator failed", new object[2] { siteId, text }));
		}
		Guid tenantKeyId = siteKeyInfo.TenantKeyId;
		if (HostServices.Singleton.PutAbsSiteKeyConfigLocator(siteId, absConfigBlobLocator, null, tenantKeyId, null))
		{
			if (!SiteKeyConfigCache.InitializeSiteKeyConfig(siteId, siteKeyConfig))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not initialize [Site={0}] using SiteKeyConfigLocator with [SiteKeyIDs={1}]. Adding config failed", new object[2] { siteId, text }));
			}
			Log.WriteTag(20026906u, Log.Tag.SiteKeyStore, Log.Level.Info, "[Site={0}] initialized SiteKeyConfigLocator with [AbsId={1}] [SiteKeyIDs={2}] [TenantKeyId={3}]", siteId, Utils.GetShortIdForLog(absConfigBlobLocator.AbsId), text, tenantKeyId);
		}
		else
		{
			AbsConfigBlobLocator<SiteKeyConfig> absSiteKeyConfigLocator = HostServices.Singleton.GetAbsSiteKeyConfigLocator(siteId);
			if (absSiteKeyConfigLocator == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not initialize [Site={0}] using SiteKeyConfigLocator with [SiteKeyIDs={1}]. Storing locator failed", new object[2] { siteId, text }));
			}
			absConfigBlobLocator = absSiteKeyConfigLocator;
			siteKeyConfig = absSiteKeyConfigLocator.GetConfig(_blobStore, requestId);
			siteKeyInfo = siteKeyConfig.GetCurrentSiteKeyInfo();
			SiteKeyConfigCache.InitializeSiteKeyConfig(siteId, siteKeyConfig);
			Log.WriteTag(25236873u, Log.Tag.SiteKeyStore, Log.Level.Info, "[Site={0}] already initialized with SiteKeyConfigLocator with [AbsId={1}] [SiteKeyIDs={2}] [TenantKeyId={3}]", siteId, Utils.GetShortIdForLog(absConfigBlobLocator.AbsId), text, siteKeyInfo.TenantKeyId);
		}
		return absConfigBlobLocator;
	}

	internal void RollSiteKeyConfig(string siteId, AbsConfigBlobLocator<SiteKeyConfig> oldConfigLocator, Guid requestId)
	{
		SiteKeyConfig siteKeyConfig = ValidateConfigParameters(siteId, oldConfigLocator, requestId);
		SiteKeyInfo currentSiteKeyInfo = siteKeyConfig.GetCurrentSiteKeyInfo();
		string nextSiteKeyId = SiteKeyData.GetNextSiteKeyId(currentSiteKeyInfo.SiteKeyId);
		SiteKeyInfo newSiteKeyInfo = SiteKeyInfo.CreateSiteKeyInfo(requestId, siteId, currentSiteKeyInfo.TenantKeyInfo, nextSiteKeyId);
		AbsConfigBlobLocator<SiteKeyConfig> absConfigBlobLocator = CreateNewSiteKeyConfig(siteId, ref newSiteKeyInfo, oldConfigLocator, siteKeyConfig, requestId);
		if (absConfigBlobLocator == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Failed to roll SiteKeyConfig [SiteId={0}] [OldTenantKeyId={1}] [NewTenantKeyId={2}] [OldSiteKeyId={3}] [NewSiteKeyId={4}]", siteId, currentSiteKeyInfo.TenantKeyId, newSiteKeyInfo.TenantKeyId, currentSiteKeyInfo.SiteKeyId, newSiteKeyInfo.SiteKeyId));
		}
		Log.WriteTag(22381792u, Log.Tag.SiteKeyStore, Log.Level.Info, "Rolled SiteKeyConfig [SiteId={0}] [OldTenantKeyId={1}] [NewTenantKeyId={2}] [OldSiteKeyId={3}] [NewSiteKeyId={4}]", siteId, currentSiteKeyInfo.TenantKeyId, newSiteKeyInfo.TenantKeyId, currentSiteKeyInfo.SiteKeyId, newSiteKeyInfo.SiteKeyId);
	}

	private SiteKeyConfig ValidateConfigParameters(string siteId, AbsConfigBlobLocator<SiteKeyConfig> configLocator, Guid requestId)
	{
		if (string.IsNullOrWhiteSpace(siteId))
		{
			throw new ArgumentException("siteId");
		}
		if (configLocator == null)
		{
			throw new ArgumentNullException("oldConfigLocator");
		}
		SiteKeyConfig config = configLocator.GetConfig(_blobStore, requestId);
		if (string.IsNullOrWhiteSpace(config.SiteId))
		{
			throw new InvalidOperationException("Old config is missing site Id");
		}
		if (config.SiteId != siteId)
		{
			throw new InvalidOperationException("Old config SiteId does not match with provided SiteId");
		}
		if (config.SiteKeyInfoCount == 0)
		{
			throw new InvalidOperationException("Old config is missing site keys");
		}
		return config;
	}

	private AbsConfigBlobLocator<SiteKeyConfig> CreateNewSiteKeyConfig(string siteId, ref SiteKeyInfo newSiteKeyInfo, AbsConfigBlobLocator<SiteKeyConfig> oldConfigLocator, SiteKeyConfig oldConfig, Guid requestId)
	{
		SiteKeyInfo currentSiteKeyInfo = oldConfig.GetCurrentSiteKeyInfo();
		SiteKeyConfig newSiteConfig = new SiteKeyConfig(requestId, siteId, newSiteKeyInfo, oldConfigLocator);
		newSiteConfig.AddSiteKeyInfos(oldConfig);
		AbsConfigBlobLocator<SiteKeyConfig> result = CreateNewSiteKeyConfigLocator(siteId, ref newSiteConfig, currentSiteKeyInfo.TenantKeyId, oldConfigLocator, requestId);
		newSiteKeyInfo = newSiteConfig.GetCurrentSiteKeyInfo();
		return result;
	}

	private AbsConfigBlobLocator<SiteKeyConfig> CreateNewSiteKeyConfigLocator(string siteId, ref SiteKeyConfig newSiteConfig, Guid oldTenantKeyId, AbsConfigBlobLocator<SiteKeyConfig> oldConfigLocator, Guid requestId)
	{
		AbsConfigBlobLocator<SiteKeyConfig> absConfigBlobLocator = AbsConfigBlobLocator<SiteKeyConfig>.Write(_blobStore, newSiteConfig, requestId);
		string text = string.Join(",", newSiteConfig.SiteKeyIDs);
		Guid tenantKeyId = newSiteConfig.GetCurrentSiteKeyInfo().TenantKeyId;
		if (!HostServices.Singleton.PutAbsSiteKeyConfigLocator(siteId, absConfigBlobLocator, oldConfigLocator, tenantKeyId, oldTenantKeyId))
		{
			AbsConfigBlobLocator<SiteKeyConfig> absSiteKeyConfigLocator = HostServices.Singleton.GetAbsSiteKeyConfigLocator(siteId);
			SiteKeyConfig config = absSiteKeyConfigLocator.GetConfig(_blobStore, requestId);
			Guid tenantKeyId2 = config.GetCurrentSiteKeyInfo().TenantKeyId;
			if (tenantKeyId2 == oldTenantKeyId)
			{
				Log.WriteTag(20735648u, Log.Tag.SiteKeyStore, Log.Level.Error, "Could not update [Site={0}] using SiteKeyConfigLocator with [SiteKeyIDs={1}]. Updating locator failed. [OldTenantKeyId={2}] [NewTenantKeyId={3}]", siteId, text, oldTenantKeyId, tenantKeyId);
				return null;
			}
			absConfigBlobLocator = absSiteKeyConfigLocator;
			newSiteConfig = config;
			text = string.Join(",", newSiteConfig.SiteKeyIDs);
			tenantKeyId = newSiteConfig.GetCurrentSiteKeyInfo().TenantKeyId;
			Log.WriteTag(25236874u, Log.Tag.SiteKeyStore, Log.Level.Info, "[Site={0}] [OldTenantKeyId={1}] already updated SiteKeyConfigLocator with [NewTenantKeyId={2}] [ConfigLocatorAbsId={3}] [SiteKeyIDs={4}]", siteId, oldTenantKeyId, tenantKeyId, Utils.GetShortIdForLog(absConfigBlobLocator.AbsId), text);
		}
		SiteKeyConfigCache.UpdateSiteKeyConfig(siteId, newSiteConfig);
		Log.WriteTag(20735649u, Log.Tag.SiteKeyStore, Log.Level.Info, "[Site={0}] [OldTenantKeyId={1}] updated cached SiteKeyConfig with [NewTenantKeyId={2}] [SiteKeyIDs={3}] ", siteId, oldTenantKeyId, tenantKeyId, text);
		return absConfigBlobLocator;
	}

	internal SiteKeyInfo GetSiteKeyInfo(string siteId, string siteKeyId, Guid requestId)
	{
		if (string.IsNullOrWhiteSpace(siteKeyId))
		{
			throw new ArgumentException("siteKeyId");
		}
		SiteKeyConfig siteKeyConfig = SiteKeyConfigCache.GetSiteKeyConfig(_blobStore, siteId, siteKeyId, requestId);
		return siteKeyConfig.GetSiteKeyInfo(siteKeyId);
	}

	internal SiteKeyData GetSiteKeyData(string siteId, string siteKeyId, Guid requestId)
	{
		if (string.IsNullOrWhiteSpace(siteKeyId))
		{
			throw new ArgumentException("siteKeyId");
		}
		return SiteKeyConfigCache.GetSiteKeyConfig(_blobStore, siteId, siteKeyId, requestId)?.GetSiteKeyData(requestId, siteKeyId);
	}

	internal void LoadSiteKeyConfigForWrite(string siteId, RequestInfo requestInfo)
	{
		if (requestInfo.RequestConditions.UseSiteKeyData)
		{
			SiteKeyConfigCache.GetSiteKeyConfigForSiteKeyIds(_blobStore, siteId, null, requestInfo.HostRequestId, logCachedRetrieval: true);
		}
	}

	internal void LoadSiteKeyConfigForGet(string siteId, IEnumerable<char> requiredSiteKeyIds, RequestInfo requestInfo)
	{
		if (requiredSiteKeyIds == null)
		{
			throw new ArgumentNullException("requiredSiteKeyIds");
		}
		SiteKeyConfigCache.GetSiteKeyConfigForSiteKeyIds(_blobStore, siteId, requiredSiteKeyIds, requestInfo.HostRequestId, logCachedRetrieval: true);
	}

	public List<AbsInfoWithLocator> EncryptAbsInfosUsingSiteKey(string siteId, IEnumerable<byte[]> absInfos, RequestInfo requestInfo)
	{
		if (!requestInfo.RequestConditions.UseSiteKeyData)
		{
			throw new InvalidOperationException("Invalid requestConditions specified. UseSiteKeyData should be true.");
		}
		SiteKeyInfo currentSiteKeyInfo = GetCurrentSiteKeyInfo(siteId, requestInfo.HostRequestId);
		if (currentSiteKeyInfo == null)
		{
			throw new InvalidOperationException("No valid SiteKeyId available for encrypting AbsInfos");
		}
		List<AbsInfoWithLocator> list = new List<AbsInfoWithLocator>();
		foreach (byte[] absInfo2 in absInfos)
		{
			AbsInfo absInfo = AbsInfo.Deserialize(absInfo2);
			absInfo.Partition = siteId;
			if (!string.IsNullOrWhiteSpace(absInfo.SiteKeyId))
			{
				if (absInfo.SiteKeyId == currentSiteKeyInfo.SiteKeyId)
				{
					Log.WriteTag(20735680u, Log.Tag.SiteKeyStore, Log.Level.Warning, "Trying to re-encrypt [AbsInfo={0}] using [SiteKeyId={1}]", absInfo.ExtendedInfoForLog, currentSiteKeyInfo.SiteKeyId);
					list.Add(new AbsInfoWithLocator(absInfo, _blobStore.GetLocatorId(absInfo)));
					continue;
				}
				ApplySiteKeyDataForGetBlob(siteId, absInfo, requestInfo);
				absInfo.SiteKeyId = null;
			}
			ApplySiteKeyDataForWriteBlob(siteId, absInfo, requestInfo);
			list.Add(new AbsInfoWithLocator(absInfo, _blobStore.GetLocatorId(absInfo)));
		}
		return list;
	}

	internal void ApplySiteKeyDataForWriteBlob(string siteId, AbsInfo absInfo, RequestInfo requestInfo)
	{
		if (!requestInfo.RequestConditions.UseSiteKeyData)
		{
			return;
		}
		string extendedInfoForLog = absInfo.ExtendedInfoForLog;
		HostRequestMetrics hostRequestMetrics = requestInfo.HostRequestMetrics;
		using (hostRequestMetrics.GetTimeCounter(requestInfo.HostRequestId, MetricsType.ApplySiteKeyForWriteBlob, extendedInfoForLog))
		{
			SiteKeyData currentSiteKeyData = GetCurrentSiteKeyData(siteId, requestInfo.HostRequestId);
			if (currentSiteKeyData == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not obtain current SiteKeyData for [SiteId={0}]", new object[1] { absInfo.Partition }));
			}
			if (!string.IsNullOrWhiteSpace(absInfo.SiteKeyId))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "SiteKeyData [SiteKeyId={0}] is already applied to [Blob={1}]", new object[2] { absInfo.SiteKeyId, absInfo.ExtendedInfoForLog }));
			}
			absInfo.DecryptionInfo.KEY = Utils.GetEncryptedKey(absInfo.DecryptionInfo.KEY, currentSiteKeyData.KeyValue);
			absInfo.SiteKeyId = currentSiteKeyData.KeyId;
		}
	}

	internal IList<AbsInfoWithLocator> DecryptAbsInfosUsingSiteKey(string siteId, IEnumerable<byte[]> absInfoStreams, RequestInfo requestInfo)
	{
		List<AbsInfoWithLocator> list = new List<AbsInfoWithLocator>();
		foreach (byte[] absInfoStream in absInfoStreams)
		{
			AbsInfo absInfo = AbsInfo.Deserialize(absInfoStream);
			ApplySiteKeyDataForGetBlob(siteId, absInfo, requestInfo);
			absInfo.SiteKeyId = null;
			list.Add(new AbsInfoWithLocator(absInfo, _blobStore.GetLocatorId(absInfo)));
		}
		return list;
	}

	internal void ApplySiteKeyDataForGetBlob(string siteId, AbsInfo absInfo, RequestInfo requestInfo)
	{
		if (string.IsNullOrWhiteSpace(absInfo.SiteKeyId))
		{
			return;
		}
		string extendedInfoForLog = absInfo.ExtendedInfoForLog;
		HostRequestMetrics hostRequestMetrics = requestInfo.HostRequestMetrics;
		using (hostRequestMetrics.GetTimeCounter(requestInfo.HostRequestId, MetricsType.ApplySiteKeyForGetBlob, extendedInfoForLog))
		{
			SiteKeyData siteKeyData = GetSiteKeyData(siteId, absInfo.SiteKeyId, requestInfo.HostRequestId);
			if (siteKeyData == null || absInfo.SiteKeyId != siteKeyData.KeyId)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not obtain current SiteKeyData for [Blob={0}] [SiteKeyId={1}]", new object[2] { absInfo.ExtendedInfoForLog, absInfo.SiteKeyId }));
			}
			absInfo.DecryptionInfo.KEY = Utils.GetDecryptedKey(absInfo.DecryptionInfo.KEY, siteKeyData.KeyValue);
		}
	}

	public string GetCurrentSiteKeyId(string siteId, Guid requestId)
	{
		return SiteKeyConfigCache.GetSiteKeyConfigForSiteKeyIds(_blobStore, siteId, null, requestId)?.GetCurrentSiteKeyInfo()?.SiteKeyId;
	}

	internal SiteKeyInfo GetCurrentSiteKeyInfo(string siteId, Guid requestId)
	{
		return SiteKeyConfigCache.GetSiteKeyConfigForSiteKeyIds(_blobStore, siteId, null, requestId)?.GetCurrentSiteKeyInfo();
	}

	internal SiteKeyData GetCurrentSiteKeyData(string siteId, Guid requestId)
	{
		return SiteKeyConfigCache.GetSiteKeyConfigForSiteKeyIds(_blobStore, siteId, null, requestId)?.GetCurrentSiteKeyData(requestId);
	}

	private static void ValidatePrimarySecondaryKeyVaultUris(Uri primaryKeyVaultUri, Uri secondaryKeyVaultUri)
	{
		if (primaryKeyVaultUri.Host.Equals(secondaryKeyVaultUri.Host, StringComparison.OrdinalIgnoreCase))
		{
			throw new TenantKeyOperationException(TenantKeyOperationErrorCode.SamePrimarySecondaryUri, string.Format(CultureInfo.InvariantCulture, "Can not use same [KeyVault={0}] for primary and secondary", new object[1] { primaryKeyVaultUri.Host }));
		}
	}
}
