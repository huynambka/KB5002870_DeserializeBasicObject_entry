using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ServerStub(typeof(BaseCalendarException), TargetTypeId = "{6031a46b-1ad4-483d-9f44-95f56434d534}")]
internal class BaseCalendarExceptionServerStub : CalendarExceptionServerStub
{
	private static Guid s_targetTypeId = new Guid("{6031a46b-1ad4-483d-9f44-95f56434d534}");

	protected override Type TargetType => typeof(BaseCalendarException);

	protected override Type TargetBaseType => typeof(CalendarException);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "PS.BaseCalendarException";

	protected override string PutUpdateMethodName => "Update";

	protected override string PatchUpdateMethodName => "Update";

	protected override string DeleteMethodName => "DeleteObject";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override string GetObjectIdentity(object target)
	{
		if (!(target is BaseCalendarException ex))
		{
			return null;
		}
		return "28c95b00-1b74-4418-a71c-9109337f3e6c:" + ex.ObjectId;
	}

	protected override Uri GetObjectUrlPath(object target)
	{
		if (!(target is BaseCalendarException ex))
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
