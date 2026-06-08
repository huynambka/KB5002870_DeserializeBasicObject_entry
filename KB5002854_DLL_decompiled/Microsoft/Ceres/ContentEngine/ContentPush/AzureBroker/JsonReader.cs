using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Microsoft.Ceres.Common.Utils.Diagnostics;
using Microsoft.Ceres.ContentEngine.ContentPush.AzurePushApi;
using Microsoft.Ceres.ContentEngine.ContentPush.Encryption;
using Microsoft.Ceres.ContentEngine.ContentPush.MigrationAzureApi;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;

internal static class JsonReader
{
	private static readonly TimeSpan DefaultOperationTimeToLive = TimeSpan.FromMinutes(15.0);

	public static AzureFeedingItem ToAzureFeedingItem(Operation op, string ssaId, X509Store keystore)
	{
		Guid.TryParse(ssaId, out var result);
		string content = Decrypt(op.encryptedContent, keystore);
		return new AzureFeedingItem(ParseType(op.type), new Guid(op.tenant), op.callbackHref, new Guid(op.correlationId), op.indexSystem, op.localId, content, (op.encryptedContent != null) ? op.encryptedContent.encryption : null, op.version, op.priority, op.origin, result, op.targetContentFarm, op.indexType, op.indexName, op.clientId, op.updateGroup, op.hideFromAnalytics, op.siteCollectionId, op.webId, op.listId, op.uniqueId, GetDeadline(op), op.groupId, op.customPayload, op.isModernGroup, op.geoLocation);
	}

	private static string Decrypt(Operation.Content c, X509Store keystore)
	{
		if (c == null)
		{
			return null;
		}
		if (c.encryption.Equals("none", StringComparison.OrdinalIgnoreCase))
		{
			byte[] bytes = Convert.FromBase64String(c.data);
			return Encoding.UTF8.GetString(bytes);
		}
		if (c.encryption.Equals("xmlenc", StringComparison.OrdinalIgnoreCase))
		{
			return Encryptor.DecryptString(c.data, keystore);
		}
		throw new InvalidDataException("Invalid encryption \"" + c.encryption + "\", don't know how to handle content.");
	}

	internal static string Reencrypt(string encryption, string decryptedContent, string targetContentFarm)
	{
		if (decryptedContent == null)
		{
			return null;
		}
		if (encryption.Equals("none", StringComparison.OrdinalIgnoreCase))
		{
			return decryptedContent;
		}
		if (encryption.Equals("xmlenc", StringComparison.OrdinalIgnoreCase))
		{
			IList<X509Certificate2> certificates = ContentFarmCertManager.Instance.GetTargetContentFarmInfo(targetContentFarm).Certificates;
			return string.Format(CultureInfo.InvariantCulture, "\"{0}\"", new object[1] { Encryptor.EncryptString(decryptedContent, certificates) });
		}
		throw new InvalidDataException("Invalid encryption \"" + encryption + "\", don't know how to handle content.");
	}

	private static AzureFeedingItem.OperationType ParseType(string type)
	{
		if (!Enum.TryParse<AzureFeedingItem.OperationType>(type.ToLower(), ignoreCase: true, out var result))
		{
			throw new InvalidDataException("Invalid type " + type + ", must be \"insert\", \"delete\", or \"update\"");
		}
		return result;
	}

	internal static List<AzureFeedingItem> CreateFeedingItems(IEnumerable<Request> requests, string farmId, string ssaId, X509Store keystore, PerformanceCounter performanceCounter)
	{
		List<AzureFeedingItem> list = new List<AzureFeedingItem>();
		Stopwatch decryptTimer = Stopwatch.StartNew();
		foreach (Request request in requests)
		{
			Operation operation = request.GetOperation();
			Guid.TryParse(operation.correlationId, out var result);
			try
			{
				ULS.CorrelationStart(result);
				AzureFeedingItem item = CreateItem(operation, farmId, ssaId, keystore, decryptTimer, performanceCounter);
				list.Add(item);
			}
			finally
			{
				ULS.CorrelationEnd();
			}
		}
		return list;
	}

	private static AzureFeedingItem CreateItem(Operation op, string farmId, string ssaId, X509Store keystore, Stopwatch decryptTimer, PerformanceCounter performanceCounter)
	{
		AzureFeedingItem azureFeedingItem;
		try
		{
			decryptTimer.Restart();
			azureFeedingItem = ToAzureFeedingItem(op, ssaId, keystore);
			decryptTimer.Stop();
			performanceCounter.Increment((Counter)250, decryptTimer.ElapsedMilliseconds, 1L);
		}
		catch (ArgumentException ex)
		{
			azureFeedingItem = CreateErrorFeedingItem(op, farmId, ssaId, "Failed creating feeding item due to ArgumentException:" + ex.ParamName, transient: false, ex);
		}
		catch (FormatException ex2)
		{
			azureFeedingItem = CreateErrorFeedingItem(op, farmId, ssaId, "Failed creating feeding item because of invalid data formatting", transient: false, ex2);
		}
		catch (InvalidDataException ex3)
		{
			azureFeedingItem = CreateErrorFeedingItem(op, farmId, ssaId, "Failed creating feeding item because of invalid data", transient: false, ex3);
		}
		catch (CryptographicException ex4)
		{
			azureFeedingItem = CreateErrorFeedingItem(op, farmId, ssaId, "Failed creating feeding item because of invalid encryption: " + ex4.Message, transient: false, ex4);
		}
		catch (CertificateNotSyncedException ex5)
		{
			azureFeedingItem = CreateErrorFeedingItem(op, farmId, ssaId, "Failed creating feeding item because certificate hasn't been synced yet: " + ex5.Message, transient: true, ex5);
		}
		if (azureFeedingItem == null)
		{
			azureFeedingItem = CreateErrorFeedingItem(op, farmId, ssaId, "Failed to create feeding item, unknown error", transient: false);
		}
		if (azureFeedingItem.Status != null && azureFeedingItem.Status.Status == AzureFeedingStatus.StatusType.Failure)
		{
			performanceCounter.Increment((Counter[])(object)new Counter[2]
			{
				(Counter)248,
				(Counter)249
			});
		}
		return azureFeedingItem;
	}

	private static AzureFeedingItem CreateErrorFeedingItem(Operation op, string farmId, string ssaId, string errorMessage, bool transient, Exception ex = null)
	{
		ULS.SendTraceTag(6344789u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Azure Broker: Failed to create feeding item for item with callback href {0}, localid {1}, version {2}, correlation {3}, transient {4}: {5}{6}", new object[7]
		{
			op.callbackHref,
			op.localId,
			op.version,
			op.correlationId,
			transient,
			errorMessage,
			(ex != null) ? $". Exception: {ex.GetType()} {ex.StackTrace}" : string.Empty
		});
		Guid.TryParse(op.correlationId, out var result);
		Guid.TryParse(op.tenant, out var result2);
		Guid.TryParse(ssaId, out var result3);
		string systemIdentifier = farmId;
		if (!string.IsNullOrEmpty(op.targetContentFarm))
		{
			systemIdentifier = op.targetContentFarm;
		}
		AzureFeedingItem azureFeedingItem = new AzureFeedingItem(AzureFeedingItem.OperationType.Update, result2, op.callbackHref, result, op.indexSystem, op.localId, null, null, op.version, op.priority, op.origin, result3, op.targetContentFarm, op.indexType, op.indexName, op.clientId, op.updateGroup, op.hideFromAnalytics, op.siteCollectionId, op.webId, op.listId, op.uniqueId, GetDeadline(op), op.groupId, op.customPayload, op.isModernGroup, op.geoLocation);
		azureFeedingItem.Status = (transient ? AzureFeedingStatus.TransientError(systemIdentifier, op.indexSystem, errorMessage) : AzureFeedingStatus.PermanentError(systemIdentifier, op.indexSystem, errorMessage));
		return azureFeedingItem;
	}

	private static DateTime GetDeadline(Operation op)
	{
		return DateTime.UtcNow + ((op.timeToLiveMs == 0) ? DefaultOperationTimeToLive : TimeSpan.FromMilliseconds(op.timeToLiveMs));
	}
}
