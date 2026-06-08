using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(ResourceEngagementTimephasedPeriod), TargetTypeId = "{6eabf361-b1c3-4302-b9c8-82d3df5c7e8f}")]
internal class ResourceEngagementTimephasedPeriodServerStub : EngagementTimephasedPeriodServerStub
{
	private static Guid s_targetTypeId = new Guid("{6eabf361-b1c3-4302-b9c8-82d3df5c7e8f}");

	protected override Type TargetType => typeof(ResourceEngagementTimephasedPeriod);

	protected override Type TargetBaseType => typeof(EngagementTimephasedPeriod);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.ResourceEngagementTimephasedPeriod";

	protected override string PatchUpdateMethodName => "RESTfulUpdate";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is ResourceEngagementTimephasedPeriod resourceEngagementTimephasedPeriod))
		{
			return null;
		}
		return "66a6b131-ba6d-49ca-a57d-f472348196d4:" + resourceEngagementTimephasedPeriod.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is ResourceEngagementTimephasedPeriod resourceEngagementTimephasedPeriod))
		{
			return null;
		}
		return resourceEngagementTimephasedPeriod.UrlPath;
	}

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
