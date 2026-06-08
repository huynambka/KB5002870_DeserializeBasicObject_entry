using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ProjectPostDeleteEventMessage
{
	private DataStoreEnum _dataStoreEnum;

	public DataStoreEnum DataStore => _dataStoreEnum;

	public ProjectPostDeleteEventMessage(DataStoreEnum store)
	{
		_dataStoreEnum = store;
	}
}
