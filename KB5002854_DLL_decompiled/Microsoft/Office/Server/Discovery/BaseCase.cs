using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Discovery.Internal;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Discovery;

internal abstract class BaseCase
{
	internal const string CaseCloseContentTypeKey = "CaseCloseContentTypeId";

	private SPWeb m_caseWeb;

	private Case m_parent;

	private List<SourceGroup> m_sourceGroups;

	private List<Source> m_sources;

	private Dictionary<int, Source> m_sourcesIndex;

	private Dictionary<int, Custodian> custodians;

	private Dictionary<string, List<Custodian>> custodianNames;

	private CaseStatistics caseStatistics;

	internal Case Parent => m_parent;

	internal string CanonicalId => DiscoveryObjectFactory.CreateObjectId(Parent);

	internal bool BlockDelete
	{
		get
		{
			foreach (SourceGroup sourceGroup in SourceGroups)
			{
				if (sourceGroup.BlockDelete)
				{
					return true;
				}
			}
			return false;
		}
	}

	internal virtual string BlockDeleteMessage => SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryBlockCaseDelete;", (string)null, Parent.CaseWeb.Language);

	internal CaseStatistics CaseStatistics => caseStatistics;

	internal abstract bool CaseClosed { get; }

	internal abstract DateTime ClosedDate { get; }

	internal abstract DateTime? CloseDate { get; }

	internal abstract SPContentTypeId SourceGroupContentTypeId { get; }

	internal abstract SPContentTypeId LocationContentTypeId { get; }

	internal Guid Id => m_caseWeb.ID;

	internal Guid ConsoleId => m_caseWeb.Site.ID;

	internal SourceCollection Sources
	{
		get
		{
			EnsureSources();
			return new SourceCollection(m_sources.AsReadOnly());
		}
	}

	internal abstract IDictionary<int, SavedSearch> SavedSearchesDictionary { get; }

	internal IDictionary<int, Custodian> CustodianDictionary
	{
		get
		{
			EnsureCustodians();
			return custodians;
		}
	}

	internal IDictionary<string, List<Custodian>> CustodianNameDictionary
	{
		get
		{
			EnsureCustodians();
			return custodianNames;
		}
	}

	internal virtual CustodianCollection Custodians
	{
		get
		{
			EnsureCustodians();
			return new CustodianCollection(custodians.Values.ToList().AsReadOnly());
		}
	}

	internal SourceGroupCollection SourceGroups
	{
		get
		{
			EnsureSourceGroups();
			return new SourceGroupCollection(m_sourceGroups.AsReadOnly());
		}
	}

	internal abstract SavedSearchCollection SavedSearches { get; }

	internal abstract ExportCollection Exports { get; }

	internal SPList SourceGroupList => EcmCommonUrls.GetList(m_caseWeb, EcmCommonUrls.Id.EDiscoverySourceGroupsList);

	internal SPList SourcesList => EcmCommonUrls.GetList(m_caseWeb, EcmCommonUrls.Id.EDiscoverySourcesList);

	internal SPList SourceInstanceList => EcmCommonUrls.GetList(m_caseWeb, EcmCommonUrls.Id.EDiscoverySourceInstancesList);

	internal virtual SPList CustodianList => EcmCommonUrls.GetList(m_caseWeb, EcmCommonUrls.Id.EDiscoveryCustodiansList);

	internal abstract SPList ExportsList { get; }

	internal abstract SPList SavedSearchesList { get; }

	internal SPSite DiscoveryConsole => m_caseWeb.Site;

	internal SPWeb CaseWeb => m_caseWeb;

	internal BaseCase(SPWeb web, Case parent)
	{
		m_caseWeb = web;
		caseStatistics = new CaseStatistics(web);
		m_parent = parent;
	}

	internal abstract void CloseCase();

	internal abstract void CloseCase(DateTime closeDate);

	internal abstract void OpenCase();

	internal SourceGroup CreateSourceGroup()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		SPListItem val = SourceGroupList.Items.Add();
		val[SPBuiltInFieldId.ContentTypeId] = SourceGroupContentTypeId;
		val[DlcFieldIds.EDiscoveryHoldId] = Guid.NewGuid();
		val[DlcFieldIds.EDiscoveryPreserve] = false;
		val[DlcFieldIds.EDiscoveryItems] = "0";
		val[DlcFieldIds.EDiscoverySize] = "0";
		SourceGroup sourceGroup = new SourceGroup(val, Parent);
		sourceGroup.Created += sourceGroup_Created;
		sourceGroup.Deleted += sourceGroup_Deleted;
		return sourceGroup;
	}

	internal Source CreateLocation()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Source source = CreateSource(LocationContentTypeId, SourceType.SharePoint15);
		source.WebId = Guid.Empty;
		source.SiteId = Guid.Empty;
		return source;
	}

	internal abstract Source CreateMailbox();

	internal abstract IList<int> CreateMailboxesFromSourceValidation(SourceValidation validator, bool createCustodians, bool expandGroupMembership);

	public virtual Custodian CreateCustodian()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		SPListItem val = CustodianList.Items.Add();
		val[SPBuiltInFieldId.ContentTypeId] = DlcContentTypeIds.Custodian;
		Custodian custodian = new Custodian(val, Parent);
		custodian.Created += custodian_Created;
		custodian.Deleting += custodian_Deleting;
		return custodian;
	}

	private void custodian_Created(object sender, EventArgs e)
	{
		Custodian custodian = sender as Custodian;
		if (custodians != null && custodian != null && !custodians.ContainsKey(custodian.Id))
		{
			AddCustodianToLists(custodian);
		}
	}

	private void custodian_Deleting(object sender, EventArgs e)
	{
		Custodian custodian = sender as Custodian;
		if (custodians == null || custodian == null)
		{
			return;
		}
		if (custodians.ContainsKey(custodian.Id))
		{
			custodians.Remove(custodian.Id);
		}
		if (!string.IsNullOrEmpty(custodian.LoginName) && custodianNames.ContainsKey(custodian.LoginName))
		{
			List<Custodian> list = custodianNames[custodian.LoginName];
			if (list.Contains(custodian))
			{
				list.Remove(custodian);
			}
		}
		if (custodianNames.ContainsKey(custodian.Name))
		{
			List<Custodian> list2 = custodianNames[custodian.Name];
			if (list2.Contains(custodian))
			{
				list2.Remove(custodian);
			}
		}
	}

	internal abstract SavedSearch CreateSavedSearch();

	internal abstract Export CreateExport();

	internal abstract Export CreateExport(bool includeVersions, bool rightsManagement, bool exportStructure);

	internal abstract string GetExportContent(List<int> sourceIds);

	private void AddCustodianToLists(Custodian custodian)
	{
		custodians.Add(custodian.Id, custodian);
		if (!string.IsNullOrEmpty(custodian.LoginName))
		{
			if (!custodianNames.ContainsKey(custodian.LoginName))
			{
				custodianNames[custodian.LoginName] = new List<Custodian>();
			}
			custodianNames[custodian.LoginName].Add(custodian);
		}
		if (!custodianNames.ContainsKey(custodian.Name))
		{
			if (!custodianNames.ContainsKey(custodian.Name))
			{
				custodianNames[custodian.Name] = new List<Custodian>();
			}
			custodianNames[custodian.Name].Add(custodian);
		}
	}

	private void EnsureCustodians()
	{
		if (custodians == null)
		{
			custodians = new Dictionary<int, Custodian>();
			custodianNames = new Dictionary<string, List<Custodian>>();
			ContentIterator contentIterator = new ContentIterator();
			contentIterator.ProcessListItems(CustodianList, delegate(SPListItem item)
			{
				Custodian custodian = new Custodian(item, Parent);
				AddCustodianToLists(custodian);
				custodian.Deleting += custodian_Deleting;
			}, (SPListItem item, Exception e) => true);
		}
	}

	private void EnsureSourceGroups()
	{
		if (m_sourceGroups == null)
		{
			m_sourceGroups = new List<SourceGroup>();
			ContentIterator contentIterator = new ContentIterator();
			contentIterator.ProcessListItems(SourceGroupList, delegate(SPListItem item)
			{
				SourceGroup sourceGroup = new SourceGroup(item, Parent);
				sourceGroup.Deleted += sourceGroup_Deleted;
				m_sourceGroups.Add(sourceGroup);
			}, (SPListItem item, Exception e) => true);
		}
	}

	internal bool TryGetSourceGroupById(int id, out SourceGroup sourceGroup)
	{
		sourceGroup = null;
		foreach (SourceGroup sourceGroup2 in SourceGroups)
		{
			if (sourceGroup2.ItemId == id)
			{
				sourceGroup = sourceGroup2;
				return true;
			}
		}
		return false;
	}

	internal bool TryGetSourceGroupByHoldId(Guid holdId, out SourceGroup sourceGroup)
	{
		sourceGroup = null;
		foreach (SourceGroup sourceGroup2 in SourceGroups)
		{
			if (sourceGroup2.HoldId == holdId)
			{
				sourceGroup = sourceGroup2;
				return true;
			}
		}
		return false;
	}

	internal abstract bool TryGetSavedSearchById(int id, out SavedSearch savedSearch);

	internal abstract bool NameExists(string name);

	internal bool TryGetCustodianById(int id, out Custodian custodian)
	{
		return CustodianDictionary.TryGetValue(id, out custodian);
	}

	internal bool TryGetCustodianByName(string loginName, SPUser user, out Custodian custodian, out bool nameExists)
	{
		custodian = null;
		nameExists = false;
		if (CustodianNameDictionary.TryGetValue(loginName, out var value))
		{
			nameExists = true;
			foreach (Custodian item in value)
			{
				if (user != null)
				{
					if (item.LoginName == ((SPPrincipal)user).LoginName)
					{
						custodian = item;
						return true;
					}
				}
				else if (string.IsNullOrEmpty(item.LoginName))
				{
					custodian = item;
					return true;
				}
			}
		}
		return false;
	}

	internal bool TryGetSourceById(int id, out Source source)
	{
		EnsureSources();
		return m_sourcesIndex.TryGetValue(id, out source);
	}

	internal bool TryGetLocationBySiteIdAndWebId(Guid siteId, Guid webId, out Source source)
	{
		source = null;
		foreach (Source source2 in Sources)
		{
			Guid guid = siteId;
			if (!source2.HasSiteIdField)
			{
				guid = Guid.Empty;
			}
			if (source2.IsLocation && source2.SiteId == guid && source2.WebId == webId)
			{
				source = source2;
				return true;
			}
		}
		return false;
	}

	internal bool TryGetSourceByContainerId(string containerId, out Source source)
	{
		source = null;
		foreach (Source source2 in Sources)
		{
			if (source2.ContainerId == containerId)
			{
				source = source2;
				return true;
			}
		}
		return false;
	}

	internal bool TryGetActionById(Guid id, out SPListItem item)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.RowLimit = 1u;
		val.Query = string.Format(CultureInfo.CurrentCulture, "<Where><Eq><FieldRef ID=\"{0}\"></FieldRef><Value Type=\"Guid\">{1}</Value></Eq></Where>", new object[2]
		{
			DlcFieldIds.EDiscoveryActionId,
			id.ToString("B")
		});
		SPListItemCollection items = SourceInstanceList.GetItems(val);
		if (((SPBaseCollection)items).Count > 0)
		{
			item = items[0];
			return true;
		}
		item = null;
		return false;
	}

	protected Source CreateSource(SPContentTypeId ctid, SourceType sourceType)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		SPListItem val = SourcesList.Items.Add();
		val[SPBuiltInFieldId.ContentTypeId] = ctid;
		Source source = new Source(val, Parent);
		source.SetPreservationStatus((DiscoveryStatus)1);
		source.FederationId = Guid.Empty;
		source.ContainerId = string.Empty;
		source.ExternalFederationId = Guid.Empty;
		source.Name = string.Empty;
		source.PreservationHistory = string.Empty;
		source.SetSourceType(sourceType);
		source.Created += source_Created;
		source.Deleting += source_Deleting;
		return source;
	}

	private void source_Created(object sender, EventArgs e)
	{
		Source source = sender as Source;
		if (m_sources != null && source != null && !m_sourcesIndex.ContainsKey(source.ItemId))
		{
			m_sourcesIndex[source.ItemId] = source;
			m_sources.Add(source);
		}
	}

	private void source_Deleting(object sender, EventArgs e)
	{
		Source source = sender as Source;
		if (m_sources != null && source != null && m_sourcesIndex.ContainsKey(source.ItemId))
		{
			m_sourcesIndex.Remove(source.ItemId);
			m_sources.Remove(source);
		}
	}

	private void sourceGroup_Created(object sender, EventArgs e)
	{
		SourceGroup sourceGroup = sender as SourceGroup;
		if (m_sourceGroups != null && sourceGroup != null)
		{
			m_sourceGroups.Add(sourceGroup);
		}
	}

	private void sourceGroup_Deleted(object sender, EventArgs e)
	{
		SourceGroup sourceGroup = sender as SourceGroup;
		if (m_sourceGroups != null && sourceGroup != null)
		{
			m_sourceGroups.Remove(sourceGroup);
		}
	}

	private void EnsureSources()
	{
		if (m_sources != null)
		{
			return;
		}
		m_sources = new List<Source>();
		m_sourcesIndex = new Dictionary<int, Source>();
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessListItems(SourcesList, delegate(SPListItem item)
		{
			try
			{
				m_sourcesIndex.Add(((SPItem)item).ID, new Source(item, Parent));
				m_sources.Add(m_sourcesIndex[((SPItem)item).ID]);
				m_sourcesIndex[((SPItem)item).ID].Deleting += source_Deleting;
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(4059874u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Found an invalid source in the sources list.");
			}
		}, (SPListItem item, Exception e) => true);
	}
}
