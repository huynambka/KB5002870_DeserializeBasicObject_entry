using System;
using System.Collections.Generic;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Discovery;

[ClientCallableType(ServerTypeId = "DF6AC2D8-CD50-4CF4-BC52-F61766F2E005", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
public class Case
{
	internal const string CaseCloseContentTypeKey = "CaseCloseContentTypeId";

	private BaseCase m_case;

	internal static Case Current => new Case(SPContext.Current.Web);

	public string CanonicalId => m_case.CanonicalId;

	internal bool BlockDelete => m_case.BlockDelete;

	internal string BlockDeleteMessage => m_case.BlockDeleteMessage;

	internal CaseStatistics CaseStatistics => m_case.CaseStatistics;

	public bool CaseClosed => m_case.CaseClosed;

	public DateTime ClosedDate => m_case.ClosedDate;

	internal DateTime? CloseDate => m_case.ClosedDate;

	public Guid Id => m_case.Id;

	public Guid ConsoleId => m_case.ConsoleId;

	public SourceCollection Sources => m_case.Sources;

	internal IDictionary<int, SavedSearch> SavedSearchesDictionary => m_case.SavedSearchesDictionary;

	internal IDictionary<int, Custodian> CustodianDictionary => m_case.CustodianDictionary;

	internal IDictionary<string, List<Custodian>> CustodianNameDictionary => m_case.CustodianNameDictionary;

	public CustodianCollection Custodians => m_case.Custodians;

	public SourceGroupCollection SourceGroups => m_case.SourceGroups;

	public SavedSearchCollection SavedSearches => m_case.SavedSearches;

	public ExportCollection Exports => m_case.Exports;

	internal SPList SourceGroupList => m_case.SourceGroupList;

	internal SPList SourcesList => m_case.SourcesList;

	internal SPList SourceInstanceList => m_case.SourceInstanceList;

	internal SPList CustodianList => m_case.CustodianList;

	internal SPList ExportsList => m_case.ExportsList;

	internal SPList SavedSearchesList => m_case.SavedSearchesList;

	internal SPSite DiscoveryConsole => m_case.DiscoveryConsole;

	internal SPWeb CaseWeb => m_case.CaseWeb;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Case(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		SPFeature val = web.Features[DlcFeatureIds.EDiscoveryCaseResources];
		SPFeature val2 = web.Features[DlcFeatureIds.EDiscoveryDataLossPrevention];
		if (val != null || val2 != null)
		{
			m_case = new EDiscoveryCase(web, this);
			return;
		}
		val = web.Site.Features[DlcFeatureIds.TimeBasedHoldConsole];
		if (val != null)
		{
			m_case = new TbhCase(web, this);
			return;
		}
		throw new ArgumentException("feature");
	}

	internal static IList<Case> GetCases(SPSite site)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		if (site == null || site.Features[DlcFeatureIds.EDiscoveryConsole] == null)
		{
			throw new ArgumentException("site is not a valid discovery portal");
		}
		List<Case> list = new List<Case>();
		foreach (SPWeb item in (SPBaseCollection)site.AllWebs)
		{
			SPWeb val = item;
			SPFeature val2 = val.Features[DlcFeatureIds.EDiscoveryCaseResources];
			if (val2 != null)
			{
				list.Add(new Case(val));
			}
		}
		return list.AsReadOnly();
	}

	internal static Case CreateCase(SPSite site, string title, string description, uint lcid, bool useUniquePermissions)
	{
		if (site == null || site.Features[DlcFeatureIds.EDiscoveryConsole] == null)
		{
			throw new ArgumentException("site is not a valid discovery portal");
		}
		SPWeb web = site.RootWeb.Webs.Add(title, title, description, lcid, "EDISC#1", useUniquePermissions, false);
		return new Case(web);
	}

	internal static bool IsValidFeature(SPListItem item)
	{
		if (item != null && item.ParentList != null)
		{
			if (!(item.ParentList.TemplateFeatureId == DlcFeatureIds.EDiscoveryCaseResources))
			{
				return item.ParentList.TemplateFeatureId == DlcFeatureIds.EDiscoveryDataLossPrevention;
			}
			return true;
		}
		return false;
	}

	public void CloseCase()
	{
		m_case.CloseCase();
	}

	public void CloseCase(DateTime closeDate)
	{
		m_case.CloseCase(closeDate);
	}

	internal void OpenCase()
	{
		m_case.OpenCase();
	}

	public SourceGroup CreateSourceGroup()
	{
		return m_case.CreateSourceGroup();
	}

	public Source CreateLocation()
	{
		return m_case.CreateLocation();
	}

	public Source CreateMailbox()
	{
		return m_case.CreateMailbox();
	}

	internal IList<int> CreateMailboxesFromSourceValidation(SourceValidation validator, bool createCustodians, bool expandGroupMembership)
	{
		return m_case.CreateMailboxesFromSourceValidation(validator, createCustodians, expandGroupMembership);
	}

	public Custodian CreateCustodian()
	{
		return m_case.CreateCustodian();
	}

	public SavedSearch CreateSavedSearch()
	{
		return m_case.CreateSavedSearch();
	}

	public Export CreateExport()
	{
		return m_case.CreateExport();
	}

	public Export CreateExport(bool includeVersions, bool rightsManagement, bool exportStructure)
	{
		return m_case.CreateExport(includeVersions, rightsManagement, exportStructure);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string GetExportContent(List<int> sourceIds)
	{
		return m_case.GetExportContent(sourceIds);
	}

	internal bool TryGetSourceGroupById(int id, out SourceGroup sourceGroup)
	{
		return m_case.TryGetSourceGroupById(id, out sourceGroup);
	}

	internal bool TryGetSourceGroupByHoldId(Guid holdId, out SourceGroup sourceGroup)
	{
		return m_case.TryGetSourceGroupByHoldId(holdId, out sourceGroup);
	}

	internal bool TryGetSavedSearchById(int id, out SavedSearch savedSearch)
	{
		return m_case.TryGetSavedSearchById(id, out savedSearch);
	}

	internal bool NameExists(string name)
	{
		return m_case.NameExists(name);
	}

	internal bool TryGetCustodianById(int id, out Custodian custodian)
	{
		return m_case.TryGetCustodianById(id, out custodian);
	}

	internal bool TryGetCustodianByName(string loginName, SPUser user, out Custodian custodian, out bool nameExists)
	{
		return m_case.TryGetCustodianByName(loginName, user, out custodian, out nameExists);
	}

	internal bool TryGetSourceById(int id, out Source source)
	{
		return m_case.TryGetSourceById(id, out source);
	}

	internal bool TryGetLocationBySiteIdAndWebId(Guid siteId, Guid webId, out Source source)
	{
		return m_case.TryGetLocationBySiteIdAndWebId(siteId, webId, out source);
	}

	internal bool TryGetSourceByContainerId(string containerId, out Source source)
	{
		return m_case.TryGetSourceByContainerId(containerId, out source);
	}

	internal bool TryGetActionById(Guid id, out SPListItem item)
	{
		return m_case.TryGetActionById(id, out item);
	}
}
