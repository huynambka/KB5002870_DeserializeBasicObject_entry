using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities;

[ServerStub(typeof(SPActivityEntitySet), TargetTypeId = "{073124b3-2993-4c09-9289-d3adefb93b87}")]
internal class SPActivityEntitySetServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{073124b3-2993-4c09-9289-d3adefb93b87}");

	protected override bool IsBeta => true;

	protected override Type TargetType => typeof(SPActivityEntitySet);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.Activities.SPActivityEntitySet";

	protected override Type CollectionChildItemType => typeof(SPActivityEntity);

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
		SPActivityEntitySet val = (SPActivityEntitySet)((target is SPActivityEntitySet) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		return val.GetActivityResult(query_);
	}
}
