using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Xml.XPath;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.SiteHealth;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPSiteHealthConflictingContentTypeRule : SPSiteHealthNonrepairableRule
{
	private HashSet<string> conflictingContentTypeNames = new HashSet<string>();

	public SPSiteHealthConflictingContentTypeRule(SPSite spSite, IXPathNavigable metadata)
		: base(spSite, metadata, new Guid("BEFE203B-A8C0-48C2-B5F0-27C10F9E1622"), "SiteHealthCheckRule_ConflictingContentType", "WSSEndUser_SHCRContentTypeConflict")
	{
	}

	public override SPSiteHealthResult Test()
	{
		ProcessWebs();
		return GenerateResult((conflictingContentTypeNames.Count > 0) ? SPSiteHealthStatusType.FailedWarning : SPSiteHealthStatusType.Passed);
	}

	protected override void Clear()
	{
		conflictingContentTypeNames.Clear();
	}

	protected override void ProcessWeb(SPWeb spWeb)
	{
		Dictionary<string, string> contentTypesByName = GetContentTypesByName(spWeb.Language);
		foreach (SPContentType contentType in spWeb.ContentTypes)
		{
			CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
			string name;
			try
			{
				Thread.CurrentThread.CurrentUICulture = spWeb.UICulture;
				name = contentType.Name;
			}
			finally
			{
				Thread.CurrentThread.CurrentUICulture = currentUICulture;
			}
			if (contentTypesByName.ContainsKey(name) && !contentTypesByName[name].Equals(contentType.StringId.ToUpperInvariant()) && !RegexExclude(contentType.StringId))
			{
				conflictingContentTypeNames.Add(name);
			}
		}
	}

	protected override void GenerateMessage()
	{
		if (base.Status == SPSiteHealthStatusType.Passed)
		{
			MessageAppend(ResourceTag("SiteHealthCheckRule_ConflictingContentType_Passed"));
			return;
		}
		MessageAppend(ResourceTag("SiteHealthCheckRule_ConflictingContentType_FailedHeader"));
		MessageChildrenStart();
		foreach (string conflictingContentTypeName in conflictingContentTypeNames)
		{
			MessageChildStart();
			MessageAppend(FormatTag(ResourceTag("SiteHealthCheckRule_ConflictingContentType_FailedItem"), StringTag(conflictingContentTypeName)));
			MessageChildEnd();
		}
		MessageChildrenEnd();
		MessageAppend(ResourceTag("SiteHealthCheckRule_ConflictingContentType_FailedFooter"));
	}
}
