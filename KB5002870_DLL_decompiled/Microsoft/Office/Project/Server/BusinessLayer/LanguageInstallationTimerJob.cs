using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class LanguageInstallationTimerJob : IProjectInstanceLevelTimerJob, IProjectServerTimerJob
{
	private IDictionary<SPDatabase, IList<int>> databaseToLanguageDictionary = new Dictionary<SPDatabase, IList<int>>();

	public string Name => "LanguageInstallation";

	public string DisplayName => PSResourceManager.PSI.GetString("LANGUAGEINSTALLATION_TIMERJOB_TITLE");

	public string Description => PSResourceManager.PSI.GetString("LANGUAGEINSTALLATION_TIMERJOB_DESCRIPTION");

	public bool IsReadOnlySafe => false;

	public SPSchedule Schedule => ServiceApplicationLevelTimerJob.DefaultDailySchedule;

	public void Execute(IPlatformContext context)
	{
		ProjectInstance projectInstance = context.GetProjectInstance();
		if (!databaseToLanguageDictionary.TryGetValue(projectInstance.ProjectServiceDatabase.SPDatabase, out var value))
		{
			ULS.SendTraceTag(5870750u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "No entry found for Database {0} . Check for languages to install.", ((SPPersistedObject)projectInstance.ProjectServiceDatabase.SPDatabase).Name);
			IEnumerable<int> first = from lang in ((IEnumerable)SPLanguageSettings.GetGlobalInstalledLanguages(context.Site.CompatibilityLevel)).OfType<SPLanguage>()
				select lang.LCID;
			List<int> installedLanguages = projectInstance.GetInstalledLanguages();
			value = new List<int>();
			foreach (int item in first.Except(installedLanguages))
			{
				ULS.SendTraceTag(5810339u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Installing DB language strings for language {0}", item);
				ProjectDatabaseConfiguration.ProvisionDatabasesMUI(projectInstance.ProjectServiceDatabase, item);
				value.Add(item);
			}
			databaseToLanguageDictionary.Add(projectInstance.ProjectServiceDatabase.SPDatabase, value);
		}
		Config config = new Config(context);
		foreach (int item2 in value)
		{
			ULS.SendTraceTag(5810368u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Deploying report center content for language {0} on site {1} ({2})", item2, context.Site.Url, context.Site.ID);
			config.DeployReportCenterContentForLanguagePack(item2);
		}
	}
}
