using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration.SiteHealth;

namespace Microsoft.Office.Project.Server.HealthRules;

internal class ProjectBICenterExistenceHealthRule : ProjectSiteHealthRule
{
	private readonly string[] _projectnewBIListNames = new string[3] { "PWA Data Connections", "PWA Reports", "PWA Templates" };

	public ProjectBICenterExistenceHealthRule(IProjectSiteHealthRuleContext context)
		: base(context, ProjectSiteHealthRuleName.ProjectBICenterExistenceHealthRule)
	{
	}

	public override ProjectSiteHealthResult Check()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		List<Tuple<bool, string, string>> errorList = new List<Tuple<bool, string, string>>();
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Expected O, but got Unknown
			SPSite val = new SPSite(_context.SiteId);
			try
			{
				SPSiteUtility.DoActionForPwaWeb(val, delegate(SPWeb web)
				{
					List<string> list = new List<string>();
					string[] projectnewBIListNames = _projectnewBIListNames;
					foreach (string text3 in projectnewBIListNames)
					{
						if (!ListExists(web, text3))
						{
							list.Add(text3);
						}
					}
					if (list.Count > 0)
					{
						errorList.Add(Tuple.Create(item1: true, web.ServerRelativeUrl, string.Join(", ", list)));
					}
				});
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		if (errorList.Count > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = string.Join(", ", from tuple in errorList
				where !tuple.Item1
				select tuple.Item2);
			string text2 = string.Join(", ", from tuple in errorList
				where tuple.Item1
				select string.Format(CultureInfo.InvariantCulture, "({0}, {1})", new object[2] { tuple.Item2, tuple.Item3 }));
			if (!string.IsNullOrEmpty(text))
			{
				stringBuilder.AppendLine(PrjAdminResourceManager.GetLocalizedString("Rule_ProjectBICenterDoesNotExist", text));
			}
			if (!string.IsNullOrEmpty(text2))
			{
				stringBuilder.AppendLine(PrjAdminResourceManager.GetLocalizedString("Rule_ProjectBICenterMissingLists", text2));
			}
			return new ProjectSiteHealthResult(base.Name, (SPSiteHealthStatusType)1, stringBuilder.ToString());
		}
		string localizedString = PrjAdminResourceManager.GetLocalizedString("Rule_ProjectBICenterExists");
		return new ProjectSiteHealthResult(base.Name, (SPSiteHealthStatusType)0, localizedString);
	}

	private static bool ListExists(SPWeb web, string listName)
	{
		try
		{
			SPList val = web.Lists[listName];
			if (val != null)
			{
				return true;
			}
			if (string.Compare(listName, "Reports", StringComparison.Ordinal) == 0)
			{
				val = web.GetList(web.ServerRelativeUrl + "/Sample Reports");
				if (val != null)
				{
					return true;
				}
			}
			ULS.SendTraceTag(3490134u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, "ProjectBICenterExistenceHealthRule: Cannot find Reporting list in BI Center: List Name: {0}, Web: {1}", listName, web.Url);
			return false;
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(3490135u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, "ProjectBICenterExistenceHealthRule: Argument exception when querying for Reporting list: {0}, Web: {1}", listName, web.Url);
			return false;
		}
	}
}
