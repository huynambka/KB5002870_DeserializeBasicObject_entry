using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportEptSyncMessage : ReportingBaseMessage
{
	private EnterpriseProjectTypeSyncAction _action;

	public Guid ItemUID => m_itemUID;

	public EnterpriseProjectTypeSyncAction Action => _action;

	public ReportEptSyncMessage(Guid itemUID, EnterpriseProjectTypeSyncAction action, bool isPartOfRefresh)
		: base(MessageAreaType.Epm, itemUID, isPartOfRefresh)
	{
		_action = action;
	}

	public override string ToString()
	{
		return string.Format(arg1: Action switch
		{
			EnterpriseProjectTypeSyncAction.AddOrUpdateEpt => "Add / Update", 
			EnterpriseProjectTypeSyncAction.DeleteEpt => "Delete", 
			_ => throw new ArgumentException($"Unexpected Action encountered: {Action}"), 
		}, format: "Enterprise Project Type Sync (UID = {0}, Action = {1}{2})", arg0: m_itemUID, arg2: m_isPartOfRefresh ? ", Part of Refresh" : string.Empty);
	}
}
