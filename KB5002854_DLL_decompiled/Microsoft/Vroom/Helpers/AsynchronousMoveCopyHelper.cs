using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.Owin;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Models.Keys;
using Microsoft.Vroom.Wrappers;
using Newtonsoft.Json;

namespace Microsoft.Vroom.Helpers;

[ServiceImplementation(typeof(IMoveCopyHelper), Name = "AsynchronousMoveCopyHelper")]
internal class AsynchronousMoveCopyHelper : IMoveCopyHelper
{
	private class MoveCopyLogMessage
	{
		public long? BytesProcessed { get; set; }

		public string Event { get; set; }

		public string JobId { get; set; }

		public string MigrationDirection { get; set; }

		public DateTime Time { get; set; }

		public long? TotalErrors { get; set; }

		public long? TotalExpectedBytes { get; set; }

		public void NormalizeStrings()
		{
			Event = ToLowerInvariant(Event);
			JobId = ToLowerInvariant(JobId);
			MigrationDirection = ToLowerInvariant(MigrationDirection);
		}

		private static string ToLowerInvariant(string input)
		{
			if (input == null)
			{
				return input;
			}
			return input.ToLowerInvariant();
		}
	}

	internal const string MoveCopyEvent_JobCancelled = "jobcancelled";

	internal const string MoveCopyEvent_JobDeleted = "jobdeleted";

	internal const string MoveCopyEvent_JobEnd = "jobend";

	internal const string MoveCopyEvent_JobError = "joberror";

	internal const string MoveCopyEvent_JobFatalError = "jobfatalerror";

	internal const string MoveCopyEvent_JobLogFileCreate = "joblogfilecreate";

	internal const string MoveCopyEvent_JobProgress = "jobprogress";

	internal const string MoveCopyEvent_JobQueued = "jobqueued";

	internal const string MoveCopyEvent_JobRestart = "jobrestart";

	internal const string MoveCopyEvent_JobStart = "jobstart";

	internal const string MoveCopyMigrationDirection_Export = "export";

	internal const string MoveCopyMigrationDirection_Import = "import";

	internal const string MoveCopyMigrationDirection_MoveCleanup = "movecleanup";

	internal const string SelmaKey = "AsynchronousMoveCopyHelper";

	private readonly IOwinRequest request;

	private readonly ISelma selma;

	public AsynchronousMoveCopyHelper(IOwinRequest request, ISelma selma)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)request, "request");
		ObjectExtensions.ThrowIfArgumentNull((object)selma, "selma");
		this.request = request;
		this.selma = selma;
	}

	public void Cancel(ISPSite site, MoveCopyJobId moveCopyJobId)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)site, "site");
		ObjectExtensions.ThrowIfArgumentNull((object)moveCopyJobId, "moveCopyJobId");
		site.DeleteMigrationJob(Guid.Parse(moveCopyJobId.JobId));
	}

	public MoveCopyJobId Copy(ISPListItem sourceItem, DriveKey targetDriveKey, ISPResourcePath targetPath, bool overwrite)
	{
		return CreateMoveCopyJob(sourceItem, targetPath, isMove: false, overwrite);
	}

	public MoveCopyJobProgress GetProgress(ISPSite site, MoveCopyJobId moveCopyJobId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		ObjectExtensions.ThrowIfArgumentNull((object)site, "site");
		ObjectExtensions.ThrowIfArgumentNull((object)moveCopyJobId, "moveCopyJobId");
		SPCopyMigrationInfo val = new SPCopyMigrationInfo();
		val.EncryptionKey = Convert.FromBase64String(moveCopyJobId.EncryptionKey);
		val.JobId = Guid.Parse(moveCopyJobId.JobId);
		val.JobQueueUri = new Uri(moveCopyJobId.JobQueueUrl);
		SPCopyMigrationInfo copyJobInfo = val;
		SPCopyJobProgress val2 = null;
		MoveCopyJobProgress moveCopyJobProgress = null;
		try
		{
			val2 = site.GetCopyJobProgress(copyJobInfo);
		}
		catch
		{
		}
		if (val2 != null && val2.Logs != null)
		{
			foreach (string log in val2.Logs)
			{
				Type typeFromHandle = typeof(MoveCopyLogMessage);
				JsonSerializerSettings val3 = new JsonSerializerSettings();
				val3.DateTimeZoneHandling = (DateTimeZoneHandling)1;
				MoveCopyLogMessage moveCopyLogMessage = (MoveCopyLogMessage)JsonConvert.DeserializeObject(log, typeFromHandle, val3);
				moveCopyLogMessage.NormalizeStrings();
				if (moveCopyLogMessage == null || moveCopyLogMessage.Event == null || moveCopyLogMessage.JobId == null || !moveCopyLogMessage.JobId.Equals(moveCopyJobId.JobId, StringComparison.OrdinalIgnoreCase) || !(moveCopyLogMessage.Time != DateTime.MinValue) || (moveCopyJobProgress != null && !(moveCopyJobProgress.AsOfDateTime < moveCopyLogMessage.Time)))
				{
					continue;
				}
				switch (moveCopyLogMessage.Event)
				{
				case "jobcancelled":
				case "joberror":
				case "jobfatalerror":
					moveCopyJobProgress = new MoveCopyJobProgress(moveCopyLogMessage.Time, "failed", log);
					break;
				case "jobdeleted":
					return new MoveCopyJobProgress(moveCopyLogMessage.Time, "cancelled", log);
				case "jobend":
					if (moveCopyLogMessage.TotalErrors.GetValueOrDefault() > 0)
					{
						goto case "jobcancelled";
					}
					if (!moveCopyLogMessage.MigrationDirection.Equals("export"))
					{
						moveCopyJobProgress = new MoveCopyJobProgress(moveCopyLogMessage.Time, "completed", log);
						break;
					}
					goto case "joblogfilecreate";
				case "joblogfilecreate":
				{
					MoveCopyJobProgress moveCopyJobProgress3 = new MoveCopyJobProgress(moveCopyLogMessage.Time, "inProgress", log);
					moveCopyJobProgress3.Percentage = 50.0;
					moveCopyJobProgress = moveCopyJobProgress3;
					break;
				}
				case "jobprogress":
				case "jobstart":
				{
					double num = 0.0;
					if (moveCopyLogMessage.BytesProcessed.HasValue && moveCopyLogMessage.TotalExpectedBytes.HasValue)
					{
						num = (double)moveCopyLogMessage.BytesProcessed.GetValueOrDefault() / (double)moveCopyLogMessage.TotalExpectedBytes.GetValueOrDefault();
					}
					double? num2 = null;
					if (moveCopyLogMessage.MigrationDirection != null)
					{
						switch (moveCopyLogMessage.MigrationDirection)
						{
						case "export":
							num2 = 50.0 * num;
							break;
						case "import":
							num2 = 50.0 * (1.0 + num);
							break;
						}
					}
					if (num2.HasValue)
					{
						MoveCopyJobProgress moveCopyJobProgress2 = new MoveCopyJobProgress(moveCopyLogMessage.Time, "inProgress", log);
						moveCopyJobProgress2.Percentage = num2.GetValueOrDefault();
						moveCopyJobProgress = moveCopyJobProgress2;
						break;
					}
					goto case "jobend";
				}
				case "jobqueued":
					moveCopyJobProgress = new MoveCopyJobProgress(moveCopyLogMessage.Time, "notStarted", log);
					break;
				case "jobrestart":
					if ("movecleanup".Equals(moveCopyLogMessage.MigrationDirection))
					{
						goto case "jobend";
					}
					goto case "jobprogress";
				}
			}
		}
		return moveCopyJobProgress;
	}

	public MoveCopyJobId Move(ISPListItem sourceItem, DriveKey targetDriveKey, ISPResourcePath targetPath, bool overwrite)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		if (!request.WasPreferenceSpecified("respond-async"))
		{
			throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "Requested move requires an async response, add 'Prefer: respond-async' to allow")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36464462u));
		}
		return CreateMoveCopyJob(sourceItem, targetPath, isMove: true, overwrite);
	}

	private MoveCopyJobId CreateMoveCopyJob(ISPListItem sourceItem, ISPResourcePath targetPath, bool isMove, bool overwrite)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		ObjectExtensions.ThrowIfArgumentNull((object)sourceItem, "sourceItem");
		ObjectExtensions.ThrowIfArgumentNull((object)targetPath, "targetPath");
		if (overwrite)
		{
			throw FluentExtensions.ExposeMessageToPublic<NotSupportedVroomException>(new NotSupportedVroomException((ErrorType)0, "Overwrite is not supported for this scenario")).ID<NotSupportedVroomException>(TaggingUtilities.ReserveTag(36464463u));
		}
		string name = sourceItem.Name;
		string targetItemName = FileNameHelper.GetLastSegment(targetPath);
		if (!string.Equals(name, targetItemName))
		{
			throw FluentExtensions.ExposeMessageToPublic<NotSupportedVroomException>(new NotSupportedVroomException((ErrorType)0, "Changing name is not supported for this scenario")).ID<NotSupportedVroomException>(TaggingUtilities.ReserveTag(36464464u));
		}
		ISPResourcePath iSPResourcePath = selma.Get<ISPResourcePath>((object)new
		{
			underlying = Selma.F<SPResourcePath>((Func<SPResourcePath>)(() => SPResourcePath.FromDecodedUrl(targetPath.DecodedUrl.Substring(0, targetPath.DecodedUrl.Length - targetItemName.Length - 1))))
		});
		ISPSite site = sourceItem.ParentList.Web.Site;
		Uri[] exportObjectUris = new Uri[1] { selma.Get<ISPResourcePath>((object)new
		{
			underlying = Selma.F<SPResourcePath>((Func<SPResourcePath>)(() => SPResourcePath.FromUri(new Uri(sourceItem.WebDavUrl))))
		}).ToUri() };
		Uri destinationUri = iSPResourcePath.ToUri();
		SPCopyMigrationOptions val = new SPCopyMigrationOptions();
		val.AllowSchemaMismatch = request.WasPreferenceSpecified("allowschemamismatch");
		val.IgnoreVersionHistory = true;
		val.IsMoveMode = isMove;
		IList<SPCopyMigrationInfo> source = site.CreateCopyJobs(exportObjectUris, destinationUri, val);
		SPCopyMigrationInfo val2 = source.FirstOrDefault();
		if (val2 == null)
		{
			throw new GeneralVroomException((ErrorType)1, "No result for copy / move job");
		}
		MoveCopyJobId moveCopyJobId = new MoveCopyJobId();
		moveCopyJobId.EncryptionKey = Convert.ToBase64String(val2.EncryptionKey);
		moveCopyJobId.JobId = val2.JobId.ToString();
		moveCopyJobId.JobQueueUrl = val2.JobQueueUri.AbsoluteUri;
		return moveCopyJobId;
	}
}
