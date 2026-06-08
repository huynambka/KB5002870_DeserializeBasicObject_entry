using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ProjectPreDeleteEventMessage
{
	private DataStoreEnum _dataStoreEnum;

	public DataStoreEnum DataStore => _dataStoreEnum;

	public ProjectPreDeleteEventMessage(DataStoreEnum store)
	{
		_dataStoreEnum = store;
	}
}
