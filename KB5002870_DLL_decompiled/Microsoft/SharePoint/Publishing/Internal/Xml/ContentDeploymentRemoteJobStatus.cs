using System;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Publishing.Administration;

namespace Microsoft.SharePoint.Publishing.Internal.Xml;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[Serializable]
public class ContentDeploymentRemoteJobStatus
{
	private ContentDeploymentJobStatus status;

	private string statusMessage;

	private DateTime lastModifiedTime;

	private DateTime startTime;

	private DateTime endTime;

	private int importedObjectCount;

	private long contentSize;

	private string importLogFileMachineName;

	private string importLogFilePath;

	private Collection<ReportMessage> reportMessages;

	public ContentDeploymentJobStatus Status
	{
		get
		{
			return status;
		}
		set
		{
			status = value;
		}
	}

	public string StatusMessage
	{
		get
		{
			return statusMessage;
		}
		set
		{
			statusMessage = value;
		}
	}

	public DateTime LastModifiedTime
	{
		get
		{
			return lastModifiedTime;
		}
		set
		{
			lastModifiedTime = value;
		}
	}

	public DateTime StartTime
	{
		get
		{
			return startTime;
		}
		set
		{
			startTime = value;
		}
	}

	public DateTime EndTime
	{
		get
		{
			return endTime;
		}
		set
		{
			endTime = value;
		}
	}

	public int ImportedObjectCount
	{
		get
		{
			return importedObjectCount;
		}
		set
		{
			importedObjectCount = value;
		}
	}

	public long ContentSize
	{
		get
		{
			return contentSize;
		}
		set
		{
			contentSize = value;
		}
	}

	public string ImportLogFileMachineName
	{
		get
		{
			return importLogFileMachineName;
		}
		set
		{
			importLogFileMachineName = value;
		}
	}

	public string ImportLogFilePath
	{
		get
		{
			return importLogFilePath;
		}
		set
		{
			importLogFilePath = value;
		}
	}

	public Collection<ReportMessage> ReportMessages
	{
		get
		{
			if (reportMessages == null)
			{
				reportMessages = new Collection<ReportMessage>();
			}
			return reportMessages;
		}
	}

	internal static ContentDeploymentRemoteJobStatus CreateNew(ContentDeploymentJobReport jobReport)
	{
		ContentDeploymentRemoteJobStatus contentDeploymentRemoteJobStatus = new ContentDeploymentRemoteJobStatus();
		foreach (ReportMessage reportMessage in jobReport.ReportMessages)
		{
			contentDeploymentRemoteJobStatus.ReportMessages.Add(reportMessage);
		}
		contentDeploymentRemoteJobStatus.Status = jobReport.Status;
		contentDeploymentRemoteJobStatus.StartTime = jobReport.StartTime;
		contentDeploymentRemoteJobStatus.EndTime = jobReport.EndTime;
		contentDeploymentRemoteJobStatus.LastModifiedTime = jobReport.EndTime;
		contentDeploymentRemoteJobStatus.ImportedObjectCount = jobReport.ImportedObjectCount;
		contentDeploymentRemoteJobStatus.StatusMessage = jobReport.StatusMessage;
		contentDeploymentRemoteJobStatus.ContentSize = jobReport.ContentSize;
		contentDeploymentRemoteJobStatus.ImportLogFileMachineName = jobReport.ImportLogServerName;
		contentDeploymentRemoteJobStatus.ImportLogFilePath = jobReport.ImportLogFileLocation;
		return contentDeploymentRemoteJobStatus;
	}
}
