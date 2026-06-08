using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ServerStub(typeof(SharedDocInfoSet), TargetTypeId = "{3aed49f2-5b02-4f61-afc7-cfb212ca8fcf}")]
internal class SharedDocInfoSetServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{3aed49f2-5b02-4f61-afc7-cfb212ca8fcf}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SharedDocInfoSet);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.Sharing.SharedDocInfoSet";

	protected override Type CollectionChildItemType => typeof(SharedDocumentInfo);

	protected override bool IsClientObjectCollection => true;

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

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

	protected override RESTfulQueryResult GetRESTfulQueryResult(object target, RESTfulQuery query_)
	{
		SharedDocInfoSet val = (SharedDocInfoSet)((target is SharedDocInfoSet) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		return val.GetSharedDocResult(query_);
	}
}
