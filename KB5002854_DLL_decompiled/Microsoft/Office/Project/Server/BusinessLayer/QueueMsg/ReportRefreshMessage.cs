using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportRefreshMessage : ReportingBaseMessage
{
	private RefreshErrorMode refreshErrorMode;

	private bool lockRDBOnErrors;

	private TimeSpan sleepTimeSpan;

	internal RefreshErrorMode ErrorMode => refreshErrorMode;

	internal bool LockReportingDatabaseOnErrors => lockRDBOnErrors;

	internal TimeSpan SleepTimeSpan => sleepTimeSpan;

	public ReportRefreshMessage(MessageAreaType messageAreaType, RefreshErrorMode errorMode, bool lockReportingDatabaseOnErrors, TimeSpan sleepTime)
		: base(messageAreaType, Guid.Empty, isPartOfRefresh: true)
	{
		refreshErrorMode = errorMode;
		lockRDBOnErrors = lockReportingDatabaseOnErrors;
		sleepTimeSpan = sleepTime;
	}

	public override string ToString()
	{
		return $"RDB area: {base.MessageArea}, error mode: {ErrorMode}, lock RDB on errors: {LockReportingDatabaseOnErrors}, refresh sleep time: {SleepTimeSpan}";
	}
}
