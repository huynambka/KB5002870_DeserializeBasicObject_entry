using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(DeletedPublishedAssignmentCollection), TargetTypeId = "{45c9d9bb-b585-4222-807c-35365fab0f70}")]
internal class DeletedPublishedAssignmentCollectionServerStub : ServerStub
{
	private static Guid s_targetTypeId = new Guid("{45c9d9bb-b585-4222-807c-35365fab0f70}");

	protected override Type TargetType => typeof(DeletedPublishedAssignmentCollection);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.DeletedPublishedAssignmentCollection";

	protected override Type CollectionChildItemType => typeof(DeletedPublishedAssignment);

	protected override bool IsClientObjectCollection => true;

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override bool IsMethodBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsMethodBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsMethodBlocked(name, proxyContext);
	}

	protected override bool IsGetPropertyBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsGetPropertyBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsGetPropertyBlocked(name, proxyContext);
	}

	protected override bool IsSetPropertyBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsSetPropertyBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsSetPropertyBlocked(name, proxyContext);
	}
}
