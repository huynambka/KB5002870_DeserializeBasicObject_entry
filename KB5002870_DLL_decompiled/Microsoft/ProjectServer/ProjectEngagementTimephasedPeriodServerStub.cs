using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(ProjectEngagementTimephasedPeriod), TargetTypeId = "{8ead628a-fec3-4780-907b-f9d83a0c3080}")]
internal class ProjectEngagementTimephasedPeriodServerStub : EngagementTimephasedPeriodServerStub
{
	private static Guid s_targetTypeId = new Guid("{8ead628a-fec3-4780-907b-f9d83a0c3080}");

	protected override Type TargetType => typeof(ProjectEngagementTimephasedPeriod);

	protected override Type TargetBaseType => typeof(EngagementTimephasedPeriod);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.ProjectEngagementTimephasedPeriod";

	protected override string PatchUpdateMethodName => "RESTfulUpdate";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is ProjectEngagementTimephasedPeriod projectEngagementTimephasedPeriod))
		{
			return null;
		}
		return "2c7d0f1f-b425-4767-9631-210bea965545:" + projectEngagementTimephasedPeriod.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is ProjectEngagementTimephasedPeriod projectEngagementTimephasedPeriod))
		{
			return null;
		}
		return projectEngagementTimephasedPeriod.UrlPath;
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
