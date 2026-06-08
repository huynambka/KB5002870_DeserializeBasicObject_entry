using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using System.Xml.XPath;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.SiteHealth;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPSiteHealthCustomizedFilesRule : SPSiteHealthNonrepairableRule
{
	private List<string> customizedFileUrls = new List<string>();

	public SPSiteHealthCustomizedFilesRule(SPSite spSite, IXPathNavigable metadata)
		: base(spSite, metadata, new Guid("CD839B0D-9707-4950-8FAC-F306CB920F6C"), "SiteHealthCheckRule_CustomizedFiles", "WSSEndUser_SHCRCustomizedFiles")
	{
	}

	public override SPSiteHealthResult Test()
	{
		ProcessSite();
		return GenerateResult((customizedFileUrls.Count > 0) ? SPSiteHealthStatusType.FailedWarning : SPSiteHealthStatusType.Passed);
	}

	protected override void Clear()
	{
		customizedFileUrls.Clear();
	}

	private void ProcessSite()
	{
		Guid value = Guid.Empty;
		using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.UpgradeSite, base.Site.RootWeb))
		{
			int num = 0;
			do
			{
				using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetCustomizedDocumentsInSite(base.Site.ID, 1000, value);
				num = 0;
				using SqlDataReader sqlDataReader = base.Site.SqlSession.ExecuteReader(sPSqlCommand);
				while (sqlDataReader.Read())
				{
					value = sqlDataReader.GetGuid(0);
					string item = sqlDataReader.GetString(1);
					num++;
					if (!RegexExclude(item))
					{
						customizedFileUrls.Add(item);
					}
				}
			}
			while (num >= 1000);
		}
	}

	protected override void GenerateMessage()
	{
		if (base.Status == SPSiteHealthStatusType.Passed)
		{
			MessageAppend(ResourceTag("SiteHealthCheckRule_CustomizedFiles_Passed"));
			return;
		}
		MessageAppend(ResourceTag("SiteHealthCheckRule_CustomizedFiles_FailedHeader"));
		MessageChildrenStart();
		foreach (string customizedFileUrl in customizedFileUrls)
		{
			MessageChildStart();
			string fullUrl = SPUtility.GetFullUrl(base.Site, customizedFileUrl);
			MessageAppend(FormatTag(ResourceTag("SiteHealthCheckRule_CustomizedFiles_FailedItem"), StringTag(fullUrl), HyperlinkTag(ResourceTag("SiteHealthCheckRule_CustomizedFiles_FailedItemReset"), "reghost.aspx?Url=" + SPHttpUtility.UrlKeyValueEncode(fullUrl))));
			MessageChildEnd();
		}
		MessageChildrenEnd();
		MessageAppend(ResourceTag("SiteHealthCheckRule_CustomizedFiles_FailedFooter"));
	}
}
