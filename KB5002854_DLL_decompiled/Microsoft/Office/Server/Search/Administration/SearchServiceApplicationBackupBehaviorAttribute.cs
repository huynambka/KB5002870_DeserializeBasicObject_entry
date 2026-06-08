using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SearchServiceApplicationBackupBehaviorAttribute : IisWebServiceApplicationBackupBehaviorAttribute
{
	private SearchServiceApplication SearchServiceApplication => ((IisWebServiceApplicationBackupBehaviorAttribute)this).ServiceApplication as SearchServiceApplication;

	public override bool OnPrepareBackup(object sender, SPBackupInformation args)
	{
		return SearchServiceApplication.OnPrepareBackup(args);
	}

	public override bool OnBackup(object sender, SPBackupInformation args)
	{
		return SearchServiceApplication.OnBackup(args);
	}

	public override bool OnBackupComplete(object sender, SPBackupInformation args)
	{
		return SearchServiceApplication.OnBackupComplete(args);
	}

	public override void AddChildObjects(SPBackupRestoreObject self)
	{
		self.Information.SetParameter("SPTypeName", (object)string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchSharedApplication_TypeFmt_Text), new object[1] { ((SPPersistedObject)SearchServiceApplication).Name }));
		self.Information.SetParameter("SPDescription", (object)StringResourceManager.GetString(LocStringId.SearchSharedApplication_Description_Text));
		((IisWebServiceBackupBehaviorAttribute)this).CanSelectForBackup = false;
		((IisWebServiceBackupBehaviorAttribute)this).CanSelectForRestore = false;
		SearchAdminDatabase searchAdminDatabase = SearchServiceApplication.SearchAdminDatabase;
		if (!((SPPersistedObject)(object)searchAdminDatabase != (SPPersistedObject)null))
		{
			return;
		}
		((SPDatabase)searchAdminDatabase).CanSelectForBackup = true;
		((SPDatabase)searchAdminDatabase).CanSelectForRestore = true;
		((SPDatabase)searchAdminDatabase).AddBackupObjects(self);
		SearchSettingsDatabase searchSettingsDatabase = SearchServiceApplication.SearchSettingsDatabase;
		if ((SPPersistedObject)(object)searchSettingsDatabase != (SPPersistedObject)null && SearchAdminUtils.IsSpo())
		{
			((SPDatabase)searchSettingsDatabase).CanSelectForBackup = true;
			((SPDatabase)searchSettingsDatabase).CanSelectForRestore = true;
			((SPDatabase)searchSettingsDatabase).AddBackupObjects(self);
		}
		foreach (CrawlStore item in (IEnumerable<CrawlStore>)SearchServiceApplication.CrawlStores)
		{
			SearchGathererDatabase database = item.Database;
			((SPDatabase)database).CanSelectForBackup = false;
			((SPDatabase)database).CanSelectForRestore = false;
			((SPDatabase)database).AddBackupObjects(self);
		}
		foreach (LinksStore item2 in (IEnumerable<LinksStore>)SearchServiceApplication.LinksStores)
		{
			SearchLinksDatabase database2 = item2.Database;
			((SPDatabase)database2).CanSelectForBackup = false;
			((SPDatabase)database2).CanSelectForRestore = false;
			((SPDatabase)database2).AddBackupObjects(self);
		}
		foreach (AnalyticsReportingStore item3 in (IEnumerable<AnalyticsReportingStore>)SearchServiceApplication.AnalyticsReportingStores)
		{
			SearchAnalyticsReportingDatabase database3 = item3.Database;
			((SPDatabase)database3).CanSelectForBackup = false;
			((SPDatabase)database3).CanSelectForRestore = false;
			((SPDatabase)database3).AddBackupObjects(self);
		}
		ULS.SendTraceTag(1074079u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Ensure Topology  added to the SharePoint GUI under search application '{0}'.", SearchServiceApplication);
		IEnumerable<ISearchComponent> source = from comp in SearchServiceApplication.ActiveTopology.GetComponents()
			where comp.GetType() != typeof(Microsoft.Office.Server.Search.Administration.Topology.CrawlComponent)
			select comp;
		int num = source.Count();
		if (SearchServiceApplication.BackupTopologyComponentsCount != num)
		{
			throw new InvalidOperationException(StringResourceManager.GetStringWithCultureInfo(LocStringId.BackupRestore_InconsistentSearchTopology, CultureInfo.CurrentCulture));
		}
		for (int num2 = 0; num2 < num; num2++)
		{
			BRTopologyComponent child = ((SPPersistedObject)SearchServiceApplication).GetChild<BRTopologyComponent>(Convert.ToString(num2));
			if ((SPPersistedObject)(object)child == (SPPersistedObject)null)
			{
				throw new InvalidOperationException(StringResourceManager.GetStringWithCultureInfo(LocStringId.BackupRestore_InconsistentSearchTopology, CultureInfo.CurrentCulture));
			}
			child.AddBackupObjects(self);
		}
		BRIndexComponent child2 = ((SPPersistedObject)SearchServiceApplication).GetChild<BRIndexComponent>("IndexController");
		if ((SPPersistedObject)(object)child2 != (SPPersistedObject)null)
		{
			child2.AddBackupObjects(self, SearchServiceApplication);
		}
		for (int num3 = 0; num3 < SearchServiceApplication.CrawlComponents.Count; num3++)
		{
			BRCrawlComponent child3 = ((SPPersistedObject)SearchServiceApplication).GetChild<BRCrawlComponent>(num3.ToString());
			((IBackupRestore)child3).AddBackupObjects(self);
		}
		((IisWebServiceBackupBehaviorAttribute)this).CanSelectForBackup = true;
		((IisWebServiceBackupBehaviorAttribute)this).CanSelectForRestore = true;
	}

	public override bool OnPreRestore(object sender, SPRestoreInformation args)
	{
		if (!args.Initializing)
		{
			return SearchServiceApplication.OnPreRestore(args);
		}
		return true;
	}

	public override bool OnPostRestore(object sender, SPRestoreInformation args)
	{
		return SearchServiceApplication.OnPostRestore(args);
	}
}
