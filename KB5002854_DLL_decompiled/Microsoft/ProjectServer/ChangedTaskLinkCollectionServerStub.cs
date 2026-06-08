using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(ChangedTaskLinkCollection), TargetTypeId = "{98eefbef-0a8c-45ed-91c2-3c958a2a936e}")]
internal class ChangedTaskLinkCollectionServerStub : ServerStub
{
	private static Guid s_targetTypeId = new Guid("{98eefbef-0a8c-45ed-91c2-3c958a2a936e}");

	protected override Type TargetType => typeof(ChangedTaskLinkCollection);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.ChangedTaskLinkCollection";

	protected override Type CollectionChildItemType => typeof(ChangedTaskLink);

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
