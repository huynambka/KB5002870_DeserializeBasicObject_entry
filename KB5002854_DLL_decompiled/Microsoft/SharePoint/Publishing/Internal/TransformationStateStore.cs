using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TransformationStateStore
{
	private bool isUpdate;

	private Guid layoutBodyFieldId;

	private Guid layoutStylesFieldId;

	private Guid pageSiteId;

	private Guid pageWebId;

	private string pageUrl;

	public bool IsUpdate
	{
		get
		{
			return isUpdate;
		}
		set
		{
			isUpdate = value;
		}
	}

	public Guid LayoutBodyFieldId
	{
		get
		{
			return layoutBodyFieldId;
		}
		set
		{
			layoutBodyFieldId = value;
		}
	}

	public Guid LayoutStylesFieldId
	{
		get
		{
			return layoutStylesFieldId;
		}
		set
		{
			layoutStylesFieldId = value;
		}
	}

	public Guid PageSiteId
	{
		get
		{
			return pageSiteId;
		}
		set
		{
			pageSiteId = value;
		}
	}

	public Guid PageWebId
	{
		get
		{
			return pageWebId;
		}
		set
		{
			pageWebId = value;
		}
	}

	public string PageUrl
	{
		get
		{
			return pageUrl;
		}
		set
		{
			pageUrl = value;
		}
	}

	public TransformationStateStore()
	{
	}

	public TransformationStateStore(Guid layoutBodyField, Guid layoutStylesField, Guid siteId, Guid webId, string pageUrl, bool isUpdate)
	{
		this.isUpdate = isUpdate;
		layoutBodyFieldId = layoutBodyField;
		layoutStylesFieldId = layoutStylesField;
		pageSiteId = siteId;
		pageWebId = webId;
		this.pageUrl = pageUrl;
	}
}
