using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Xml.XPath;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.SiteHealth;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPSiteHealthMissingParentContentTypeRule : SPSiteHealthNonrepairableRule
{
	private List<SPContentType> orphanedChildren = new List<SPContentType>();

	public SPSiteHealthMissingParentContentTypeRule(SPSite spSite, IXPathNavigable metadata)
		: base(spSite, metadata, new Guid("A9A6769F-7289-4B9F-AE7F-5DB4B997D284"), "SiteHealthCheckRule_MissingParentContentType", "WSSEndUser_SHCRMissingParentContentType")
	{
	}

	public override SPSiteHealthResult Test()
	{
		ProcessWebs();
		return GenerateResult((orphanedChildren.Count > 0) ? SPSiteHealthStatusType.FailedWarning : SPSiteHealthStatusType.Passed);
	}

	protected override void Clear()
	{
		orphanedChildren.Clear();
	}

	protected override void ProcessWeb(SPWeb spWeb)
	{
		Dictionary<string, string> contentTypesById = GetContentTypesById(spWeb.Language);
		HashSet<string> hashSet = null;
		foreach (SPContentType contentType in spWeb.ContentTypes)
		{
			if (contentType.Parent == null)
			{
				continue;
			}
			string text = contentType.Parent.StringId.ToUpperInvariant();
			if (contentTypesById.ContainsKey(text))
			{
				continue;
			}
			if (hashSet == null)
			{
				hashSet = new HashSet<string>();
				foreach (SPContentType availableContentType in spWeb.AvailableContentTypes)
				{
					hashSet.Add(availableContentType.StringId.ToUpperInvariant());
				}
			}
			if (!hashSet.Contains(text))
			{
				orphanedChildren.Add(contentType);
			}
		}
	}

	protected override void GenerateMessage()
	{
		if (base.Status == SPSiteHealthStatusType.Passed)
		{
			MessageAppend(ResourceTag("SiteHealthCheckRule_MissingParentContentType_Passed"));
			return;
		}
		MessageAppend(ResourceTag("SiteHealthCheckRule_MissingParentContentType_FailedHeader"));
		MessageChildrenStart();
		foreach (SPContentType orphanedChild in orphanedChildren)
		{
			MessageChildStart();
			MessageAppend(FormatTag(ResourceTag("SiteHealthCheckRule_MissingParentContentType_FailedItem"), StringTag(orphanedChild.Parent.Name), StringTag(orphanedChild.Name)));
			MessageChildEnd();
		}
		MessageChildrenEnd();
		MessageAppend(ResourceTag("SiteHealthCheckRule_MissingParentContentType_FailedFooter"));
	}
}
