using System;
using System.Globalization;
using System.Threading;
using Microsoft.Azure.Storage;
using Microsoft.Azure.Storage.Blob;
using Microsoft.Azure.Storage.Queue;
using Microsoft.Azure.Storage.RetryPolicies;

namespace AzureJobs.Messaging;

public class AzureJobsRequestInfo
{
	private const string c_GAPIPrefix = "AzureJobs";

	private const int c_defaultRetryAttempts = 3;

	private const long c_defaultRetryDelayMs = 50L;

	public readonly CancellationToken CancellationToken;

	public readonly Guid RequestId;

	public readonly int RetryAttempts;

	public readonly TimeSpan RetryDelay;

	public readonly TimeSpan? InitialVisibilityDelay;

	private OperationContext _operationContext;

	private QueueRequestOptions _queueRequestOptions;

	private BlobRequestOptions _blobRequestOptions;

	public OperationContext OperationContext
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected O, but got Unknown
			if (_operationContext == null)
			{
				OperationContext val = new OperationContext();
				val.ClientRequestID = "AzureJobs" + RequestId.ToString();
				_operationContext = val;
			}
			return _operationContext;
		}
	}

	public QueueRequestOptions QueueRequestOptions
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			if (_queueRequestOptions == null)
			{
				QueueRequestOptions val = new QueueRequestOptions();
				val.RetryPolicy = (IRetryPolicy)new ExponentialRetry(RetryDelay, RetryAttempts);
				_queueRequestOptions = val;
			}
			return _queueRequestOptions;
		}
	}

	public BlobRequestOptions BlobRequestOptions
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected O, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			if (_blobRequestOptions == null)
			{
				BlobRequestOptions val = new BlobRequestOptions();
				val.RetryPolicy = (IRetryPolicy)new ExponentialRetry(RetryDelay, RetryAttempts);
				_blobRequestOptions = val;
			}
			return _blobRequestOptions;
		}
	}

	public AzureJobsRequestInfo(CancellationToken token, Guid requestId)
		: this(token, requestId, 3, TimeSpan.FromMilliseconds(50.0), null)
	{
	}

	public AzureJobsRequestInfo(CancellationToken token, Guid requestId, TimeSpan? initialVisibilityDelay)
		: this(token, requestId, 3, TimeSpan.FromMilliseconds(50.0), initialVisibilityDelay)
	{
	}

	public AzureJobsRequestInfo(CancellationToken token, Guid requestId, int retryAttempts, TimeSpan retryDelay, TimeSpan? initialVisibilityDelay)
	{
		CancellationToken = token;
		RequestId = requestId;
		RetryAttempts = retryAttempts;
		RetryDelay = retryDelay;
		InitialVisibilityDelay = initialVisibilityDelay;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "[RequestId={0}] [RetryAttempts={1}] [RetryDelayMS={2}]", new object[3] { RequestId, RetryAttempts, RetryDelay.TotalMilliseconds });
	}
}
