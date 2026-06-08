using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(ChangedProjectResourceCollection), TargetTypeId = "{68ef67ef-1528-43b2-a06d-79865276ecaf}")]
internal class ChangedProjectResourceCollectionServerStub : ServerStub
{
	private static Guid s_targetTypeId = new Guid("{68ef67ef-1528-43b2-a06d-79865276ecaf}");

	protected override Type TargetType => typeof(ChangedProjectResourceCollection);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.ChangedProjectResourceCollection";

	protected override Type CollectionChildItemType => typeof(ChangedProjectResource);

	protected override bool IsClientObjectCollection => true;

	protected override string CollectionIndexerMethodName => "GetById";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.IntrinsicRESTful;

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
