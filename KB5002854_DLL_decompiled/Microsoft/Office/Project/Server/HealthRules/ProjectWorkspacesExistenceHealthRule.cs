using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.SiteHealth;

namespace Microsoft.Office.Project.Server.HealthRules;

internal class ProjectWorkspacesExistenceHealthRule : ProjectSiteHealthRule
{
	public ProjectWorkspacesExistenceHealthRule(IProjectSiteHealthRuleContext context)
		: base(context, ProjectSiteHealthRuleName.ProjectWorkspacesExistenceHealthRule)
	{
	}

	public override ProjectSiteHealthResult Check()
	{
		List<Tuple<Guid, string>> list = new List<Tuple<Guid, string>>();
		Type platformContextFactoryTypeViaReflection = Utils.GetPlatformContextFactoryTypeViaReflection();
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		Type typeViaReflection = Utils.GetTypeViaReflection(executingAssembly, "Microsoft.Office.Project.Server.BusinessLayer.Project");
		object disposable = null;
		try
		{
			disposable = Utils.GetPlatformContextAsFarmAdminViaReflection(platformContextFactoryTypeViaReflection, _context.SiteId, (SPUrlZone)0);
			dynamic val = Activator.CreateInstance(typeViaReflection, disposable);
			DataSet dataSet = (DataSet)val.ReadProjectsWSSData();
			DataTable dataTable = dataSet.Tables[0];
			foreach (DataRow row in dataTable.Rows)
			{
				if (!row.IsNull("PROJ_UID") && Guid.TryParse(row["PROJ_UID"].ToString(), out var result))
				{
					bool webExists = false;
					string item = string.Empty;
					if (!row.IsNull("PROJ_NAME"))
					{
						item = row["PROJ_NAME"].ToString();
					}
					Action<SPWeb> action = delegate(SPWeb web)
					{
						webExists = web.Exists;
					};
					typeViaReflection.InvokeMember("RunActionWithProjectWorkspaceWeb", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.InvokeMethod, null, null, new object[3] { disposable, result, action }, CultureInfo.InvariantCulture);
					if (!webExists)
					{
						list.Add(Tuple.Create(result, item));
					}
				}
			}
		}
		finally
		{
			PSUtility.SafeDispose(ref disposable);
		}
		string message = GetMessage(list);
		return new ProjectSiteHealthResult(base.Name, (SPSiteHealthStatusType)((list.Count != 0) ? 1 : 0), message);
	}

	private string GetMessage(List<Tuple<Guid, string>> errors)
	{
		if (errors.Count > 0)
		{
			return PrjAdminResourceManager.GetLocalizedString("Rule_MissingWorkspaceWeb", string.Join(", ", errors.Select((Tuple<Guid, string> error) => string.Format(CultureInfo.InvariantCulture, "'{0}'", new object[1] { error.Item1 }))));
		}
		return PrjAdminResourceManager.GetLocalizedString("Rule_NoWorkspaceWebMissing");
	}
}
