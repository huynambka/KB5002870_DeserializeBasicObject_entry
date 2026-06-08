using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Azure.Storage;
using Microsoft.Azure.Storage.Auth;
using Microsoft.Azure.Storage.Blob;
using Microsoft.Azure.Storage.Blob.Protocol;
using Microsoft.Azure.Storage.Shared.Protocol;

namespace AbsBlobStore;

internal class AbsBlobContainer : BlobContainer
{
	private readonly bool _useAzureClientSDK;

	private readonly AzureCloudBlobContainer _azureContainerForRead;

	private readonly AzureCloudBlobContainer _azureContainerForWrite;

	private readonly AzureAccessCondition _azureDoesNotExistCondition = AzureAccessCondition.GenerateIfNotModifiedSinceCondition(new DateTime(2000, 1, 1));

	private readonly CloudBlobContainer _containerForRead;

	private readonly CloudBlobContainer _containerForWrite;

	private readonly BlobRequestOptions _readRequestOptions;

	private readonly AccessCondition _doesNotExistCondition;

	internal override string ContainerAccountName
	{
		get
		{
			if (!_useAzureClientSDK)
			{
				return _azureContainerForRead.StorageAccountName;
			}
			return _containerForRead.Uri.GetAccountName();
		}
	}

	internal override string ContainerName
	{
		get
		{
			if (!_useAzureClientSDK)
			{
				return _azureContainerForRead.Name;
			}
			return _containerForRead.Name;
		}
	}

	public AbsBlobContainer(Uri uri, string readSas, string writeSas, int containerIndex, ContainerGroupMemberType containerType)
		: base(containerIndex, containerType)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		//IL_00c0: Expected O, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected O, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected O, but got Unknown
		//IL_00df: Expected O, but got Unknown
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected O, but got Unknown
		Uri uri2 = ((uri.Scheme == Uri.UriSchemeHttps) ? uri : new UriBuilder(uri)
		{
			Scheme = Uri.UriSchemeHttps,
			Port = -1
		}.Uri);
		Uri uri3 = ((uri.Scheme == Uri.UriSchemeHttp) ? uri : new UriBuilder(uri)
		{
			Scheme = Uri.UriSchemeHttp,
			Port = -1
		}.Uri);
		_useAzureClientSDK = HostServices.Singleton.UseAzureClientSDK;
		if (_useAzureClientSDK)
		{
			_readRequestOptions = new BlobRequestOptions();
			_containerForRead = new CloudBlobContainer(new StorageUri(uri3), new StorageCredentials(readSas));
			if (!string.IsNullOrWhiteSpace(writeSas))
			{
				_containerForWrite = new CloudBlobContainer(new StorageUri(uri2), new StorageCredentials(writeSas));
			}
			_doesNotExistCondition = AccessCondition.GenerateIfNotModifiedSinceCondition((DateTimeOffset)new DateTime(2000, 1, 1));
		}
		else
		{
			_azureContainerForRead = new AzureCloudBlobContainer(uri3, readSas);
			if (!string.IsNullOrWhiteSpace(writeSas))
			{
				_azureContainerForWrite = new AzureCloudBlobContainer(uri2, writeSas);
			}
		}
	}

	public override Uri GetReadSasUri(ref DateTime ExpirationDate)
	{
		return GetUri(_azureContainerForRead, _containerForRead, _useAzureClientSDK, ref ExpirationDate);
	}

	public override Uri GetWriteSasUri()
	{
		DateTime expirationDate = DateTime.MaxValue;
		return GetUri(_azureContainerForWrite, _containerForWrite, _useAzureClientSDK, ref expirationDate);
	}

	private static Uri GetUri(AzureCloudBlobContainer azureContainer, CloudBlobContainer blobContainer, bool useAzureClientSDK, ref DateTime expirationDate)
	{
		UriBuilder uriBuilder = null;
		if (useAzureClientSDK)
		{
			uriBuilder = new UriBuilder(blobContainer.Uri);
			uriBuilder.Query = blobContainer.ServiceClient.Credentials.SASToken.TrimStart('?');
		}
		else
		{
			uriBuilder = new UriBuilder(azureContainer.Uri);
			uriBuilder.Query = azureContainer.SASToken.TrimStart('?');
		}
		if (expirationDate > Utils.GetSasExpiration(uriBuilder.Query))
		{
			expirationDate = Utils.GetSasExpiration(uriBuilder.Query);
		}
		return uriBuilder.Uri;
	}

	internal override async Task<ContainerLatencyResult> Probe(Guid requestId)
	{
		ContainerLatencyResult result = new ContainerLatencyResult
		{
			ContainerType = _containerType.ToString(),
			ReadResult = new LatencyResult(),
			WriteResult = new LatencyResult()
		};
		Stopwatch readTime = new Stopwatch();
		Stopwatch writeTime = new Stopwatch();
		string writeBlobGuid = Rand.RandomValue<Guid>(new object[0]).ToString();
		if (_useAzureClientSDK)
		{
			using (MemoryStream memStream = new MemoryStream())
			{
				try
				{
					CloudBlockBlob readBlobRef = GetBlobRef("F1D688BA-DC0C-4B2B-A801-D5530CB6F0E7", "F1D688BA-DC0C-4B2B-A801-D5530CB6F0E7", forRead: true);
					using (CancellationTokenSource cancellationSource = new CancellationTokenSource(60000))
					{
						readTime.Start();
						OperationContext val = new OperationContext();
						val.ClientRequestID = requestId.ToString();
						await ((CloudBlob)readBlobRef).DownloadToStreamAsync((Stream)memStream, (AccessCondition)null, (BlobRequestOptions)null, val, cancellationSource.Token).ConfigureAwait(continueOnCapturedContext: false);
						readTime.Stop();
					}
					if (((CloudBlob)readBlobRef).Properties.ContentMD5 != "z1A2s9Rd/US7zb+JM9ZSTw==")
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Probe test blob MD5 is not valid. Expected {0}, Found {1}", new object[2]
						{
							"z1A2s9Rd/US7zb+JM9ZSTw==",
							((CloudBlob)readBlobRef).Properties.ContentMD5
						}));
					}
				}
				catch (Exception exception)
				{
					result.ReadResult.Exception = exception;
				}
				try
				{
					CloudBlockBlob writeBlobRef = GetBlobRef("F1D688BA-DC0C-4B2B-A801-D5530CB6F0E7", writeBlobGuid, forRead: false);
					((CloudBlob)writeBlobRef).Properties.ContentMD5 = AbsCrypto.GetMD5Hash(memStream);
					memStream.Seek(0L, SeekOrigin.Begin);
					using (CancellationTokenSource cancellationSource2 = new CancellationTokenSource(60000))
					{
						writeTime.Start();
						OperationContext val2 = new OperationContext();
						val2.ClientRequestID = requestId.ToString();
						await writeBlobRef.UploadFromStreamAsync((Stream)memStream, (AccessCondition)null, (BlobRequestOptions)null, val2, cancellationSource2.Token).ConfigureAwait(continueOnCapturedContext: false);
						writeTime.Stop();
					}
					if (((CloudBlob)writeBlobRef).Properties.ContentMD5 != "z1A2s9Rd/US7zb+JM9ZSTw==")
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Write test blob failed. Invalid MD5. Expected {0}, Found {1}", new object[2]
						{
							"z1A2s9Rd/US7zb+JM9ZSTw==",
							((CloudBlob)writeBlobRef).Properties.ContentMD5
						}));
					}
				}
				catch (Exception exception2)
				{
					result.WriteResult.Exception = exception2;
				}
			}
			result.ContainerPath = _containerForRead.Uri.ForLog();
			result.SASExpiration = Utils.GetSasExpiration(_containerForRead.ServiceClient.Credentials.SASToken);
			result.SASServiceVersion = Utils.GetSasServiceVersion(_containerForRead.ServiceClient.Credentials.SASToken);
		}
		else
		{
			using (MemoryStream memStream2 = new MemoryStream())
			{
				try
				{
					AzureCloudBlockBlob readBlobRef2 = GetAzureBlobRef("F1D688BA-DC0C-4B2B-A801-D5530CB6F0E7", "F1D688BA-DC0C-4B2B-A801-D5530CB6F0E7", forRead: true);
					using (CancellationTokenSource cancellationSource3 = new CancellationTokenSource(60000))
					{
						readTime.Start();
						await AzureStorageRESTApi.Instance.GetBlobAsync(null, readBlobRef2, requestId, memStream2, new BlobOperationResult(), cancellationSource3.Token).ConfigureAwait(continueOnCapturedContext: false);
						readTime.Stop();
					}
					if (readBlobRef2.ContentMD5 != "z1A2s9Rd/US7zb+JM9ZSTw==")
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Probe test blob MD5 is not valid. Expected {0}, Found {1}", new object[2] { "z1A2s9Rd/US7zb+JM9ZSTw==", readBlobRef2.ContentMD5 }));
					}
				}
				catch (Exception exception3)
				{
					result.ReadResult.Exception = exception3;
				}
				try
				{
					AzureCloudBlockBlob writeBlobRef2 = GetAzureBlobRef("F1D688BA-DC0C-4B2B-A801-D5530CB6F0E7", writeBlobGuid, forRead: false);
					writeBlobRef2.ContentMD5 = AbsCrypto.GetMD5Hash(memStream2);
					memStream2.Seek(0L, SeekOrigin.Begin);
					using (CancellationTokenSource cancellationSource4 = new CancellationTokenSource(60000))
					{
						writeTime.Start();
						await AzureStorageRESTApi.Instance.PutBlobAsync(null, writeBlobRef2, requestId, null, memStream2, cancellationSource4.Token).ConfigureAwait(continueOnCapturedContext: false);
						writeTime.Stop();
					}
					if (writeBlobRef2.ContentMD5 != "z1A2s9Rd/US7zb+JM9ZSTw==")
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Write test blob failed. Invalid MD5. Expected {0}, Found {1}", new object[2] { "z1A2s9Rd/US7zb+JM9ZSTw==", writeBlobRef2.ContentMD5 }));
					}
				}
				catch (Exception exception4)
				{
					result.WriteResult.Exception = exception4;
				}
			}
			result.ContainerPath = _azureContainerForRead.Uri.ForLog();
			result.SASExpiration = Utils.GetSasExpiration(_azureContainerForRead.SASToken);
			result.SASServiceVersion = Utils.GetSasServiceVersion(_azureContainerForRead.SASToken);
		}
		result.ReadResult.LatencyInMilliseconds = readTime.ElapsedMilliseconds;
		result.WriteResult.LatencyInMilliseconds = writeTime.ElapsedMilliseconds;
		return result;
	}

	protected override async Task GetBlobImplAsync(AbsInfo absInfo, Stream data, BlobOperationResult result, RequestInfo requestInfo, CancellationToken cancellationToken)
	{
		using (Log.LogContext.Create(requestInfo.HostRequestId))
		{
			if (_useAzureClientSDK)
			{
				CloudBlockBlob blobRef = null;
				result.ErrorCode = ErrorCodes.Unknown;
				uint tag = 0u;
				try
				{
					PrepareForRequest(absInfo, requestInfo, forRead: true, out blobRef, out var context);
					if (!requestInfo.RequestConditions.GetReadBlobInfoOnly)
					{
						await ((CloudBlob)blobRef).DownloadToStreamAsync(data, (AccessCondition)null, _readRequestOptions, context, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					}
					else
					{
						await ((CloudBlob)blobRef).FetchAttributesAsync().ConfigureAwait(continueOnCapturedContext: false);
					}
					HostServices.Singleton.StartLoggingCorrelationId(requestInfo.HostRequestId);
					if (blobRef.IsKnownSoftDeleted())
					{
						result.ChainedErrorCode = ErrorCodes.ReadAlreadyDeletedBlob;
						tag = Utils.GenerateGetBlobExceptionTag(result.ChainedErrorCode);
					}
					if (blobRef.IsIncrementalDeleted())
					{
						result.ChainedErrorCode = ErrorCodes.ReadIncrementallyDeletedBlob;
						tag = Utils.GenerateGetBlobExceptionTag(result.ChainedErrorCode);
						Dictionary<string, string> dictionary = new Dictionary<string, string>();
						dictionary.Add("HostRequestId", requestInfo.HostRequestId.ToString("D"));
						dictionary.Add("ContainerUri", ((CloudBlob)blobRef).Uri.ForLog());
						dictionary.Add("SiteId", absInfo.Partition);
						dictionary.Add("BlobInfo", absInfo.ExtendedInfoForLog);
						Dictionary<string, string> alertProperties = dictionary;
						HostServices.Singleton.RaiseEscalation("SPODeletedBlobConsumed", "Deleted blob was consumed", "Deleted blob was consumed", absInfo.Partition, alertProperties, throwException: false);
					}
					if (!absInfo.CreationTime.HasValue)
					{
						absInfo.CreationTime = GetBlobCreationTime(((CloudBlob)blobRef).Metadata, absInfo);
					}
					if (!absInfo.LastModifiedTimeUtc.HasValue && ((CloudBlob)blobRef).Properties.LastModified.HasValue)
					{
						absInfo.LastModifiedTimeUtc = ((CloudBlob)blobRef).Properties.LastModified.Value.UtcDateTime;
					}
					result.ErrorCode = ErrorCodes.Nil;
					result.ContentMD5 = ((CloudBlob)blobRef).Properties.ContentMD5;
					result.ContentLength = ((CloudBlob)blobRef).Properties.Length;
				}
				catch (Exception ex)
				{
					HandleGetBlobException(ex, result);
				}
				ErrorCodes errorCode = ErrorCodes.Nil;
				if (result.ErrorCode != ErrorCodes.Nil)
				{
					errorCode = result.ErrorCode;
				}
				else if (result.ChainedErrorCode != ErrorCodes.Nil && result.ChainedErrorCode != ErrorCodes.Unknown)
				{
					errorCode = result.ChainedErrorCode;
				}
				if (errorCode != ErrorCodes.Nil)
				{
					if (tag == 0)
					{
						tag = Utils.GenerateGetBlobExceptionTag(errorCode);
					}
					HostServices.Singleton.WriteToCounter(errorCode, 1L);
					Log.WriteTag(tag, Log.Tag.BlobStore, Utils.GetLogLevelForError(errorCode), "Downloading [blob={0}] from [account={1}] [container={2}] failed with [errcode={3}] : {4}.", GetExtendedInfo(absInfo), GetStorageAccountName(blobRef), GetContainerName(blobRef), errorCode, result.Exception);
				}
				return;
			}
			AzureCloudBlockBlob blobRef2 = null;
			result.ErrorCode = ErrorCodes.Unknown;
			uint tag2 = 0u;
			try
			{
				PrepareForRequest(absInfo, requestInfo, forRead: true, out blobRef2);
				if (!requestInfo.RequestConditions.GetReadBlobInfoOnly)
				{
					await AzureStorageRESTApi.Instance.GetBlobAsync(absInfo, blobRef2, requestInfo.HostRequestId, data, result, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				}
				else
				{
					await AzureStorageRESTApi.Instance.GetBlobInfoAsync(absInfo, blobRef2, requestInfo.HostRequestId, result, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				}
				HostServices.Singleton.StartLoggingCorrelationId(requestInfo.HostRequestId);
				if (blobRef2.IsKnownSoftDeleted())
				{
					result.ChainedErrorCode = ErrorCodes.ReadAlreadyDeletedBlob;
					tag2 = Utils.GenerateGetBlobExceptionTag(result.ChainedErrorCode);
				}
				if (blobRef2.IsIncrementalDeleted())
				{
					result.ChainedErrorCode = ErrorCodes.ReadIncrementallyDeletedBlob;
					tag2 = Utils.GenerateGetBlobExceptionTag(result.ChainedErrorCode);
					Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
					dictionary2.Add("HostRequestId", requestInfo.HostRequestId.ToString("D"));
					dictionary2.Add("ContainerUri", blobRef2.Uri.ForLog());
					dictionary2.Add("SiteId", absInfo.Partition);
					dictionary2.Add("BlobInfo", absInfo.ExtendedInfoForLog);
					Dictionary<string, string> alertProperties2 = dictionary2;
					HostServices.Singleton.RaiseEscalation("SPODeletedBlobConsumed", "Deleted blob was consumed", "Deleted blob was consumed", absInfo.Partition, alertProperties2, throwException: false);
				}
				if (!absInfo.CreationTime.HasValue)
				{
					absInfo.CreationTime = GetBlobCreationTime(blobRef2.Metadata, absInfo);
				}
				if (!absInfo.LastModifiedTimeUtc.HasValue)
				{
					absInfo.LastModifiedTimeUtc = blobRef2.LastModifiedTimeUtc;
				}
				result.ErrorCode = ErrorCodes.Nil;
				result.ContentMD5 = blobRef2.ContentMD5;
				result.ContentLength = blobRef2.ContentLength;
			}
			catch (Exception ex2)
			{
				HandleGetBlobException(ex2, result);
			}
			ErrorCodes errorCode2 = ErrorCodes.Nil;
			if (result.ErrorCode != ErrorCodes.Nil)
			{
				errorCode2 = result.ErrorCode;
			}
			else if (result.ChainedErrorCode != ErrorCodes.Nil && result.ChainedErrorCode != ErrorCodes.Unknown)
			{
				errorCode2 = result.ChainedErrorCode;
			}
			if (errorCode2 != ErrorCodes.Nil)
			{
				if (tag2 == 0)
				{
					tag2 = Utils.GenerateGetBlobExceptionTag(errorCode2);
				}
				HostServices.Singleton.WriteToCounter(errorCode2, 1L);
				Log.WriteTag(tag2, Log.Tag.BlobStore, Utils.GetLogLevelForError(errorCode2), "Downloading [blob={0}] from [account={1}] [container={2}] failed with [errcode={3}] : {4}.", GetExtendedInfo(absInfo), GetStorageAccountName(blobRef2), GetContainerName(blobRef2), errorCode2, result.Exception);
			}
		}
	}

	private DateTime? GetBlobCreationTime(IDictionary<string, string> metadata, AbsInfo absInfo)
	{
		string value = null;
		if (!metadata.TryGetValue("CreationTime", out value) || string.IsNullOrWhiteSpace(value))
		{
			Log.WriteTag(22947473u, Log.Tag.BlobStore, Log.Level.Warning, "Could not find CreationTime header on [AbsPartition={0}] [Blob={1}] in [Container={2}|{3}]", absInfo.Partition, absInfo.ExtendedInfoForLog, ContainerAccountName, ContainerName);
			return null;
		}
		if (DateTimeOffset.TryParseExact(value, "yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var result))
		{
			return result.UtcDateTime;
		}
		Log.WriteTag(22947474u, Log.Tag.BlobStore, Log.Level.Warning, "Could not parse CreationTime header [Value={0}] on [AbsPartition={1}] [Blob={2}] in [Container={3}|{4}]", value, absInfo.Partition, absInfo.ExtendedInfoForLog, ContainerAccountName, ContainerName);
		return null;
	}

	protected override async Task WriteBlobImplAsync(AbsInfo absInfo, Stream data, BlobOperationResult result, RequestInfo requestInfo, CancellationToken cancellationToken)
	{
		using (Log.LogContext.Create(requestInfo.HostRequestId))
		{
			if (_useAzureClientSDK)
			{
				CloudBlockBlob blobRef = null;
				result.ErrorCode = ErrorCodes.Unknown;
				try
				{
					PrepareForRequest(absInfo, requestInfo, forRead: false, out blobRef, out var context);
					if (!absInfo.CreationTime.HasValue)
					{
						absInfo.CreationTime = DateTime.UtcNow;
					}
					((CloudBlob)blobRef).Metadata["CreationTime"] = absInfo.CreationTime.Value.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
					((CloudBlob)blobRef).Properties.ContentMD5 = absInfo.ContentMD5;
					await blobRef.UploadFromStreamAsync(data, _doesNotExistCondition, (BlobRequestOptions)null, context, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					HostServices.Singleton.StartLoggingCorrelationId(requestInfo.HostRequestId);
					if (result.ContentMD5 == null)
					{
						result.ContentMD5 = ((CloudBlob)blobRef).Properties.ContentMD5;
					}
					if (!absInfo.LastModifiedTimeUtc.HasValue && ((CloudBlob)blobRef).Properties.LastModified.HasValue)
					{
						absInfo.LastModifiedTimeUtc = ((CloudBlob)blobRef).Properties.LastModified.Value.UtcDateTime;
					}
					result.ErrorCode = ((!(result.ContentMD5 == absInfo.ContentMD5)) ? ErrorCodes.ContentMD5Mismatch : ErrorCodes.Nil);
				}
				catch (Exception ex)
				{
					HandleWriteBlobException(ex, result);
				}
				if (result.ErrorCode != ErrorCodes.Nil)
				{
					HostServices.Singleton.WriteToCounter(result.ErrorCode, 1L);
					uint tagId = Utils.GenerateWriteBlobExceptionTag(result.ErrorCode);
					Log.WriteTag(tagId, Log.Tag.BlobStore, Log.Level.Warning, "Uploading [blob={0}] to [account={1}] [container={2}] failed with [errcode={3}] : {4}", GetExtendedInfo(absInfo), GetStorageAccountName(blobRef), GetContainerName(blobRef), result.ErrorCode, result.Exception);
				}
				return;
			}
			AzureCloudBlockBlob blobRef2 = null;
			result.ErrorCode = ErrorCodes.Unknown;
			try
			{
				PrepareForRequest(absInfo, requestInfo, forRead: false, out blobRef2);
				if (!absInfo.CreationTime.HasValue)
				{
					absInfo.CreationTime = DateTime.UtcNow;
				}
				blobRef2.Metadata["CreationTime"] = absInfo.CreationTime.Value.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
				blobRef2.ContentMD5 = absInfo.ContentMD5;
				await AzureStorageRESTApi.Instance.PutBlobAsync(absInfo, blobRef2, requestInfo.HostRequestId, _azureDoesNotExistCondition, data, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				HostServices.Singleton.StartLoggingCorrelationId(requestInfo.HostRequestId);
				if (result.ContentMD5 == null)
				{
					result.ContentMD5 = blobRef2.ContentMD5;
				}
				if (!absInfo.LastModifiedTimeUtc.HasValue)
				{
					absInfo.LastModifiedTimeUtc = blobRef2.LastModifiedTimeUtc;
				}
				result.ErrorCode = ((!(result.ContentMD5 == absInfo.ContentMD5)) ? ErrorCodes.ContentMD5Mismatch : ErrorCodes.Nil);
			}
			catch (Exception ex2)
			{
				HandleWriteBlobException(ex2, result);
			}
			if (result.ErrorCode != ErrorCodes.Nil)
			{
				HostServices.Singleton.WriteToCounter(result.ErrorCode, 1L);
				uint tagId2 = Utils.GenerateWriteBlobExceptionTag(result.ErrorCode);
				Log.WriteTag(tagId2, Log.Tag.BlobStore, Log.Level.Warning, "Uploading [blob={0}] to [account={1}] [container={2}] failed with [errcode={3}] : {4}", GetExtendedInfo(absInfo), GetStorageAccountName(blobRef2), GetContainerName(blobRef2), result.ErrorCode, result.Exception);
			}
		}
	}

	protected override async Task DeleteBlobImplAsync(AbsInfo absInfo, BlobOperationResult result, RequestInfo requestInfo, DateTime timeStamp)
	{
		if (_useAzureClientSDK)
		{
			CloudBlockBlob blobRef = null;
			try
			{
				PrepareForRequest(absInfo, requestInfo, forRead: false, out blobRef, out var context);
				((CloudBlob)blobRef).Metadata["SoftDeleted"] = BlobContainer.CreateDeleteInfo(requestInfo.HostRequestId, timeStamp, requestInfo.RequestConditions.DeleteVerificationLevel);
				await ((CloudBlob)blobRef).SetMetadataAsync((AccessCondition)null, (BlobRequestOptions)null, context).ConfigureAwait(continueOnCapturedContext: false);
				HostServices.Singleton.StartLoggingCorrelationId(requestInfo.HostRequestId);
				result.ErrorCode = ErrorCodes.Nil;
			}
			catch (Exception e)
			{
				HandleDeleteBlobException(e, result);
			}
			if (result.ErrorCode != ErrorCodes.Nil)
			{
				HostServices.Singleton.WriteToCounter(result.ErrorCode, 1L);
				uint tagId = Utils.GenerateDeleteBlobExceptionTag(result.ErrorCode);
				Log.WriteTag(tagId, Log.Tag.BlobStore, Log.Level.Warning, "Soft delete of [blob={0}] from [account={1}] [container={2}] failed with [errcode={3}] : {4}.", GetExtendedInfo(absInfo), GetStorageAccountName(blobRef), GetContainerName(blobRef), result.ErrorCode, result.Exception);
			}
		}
		else
		{
			AzureCloudBlockBlob blobRef2 = null;
			try
			{
				PrepareForRequest(absInfo, requestInfo, forRead: false, out blobRef2);
				blobRef2.Metadata["SoftDeleted"] = BlobContainer.CreateDeleteInfo(requestInfo.HostRequestId, timeStamp, requestInfo.RequestConditions.DeleteVerificationLevel);
				await AzureStorageRESTApi.Instance.SetMetadataAsync(absInfo, blobRef2, requestInfo.HostRequestId).ConfigureAwait(continueOnCapturedContext: false);
				HostServices.Singleton.StartLoggingCorrelationId(requestInfo.HostRequestId);
				result.ErrorCode = ErrorCodes.Nil;
			}
			catch (Exception ex)
			{
				HandleDeleteAzureBlobException(ex, result);
			}
			if (result.ErrorCode != ErrorCodes.Nil)
			{
				HostServices.Singleton.WriteToCounter(result.ErrorCode, 1L);
				uint tagId2 = Utils.GenerateDeleteBlobExceptionTag(result.ErrorCode);
				Log.WriteTag(tagId2, Log.Tag.BlobStore, Log.Level.Warning, "Soft delete of [blob={0}] from [account={1}] [container={2}] failed with [errcode={3}] : {4}.", GetExtendedInfo(absInfo), GetStorageAccountName(blobRef2), GetContainerName(blobRef2), result.ErrorCode, result.Exception);
			}
		}
	}

	protected override async Task DeletePartitionImplAsync(string partitionKey, DeletePartitionResult result, RequestInfo requestInfo, DateTime timeStamp)
	{
		AbsInfo absInfo = new AbsInfo(-1, null)
		{
			AbsId = "7aec5821-07bc-4c81-9409-1d2710981c9d",
			Partition = partitionKey
		};
		string deleteInfo = BlobContainer.CreateDeleteInfo(requestInfo.HostRequestId, timeStamp, requestInfo.RequestConditions.DeleteVerificationLevel);
		if (_useAzureClientSDK)
		{
			CloudBlockBlob blobRef = null;
			try
			{
				PrepareForRequest(absInfo, requestInfo, forRead: false, out blobRef, out var context);
				((CloudBlob)blobRef).Metadata["CreationTime"] = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
				using (MemoryStream stm = new MemoryStream(Encoding.UTF8.GetBytes(deleteInfo)))
				{
					((CloudBlob)blobRef).Properties.ContentMD5 = AbsCrypto.GetMD5Hash(stm);
					stm.Seek(0L, SeekOrigin.Begin);
					await blobRef.UploadFromStreamAsync((Stream)stm, (AccessCondition)null, (BlobRequestOptions)null, context).ConfigureAwait(continueOnCapturedContext: false);
				}
				HostServices.Singleton.StartLoggingCorrelationId(requestInfo.HostRequestId);
				result.ErrorCode = ErrorCodes.Nil;
				return;
			}
			catch (Exception ex)
			{
				HandleDeletePartitionException(ex, result, GetStorageAccountName(blobRef), GetContainerName(blobRef), partitionKey);
				return;
			}
		}
		AzureCloudBlockBlob blobRef2 = null;
		try
		{
			PrepareForRequest(absInfo, requestInfo, forRead: false, out blobRef2);
			blobRef2.Metadata["CreationTime"] = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
			using (MemoryStream stm2 = new MemoryStream(Encoding.UTF8.GetBytes(deleteInfo)))
			{
				blobRef2.ContentMD5 = AbsCrypto.GetMD5Hash(stm2);
				stm2.Seek(0L, SeekOrigin.Begin);
				await AzureStorageRESTApi.Instance.PutBlobAsync(absInfo, blobRef2, requestInfo.HostRequestId, null, stm2, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
			}
			HostServices.Singleton.StartLoggingCorrelationId(requestInfo.HostRequestId);
			result.ErrorCode = ErrorCodes.Nil;
		}
		catch (Exception ex2)
		{
			HandleDeletePartitionException(ex2, result, GetStorageAccountName(blobRef2), GetContainerName(blobRef2), partitionKey);
		}
	}

	private void PrepareForRequest(AbsInfo absInfo, RequestInfo requestInfo, bool forRead, out CloudBlockBlob blobRef, out OperationContext context)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		blobRef = GetBlobRef(absInfo.Partition, absInfo.AbsId, forRead);
		OperationContext val = new OperationContext();
		val.ClientRequestID = requestInfo.HostRequestId.ToString();
		context = val;
		absInfo.UriBag.Add(new Tuple<string, string>(((CloudBlob)blobRef).Uri.AbsoluteUri, ((CloudBlob)blobRef).ServiceClient.Credentials.SASToken));
		EnsureProperConnectionSetup(((CloudBlob)blobRef).Uri, requestInfo.RequestConditions.MaxConcurrentHttpOperations);
	}

	private void PrepareForRequest(AbsInfo absInfo, RequestInfo requestInfo, bool forRead, out AzureCloudBlockBlob blobRef)
	{
		blobRef = GetAzureBlobRef(absInfo.Partition, absInfo.AbsId, forRead);
		absInfo.UriBag.Add(new Tuple<string, string>(blobRef.Uri.AbsoluteUri, blobRef.SASToken));
		EnsureProperConnectionSetup(blobRef.Uri, requestInfo.RequestConditions.MaxConcurrentHttpOperations);
	}

	private CloudBlockBlob GetBlobRef(string partitionKey, string absId, bool forRead)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { partitionKey, absId });
		CloudBlobContainer val = (forRead ? _containerForRead : _containerForWrite);
		return val.GetBlockBlobReference(text);
	}

	private AzureCloudBlockBlob GetAzureBlobRef(string partitionKey, string absId, bool forRead)
	{
		string blobAddress = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { partitionKey, absId });
		AzureCloudBlobContainer azureCloudBlobContainer = (forRead ? _azureContainerForRead : _azureContainerForWrite);
		return azureCloudBlobContainer.GetBlockBlobReference(blobAddress);
	}

	private static void HandleCommonExceptions(Exception exception, BlobOperationResult result)
	{
		StorageException ex = (StorageException)(object)((exception is StorageException) ? exception : null);
		WebException ex2 = exception as WebException;
		if (ex2 == null && ex != null && ((Exception)(object)ex).InnerException != null)
		{
			ex2 = ((Exception)(object)ex).InnerException as WebException;
		}
		if (ex2 == null && exception is HttpRequestException { InnerException: not null } ex3)
		{
			ex2 = ex3.InnerException as WebException;
		}
		if (ex2 != null)
		{
			HandleWebException(ex2, result);
		}
		else if (ex != null && ((Exception)(object)ex).InnerException is TimeoutException)
		{
			result.ErrorCode = ErrorCodes.OperationTimedOut;
		}
		else if (exception is TaskCanceledException)
		{
			result.ErrorCode = ErrorCodes.OperationCancelled;
		}
	}

	private static void HandleWebException(WebException exception, BlobOperationResult result)
	{
		result.Exception = exception;
		if (exception.Status == WebExceptionStatus.ConnectFailure || exception.Status == WebExceptionStatus.NameResolutionFailure || exception.Status == WebExceptionStatus.RequestProhibitedByProxy || exception.Status == WebExceptionStatus.Timeout || exception.Status == WebExceptionStatus.ProtocolError || exception.Status == WebExceptionStatus.KeepAliveFailure)
		{
			result.ErrorCode = ErrorCodes.ConnectionError;
		}
		else
		{
			result.ErrorCode = ErrorCodes.GenericWebException;
		}
	}

	private static void HandleDeletePartitionException(Exception ex, DeletePartitionResult result, string storageAccountName, string containerName, string partitionKey)
	{
		result.ErrorCode = ErrorCodes.GenericPartitionDeleteError;
		result.ComponentErrorCodes.Add(new Tuple<string, Exception>(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { storageAccountName, containerName }), ex));
		Log.WriteTag(9193375u, Log.Tag.BlobStore, Log.Level.Info, "Soft delete of [partition={0}] in [account={1}] [container={2}] failed with {3}.", partitionKey.Substring(0, 13), storageAccountName, containerName, ex);
	}

	private void HandleDeleteBlobException(Exception e, BlobOperationResult result)
	{
		result.Exception = e;
		StorageException ex = (StorageException)(object)((e is StorageException) ? e : null);
		if (ex != null && ex.RequestInformation.ErrorCode == BlobErrorCodeStrings.BlobNotFound)
		{
			result.ErrorCode = ErrorCodes.BlobNotFound;
		}
		else
		{
			result.ErrorCode = ErrorCodes.GenericBlobDeletionError;
		}
	}

	private void HandleDeleteAzureBlobException(Exception ex, BlobOperationResult result)
	{
		result.Exception = ex;
		if (ex is HttpException ex2 && ex2.GetHttpCode() == 404)
		{
			result.ErrorCode = ErrorCodes.BlobNotFound;
		}
		else
		{
			result.ErrorCode = ErrorCodes.GenericBlobDeletionError;
		}
	}

	private void HandleGetBlobException(Exception ex, BlobOperationResult result)
	{
		result.Exception = ex;
		StorageException ex2 = (StorageException)(object)((ex is StorageException) ? ex : null);
		if (ex2 != null && (ex2.RequestInformation.ErrorCode == BlobErrorCodeStrings.BlobNotFound || ex2.RequestInformation.HttpStatusCode == 404))
		{
			result.Exception = (Exception)(object)ex2;
			result.ErrorCode = ((_containerType == ContainerGroupMemberType.NearContainer) ? ErrorCodes.NearBlobNotFound : ErrorCodes.FarBlobNotFound);
		}
		else if (ex is HttpException ex3)
		{
			GetErrorCodeFromHttpError(result, ex3, ErrorCodes.GenericBlobDownloadError, _containerType);
		}
		else
		{
			HandleBlobException(ex, result, ErrorCodes.GenericBlobDownloadError);
		}
	}

	private void HandleWriteBlobException(Exception ex, BlobOperationResult result)
	{
		StorageException ex2 = (StorageException)(object)((ex is StorageException) ? ex : null);
		if (ex2 != null && ex2.RequestInformation.ErrorCode == StorageErrorCodeStrings.ConditionNotMet)
		{
			result.Exception = (Exception)(object)ex2;
			result.ErrorCode = ErrorCodes.AttemptToOverwriteExistingBlob;
		}
		else if (ex is HttpException ex3)
		{
			GetErrorCodeFromHttpError(result, ex3, ErrorCodes.GenericBlobUploadError, _containerType);
		}
		else
		{
			HandleBlobException(ex, result, ErrorCodes.GenericBlobUploadError);
		}
	}

	private void HandleCopyBlobException(Exception ex, BlobOperationResult result)
	{
		HttpException ex2 = ex as HttpException;
		if (ex2 != null && ex2.GetHttpCode() == 409)
		{
			result.Exception = ex2;
			result.ErrorCode = ErrorCodes.CopyPending;
		}
		else if (ex2 != null)
		{
			GetErrorCodeFromHttpError(result, ex2, ErrorCodes.GenericBlobCopyError, _containerType);
			return;
		}
		HandleBlobException(ex, result, ErrorCodes.GenericBlobCopyError);
	}

	private static void GetErrorCodeFromHttpError(BlobOperationResult result, HttpException ex, ErrorCodes genericCode, ContainerGroupMemberType containerMember)
	{
		ErrorCodes errorCode = genericCode;
		int httpCode = ex.GetHttpCode();
		int num = httpCode;
		if (num == 404)
		{
			errorCode = ((containerMember == ContainerGroupMemberType.NearContainer) ? ErrorCodes.NearBlobNotFound : ErrorCodes.FarBlobNotFound);
		}
		else
		{
			ErrorCodes? errorCodeFromHttpError = GetErrorCodeFromHttpError(ex, containerMember);
			if (errorCodeFromHttpError.HasValue)
			{
				errorCode = errorCodeFromHttpError.Value;
			}
		}
		result.ErrorCode = errorCode;
		result.Exception = new HttpException(httpCode, string.Format(CultureInfo.InvariantCulture, "[StatusCode={0}] : {1}", new object[2] { httpCode, ex }));
	}

	internal static ErrorCodes? GetErrorCodeFromHttpError(HttpException ex, ContainerGroupMemberType containerMember)
	{
		int httpCode = ex.GetHttpCode();
		switch (httpCode)
		{
		case 412:
			return ErrorCodes.AttemptToOverwriteExistingBlob;
		case 404:
			return ErrorCodes.BlobNotFound;
		case 408:
			return ErrorCodes.OperationTimedOut;
		case 403:
			return ErrorCodes.Forbidden;
		case 400:
			return ErrorCodes.ContentMD5Mismatch;
		case 503:
			return (containerMember == ContainerGroupMemberType.NearContainer) ? ErrorCodes.NearBlobRequestThrottle : ErrorCodes.FarBlobRequestThrottle;
		default:
			if (httpCode >= 500 && httpCode <= 599)
			{
				return (containerMember == ContainerGroupMemberType.NearContainer) ? ErrorCodes.NearAzureStorageServiceGenericError : ErrorCodes.FarAzureStorageServiceGenericError;
			}
			return null;
		}
	}

	private static void HandleBlobException(Exception exception, BlobOperationResult result, ErrorCodes genericCode)
	{
		result.Exception = exception;
		if (exception is OperationCanceledException)
		{
			result.ErrorCode = ErrorCodes.OperationCancelled;
		}
		else
		{
			HandleCommonExceptions(exception, result);
		}
		if (result.ErrorCode == ErrorCodes.Unknown)
		{
			result.ErrorCode = genericCode;
		}
	}

	private static string GetStorageAccountName(CloudBlockBlob blob)
	{
		if (blob != null)
		{
			return ((CloudBlob)blob).Container.StorageAccountName();
		}
		return "unknown";
	}

	private static string GetContainerName(CloudBlockBlob blob)
	{
		if (blob != null)
		{
			return ((CloudBlob)blob).Container.Name;
		}
		return "unknown";
	}

	private static string GetStorageAccountName(AzureCloudBlockBlob blob)
	{
		if (blob != null)
		{
			return blob.StorageAccountName;
		}
		return "unknown";
	}

	private static string GetContainerName(AzureCloudBlockBlob blob)
	{
		if (blob != null)
		{
			return blob.ContainerName;
		}
		return "unknown";
	}

	private void EnsureProperConnectionSetup(Uri uri, int maxConnections)
	{
		ServicePoint servicePoint = ServicePointManager.FindServicePoint(uri);
		if (servicePoint.ConnectionLimit < maxConnections)
		{
			servicePoint.ConnectionLimit = maxConnections;
		}
		servicePoint.Expect100Continue = false;
		servicePoint.UseNagleAlgorithm = false;
		servicePoint.SetTcpKeepAlive(enabled: true, 1000, 2000);
		servicePoint.MaxIdleTime = 50000;
		servicePoint.ConnectionLeaseTimeout = 60000;
	}

	internal override async Task UnmarkIncrementallyDeletedAsync(AbsBlobInfo blobInfo, RequestInfo requestInfo)
	{
		using (Log.LogContext.Create(requestInfo.HostRequestId))
		{
			if (_useAzureClientSDK)
			{
				CloudBlockBlob blobRef = null;
				blobInfo.Result.ErrorCode = ErrorCodes.Unknown;
				try
				{
					PrepareForRequest(blobInfo.AbsInfo, requestInfo, forRead: false, out blobRef, out var context);
					if (!blobInfo.AbsInfo.CreationTime.HasValue)
					{
						blobInfo.AbsInfo.CreationTime = DateTime.UtcNow;
					}
					((CloudBlob)blobRef).Metadata["CreationTime"] = blobInfo.AbsInfo.CreationTime.Value.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
					await ((CloudBlob)blobRef).SetMetadataAsync((AccessCondition)null, (BlobRequestOptions)null, context).ConfigureAwait(continueOnCapturedContext: false);
					HostServices.Singleton.StartLoggingCorrelationId(requestInfo.HostRequestId);
					blobInfo.Result.ErrorCode = ErrorCodes.Nil;
				}
				catch (Exception ex)
				{
					HandleWriteBlobException(ex, blobInfo.Result);
				}
				if (blobInfo.Result.ErrorCode != ErrorCodes.Nil)
				{
					HostServices.Singleton.WriteToCounter(blobInfo.Result.ErrorCode, 1L);
					uint tagId = Utils.GenerateWriteBlobExceptionTag(blobInfo.Result.ErrorCode);
					Log.WriteTag(tagId, Log.Tag.BlobStore, Log.Level.Warning, "Unmarking incrementally deleted [blob={0}] to [account={1}] [container={2}] failed with [errcode={3}] : {4}", GetExtendedInfo(blobInfo.AbsInfo), GetStorageAccountName(blobRef), GetContainerName(blobRef), blobInfo.Result.ErrorCode, blobInfo.Result.Exception);
				}
				return;
			}
			AzureCloudBlockBlob blobRef2 = null;
			blobInfo.Result.ErrorCode = ErrorCodes.Unknown;
			try
			{
				PrepareForRequest(blobInfo.AbsInfo, requestInfo, forRead: false, out blobRef2);
				if (!blobInfo.AbsInfo.CreationTime.HasValue)
				{
					blobInfo.AbsInfo.CreationTime = DateTime.UtcNow;
				}
				blobRef2.Metadata["CreationTime"] = blobInfo.AbsInfo.CreationTime.Value.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
				await AzureStorageRESTApi.Instance.SetMetadataAsync(blobInfo.AbsInfo, blobRef2, requestInfo.HostRequestId).ConfigureAwait(continueOnCapturedContext: false);
				HostServices.Singleton.StartLoggingCorrelationId(requestInfo.HostRequestId);
				blobInfo.Result.ErrorCode = ErrorCodes.Nil;
			}
			catch (Exception ex2)
			{
				HandleWriteBlobException(ex2, blobInfo.Result);
			}
			if (blobInfo.Result.ErrorCode != ErrorCodes.Nil)
			{
				HostServices.Singleton.WriteToCounter(blobInfo.Result.ErrorCode, 1L);
				uint tagId2 = Utils.GenerateWriteBlobExceptionTag(blobInfo.Result.ErrorCode);
				Log.WriteTag(tagId2, Log.Tag.BlobStore, Log.Level.Warning, "Unmarking incrementally deleted [blob={0}] to [account={1}] [container={2}] failed with [errcode={3}] : {4}", GetExtendedInfo(blobInfo.AbsInfo), GetStorageAccountName(blobRef2), GetContainerName(blobRef2), blobInfo.Result.ErrorCode, blobInfo.Result.Exception);
			}
		}
	}

	internal override async Task MarkIncrementallyDeletedAsync(AbsBlobInfo blobInfo, RequestInfo requestInfo)
	{
		using (Log.LogContext.Create(requestInfo.HostRequestId))
		{
			if (_useAzureClientSDK)
			{
				CloudBlockBlob blobRef = null;
				blobInfo.Result.ErrorCode = ErrorCodes.Unknown;
				try
				{
					PrepareForRequest(blobInfo.AbsInfo, requestInfo, forRead: false, out blobRef, out var context);
					if (!blobInfo.AbsInfo.CreationTime.HasValue)
					{
						blobInfo.AbsInfo.CreationTime = DateTime.UtcNow;
					}
					((CloudBlob)blobRef).Metadata["CreationTime"] = blobInfo.AbsInfo.CreationTime.Value.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
					((CloudBlob)blobRef).Metadata["IncrementalDeletedDate"] = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
					((CloudBlob)blobRef).Metadata["IncrementalDeletedRequestId"] = requestInfo.HostRequestId.ToString("D");
					await ((CloudBlob)blobRef).SetMetadataAsync((AccessCondition)null, (BlobRequestOptions)null, context).ConfigureAwait(continueOnCapturedContext: false);
					HostServices.Singleton.StartLoggingCorrelationId(requestInfo.HostRequestId);
					blobInfo.Result.ErrorCode = ErrorCodes.Nil;
				}
				catch (Exception ex)
				{
					HandleWriteBlobException(ex, blobInfo.Result);
				}
				if (blobInfo.Result.ErrorCode != ErrorCodes.Nil)
				{
					HostServices.Singleton.WriteToCounter(blobInfo.Result.ErrorCode, 1L);
					uint tagId = Utils.GenerateWriteBlobExceptionTag(blobInfo.Result.ErrorCode);
					Log.WriteTag(tagId, Log.Tag.BlobStore, Log.Level.Warning, "Marking incrementally deleted [blob={0}] to [account={1}] [container={2}] failed with [errcode={3}] : {4}", GetExtendedInfo(blobInfo.AbsInfo), GetStorageAccountName(blobRef), GetContainerName(blobRef), blobInfo.Result.ErrorCode, blobInfo.Result.Exception);
				}
				return;
			}
			AzureCloudBlockBlob blobRef2 = null;
			blobInfo.Result.ErrorCode = ErrorCodes.Unknown;
			try
			{
				PrepareForRequest(blobInfo.AbsInfo, requestInfo, forRead: false, out blobRef2);
				if (!blobInfo.AbsInfo.CreationTime.HasValue)
				{
					blobInfo.AbsInfo.CreationTime = DateTime.UtcNow;
				}
				blobRef2.Metadata["CreationTime"] = blobInfo.AbsInfo.CreationTime.Value.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
				blobRef2.Metadata["IncrementalDeletedDate"] = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
				blobRef2.Metadata["IncrementalDeletedRequestId"] = requestInfo.HostRequestId.ToString("D");
				await AzureStorageRESTApi.Instance.SetMetadataAsync(blobInfo.AbsInfo, blobRef2, requestInfo.HostRequestId).ConfigureAwait(continueOnCapturedContext: false);
				HostServices.Singleton.StartLoggingCorrelationId(requestInfo.HostRequestId);
				blobInfo.Result.ErrorCode = ErrorCodes.Nil;
			}
			catch (Exception ex2)
			{
				HandleWriteBlobException(ex2, blobInfo.Result);
			}
			if (blobInfo.Result.ErrorCode != ErrorCodes.Nil)
			{
				HostServices.Singleton.WriteToCounter(blobInfo.Result.ErrorCode, 1L);
				uint tagId2 = Utils.GenerateWriteBlobExceptionTag(blobInfo.Result.ErrorCode);
				Log.WriteTag(tagId2, Log.Tag.BlobStore, Log.Level.Warning, "Marking incrementally deleted [blob={0}] to [account={1}] [container={2}] failed with [errcode={3}] : {4}", GetExtendedInfo(blobInfo.AbsInfo), GetStorageAccountName(blobRef2), GetContainerName(blobRef2), blobInfo.Result.ErrorCode, blobInfo.Result.Exception);
			}
		}
	}
}
