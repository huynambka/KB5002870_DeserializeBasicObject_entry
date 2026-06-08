using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(ResourceCalendarException), TargetTypeId = "{a97fc58a-d322-4664-a152-916f64f8bf02}")]
internal class ResourceCalendarExceptionServerStub : CalendarExceptionServerStub
{
	private static Guid s_targetTypeId = new Guid("{a97fc58a-d322-4664-a152-916f64f8bf02}");

	protected override Type TargetType => typeof(ResourceCalendarException);

	protected override Type TargetBaseType => typeof(CalendarException);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.ResourceCalendarException";

	protected override string PutUpdateMethodName => "Update";

	protected override string PatchUpdateMethodName => "Update";

	protected override string DeleteMethodName => "DeleteObject";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is ResourceCalendarException ex))
		{
			return null;
		}
		return "cdeae4ce-0395-414c-8187-b359f87b2a9f:" + ex.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is ResourceCalendarException ex))
		{
			return null;
		}
		return ex.UrlPath;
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
