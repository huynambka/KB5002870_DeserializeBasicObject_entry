using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.AnalysisServices.Streaming.Azure;

namespace Microsoft.AnalysisServices.Streaming.Workbook;

internal sealed class ShadowWorkbook : IShadowWorkbook, IDisposable
{
	private Stream workbookStream;

	private Uri spIntegrationEndpointHostingCluster;

	private string workbookLocation;

	private Guid correlationId;

	private string etag;

	private long maxWorkbookSizeBytes;

	private static readonly Dictionary<SharepointService.ShadowWorkbookDownloadStatus, PublishingStatus> s_statusMap = new Dictionary<SharepointService.ShadowWorkbookDownloadStatus, PublishingStatus>
	{
		{
			SharepointService.ShadowWorkbookDownloadStatus.None,
			PublishingStatus.NotPublished
		},
		{
			SharepointService.ShadowWorkbookDownloadStatus.TooLarge,
			PublishingStatus.TooLarge
		},
		{
			SharepointService.ShadowWorkbookDownloadStatus.PublishingInProgress,
			PublishingStatus.InProgress
		},
		{
			SharepointService.ShadowWorkbookDownloadStatus.Published,
			PublishingStatus.Published
		}
	};

	public long Size { get; private set; }

	public PublishingStatus Status { get; private set; }

	public ShadowWorkbook(Uri spIntegrationEndpointHostingCluster, string workbookLocation, string etag, long maxWorkbookSizeBytes, Guid correlationId)
	{
		this.correlationId = correlationId;
		this.spIntegrationEndpointHostingCluster = spIntegrationEndpointHostingCluster;
		this.workbookLocation = workbookLocation;
		this.etag = etag;
		this.maxWorkbookSizeBytes = maxWorkbookSizeBytes;
		TryDownload();
	}

	public Stream GetWorkbookStream()
	{
		if (Status != PublishingStatus.Published)
		{
			throw new ShadowWorkbookException("GetWorkbookStream", Status, workbookLocation, etag, spIntegrationEndpointHostingCluster.ToString(), correlationId);
		}
		return workbookStream;
	}

	public void Dispose()
	{
		if (workbookStream != null)
		{
			workbookStream.Dispose();
			workbookStream = null;
		}
	}

	private void TryDownload()
	{
		SharepointService sharepointService = new SharepointService(spIntegrationEndpointHostingCluster);
		long workbookSize = 0L;
		SharepointService.ShadowWorkbookDownloadStatus workbookStatus = SharepointService.ShadowWorkbookDownloadStatus.None;
		LogInformation("Start TryDownload Cluster {0}, ETAG {1}, Max size = {2}", spIntegrationEndpointHostingCluster, etag, maxWorkbookSizeBytes);
		Stream stream = (workbookStream = sharepointService.DownloadShadowWorkbookIfExists(workbookLocation, etag, maxWorkbookSizeBytes, out workbookSize, out workbookStatus));
		Size = workbookSize;
		Status = s_statusMap[workbookStatus];
		LogInformation("Completed TryDownload Cluster {0}, ETAG {1}, Status={2}, WB Size={3}, Stream?={4}", spIntegrationEndpointHostingCluster, etag, Status, Size, stream != null);
	}

	private void LogInformation(string messageFormat, params object[] formatParameters)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "{0} :", new object[1] { correlationId });
		messageFormat = text + messageFormat;
		ServerPool.Diagnostics.LogInformation(messageFormat, formatParameters);
	}

	private void LogError(string messageFormat, params object[] formatParameters)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "{0} :", new object[1] { correlationId });
		messageFormat = text + messageFormat;
		ServerPool.Diagnostics.LogError(messageFormat, formatParameters);
	}
}
