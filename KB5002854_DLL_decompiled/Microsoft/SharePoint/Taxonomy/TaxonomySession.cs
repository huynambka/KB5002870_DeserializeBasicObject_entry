using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[ClientCallableType(ServerTypeId = "981CBC68-9EDC-4f8d-872F-71146FCBB84F", FactoryType = typeof(TaxonomyClientObjectFactory), ObjectIdentityPropertyName = "CanonicalId", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TaxonomySession
{
	internal const int DEFAULT_LANGUAGE = -1;

	internal const int WORKING_LANGUAGE = -2;

	private bool permissionsChecked;

	private AppPermission appPermission;

	private string currentUserName = string.Empty;

	private TermStoreCollection termStores;

	private StringCollection offlineTermStoreNames;

	private StringCollection unauthorizedTermStoreNames;

	private TaxonomySessionContext context;

	private SPWeb currentContextWeb;

	private SPWeb webForPermissions;

	private SPList listForPermissions;

	private bool closeWebForPermissionsIfAsked = true;

	internal AppPermission AppPermission
	{
		get
		{
			if (!permissionsChecked)
			{
				if (SPAppRequestContext.Current != null)
				{
					SPAppPrincipalTenantPermissionInfo tenantPermissionInfo = SPAppRequestContext.Current.GetTenantPermissionInfo(Context.ServiceContext, AppPermissionProvider.TypeID);
					if (tenantPermissionInfo == null || !AppPermission.TryDeserialize(tenantPermissionInfo.GetPermBinary(), out appPermission))
					{
						appPermission = AppPermission.Create(canAccessTermStore: false, canModifyTermStore: false);
						throw new UnauthorizedAccessException(Resources.GetString("ErrorInsufficientPermissions"));
					}
				}
				else
				{
					appPermission = AppPermission.Create(canAccessTermStore: true, canModifyTermStore: true);
				}
				permissionsChecked = true;
			}
			return appPermission;
		}
	}

	public TermStore DefaultKeywordsTermStore
	{
		get
		{
			TermStore result = null;
			int num = 0;
			foreach (TermStore termStore in TermStores)
			{
				if (termStore.SharedServiceProxy.IsDefaultKeywordTaxonomy)
				{
					result = termStore;
					num = checked(num + 1);
				}
			}
			if (num > 1 || termStores.Count == 0)
			{
				result = null;
			}
			return result;
		}
	}

	public TermStore DefaultSiteCollectionTermStore
	{
		get
		{
			TermStore result = null;
			int num = 0;
			foreach (TermStore termStore in TermStores)
			{
				if (termStore.SharedServiceProxy.IsDefaultSiteCollectionTaxonomy)
				{
					result = termStore;
					num = checked(num + 1);
				}
			}
			if (num > 1)
			{
				result = null;
			}
			return result;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public StringCollection OfflineTermStoreNames => offlineTermStoreNames;

	internal StringCollection UnauthorizedTermStoreNames => unauthorizedTermStoreNames;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermStoreCollection TermStores => termStores;

	internal string CanonicalId => "ss:";

	internal bool IsSetFromUI { get; set; }

	internal string CurrentUserName
	{
		get
		{
			if (string.IsNullOrEmpty(currentUserName))
			{
				currentUserName = CommonUtilities.GetCurrentUserName();
			}
			return currentUserName;
		}
	}

	internal SPList ListForPermissions => listForPermissions;

	internal TaxonomySessionContext Context => context;

	internal SPWeb WebForPermissions => webForPermissions;

	internal SPWeb CurrentContextWeb => currentContextWeb;

	internal Guid WebIdForPersistedTermSet { get; set; }

	private TaxonomySession()
	{
	}

	public TaxonomySession(SPSite site)
	{
		Initialize(new TaxonomySessionContext(site), updateCache: false, null, null, includeOfflineTermStores: false);
	}

	public TaxonomySession(SPSite site, bool updateCache)
	{
		Initialize(new TaxonomySessionContext(site), updateCache, null, null, includeOfflineTermStores: false);
	}

	internal TaxonomySession(SPSite site, bool updateCache, bool includeOfflineTermStores)
	{
		Initialize(new TaxonomySessionContext(site), updateCache, null, null, includeOfflineTermStores);
	}

	public TaxonomySession(SPWeb webForPermissions, bool updateCache)
	{
		CommonUtilities.ConfirmNotNull(webForPermissions, "webForPermissions");
		Initialize(new TaxonomySessionContext(webForPermissions.Site), updateCache, webForPermissions, null, includeOfflineTermStores: false);
	}

	public TaxonomySession(SPList listForPermissions, bool updateCache)
	{
		CommonUtilities.ConfirmNotNull(listForPermissions, "listForPermissions");
		SPSite site = listForPermissions.ParentWeb.Site;
		Initialize(new TaxonomySessionContext(site), updateCache, null, listForPermissions, includeOfflineTermStores: false);
	}

	internal TaxonomySession(SPServiceContext serviceContext)
	{
		Initialize(new TaxonomySessionContext(serviceContext), updateCache: false, null, null, includeOfflineTermStores: false);
	}

	[ClientCallableMethod(Name = "GetTaxonomySession", ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal static TaxonomySession GetTaxonomySessionCsom()
	{
		return TaxonomyClientObjectFactory.GetTaxonomySessionCsom();
	}

	internal TaxonomySession(TaxonomySessionContext context, bool updateCache)
	{
		Initialize(context, updateCache, null, null, includeOfflineTermStores: false);
	}

	private void Initialize(TaxonomySessionContext sessionContext, bool updateCache, SPWeb webForPermissions, SPList listForPermissions, bool includeOfflineTermStores)
	{
		ULS.SendTraceTag(1668165938u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: constructor TaxonomySession.TaxonomySession");
		CommonUtilities.ConfirmNotNull(sessionContext, "sessionContext");
		context = sessionContext;
		this.webForPermissions = webForPermissions;
		this.listForPermissions = listForPermissions;
		if (this.listForPermissions != null)
		{
			this.webForPermissions = this.listForPermissions.ParentWeb;
		}
		SPWeb val = CommonUtility.TryGetCurrentContextWeb();
		if (val != null)
		{
			SPSite siteOrNull = context.SiteOrNull;
			if (siteOrNull != null && val.Site.ID == siteOrNull.ID)
			{
				currentContextWeb = val;
			}
		}
		if (currentContextWeb != null)
		{
			if (this.webForPermissions == null)
			{
				closeWebForPermissionsIfAsked = false;
				this.webForPermissions = currentContextWeb;
			}
			WebIdForPersistedTermSet = currentContextWeb.ID;
		}
		Collection<TermStore> collection = new Collection<TermStore>();
		Collection<Guid> collection2 = new Collection<Guid>();
		offlineTermStoreNames = new StringCollection();
		unauthorizedTermStoreNames = new StringCollection();
		SPServiceContext serviceContext = context.ServiceContext;
		IEnumerable<SPServiceApplicationProxy> proxies = serviceContext.GetProxies(typeof(MetadataWebServiceApplicationProxy));
		foreach (MetadataWebServiceApplicationProxy item in proxies)
		{
			bool flag = true;
			if (item.IsPartitioned && SPSiteSubscriptionIdentifier.op_Implicit(serviceContext.SiteSubscriptionId) == Guid.Empty)
			{
				flag = false;
				ULS.SendTraceTag(1651928881u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Skipping partitioned term store for proxy '{0}' because current service context is not part of a subscription.", ((SPPersistedObject)item).DisplayName);
			}
			if (!((SPPersistedObject)(object)item != (SPPersistedObject)null) || !flag)
			{
				continue;
			}
			Guid rawPartitionId = item.GetRawPartitionId(context);
			TermStore termStore = null;
			try
			{
				termStore = new TermStore(item, this, rawPartitionId, updateCache);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1647865396u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "Failed to get term store for proxy '{0}'. Exception: {1}", ((SPPersistedObject)item).DisplayName, ex.ToString());
				if (!offlineTermStoreNames.Contains(((SPPersistedObject)item).DisplayName))
				{
					offlineTermStoreNames.Add(((SPPersistedObject)item).DisplayName);
				}
				if (ex is UnauthorizedAccessException)
				{
					if (!unauthorizedTermStoreNames.Contains(((SPPersistedObject)item).DisplayName))
					{
						unauthorizedTermStoreNames.Add(((SPPersistedObject)item).DisplayName);
					}
				}
				else if (includeOfflineTermStores)
				{
					termStore = new TermStore(item, this, rawPartitionId, updateCache);
				}
			}
			if (termStore == null)
			{
				continue;
			}
			if (termStore.IsOnline)
			{
				if (collection2.Contains(termStore.Id))
				{
					ULS.SendTraceTag(1634350444u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "Found two term stores with the same Id {0} for site {1}.", termStore.Id.ToString(), context.UrlOrEmpty);
				}
				collection.Add(termStore);
				collection2.Add(termStore.Id);
				continue;
			}
			if (!offlineTermStoreNames.Contains(termStore.Name))
			{
				offlineTermStoreNames.Add(termStore.Name);
			}
			if (termStore.IsAccessDenied && !unauthorizedTermStoreNames.Contains(((SPPersistedObject)item).DisplayName))
			{
				unauthorizedTermStoreNames.Add(((SPPersistedObject)item).DisplayName);
			}
			if (includeOfflineTermStores && !termStore.IsAccessDenied)
			{
				collection.Add(termStore);
				if (termStore.IsInitialized)
				{
					collection2.Add(termStore.Id);
				}
			}
		}
		termStores = new TermStoreCollection(collection);
		ULS.SendTraceTag(1668165939u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: constructor TaxonomySession.TaxonomySession");
	}

	[ClientCallable(Name = "GetTerms", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal TermCollection GetTermsCsom(LabelMatchInformationCsom labelMatchInformation)
	{
		CommonUtilities.ConfirmNotNull(labelMatchInformation, "labelMatchInformation");
		if (labelMatchInformation.TermLabel == null)
		{
			throw new ArgumentNullException("labelMatchInformation.TermLabel");
		}
		if (!labelMatchInformation.TrimUnavailableInternal.HasValue)
		{
			throw new ArgumentNullException("labelMatchInformation.TrimUnavailable");
		}
		if (labelMatchInformation.LcidInternal.HasValue)
		{
			return GetTermsWithLcid(labelMatchInformation);
		}
		return GetTermsWithNoLcid(labelMatchInformation);
	}

	private TermCollection GetTermsWithLcid(LabelMatchInformationCsom labelMatchInformation)
	{
		if (labelMatchInformation.DefaultLabelOnlyInternal.HasValue && labelMatchInformation.StringMatchOptionInternal.HasValue && labelMatchInformation.ResultCollectionSizeInternal.HasValue && labelMatchInformation.TrimDeprecatedInternal.HasValue && !labelMatchInformation.ExcludeKeywordInternal.HasValue)
		{
			return GetTerms(labelMatchInformation.TermLabel, labelMatchInformation.Lcid, labelMatchInformation.DefaultLabelOnly, labelMatchInformation.StringMatchOption, labelMatchInformation.ResultCollectionSize, labelMatchInformation.TrimUnavailable, labelMatchInformation.TrimDeprecated);
		}
		if (!labelMatchInformation.DefaultLabelOnlyInternal.HasValue && !labelMatchInformation.StringMatchOptionInternal.HasValue && !labelMatchInformation.ResultCollectionSizeInternal.HasValue && !labelMatchInformation.TrimDeprecatedInternal.HasValue && !labelMatchInformation.ExcludeKeywordInternal.HasValue)
		{
			return GetTerms(labelMatchInformation.TermLabel, labelMatchInformation.Lcid, labelMatchInformation.TrimUnavailable);
		}
		if (labelMatchInformation.DefaultLabelOnlyInternal.HasValue)
		{
			throw new ArgumentException("labelMatchInformation.DefaultLabelOnly");
		}
		if (labelMatchInformation.StringMatchOptionInternal.HasValue)
		{
			throw new ArgumentException("labelMatchInformation.StringMatchOption");
		}
		if (labelMatchInformation.ResultCollectionSizeInternal.HasValue)
		{
			throw new ArgumentException("labelMatchInformation.ResultCollectionSize");
		}
		if (labelMatchInformation.TrimDeprecatedInternal.HasValue)
		{
			throw new ArgumentException("labelMatchInformation.TrimDeprecated");
		}
		if (labelMatchInformation.ExcludeKeywordInternal.HasValue)
		{
			throw new ArgumentException("labelMatchInformation.ExcludeKeyword");
		}
		return null;
	}

	private TermCollection GetTermsWithNoLcid(LabelMatchInformationCsom labelMatchInformation)
	{
		if (labelMatchInformation.DefaultLabelOnlyInternal.HasValue && labelMatchInformation.StringMatchOptionInternal.HasValue && labelMatchInformation.ResultCollectionSizeInternal.HasValue && !labelMatchInformation.TrimDeprecatedInternal.HasValue && !labelMatchInformation.ExcludeKeywordInternal.HasValue)
		{
			return GetTerms(labelMatchInformation.TermLabel, labelMatchInformation.DefaultLabelOnly, labelMatchInformation.StringMatchOption, labelMatchInformation.ResultCollectionSize, labelMatchInformation.TrimUnavailable);
		}
		if (!labelMatchInformation.DefaultLabelOnlyInternal.HasValue && !labelMatchInformation.StringMatchOptionInternal.HasValue && !labelMatchInformation.ResultCollectionSizeInternal.HasValue && !labelMatchInformation.TrimDeprecatedInternal.HasValue && !labelMatchInformation.ExcludeKeywordInternal.HasValue)
		{
			return GetTerms(labelMatchInformation.TermLabel, labelMatchInformation.TrimUnavailable);
		}
		if (labelMatchInformation.DefaultLabelOnlyInternal.HasValue)
		{
			throw new ArgumentException("labelMatchInformation.DefaultLabelOnly");
		}
		if (labelMatchInformation.StringMatchOptionInternal.HasValue)
		{
			throw new ArgumentException("labelMatchInformation.StringMatchOption");
		}
		if (labelMatchInformation.ResultCollectionSizeInternal.HasValue)
		{
			throw new ArgumentException("labelMatchInformation.ResultCollectionSize");
		}
		if (labelMatchInformation.TrimDeprecatedInternal.HasValue)
		{
			throw new ArgumentException("labelMatchInformation.TrimDeprecated");
		}
		if (labelMatchInformation.ExcludeKeywordInternal.HasValue)
		{
			throw new ArgumentException("labelMatchInformation.ExcludeKeyword");
		}
		return null;
	}

	public TermCollection GetTerms(string termLabel, bool trimUnavailable)
	{
		CommonUtilities.ConfirmNotNullOrEmpty(termLabel, "termLabel");
		List<Term> list = new List<Term>();
		foreach (TermStore termStore in TermStores)
		{
			List<Term> internalCollection = termStore.GetTerms(termLabel, trimUnavailable).InternalCollection;
			list.AddRange(internalCollection);
		}
		return new TermCollection(new Collection<Term>(list));
	}

	public TermCollection GetTerms(string termLabel, int lcid, bool trimUnavailable)
	{
		List<Term> list = new List<Term>();
		foreach (TermStore termStore in TermStores)
		{
			List<Term> internalCollection = termStore.GetTerms(termLabel, lcid, trimUnavailable).InternalCollection;
			list.AddRange(internalCollection);
		}
		return new TermCollection(new Collection<Term>(list));
	}

	public TermCollection GetTerms(string termLabel, bool defaultLabelOnly, StringMatchOption stringMatchOption, int resultCollectionSize, bool trimUnavailable)
	{
		List<Term> list = new List<Term>();
		foreach (TermStore termStore in TermStores)
		{
			List<Term> internalCollection = termStore.GetTerms(termLabel, defaultLabelOnly, stringMatchOption, resultCollectionSize, trimUnavailable).InternalCollection;
			list.AddRange(internalCollection);
		}
		return new TermCollection(new Collection<Term>(list));
	}

	public static void SyncHiddenList(SPSite site)
	{
		if (site == null)
		{
			return;
		}
		TaxonomySession session = new TaxonomySession(site);
		SPList lookupList = TaxonomyField.GetLookupList(site);
		List<int> listItemIdsForCatalogPush = new List<int>();
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessListItems(lookupList, delegate(SPListItem item)
		{
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Expected O, but got Unknown
			Term term = null;
			try
			{
				Guid guid = new Guid((string)((SPItem)item)["IdForTermSet"]);
				Guid termId = new Guid((string)((SPItem)item)["IdForTerm"]);
				if (guid != Guid.Empty)
				{
					foreach (TermStore termStore in session.TermStores)
					{
						TermSet termSet = termStore.GetTermSet(guid);
						if (termSet != null)
						{
							term = termSet.GetTerm(termId);
							break;
						}
					}
				}
				else
				{
					term = session.GetTerm(termId);
				}
				if (term != null)
				{
					TaxonomyField.UpdateHiddenListItem(item, term, guid == Guid.Empty, ref listItemIdsForCatalogPush);
				}
			}
			catch (FormatException)
			{
			}
			catch (ArgumentOutOfRangeException)
			{
			}
			if (term == null)
			{
				string text = ((SPItem)item)["Term"] as string;
				string text2 = ((SPItem)item)["Path"] as string;
				((SPItem)item)["IdForTermStore"] = Guid.Empty;
				foreach (SPField item in (SPBaseCollection)lookupList.Fields)
				{
					SPField val = item;
					if (val.Title.StartsWith("Term", StringComparison.Ordinal) && val.Title.Length > "Term".Length)
					{
						if (string.IsNullOrEmpty(item[val.Id] as string))
						{
							item[val.Id] = text;
						}
					}
					else if (val.Title.StartsWith("Path", StringComparison.Ordinal) && val.Title.Length > "Path".Length && string.IsNullOrEmpty(item[val.Id] as string))
					{
						item[val.Id] = text2;
					}
				}
				((SPItem)item).Update();
			}
		}, delegate(SPListItem item, Exception e)
		{
			ULS.SendTraceTag(1680945460u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Exception while updating hidden list items {0}", e.ToString());
			return true;
		});
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void UpdateCache()
	{
		foreach (TermStore termStore in TermStores)
		{
			termStore.UpdateCache();
		}
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, CacheReturnValue = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Term GetTerm(Guid termId)
	{
		foreach (TermStore termStore in TermStores)
		{
			Term term = termStore.GetTerm(termId);
			if (term != null)
			{
				return term;
			}
		}
		return null;
	}

	[ClientCallable(Name = "GetTermsById", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermCollection GetTerms(Guid[] termIds)
	{
		CommonUtilities.ConfirmNotNull(termIds, "termIds");
		Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>();
		Collection<Term> collection = new Collection<Term>();
		foreach (TermStore termStore in TermStores)
		{
			TermCollection terms = termStore.GetTerms(termIds);
			foreach (Term item in terms)
			{
				if (!dictionary.ContainsKey(item.Id))
				{
					dictionary[item.Id] = true;
					collection.Add(item);
				}
			}
			if (dictionary.Count == termIds.Length)
			{
				break;
			}
		}
		return new TermCollection(collection);
	}

	public TermCollection GetTerms(string termLabel, int lcid, bool defaultLabelOnly, StringMatchOption stringMatchOption, int resultCollectionSize, bool trimUnavailable, bool trimDeprecated)
	{
		List<Term> list = new List<Term>();
		foreach (TermStore termStore in TermStores)
		{
			int num = lcid;
			if (lcid == -1)
			{
				num = termStore.DefaultLanguage;
			}
			if (lcid == -2)
			{
				num = termStore.WorkingLanguage;
			}
			if (!termStore.Languages.Contains(num))
			{
				num = termStore.DefaultLanguage;
			}
			List<Term> internalCollection = termStore.GetTerms(termLabel, num, defaultLabelOnly, stringMatchOption, resultCollectionSize, trimUnavailable, trimDeprecated, excludeKeyword: false).InternalCollection;
			list.AddRange(internalCollection);
		}
		return new TermCollection(new Collection<Term>(list));
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermCollection GetTermsInDefaultLanguage(string termLabel, bool defaultLabelOnly, StringMatchOption stringMatchOption, int resultCollectionSize, bool trimUnavailable, bool trimDeprecated)
	{
		return GetTerms(termLabel, -1, defaultLabelOnly, stringMatchOption, resultCollectionSize, trimUnavailable, trimDeprecated);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermCollection GetTermsInWorkingLocale(string termLabel, bool defaultLabelOnly, StringMatchOption stringMatchOption, int resultCollectionSize, bool trimUnavailable, bool trimDeprecated)
	{
		return GetTerms(termLabel, -2, defaultLabelOnly, stringMatchOption, resultCollectionSize, trimUnavailable, trimDeprecated);
	}

	[ClientCallable(Name = "GetTermsWithCustomProperty", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal TermCollection GetTermsWithCustomPropertyCsom(CustomPropertyMatchInformationCsom customPropertyMatchInformation)
	{
		CommonUtilities.ConfirmNotNull(customPropertyMatchInformation, "customPropertyMatchInformation");
		if (customPropertyMatchInformation.CustomPropertyName == null)
		{
			throw new ArgumentNullException("customPropertyMatchInformation.CustomPropertyName");
		}
		if (!customPropertyMatchInformation.TrimUnavailableInternal.HasValue)
		{
			throw new ArgumentNullException("customPropertyMatchInformation.TrimUnavailable");
		}
		if (customPropertyMatchInformation.CustomPropertyValue != null)
		{
			if (customPropertyMatchInformation.StringMatchOptionInternal.HasValue)
			{
				if (customPropertyMatchInformation.ResultCollectionSizeInternal.HasValue)
				{
					return GetTermsWithCustomProperty(customPropertyMatchInformation.CustomPropertyName, customPropertyMatchInformation.CustomPropertyValue, customPropertyMatchInformation.StringMatchOption, customPropertyMatchInformation.ResultCollectionSize, customPropertyMatchInformation.TrimUnavailable);
				}
				return GetTermsWithCustomProperty(customPropertyMatchInformation.CustomPropertyName, customPropertyMatchInformation.CustomPropertyValue, customPropertyMatchInformation.StringMatchOption, customPropertyMatchInformation.TrimUnavailable);
			}
			if (customPropertyMatchInformation.ResultCollectionSizeInternal.HasValue)
			{
				throw new ArgumentException("customPropertyMatchInformation.ResultCollectionSize");
			}
			return GetTermsWithCustomProperty(customPropertyMatchInformation.CustomPropertyName, customPropertyMatchInformation.CustomPropertyValue, customPropertyMatchInformation.TrimUnavailable);
		}
		if (customPropertyMatchInformation.StringMatchOptionInternal.HasValue)
		{
			throw new ArgumentException("customPropertyMatchInformation.StringMatchOption");
		}
		if (customPropertyMatchInformation.ResultCollectionSizeInternal.HasValue)
		{
			return GetTermsWithCustomProperty(customPropertyMatchInformation.CustomPropertyName, customPropertyMatchInformation.ResultCollectionSize, customPropertyMatchInformation.TrimUnavailable);
		}
		return GetTermsWithCustomProperty(customPropertyMatchInformation.CustomPropertyName, customPropertyMatchInformation.TrimUnavailable);
	}

	public TermCollection GetTermsWithCustomProperty(string customPropertyName, bool trimUnavailable)
	{
		List<Term> list = new List<Term>();
		foreach (TermStore termStore in TermStores)
		{
			List<Term> internalCollection = termStore.GetTermsWithCustomProperty(customPropertyName, trimUnavailable).InternalCollection;
			list.AddRange(internalCollection);
		}
		return new TermCollection(new Collection<Term>(list));
	}

	public TermCollection GetTermsWithCustomProperty(string customPropertyName, int resultCollectionSize, bool trimUnavailable)
	{
		List<Term> list = new List<Term>();
		foreach (TermStore termStore in TermStores)
		{
			List<Term> internalCollection = termStore.GetTermsWithCustomProperty(customPropertyName, resultCollectionSize, trimUnavailable).InternalCollection;
			list.AddRange(internalCollection);
		}
		return new TermCollection(new Collection<Term>(list));
	}

	public TermCollection GetTermsWithCustomProperty(string customPropertyName, string customPropertyValue, bool trimUnavailable)
	{
		List<Term> list = new List<Term>();
		foreach (TermStore termStore in TermStores)
		{
			List<Term> internalCollection = termStore.GetTermsWithCustomProperty(customPropertyName, customPropertyValue, trimUnavailable).InternalCollection;
			list.AddRange(internalCollection);
		}
		return new TermCollection(new Collection<Term>(list));
	}

	public TermCollection GetTermsWithCustomProperty(string customPropertyName, string customPropertyValue, StringMatchOption stringMatchOption, bool trimUnavailable)
	{
		List<Term> list = new List<Term>();
		foreach (TermStore termStore in TermStores)
		{
			List<Term> internalCollection = termStore.GetTermsWithCustomProperty(customPropertyName, customPropertyValue, stringMatchOption, trimUnavailable).InternalCollection;
			list.AddRange(internalCollection);
		}
		return new TermCollection(new Collection<Term>(list));
	}

	public TermCollection GetTermsWithCustomProperty(string customPropertyName, string customPropertyValue, StringMatchOption stringMatchOption, int resultCollectionSize, bool trimUnavailable)
	{
		List<Term> list = new List<Term>();
		foreach (TermStore termStore in TermStores)
		{
			List<Term> internalCollection = termStore.GetTermsWithCustomProperty(customPropertyName, customPropertyValue, stringMatchOption, resultCollectionSize, trimUnavailable).InternalCollection;
			list.AddRange(internalCollection);
		}
		return new TermCollection(new Collection<Term>(list));
	}

	public TermSetCollection GetTermSets(string[] requiredTermLabels)
	{
		List<TermSet> list = new List<TermSet>();
		foreach (TermStore termStore in TermStores)
		{
			List<TermSet> internalCollection = termStore.GetTermSets(requiredTermLabels).InternalCollection;
			list.AddRange(internalCollection);
		}
		return new TermSetCollection(new Collection<TermSet>(list));
	}

	[ClientCallable(Name = "GetTermSetsByName", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermSetCollection GetTermSets(string termSetName, int lcid)
	{
		List<TermSet> list = new List<TermSet>();
		foreach (TermStore termStore in TermStores)
		{
			List<TermSet> internalCollection = termStore.GetTermSets(termSetName, lcid).InternalCollection;
			list.AddRange(internalCollection);
		}
		return new TermSetCollection(new Collection<TermSet>(list));
	}

	[ClientCallable(Name = "GetTermSetsByTermLabel", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TermSetCollection GetTermSets(string[] requiredTermLabels, int lcid)
	{
		List<TermSet> list = new List<TermSet>();
		foreach (TermStore termStore in TermStores)
		{
			int lcid2 = lcid;
			if (lcid == -2)
			{
				lcid2 = termStore.WorkingLanguage;
			}
			if (lcid == -1)
			{
				lcid2 = termStore.DefaultLanguage;
			}
			List<TermSet> internalCollection = termStore.GetTermSets(requiredTermLabels, lcid2).InternalCollection;
			list.AddRange(internalCollection);
		}
		return new TermSetCollection(new Collection<TermSet>(list));
	}

	[ClientCallableMethod(Name = "GetDefaultKeywordsTermStore", ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal TermStore GetDefaultKeywordsTermStoreCsom()
	{
		return DefaultKeywordsTermStore;
	}

	[ClientCallableMethod(Name = "GetDefaultSiteCollectionTermStore", ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal TermStore GetDefaultSiteCollectionTermStoreCsom()
	{
		return DefaultSiteCollectionTermStore;
	}

	internal string GetTermSetsWithAllTerms(Guid[] termStoreIds, Guid[] termSetIds, int lcid, DateTime[] clientTimes, int[] clientVersions, out string serverTimes)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder.Append("<Container>");
		stringBuilder2.Append("<Container>");
		Dictionary<Guid, List<int>> dictionary = new Dictionary<Guid, List<int>>();
		checked
		{
			for (int i = 0; i < termStoreIds.Length; i++)
			{
				if (!dictionary.ContainsKey(termStoreIds[i]))
				{
					dictionary.Add(termStoreIds[i], new List<int>());
				}
				dictionary[termStoreIds[i]].Add(i);
			}
			foreach (KeyValuePair<Guid, List<int>> item in dictionary)
			{
				try
				{
					TermStore termStore = TermStores[item.Key];
					Guid[] array = new Guid[item.Value.Count];
					DateTime[] array2 = new DateTime[item.Value.Count];
					int[] array3 = new int[item.Value.Count];
					for (int j = 0; j < item.Value.Count; j++)
					{
						ref Guid reference = ref array[j];
						reference = termSetIds[item.Value[j]];
						ref DateTime reference2 = ref array2[j];
						reference2 = clientTimes[item.Value[j]];
						array3[j] = clientVersions[item.Value[j]];
					}
					int num = lcid;
					if (!termStore.Languages.Contains(num))
					{
						num = termStore.DefaultLanguage;
					}
					CultureInfo cultureInfo = CultureInfo.GetCultureInfo(num);
					stringBuilder.Append(termStore.GetTermSetsWithAllTerms(array, cultureInfo, array2, array3, out var serverTimes2));
					stringBuilder2.Append(serverTimes2);
				}
				catch (ArgumentException)
				{
				}
			}
			stringBuilder.Append("</Container>");
			stringBuilder2.Append("</Container>");
			serverTimes = stringBuilder2.ToString();
			return stringBuilder.ToString();
		}
	}

	internal TermStore GetTermStore(MetadataWebServiceApplicationProxy proxy)
	{
		return GetTermStore(((SPPersistedObject)proxy).Id);
	}

	internal TermStore GetTermStore(Guid proxyId)
	{
		TermStore result = null;
		foreach (TermStore termStore in TermStores)
		{
			if (((SPPersistedObject)termStore.SharedServiceProxy).Id == proxyId)
			{
				result = termStore;
				break;
			}
		}
		return result;
	}

	internal UpdateToken GetUpdateTokenForTermSet(Guid termStoreId, Guid termSetId)
	{
		foreach (TermStore termStore in TermStores)
		{
			if (termStore.Id == termStoreId)
			{
				return TaxonomyCacheHelpers.GetUpdateTokenForTermSet(termStore.SharedServiceId, termStore.PartitionId, termSetId);
			}
		}
		return TaxonomyCache.UnknownStateUpdateToken;
	}

	internal void CloseWebForPermissionsIfNecessary()
	{
		if (WebForPermissions != null && closeWebForPermissionsIfAsked)
		{
			WebForPermissions.Close();
		}
	}
}
