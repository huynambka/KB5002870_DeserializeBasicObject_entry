using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(ResourceEngagementComment), TargetTypeId = "{7f70c43f-a1ec-4e6e-aa7b-b64f1de941a2}")]
internal class ResourceEngagementCommentServerStub : EngagementCommentServerStub
{
	private static Guid s_targetTypeId = new Guid("{7f70c43f-a1ec-4e6e-aa7b-b64f1de941a2}");

	protected override Type TargetType => typeof(ResourceEngagementComment);

	protected override Type TargetBaseType => typeof(EngagementComment);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.ResourceEngagementComment";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is ResourceEngagementComment resourceEngagementComment))
		{
			return null;
		}
		return "828257f3-3dce-447f-80df-f52dc26fa4e2:" + resourceEngagementComment.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is ResourceEngagementComment resourceEngagementComment))
		{
			return null;
		}
		return resourceEngagementComment.UrlPath;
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
