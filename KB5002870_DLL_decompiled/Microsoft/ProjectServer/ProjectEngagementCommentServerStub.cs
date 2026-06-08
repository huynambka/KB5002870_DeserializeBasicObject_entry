using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(ProjectEngagementComment), TargetTypeId = "{fd2a8cfe-6dff-4e20-bf37-680657c98446}")]
internal class ProjectEngagementCommentServerStub : EngagementCommentServerStub
{
	private static Guid s_targetTypeId = new Guid("{fd2a8cfe-6dff-4e20-bf37-680657c98446}");

	protected override Type TargetType => typeof(ProjectEngagementComment);

	protected override Type TargetBaseType => typeof(EngagementComment);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.ProjectEngagementComment";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is ProjectEngagementComment projectEngagementComment))
		{
			return null;
		}
		return "dc5fafb3-494c-4d6e-8f48-b78078f348ba:" + projectEngagementComment.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is ProjectEngagementComment projectEngagementComment))
		{
			return null;
		}
		return projectEngagementComment.UrlPath;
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
