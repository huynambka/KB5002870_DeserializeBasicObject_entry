using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Internal.Diagnostics;

namespace AbsBlobStore;

internal static class TenantKeyOperations
{
	internal static async Task<TenantKeyOperationResult> GetDecryptedTenantKeyAsync(Guid requestId, string siteId, TenantKeyInfo tenantKeyInfo)
	{
		using (Log.LogContext.Create(requestId))
		{
			Task primaryKeyVaultTask = null;
			TenantKeyOperationResult result = new TenantKeyOperationResult(requestId);
			TenantKeyOperationResult primaryResult = new TenantKeyOperationResult(requestId)
			{
				KeyUsed = TenantKeyType.Primary
			};
			TenantKeyOperationResult secondaryResult = new TenantKeyOperationResult(requestId)
			{
				KeyUsed = TenantKeyType.Secondary
			};
			try
			{
				using DecryptTenantKeyContext context = new DecryptTenantKeyContext(requestId, result);
				primaryKeyVaultTask = DecryptTenantKeyAsync(requestId, HostServices.Singleton.PrimaryKeyVaultDelay, siteId, tenantKeyInfo.CustomerPrimaryKeyUri, tenantKeyInfo.EncryptedTenantKeyPrimary, context, primaryResult);
				Task secondaryKeyVaultTask = DecryptTenantKeyAsync(requestId, HostServices.Singleton.SecondaryKeyVaultDelay, siteId, tenantKeyInfo.CustomerSecondaryKeyUri, tenantKeyInfo.EncryptedTenantKeySecondary, context, secondaryResult);
				await Task.WhenAll(primaryKeyVaultTask, secondaryKeyVaultTask).ConfigureAwait(continueOnCapturedContext: false);
				HostServices.Singleton.StartLoggingCorrelationId(requestId);
			}
			catch (TaskCanceledException ex)
			{
				string text = ((ex.Task == primaryKeyVaultTask) ? "Primary" : "Secondary");
				Log.WriteTag(21839892u, Log.Tag.SiteKeyStore, Log.Level.Info, "Cancelled {0} KeyVault fetch. Exception {1}", text, ex);
			}
			Log.WriteTag(21839893u, Log.Tag.SiteKeyStore, Log.Level.Info, "KeyVault decryption PrimaryResult {0}", primaryResult);
			Log.WriteTag(21839894u, Log.Tag.SiteKeyStore, Log.Level.Info, "KeyVault decryption SecondaryResult {0}", secondaryResult);
			if (!primaryResult.IsCancelled && !primaryResult.IsSuccess)
			{
				Log.WriteTag(21839895u, Log.Tag.SiteKeyStore, Log.Level.Error, "Failed KeyVault decryption using Primary [Uri={0}]. Exception {1}", tenantKeyInfo.CustomerPrimaryKeyUri, primaryResult.Exception);
			}
			if (!secondaryResult.IsCancelled && !secondaryResult.IsSuccess)
			{
				Log.WriteTag(21839896u, Log.Tag.SiteKeyStore, Log.Level.Error, "Failed KeyVault decryption using Secondary [Uri={0}]. Exception {1}", tenantKeyInfo.CustomerSecondaryKeyUri, secondaryResult.Exception);
			}
			if (primaryResult.IsSuccess && primaryResult.Output != null)
			{
				result.CopyFrom(primaryResult);
			}
			else if (secondaryResult.IsSuccess && secondaryResult.Output != null)
			{
				result.CopyFrom(secondaryResult);
			}
			if (result.Output == null)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "Could not decrypt tenant key using any customer key Uris. [CustomerPrimaryKeyUri={0}] [CustomerSecondaryKeyUri={1}]", new object[2] { tenantKeyInfo.CustomerPrimaryKeyUri, tenantKeyInfo.CustomerSecondaryKeyUri });
				result.Exception = new AggregateException(message, primaryResult.Exception, secondaryResult.Exception);
				result.ErrorCode = primaryResult.ErrorCode;
				result.ChainedErrorCode = secondaryResult.ErrorCode;
			}
			return result;
		}
	}

	internal static async Task<Tuple<TenantKeyData, TenantKeyData>> GetEncryptedTenantKeyAsync(Guid requestId, string siteId, Uri customerPrimaryKeyUri, Uri customerSecondaryKeyUri, TenantKeyData tenantKey)
	{
		using (Log.LogContext.Create(requestId))
		{
			Task primaryKeyVaultTask = null;
			TenantKeyOperationResult primaryResult = new TenantKeyOperationResult(requestId)
			{
				KeyUsed = TenantKeyType.Primary
			};
			TenantKeyOperationResult secondaryResult = new TenantKeyOperationResult(requestId)
			{
				KeyUsed = TenantKeyType.Secondary
			};
			try
			{
				primaryKeyVaultTask = EncryptTenantKeyAsync(requestId, siteId, customerPrimaryKeyUri, tenantKey, CancellationToken.None, primaryResult);
				Task secondaryKeyVaultTask = EncryptTenantKeyAsync(requestId, siteId, customerSecondaryKeyUri, tenantKey, CancellationToken.None, secondaryResult);
				await Task.WhenAll(primaryKeyVaultTask, secondaryKeyVaultTask).ConfigureAwait(continueOnCapturedContext: false);
				HostServices.Singleton.StartLoggingCorrelationId(requestId);
			}
			catch (TaskCanceledException ex)
			{
				string text = ((ex.Task == primaryKeyVaultTask) ? "Primary" : "Secondary");
				Log.WriteTag(21839897u, Log.Tag.SiteKeyStore, Log.Level.Info, "Cancelled {0} KeyVault fetch", text);
				return null;
			}
			Log.WriteTag(21839898u, Log.Tag.SiteKeyStore, Log.Level.Info, "KeyVault encryption [PrimaryResult={0}]", primaryResult);
			Log.WriteTag(21839899u, Log.Tag.SiteKeyStore, Log.Level.Info, "KeyVault encryption [SecondaryResult={0}]", secondaryResult);
			if (!primaryResult.IsSuccess)
			{
				Log.WriteTag(21839900u, Log.Tag.SiteKeyStore, Log.Level.Error, "Failed KeyVault encryption using Primary [Uri={0}] [Cancelled={1}] Exception {2}", customerPrimaryKeyUri, primaryResult.IsCancelled, primaryResult.Exception);
			}
			if (!secondaryResult.IsSuccess)
			{
				Log.WriteTag(21839901u, Log.Tag.SiteKeyStore, Log.Level.Error, "Failed KeyVault encryption using Secondary [Uri={0}] [Cancelled={1}] Exception {2}", customerSecondaryKeyUri, secondaryResult.IsCancelled, secondaryResult.Exception);
			}
			if (!primaryResult.IsSuccess || !secondaryResult.IsSuccess || primaryResult.Output == null || secondaryResult.Output == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not successfully encrypt TenantKey using primary / secondary key. [PrimaryResult={0}] [SecondaryResult={1}]", new object[2] { primaryResult, secondaryResult }));
			}
			return new Tuple<TenantKeyData, TenantKeyData>(primaryResult.Output, secondaryResult.Output);
		}
	}

	private static async Task DecryptTenantKeyAsync(Guid requestId, int millisecondsDelay, string siteId, Uri keyUri, TenantKeyData encryptedTenantKey, DecryptTenantKeyContext context, TenantKeyOperationResult result)
	{
		try
		{
			await context.OnPreExecute(millisecondsDelay, result).ConfigureAwait(continueOnCapturedContext: false);
			HostServices.Singleton.StartLoggingCorrelationId(requestId);
			if (result.IsCancelled)
			{
				Log.WriteTag(21839902u, Log.Tag.SiteKeyStore, Log.Level.Info, "Cancelled DecryptTenantKey from [Uri={0}]", keyUri);
				return;
			}
			Log.WriteTag(21839903u, Log.Tag.SiteKeyStore, Log.Level.Info, "Decrypting [TenantKeyId={0}] using [KeyVaultUri={1}]", encryptedTenantKey.KeyId, keyUri);
			TenantKeyData tenantKey = await HostServices.Singleton.DecryptTenantKeyAsync(requestId, siteId, keyUri, encryptedTenantKey, context.CancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			HostServices.Singleton.StartLoggingCorrelationId(requestId);
			result.RequestId = requestId;
			if (tenantKey != null)
			{
				result.ErrorCode = TenantKeyOperationErrorCode.Nil;
			}
			result.Output = tenantKey;
		}
		catch (Exception exception)
		{
			HandleVaultException("Decryption", encryptedTenantKey.KeyId, keyUri, exception, result);
		}
		context.OnPostExecute(result);
	}

	internal static async Task EncryptTenantKeyAsync(Guid requestId, string siteId, Uri keyUri, TenantKeyData tenantKey, CancellationToken cancellationToken, TenantKeyOperationResult result)
	{
		using (Log.LogContext.Create(requestId))
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				Log.WriteTag(21839906u, Log.Tag.SiteKeyStore, Log.Level.Info, "Encrypting [TenantKeyId={0}] using KeyVault {1}", tenantKey.KeyId, keyUri);
				TenantKeyData encryptedTenantKey = await HostServices.Singleton.EncryptTenantKeyAsync(requestId, siteId, keyUri, tenantKey, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				HostServices.Singleton.StartLoggingCorrelationId(requestId);
				result.RequestId = requestId;
				if (encryptedTenantKey != null)
				{
					result.ErrorCode = TenantKeyOperationErrorCode.Nil;
				}
				result.Output = encryptedTenantKey;
			}
			catch (Exception exception)
			{
				HandleVaultException("Encryption", tenantKey.KeyId, keyUri, exception, result);
			}
		}
	}

	internal static void HandleVaultException(string operation, Guid tenantKeyId, Uri keyUri, Exception exception, TenantKeyOperationResult result)
	{
		result.Exception = exception;
		if (exception is TenantKeyOperationException ex)
		{
			result.ErrorCode = ex.ErrorCode;
		}
		if (result.ErrorCode == TenantKeyOperationErrorCode.Uninitialized || result.ErrorCode == TenantKeyOperationErrorCode.Unknown)
		{
			result.ErrorCode = TenantKeyOperationErrorCode.Unknown;
			if (exception is TaskCanceledException)
			{
				result.ErrorCode = TenantKeyOperationErrorCode.Canceled;
				Log.WriteTag(21839904u, Log.Tag.SiteKeyStore, Log.Level.Info, "Cancelled [Operation={0}] on TenantKey using [Uri={1}]", operation, keyUri);
				return;
			}
			if (exception is HttpException ex3)
			{
				result.Exception = ex3;
				switch (ex3.GetHttpCode())
				{
				case 403:
					result.ErrorCode = TenantKeyOperationErrorCode.Forbidden;
					break;
				case 404:
					result.ErrorCode = TenantKeyOperationErrorCode.NotFound;
					break;
				case 503:
					result.ErrorCode = TenantKeyOperationErrorCode.ServiceUnavailable;
					break;
				default:
					result.ErrorCode = TenantKeyOperationErrorCode.Unknown;
					break;
				}
			}
		}
		uint tagId = GenerateKeyVaultErrorCodeTag(result.ErrorCode);
		Log.WriteTag(tagId, Log.Tag.SiteKeyStore, Log.Level.Error, "[Operation={0}] failed for [TenantKeyId={1}] using [KeyVaultUri={2}] [ErrorCode={3}] Error {4}", operation, tenantKeyId, keyUri, result.ErrorCode, exception);
	}

	private static uint GenerateKeyVaultErrorCodeTag(TenantKeyOperationErrorCode errCode)
	{
		return errCode switch
		{
			TenantKeyOperationErrorCode.Unknown => TaggingUtilities.ReserveTag(22374537u), 
			TenantKeyOperationErrorCode.Canceled => TaggingUtilities.ReserveTag(22374538u), 
			TenantKeyOperationErrorCode.Forbidden => TaggingUtilities.ReserveTag(22374539u), 
			TenantKeyOperationErrorCode.ServiceUnavailable => TaggingUtilities.ReserveTag(22374540u), 
			_ => TaggingUtilities.ReserveTag(22374541u), 
		};
	}
}
