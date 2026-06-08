using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPFieldGeolocation), TargetTypeId = "{d5a367f2-3b74-4984-ab50-9a700883c90b}")]
internal class SPFieldGeolocationServerStub : SPFieldServerStub
{
	private static Guid s_targetTypeId = new Guid("{d5a367f2-3b74-4984-ab50-9a700883c90b}");

	protected override Type TargetType => typeof(SPFieldGeolocation);

	protected override Type TargetBaseType => typeof(SPField);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.FieldGeolocation";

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
