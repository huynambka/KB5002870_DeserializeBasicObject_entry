using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.SharePoint.Publishing.Navigation;

[ClientCallableType(ServerTypeId = "00AC02AA-86E2-4D48-AA73-341ED7962374", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class WebNavigationSettings : FreezableObject
{
	internal const string PropertyBagKey = "_webnavigationsettings";

	private const string TagNewPageSettings = "NewPageSettings";

	private const string TagAddNewPagesToNavigation = "AddNewPagesToNavigation";

	private const string TagCreateFriendlyUrlsForNewPages = "CreateFriendlyUrlsForNewPages";

	private const string TagSiteMapProviderSettings = "SiteMapProviderSettings";

	private const string TagWebNavigationSettings = "WebNavigationSettings";

	private readonly SPWeb web;

	private readonly bool isRootWeb;

	private readonly Dictionary<string, SiteMapProviderSettingsBase> siteMapProviderSettingsByName = new Dictionary<string, SiteMapProviderSettingsBase>(NavigationHelpers.SiteMapProviderNameComparer);

	private readonly StandardNavigationSettings globalNavigation;

	private readonly StandardNavigationSettings currentNavigation;

	private CachedExceptionData loadErrorData;

	private bool addNewPagesToNavigation;

	private bool createFriendlyUrlsForNewPages;

	internal Exception LoadError
	{
		get
		{
			if (loadErrorData == null)
			{
				return null;
			}
			return loadErrorData.OriginalException;
		}
	}

	internal IList<SiteMapProviderSettingsBase> SiteMapProviderSettingsList => new ReadOnlyCollection<SiteMapProviderSettingsBase>(siteMapProviderSettingsByName.Values.ToArray());

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	public StandardNavigationSettings GlobalNavigation => globalNavigation;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	public StandardNavigationSettings CurrentNavigation => currentNavigation;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool AddNewPagesToNavigation
	{
		get
		{
			return addNewPagesToNavigation;
		}
		set
		{
			RequireNotFrozen();
			addNewPagesToNavigation = value;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool CreateFriendlyUrlsForNewPages
	{
		get
		{
			return createFriendlyUrlsForNewPages;
		}
		set
		{
			RequireNotFrozen();
			createFriendlyUrlsForNewPages = value;
		}
	}

	internal bool NavigationEditableByPageAuthors
	{
		get
		{
			if (!AddNewPagesToNavigation)
			{
				return CreateFriendlyUrlsForNewPages;
			}
			return true;
		}
	}

	private WebNavigationSettings()
	{
		globalNavigation = new StandardNavigationSettings(this, StandardNavigationScheme.GlobalNavigation);
		currentNavigation = new StandardNavigationSettings(this, StandardNavigationScheme.CurrentNavigation);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public WebNavigationSettings(SPWeb web)
		: this()
	{
		CommonUtilities.ConfirmNotNull(web, "web");
		this.web = web;
		isRootWeb = web.IsRootWeb;
		LoadFromWeb();
	}

	internal WebNavigationSettings(ICachedArea cachedArea)
		: this()
	{
		CommonUtilities.ConfirmNotNull(cachedArea, "cachedArea");
		web = null;
		isRootWeb = string.IsNullOrEmpty(cachedArea.ParentID);
		LoadFromCachedArea(cachedArea);
		Freeze();
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	private void LoadFromWeb()
	{
		loadErrorData = null;
		ResetToDefaults();
		try
		{
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(web);
			PortalNavigation portalNavigation = new PortalNavigation(publishingWeb);
			GlobalNavigation.InheritPortalSettingsFromParent = portalNavigation.InheritGlobal;
			CurrentNavigation.InheritPortalSettingsFromParent = portalNavigation.InheritCurrent;
			string xml = ((StringDictionary)(object)web.Properties)["_webnavigationsettings"];
			LoadXmlPropertiesFromString(xml);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1665169u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "WebNavigationSettings.LoadFromWeb(): Error loading settings for web {0}: {1}", web.ServerRelativeUrl, ex.Message);
			loadErrorData = new CachedExceptionData(ex);
			ResetToDefaults();
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	private void LoadFromCachedArea(ICachedArea cachedArea)
	{
		loadErrorData = null;
		ResetToDefaults();
		try
		{
			GlobalNavigation.InheritPortalSettingsFromParent = cachedArea.InheritGlobalNavigation;
			CurrentNavigation.InheritPortalSettingsFromParent = cachedArea.InheritCurrentNavigation;
			string xml = cachedArea.Properties["_webnavigationsettings"] as string;
			LoadXmlPropertiesFromString(xml);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1665170u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "WebNavigationSettings.LoadFromCachedArea(): Error loading settings for web {0}: {1}", cachedArea.Url, ex.Message);
			loadErrorData = new CachedExceptionData(ex);
			ResetToDefaults();
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	private void LoadXmlPropertiesFromString(string xml)
	{
		RequireNotFrozen();
		if (string.IsNullOrWhiteSpace(xml))
		{
			return;
		}
		XDocument container;
		using (StringReader textReader = new StringReader(xml))
		{
			container = XDocument.Load(textReader, LoadOptions.SetLineInfo);
		}
		XElement xElement = container.RequiredElement("WebNavigationSettings");
		if (xElement.RequiredAttribute("Version").Value != "1.1")
		{
			ULS.SendTraceTag(1340884u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "WebNavigationSettings: Discarding data from obsolete version");
			return;
		}
		siteMapProviderSettingsByName.Clear();
		XElement xElement2 = xElement.RequiredElement("SiteMapProviderSettings");
		foreach (XElement item in xElement2.Elements())
		{
			SiteMapProviderSettingsBase siteMapProviderSettingsBase;
			if (item.Name == typeof(SwitchableSiteMapProviderSettings).Name)
			{
				siteMapProviderSettingsBase = new SwitchableSiteMapProviderSettings(null);
			}
			else
			{
				if (!(item.Name == typeof(TaxonomySiteMapProviderSettings).Name))
				{
					throw new InvalidDataException(Resources.GetFormattedString("TaxonomyNavUnsupportedProviderTypeInXml", item.Name));
				}
				siteMapProviderSettingsBase = new TaxonomySiteMapProviderSettings(null);
			}
			siteMapProviderSettingsBase.ReadFromXml(item);
			siteMapProviderSettingsByName.Add(siteMapProviderSettingsBase.Name, siteMapProviderSettingsBase);
		}
		XElement element = xElement.RequiredElement("NewPageSettings");
		XElementPropertyBagAccessor xElementPropertyBagAccessor = XElementPropertyBagAccessor.Create(element);
		AddNewPagesToNavigation = xElementPropertyBagAccessor.GetBoolean("AddNewPagesToNavigation") ?? true;
		CreateFriendlyUrlsForNewPages = xElementPropertyBagAccessor.GetBoolean("CreateFriendlyUrlsForNewPages") ?? true;
	}

	internal CachedException CreateCachedExceptionIfLoadError()
	{
		if (loadErrorData == null)
		{
			return null;
		}
		return loadErrorData.CreateCachedException();
	}

	internal void CopyTo(WebNavigationSettings destination)
	{
		destination.RequireNotFrozen();
		destination.siteMapProviderSettingsByName.Clear();
		foreach (SiteMapProviderSettingsBase siteMapProviderSettings in SiteMapProviderSettingsList)
		{
			if (siteMapProviderSettings is TaxonomySiteMapProviderSettings taxonomySiteMapProviderSettings)
			{
				TaxonomySiteMapProviderSettings taxonomySiteMapProviderSettings2 = new TaxonomySiteMapProviderSettings(null);
				taxonomySiteMapProviderSettings.CopyTo(taxonomySiteMapProviderSettings2);
				destination.siteMapProviderSettingsByName.Add(taxonomySiteMapProviderSettings2.Name, taxonomySiteMapProviderSettings2);
			}
			else if (siteMapProviderSettings is SwitchableSiteMapProviderSettings switchableSiteMapProviderSettings)
			{
				SwitchableSiteMapProviderSettings switchableSiteMapProviderSettings2 = new SwitchableSiteMapProviderSettings(null);
				switchableSiteMapProviderSettings.CopyTo(switchableSiteMapProviderSettings2);
				destination.siteMapProviderSettingsByName.Add(switchableSiteMapProviderSettings2.Name, switchableSiteMapProviderSettings2);
			}
		}
		destination.AddNewPagesToNavigation = AddNewPagesToNavigation;
		destination.CreateFriendlyUrlsForNewPages = CreateFriendlyUrlsForNewPages;
		destination.CurrentNavigation.InheritPortalSettingsFromParent = CurrentNavigation.InheritPortalSettingsFromParent;
		destination.GlobalNavigation.InheritPortalSettingsFromParent = GlobalNavigation.InheritPortalSettingsFromParent;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	private void SaveToWeb(TaxonomySession taxonomySession)
	{
		ValidateSettings();
		loadErrorData = null;
		UpdateTermSetAttachments(taxonomySession);
		PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(web);
		PortalNavigation portalNavigation = new PortalNavigation(publishingWeb);
		portalNavigation.InheritGlobal = GlobalNavigation.InheritPortalSettingsFromParent;
		portalNavigation.InheritCurrent = CurrentNavigation.InheritPortalSettingsFromParent;
		publishingWeb.Update();
		((StringDictionary)(object)web.Properties)["_webnavigationsettings"] = SaveXmlPropertiesToString();
		web.Properties.Update();
	}

	private string SaveXmlPropertiesToString()
	{
		XElement xElement = new XElement("SiteMapProviderSettings");
		foreach (SiteMapProviderSettingsBase item in SiteMapProviderSettingsList.OrderBy((SiteMapProviderSettingsBase s) => s.Name, NavigationHelpers.SiteMapProviderNameComparer).OrderBy((SiteMapProviderSettingsBase s) => s.Name, StringComparer.Ordinal))
		{
			XElement xElement2 = new XElement(item.GetType().Name);
			item.WriteToXml(xElement2);
			xElement.Add(xElement2);
		}
		XElement xElement3 = new XElement("NewPageSettings");
		XElementPropertyBagAccessor xElementPropertyBagAccessor = XElementPropertyBagAccessor.Create(xElement3);
		xElementPropertyBagAccessor.SetBoolean("AddNewPagesToNavigation", AddNewPagesToNavigation);
		xElementPropertyBagAccessor.SetBoolean("CreateFriendlyUrlsForNewPages", CreateFriendlyUrlsForNewPages);
		XDocument xDocument = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), new XElement("WebNavigationSettings", new XAttribute("Version", "1.1"), xElement, xElement3));
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		xDocument.Save(stringWriter);
		stringWriter.WriteLine();
		return stringWriter.ToString();
	}

	private void UpdateTermSetAttachments(TaxonomySession taxonomySession)
	{
		if (taxonomySession == null)
		{
			taxonomySession = TaxonomyNavigation.CreateTaxonomySessionForEdit(web);
		}
		WebNavigationSettings webNavigationSettings = new WebNavigationSettings(web);
		if (webNavigationSettings.loadErrorData != null)
		{
			ULS.SendTraceTag(1340885u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "WebNavigationSettings.UpdateTermSetAttachments(): Discarding bad settings: " + webNavigationSettings.loadErrorData.OriginalException.Message);
		}
		Dictionary<Guid, TermStore> dictionary = new Dictionary<Guid, TermStore>();
		HashSet<Tuple<Guid, Guid>> termSetReferences = webNavigationSettings.GetTermSetReferences();
		HashSet<Tuple<Guid, Guid>> termSetReferences2 = GetTermSetReferences();
		HashSet<Tuple<Guid, Guid>> hashSet = new HashSet<Tuple<Guid, Guid>>();
		hashSet.UnionWith(termSetReferences);
		hashSet.ExceptWith(termSetReferences2);
		HashSet<Tuple<Guid, Guid>> hashSet2 = new HashSet<Tuple<Guid, Guid>>();
		hashSet2.UnionWith(termSetReferences2);
		hashSet2.ExceptWith(termSetReferences);
		foreach (Tuple<Guid, Guid> item in hashSet)
		{
			TaxonomyNavigation.RemoveAttachedWeb(web, item.Item1, item.Item2, taxonomySession, dictionary);
		}
		foreach (Tuple<Guid, Guid> item2 in hashSet2)
		{
			TaxonomyNavigation.AssignAttachedWeb(web, item2.Item1, item2.Item2, taxonomySession, dictionary);
			AddTermStoreLanguage(item2.Item1, taxonomySession, dictionary);
		}
		if (dictionary.Count == 0)
		{
			ULS.SendTraceTag(873863u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "WebNavigationSettings.UpdateTermSetAttachments(): No data written because nothing has changed.");
			return;
		}
		foreach (TermStore value in dictionary.Values)
		{
			ULS.SendTraceTag(873864u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "WebNavigationSettings.UpdateTermSetAttachments(): Committing changes to TermStore \"" + value.Name + "\"");
			value.CommitAll();
		}
		ULS.SendTraceTag(873865u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "WebNavigationSettings.UpdateTermSetAttachments(): Successfully updated " + dictionary.Count + " term set(s).");
	}

	private void AddTermStoreLanguage(Guid termStoreId, TaxonomySession taxonomySession, Dictionary<Guid, TermStore> termStoresToCommit)
	{
		if (!termStoresToCommit.TryGetValue(termStoreId, out var value))
		{
			value = NavigationHelpers.GetTermStoreFromTaxonomy(taxonomySession, termStoreId, exceptionIfNotFound: true);
		}
		PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(web);
		if (Variations.AddLabelLocaleToTermStoreLanguages(publishingWeb, value))
		{
			termStoresToCommit[termStoreId] = value;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void Update(TaxonomySession taxonomySession)
	{
		SaveToWeb(taxonomySession);
	}

	public void Update()
	{
		Update(null);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void ResetToDefaults()
	{
		RequireNotFrozen();
		siteMapProviderSettingsByName.Clear();
		if (isRootWeb)
		{
			GlobalNavigation.Source = StandardNavigationSource.PortalProvider;
			CurrentNavigation.Source = StandardNavigationSource.PortalProvider;
		}
		else
		{
			GlobalNavigation.Source = ((!GlobalNavigation.InheritPortalSettingsFromParent) ? StandardNavigationSource.PortalProvider : StandardNavigationSource.InheritFromParentWeb);
			CurrentNavigation.Source = ((!CurrentNavigation.InheritPortalSettingsFromParent) ? StandardNavigationSource.PortalProvider : StandardNavigationSource.InheritFromParentWeb);
		}
		AddNewPagesToNavigation = true;
		CreateFriendlyUrlsForNewPages = true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal void ValidateSettings()
	{
		RequireNotFrozen();
		if (!web.IsRootWeb)
		{
			return;
		}
		bool flag = false;
		flag |= GlobalNavigation.InheritPortalSettingsFromParent;
		flag |= CurrentNavigation.InheritPortalSettingsFromParent;
		foreach (SiteMapProviderSettingsBase siteMapProviderSettings in SiteMapProviderSettingsList)
		{
			flag |= siteMapProviderSettings.UseParentSiteMap;
		}
		if (flag)
		{
			throw new InvalidOperationException(Resources.GetFormattedString("TaxonomyNavRootWebCannotInherit"));
		}
	}

	internal override void OnFreezing()
	{
		foreach (SiteMapProviderSettingsBase siteMapProviderSettings in SiteMapProviderSettingsList)
		{
			siteMapProviderSettings.Freeze();
		}
	}

	internal int CalculateEstimatedSize()
	{
		int num = 0;
		checked
		{
			num += CachedObjectUtils.EstimateSize(siteMapProviderSettingsByName);
			num += CachedObjectUtils.EstimateSize(globalNavigation);
			num += CachedObjectUtils.EstimateSize(currentNavigation);
			num += CachedObjectUtils.EstimateSize(addNewPagesToNavigation);
			return num + CachedObjectUtils.EstimateSize(createFriendlyUrlsForNewPages);
		}
	}

	internal StandardNavigationSettings GetStandardNavigationSettings(StandardNavigationScheme scheme)
	{
		return scheme switch
		{
			StandardNavigationScheme.CurrentNavigation => CurrentNavigation, 
			StandardNavigationScheme.GlobalNavigation => GlobalNavigation, 
			_ => null, 
		};
	}

	internal T GetSiteMapProviderSettings<T>(string name, bool nullIfWrongType) where T : SiteMapProviderSettingsBase
	{
		if (!siteMapProviderSettingsByName.TryGetValue(name, out var value))
		{
			return null;
		}
		T val = value as T;
		if (val == null && !nullIfWrongType)
		{
			throw new InvalidOperationException(Resources.GetFormattedString("TaxonomyNavWrongProviderSettingsType", name, typeof(T).Name));
		}
		return val;
	}

	internal T GetSiteMapProviderSettings<T>(string name) where T : SiteMapProviderSettingsBase
	{
		return GetSiteMapProviderSettings<T>(name, nullIfWrongType: false);
	}

	internal T GetOrCreateSiteMapProviderSettings<T>(string name) where T : SiteMapProviderSettingsBase
	{
		T val = GetSiteMapProviderSettings<T>(name, nullIfWrongType: true);
		if (val == null)
		{
			RequireNotFrozen();
			val = (T)Activator.CreateInstance(typeof(T), name);
			siteMapProviderSettingsByName[name] = val;
		}
		return val;
	}

	internal HashSet<Tuple<Guid, Guid>> GetTermSetReferences()
	{
		HashSet<Tuple<Guid, Guid>> hashSet = new HashSet<Tuple<Guid, Guid>>();
		foreach (SiteMapProviderSettingsBase siteMapProviderSettings in SiteMapProviderSettingsList)
		{
			if (siteMapProviderSettings is TaxonomySiteMapProviderSettings { Disabled: false, UseParentSiteMap: false } taxonomySiteMapProviderSettings)
			{
				Tuple<Guid, Guid> item = Tuple.Create(taxonomySiteMapProviderSettings.TermStoreId, taxonomySiteMapProviderSettings.TermSetId);
				hashSet.Add(item);
			}
		}
		return hashSet;
	}
}
