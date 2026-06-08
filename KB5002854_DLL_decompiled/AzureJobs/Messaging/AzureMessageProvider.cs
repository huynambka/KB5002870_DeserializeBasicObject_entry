using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using AbsBlobStore;
using AbsBlobStore.Migration;
using AzureJobs.Logging;
using AzureJobs.Utilities;
using Microsoft.Azure.Storage;
using Microsoft.Azure.Storage.Blob;
using Microsoft.Azure.Storage.Queue;

namespace AzureJobs.Messaging;

public class AzureMessageProvider : IMessageProvider
{
	private const long c_MaxBytesPerMessageFromByteArray = 59392L;

	private readonly CloudQueue m_queue;

	private readonly CloudBlobContainer m_container;

	private long m_MaxBytesPerMessage = 24576L;

	private static readonly AccessCondition s_immutableAccessCondition;

	private static readonly char[] s_idDelimiter;

	public string Name => m_queue.Uri.ToString();

	public MessageProviderSettings Settings { get; set; }

	public AzureMessageProvider(CloudQueue queue, CloudBlobContainer container, MessageProviderSettings settings)
	{
		Settings = settings;
		m_queue = queue;
		m_container = container;
		try
		{
			_ = m_queue.Metadata;
			_ = m_container.Metadata;
		}
		catch (Exception exception)
		{
			AzureJobsLog.LogException(exception);
			throw;
		}
		if (settings != null && settings.UseCompressionForSending)
		{
			m_MaxBytesPerMessage = 59392L;
		}
	}

	public async Task<bool> ClearAsync(AzureJobsRequestInfo info)
	{
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			await m_queue.ClearAsync(info.QueueRequestOptions, info.OperationContext, info.CancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			AzureJobsLog.LogInformational("[Queue Clear Success] Cleared Queue {0} {1}", this, info);
			return true;
		}
		catch (StorageException ex)
		{
			StorageException exception = ex;
			AzureJobsLog.LogCritical("[Queue Clear Failure] Failed to clear Queue {0} {1}", this, info);
			AzureJobsLog.LogException((Exception)(object)exception);
			throw;
		}
	}

	public async Task<int> MessageCountAsync(AzureJobsRequestInfo info)
	{
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			await m_queue.FetchAttributesAsync(info.QueueRequestOptions, info.OperationContext, info.CancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (!m_queue.ApproximateMessageCount.HasValue)
			{
				throw new InvalidOperationException("Queue Count Failure");
			}
			AzureJobsLog.LogInformational("[Queue Message Count Request] {0} [MessageCount={1}] {2}", this, m_queue.ApproximateMessageCount.Value, info);
			return m_queue.ApproximateMessageCount.Value;
		}
		catch (StorageException ex)
		{
			StorageException exception = ex;
			AzureJobsLog.LogCritical("[Queue Message Count Failure] Failed to get message count {0} {1}", this, info);
			AzureJobsLog.LogException((Exception)(object)exception);
			throw;
		}
	}

	public async Task CreateAsync(AzureJobsRequestInfo info)
	{
		try
		{
			AzureJobsLog.LogInformational("[Queue Provisioning Attempt] Attemping to provision {0} {1}", this, info);
			await m_queue.CreateAsync(info.QueueRequestOptions, info.OperationContext, info.CancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (StorageException ex)
		{
			StorageException ex2 = ex;
			if (!MigProvUtils.IsStorageConflictException((Exception)(object)ex2))
			{
				AzureJobsLog.LogCritical("[Queue Provisioning Failure] Failed to provision {0} {1}", this, info);
				AzureJobsLog.LogException((Exception)(object)ex2);
				throw;
			}
		}
		try
		{
			AzureJobsLog.LogInformational("[Container Provisioning Attempt] Attemping to provision {0} {1}", this, info);
			await m_container.CreateAsync((BlobContainerPublicAccessType)0, info.BlobRequestOptions, info.OperationContext, info.CancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (StorageException ex3)
		{
			StorageException ex4 = ex3;
			if (!MigProvUtils.IsStorageConflictException((Exception)(object)ex4))
			{
				AzureJobsLog.LogCritical("[Container Provisioning Failure] Failed to provision {0} {1}", this, info);
				AzureJobsLog.LogException((Exception)(object)ex4);
				throw;
			}
		}
	}

	public async Task DeleteAsync(AzureJobsRequestInfo info)
	{
		try
		{
			await m_queue.DeleteAsync(info.QueueRequestOptions, info.OperationContext, info.CancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			await m_container.DeleteAsync((AccessCondition)null, info.BlobRequestOptions, info.OperationContext, info.CancellationToken);
			AzureJobsLog.LogInformational("[Queue Delete Success] Deleted Queue {0} {1}", this, info);
		}
		catch (StorageException ex)
		{
			StorageException exception = ex;
			AzureJobsLog.LogCritical("[Queue Delete Failure] Failed to delete Queue {0} {1}", this, info);
			AzureJobsLog.LogException((Exception)(object)exception);
			throw;
		}
	}

	public async Task<bool> ExistsAsync(AzureJobsRequestInfo info)
	{
		return await m_queue.ExistsAsync(info.QueueRequestOptions, info.OperationContext, info.CancellationToken) && await m_container.ExistsAsync(info.BlobRequestOptions, info.OperationContext, info.CancellationToken);
	}

	public async Task<bool> AddMessageAsync(AbstractMessage message, AzureJobsRequestInfo azureJobsRequestInfo, TimeSpan? initialVisibilityDelay)
	{
		try
		{
			byte[] serializedMessage = SerializationUtils.Serializer.SerializeToBytes(message);
			if (serializedMessage.Length > m_MaxBytesPerMessage)
			{
				PointerMessage pointerMessage = await UploadMessageToBlob(serializedMessage, azureJobsRequestInfo);
				serializedMessage = SerializationUtils.Serializer.SerializeToBytes(pointerMessage);
			}
			return await UploadMessageToQueue(serializedMessage, azureJobsRequestInfo, initialVisibilityDelay);
		}
		catch (Exception exception)
		{
			AzureJobsLog.LogCritical("[AddMessage] {0} [Message={1}] [Result={2}] {3}", this, message.Content, false, azureJobsRequestInfo);
			AzureJobsLog.LogException(exception);
			throw;
		}
	}

	private async Task<bool> UploadMessageToQueue(byte[] serializedMessage, AzureJobsRequestInfo azureJobsRequestInfo, TimeSpan? initialVisibilityDelay)
	{
		CloudQueueMessage queueMessage;
		if (Settings != null && Settings.UseCompressionForSending)
		{
			queueMessage = new CloudQueueMessage(await SerializationUtils.Serializer.CompressAsync(serializedMessage, azureJobsRequestInfo.CancellationToken).ConfigureAwait(continueOnCapturedContext: false));
		}
		else
		{
			string text = Encoding.UTF8.GetString(serializedMessage);
			queueMessage = new CloudQueueMessage(text, false);
		}
		Stopwatch watch = Stopwatch.StartNew();
		await m_queue.AddMessageAsync(queueMessage, (TimeSpan?)null, initialVisibilityDelay, azureJobsRequestInfo.QueueRequestOptions, azureJobsRequestInfo.OperationContext, azureJobsRequestInfo.CancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		AzureJobsLog.LogInformational("[AzureJobs Perf] Queue upload took {0} ms", watch.ElapsedMilliseconds);
		return true;
	}

	private async Task<PointerMessage> UploadMessageToBlob(byte[] serializedBytes, AzureJobsRequestInfo azureJobsRequestInfo)
	{
		string randomBlobId = Rand.RandomValue<Guid>(new object[0]).ToString("D");
		CloudBlockBlob jobBlob = m_container.GetBlockBlobReference(randomBlobId);
		if (Settings != null && Settings.UseCompressionForSending)
		{
			((CloudBlob)jobBlob).Metadata["MessageFormat"] = "CompressedJSON";
			byte[] compressedBytes = await SerializationUtils.Serializer.CompressAsync(serializedBytes, azureJobsRequestInfo.CancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			Stopwatch watch = Stopwatch.StartNew();
			await jobBlob.UploadFromByteArrayAsync(compressedBytes, 0, compressedBytes.Length, s_immutableAccessCondition, azureJobsRequestInfo.BlobRequestOptions, azureJobsRequestInfo.OperationContext, azureJobsRequestInfo.CancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			AzureJobsLog.LogInformational("[AzureJobs Perf] Compressed Blob Upload of size {0} took {1} ms", compressedBytes.Length, watch.ElapsedMilliseconds);
		}
		else
		{
			((CloudBlob)jobBlob).Metadata["MessageFormat"] = "JSONString";
			string json = Encoding.UTF8.GetString(serializedBytes);
			Stopwatch watch2 = Stopwatch.StartNew();
			await jobBlob.UploadTextAsync(json, (Encoding)null, s_immutableAccessCondition, azureJobsRequestInfo.BlobRequestOptions, azureJobsRequestInfo.OperationContext, azureJobsRequestInfo.CancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			AzureJobsLog.LogInformational("[AzureJobs Perf] Uncompressed Blob Upload of size {0} took {1} ms", serializedBytes.Length, watch2.ElapsedMilliseconds);
		}
		AzureJobsLog.LogInformational("[AddMessage-Blob] [BlobUri={0}] [BlobGuid={1}] {2}", ((CloudBlob)jobBlob).Uri, randomBlobId, azureJobsRequestInfo);
		return new PointerMessage(((CloudBlob)jobBlob).Name);
	}

	public async Task<AbstractMessage> LeaseMessageAsync(AzureJobsRequestInfo azureJobsRequestInfo, TimeSpan? checkoutTime)
	{
		checked
		{
			try
			{
				Stopwatch watch = Stopwatch.StartNew();
				CloudQueueMessage queueMessage = await m_queue.GetMessageAsync(checkoutTime, azureJobsRequestInfo.QueueRequestOptions, azureJobsRequestInfo.OperationContext, azureJobsRequestInfo.CancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				if (queueMessage == null)
				{
					return null;
				}
				AzureJobsLog.LogInformational("[AzureJobs Perf] Message retrieval took {0} ms", watch.ElapsedMilliseconds);
				AbstractMessage message = await DownloadMessageFromQueueAsync(queueMessage, azureJobsRequestInfo).ConfigureAwait(continueOnCapturedContext: false);
				message.RetrievalCount++;
				TransformMessageWithAzureMessage(message, queueMessage);
				if (message is PointerMessage pointerMessage && pointerMessage.m_blobUri == null)
				{
					await DownloadContentFromBlobAsync(pointerMessage);
					message = pointerMessage;
				}
				AzureJobsLog.LogInformational("[GetMessage] {0} [Result={1}] [MessageId={2}] [PopReceipt={3}] {4}", this, true, queueMessage.Id, queueMessage.PopReceipt, azureJobsRequestInfo);
				return message;
			}
			catch (Exception exception)
			{
				AzureJobsLog.LogException(exception);
				AzureJobsLog.LogCritical("[GetMessage] {0} [Result={1}] [MessageId={2}] [PopReceipt={3}] {4}", this, false, string.Empty, string.Empty, azureJobsRequestInfo);
				throw;
			}
		}
	}

	private async Task<AbstractMessage> DownloadMessageFromQueueAsync(CloudQueueMessage queueMessage, AzureJobsRequestInfo azureJobsRequestInfo)
	{
		AbstractMessage message = null;
		try
		{
			string asString = queueMessage.AsString;
			message = SerializationUtils.Serializer.DeserializeJSON<AbstractMessage>(asString);
		}
		catch (DecoderFallbackException)
		{
			AzureJobsLog.LogInformational("[Serialization] Speculative string deserialization failed, attempting to decompress.");
		}
		if (message == null)
		{
			byte[] decompressedBytes = await SerializationUtils.Serializer.DecompressAsync(queueMessage.AsBytes, azureJobsRequestInfo.CancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			message = SerializationUtils.Serializer.DeserializeJSON<AbstractMessage>(decompressedBytes);
		}
		return message;
	}

	private async Task DownloadContentFromBlobAsync(PointerMessage message)
	{
		CloudBlockBlob blob = m_container.GetBlockBlobReference(message.BlobName);
		await ((CloudBlob)blob).FetchAttributesAsync();
		if (((CloudBlob)blob).Metadata.ContainsKey("MessageFormat") && ((CloudBlob)blob).Metadata["MessageFormat"].Equals("CompressedJSON", StringComparison.OrdinalIgnoreCase))
		{
			using (MemoryStream stream = new MemoryStream())
			{
				Stopwatch watch = Stopwatch.StartNew();
				await ((CloudBlob)blob).DownloadToStreamAsync((Stream)stream).ConfigureAwait(continueOnCapturedContext: false);
				AzureJobsLog.LogInformational("[AzureJobs Perf] Compressed blob download of {0} bytes took {1} ms", stream.Length, watch.ElapsedMilliseconds);
				byte[] decompressed = await SerializationUtils.Serializer.DecompressAsync(stream.ToArray());
				AbstractMessage blobMessage = SerializationUtils.Serializer.DeserializeJSON<AbstractMessage>(decompressed);
				message.Content = blobMessage.Content;
				return;
			}
		}
		Stopwatch watch2 = Stopwatch.StartNew();
		string serializedMessage = await blob.DownloadTextAsync().ConfigureAwait(continueOnCapturedContext: false);
		AzureJobsLog.LogInformational("[AzureJobs Perf] Uncompressed blob download of {0} bytes took {1} ms", serializedMessage.Length, watch2.ElapsedMilliseconds);
		try
		{
			AbstractMessage abstractMessage = SerializationUtils.Serializer.DeserializeJSON<AbstractMessage>(serializedMessage);
			message.Content = abstractMessage.Content;
		}
		catch (SerializationException exception)
		{
			AzureJobsLog.LogException(exception);
			AzureJobsLog.LogWarning("[AzureJobs] Deprecated format found. Sucessfully deserialized.");
			message.Content = serializedMessage;
		}
	}

	public async Task<bool> DeleteMessageAsync(AbstractMessage message, AzureJobsRequestInfo azureJobsRequestInfo)
	{
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			Tuple<string, string> trackingInfo = GetPopReceiptAndIdFromMessage(message);
			await m_queue.DeleteMessageAsync(trackingInfo.Item1, trackingInfo.Item2, azureJobsRequestInfo.QueueRequestOptions, azureJobsRequestInfo.OperationContext, azureJobsRequestInfo.CancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			AzureJobsLog.LogInformational("[DeleteMessage] {0} [Message={1}] [Result={2}] [MessageId={3}] [PopReceipt={4}] {5}", this, "", true, trackingInfo, trackingInfo, azureJobsRequestInfo);
			return true;
		}
		catch (Exception exception)
		{
			AzureJobsLog.LogException(exception);
			AzureJobsLog.LogCritical("[DeleteMessage] {0} [Message={1}] [Result={2}] [MessageId={3}] [PopReceipt={4}] {5}", this, message.Content, false, string.Empty, string.Empty, azureJobsRequestInfo);
			return false;
		}
	}

	private static void TransformMessageWithAzureMessage(AbstractMessage message, CloudQueueMessage azureMessage)
	{
		message.MessageId = string.Join(new string(s_idDelimiter), azureMessage.Id, azureMessage.PopReceipt, message.MessageId);
	}

	private static Tuple<string, string> GetPopReceiptAndIdFromMessage(AbstractMessage message)
	{
		string[] array = message.MessageId.Split(s_idDelimiter, 3);
		message.MessageId = array[2];
		return new Tuple<string, string>(array[0], array[1]);
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "[QueueUri={0}] [ContainerUri={1}]", new object[2]
		{
			m_queue.Uri.ForLog(),
			m_container.Uri.ForLog()
		});
	}

	static AzureMessageProvider()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		AccessCondition val = new AccessCondition();
		val.IfNotModifiedSinceTime = new DateTime(2000, 1, 1);
		s_immutableAccessCondition = val;
		s_idDelimiter = new char[1] { ';' };
	}
}
