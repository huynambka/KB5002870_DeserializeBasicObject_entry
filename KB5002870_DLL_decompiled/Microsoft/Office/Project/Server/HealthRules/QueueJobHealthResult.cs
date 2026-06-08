using System;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.HealthRules;

public class QueueJobHealthResult
{
	public Guid JobGroupId { get; private set; }

	public QueueConstants.QueueMsgType MessageType { get; private set; }

	public QueueConstants.JobState JobState { get; private set; }

	public string ServerName { get; private set; }

	public QueueJobHealthResult(QueueStatusDataSet.StatusRow row)
	{
		JobGroupId = row.JobGroupGUID;
		MessageType = (QueueConstants.QueueMsgType)row.MessageType;
		JobState = (QueueConstants.JobState)row.JobCompletionState;
		if (!row.IsServerIdNull() && (SPPersistedObject)(object)((SPPersistedObjectCollection<SPServer>)(object)SPFarm.Local.Servers)[row.ServerId] != (SPPersistedObject)null)
		{
			ServerName = ((SPPersistedObject)((SPPersistedObjectCollection<SPServer>)(object)SPFarm.Local.Servers)[row.ServerId]).DisplayName;
		}
		else
		{
			ServerName = string.Empty;
		}
	}
}
