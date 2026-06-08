using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal enum EnterpriseProjectTypeSyncAction
{
	AddOrUpdateEpt = 1,
	DeleteEpt
}
