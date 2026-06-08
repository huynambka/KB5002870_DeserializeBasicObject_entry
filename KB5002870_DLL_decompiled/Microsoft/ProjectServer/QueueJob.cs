using System;
using System.Globalization;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "0BD5C2EE-0707-4D67-BDCC-12BE1D71316A", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(QueueJobObjectFactory), ObjectUrlPathPropertyName = "UrlPath", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/QueueJobs('{jobid}')")]
public class QueueJob : PJClientCallable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/QueueJobs('{jobid}')";

	private Lazy<Uri> _urlPath;

	internal QueueJobCollection JobCollection { get; set; }

	internal QueueStatusDataSet.StatusRow JobRow { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal string ObjectId => PJClientCallable<UpdateTracker>.MergeIds(JobCollection.ProjectEntity.Id, base.ClientId);

	[ClientCallableProperty]
	public Guid Id => base.ClientId;

	[ClientCallableProperty]
	public Project Project => JobCollection.ProjectEntity;

	[ClientCallableProperty]
	public SPUser Submitter
	{
		get
		{
			if (JobRow == null)
			{
				return base.Context.Web.CurrentUser;
			}
			return UsersCollection.Instance.GetSPUserByResourceUid(JobRow.ResourceGUID);
		}
	}

	[ClientCallableProperty]
	public QueueConstants.QueueMsgType MessageType
	{
		get
		{
			if (JobRow != null)
			{
				return (QueueConstants.QueueMsgType)JobRow.MessageType;
			}
			return QueueConstants.QueueMsgType.Unknown;
		}
	}

	[ClientCallableProperty]
	public QueueConstants.JobState JobState
	{
		get
		{
			if (JobRow != null)
			{
				return (QueueConstants.JobState)JobRow.JobCompletionState;
			}
			return QueueConstants.JobState.Success;
		}
	}

	[ClientCallableProperty]
	public int PercentComplete
	{
		get
		{
			if (JobRow != null)
			{
				return JobRow.PercentComplete;
			}
			return 100;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan WaitTime
	{
		get
		{
			if (JobRow != null)
			{
				return new TimeSpan(0, 0, JobRow.WaitTime);
			}
			return TimeSpan.Zero;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int WaitMilliseconds
	{
		get
		{
			if (JobRow != null)
			{
				return JobRow.WaitTime * 1000;
			}
			return 0;
		}
	}

	internal QueueJob()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2] { JobCollection.UrlPath, base.ClientId }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
	}

	[ClientCallableMethod]
	public void Cancel()
	{
		CallPSITag(1667278u, delegate(PSI psi)
		{
			psi.CSOMWebService.CancelJobAndCorrelation(base.ClientId, cancelSendIncompleteJobs: true);
		});
	}
}
