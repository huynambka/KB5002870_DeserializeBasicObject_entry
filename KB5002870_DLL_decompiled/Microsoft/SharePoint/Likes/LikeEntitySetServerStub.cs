using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Likes;

[ServerStub(typeof(LikeEntitySet), TargetTypeId = "{f6a8fb59-0acd-44e3-aa48-ffaea55d1cb6}")]
internal class LikeEntitySetServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static Guid s_targetTypeId = new Guid("{f6a8fb59-0acd-44e3-aa48-ffaea55d1cb6}");

	protected override Type TargetType => typeof(LikeEntitySet);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "Microsoft.SharePoint.Likes.LikeEntitySet";

	protected override Type CollectionChildItemType => typeof(LikeEntity);

	protected override bool IsClientObjectCollection => true;

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.RESTful;

	protected override Uri GetObjectUrlPath(object target)
	{
		LikeEntitySet val = (LikeEntitySet)((target is LikeEntitySet) ? target : null);
		if (val == null)
		{
			return null;
		}
		return val.UrlPath;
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

	protected override RESTfulQueryResult GetRESTfulQueryResult(object target, RESTfulQuery query_)
	{
		LikeEntitySet val = (LikeEntitySet)((target is LikeEntitySet) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		return val.GetUsersQueryResult(query_);
	}
}
