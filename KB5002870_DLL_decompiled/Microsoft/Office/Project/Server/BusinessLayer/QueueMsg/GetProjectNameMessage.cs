using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class GetProjectNameMessage
{
	private Guid _projectUID;

	private DataStoreEnum _dataStoreEnum;

	public Guid ProjectUID => _projectUID;

	public DataStoreEnum DataStore => _dataStoreEnum;

	public GetProjectNameMessage(Guid projectUID, DataStoreEnum dataStoreEnum)
	{
		_dataStoreEnum = dataStoreEnum;
		_projectUID = projectUID;
	}

	public override string ToString()
	{
		return GetType().ToString() + ": projectUid = " + _projectUID.ToString(string.Empty, CultureInfo.InvariantCulture);
	}
}
