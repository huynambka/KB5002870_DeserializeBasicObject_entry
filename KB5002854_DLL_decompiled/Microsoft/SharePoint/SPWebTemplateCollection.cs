using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "WebTemplateCollection", ServerTypeId = "{15c2ecda-d49e-4fda-97c8-c538a203dfb5}", CollectionChildItemType = typeof(SPWebTemplate), CollectionIndexerMethodClientName = "GetByName", SampleUrl = "{apiroot}/web/GetAvailableWebTemplates({languageid},{includecrosslanguage})")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPWebTemplateCollection : SPBaseCollection
{
	private Dictionary<string, int> m_TemplateNameToIndex;

	private ArrayList m_Templates;

	private bool m_isDirty;

	private static Dictionary<int, string> s_dictWebTemplates;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (m_isDirty)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(1668167032u, ULSCat.msoulscat_WSS_General, "DirtyCollection");
			}
			return m_Templates.Count;
		}
	}

	internal override bool IsDirty => m_isDirty;

	public SPWebTemplate this[int index]
	{
		get
		{
			if (m_isDirty)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(1668167033u, ULSCat.msoulscat_WSS_General, "DirtyCollection");
			}
			return (SPWebTemplate)m_Templates[index];
		}
	}

	public SPWebTemplate this[[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(Name = "name")] string strKey]
	{
		[ClientCallableExceptionConstraint(FixedId = "System.ArgumentException$0", ErrorType = typeof(ArgumentException), Condition = "The web template specified by strKey does not exist.")]
		[ClientCallableMethod(Name = "GetByName", CacheReturnValue = true, CaseInsensitiveCache = true, OperationType = OperationType.Read)]
		get
		{
			SPWebTemplate sPWebTemplate = TryGetByKey(strKey);
			if (sPWebTemplate == null)
			{
				throw new ArgumentException(SPResource.GetString("InvalidArgsToWebTemplate", strKey), "WebTemplate");
			}
			return sPWebTemplate;
		}
	}

	internal SPWebTemplateCollection()
	{
		m_Templates = new ArrayList();
		m_TemplateNameToIndex = new Dictionary<string, int>();
	}

	internal SPWebTemplateCollection(ArrayList webTemplatesArray)
		: this()
	{
		foreach (SPWebTemplate item in webTemplatesArray)
		{
			Add(item);
		}
		m_isDirty = false;
	}

	internal SPWebTemplateCollection(string xmlWebTemplates, uint LCID)
		: this()
	{
		GetWebTemplatesFromXml(null, xmlWebTemplates, LCID);
		m_isDirty = false;
	}

	internal SPWebTemplateCollection(SPSite site, uint localeId, int compatibilityLevel)
		: this()
	{
		if (site == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1668167030u, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentNullException));
		}
		int num = site.CompatibilityLevel;
		if (num != compatibilityLevel)
		{
			num = compatibilityLevel;
		}
		using (SPRequest sPRequest = SPFarm.RequestNoAuth)
		{
			string webTemplates = sPRequest.GetWebTemplates(localeId, num);
			GetWebTemplatesFromXml(site, webTemplates, localeId);
		}
		GetFeatureWebTemplates(site, localeId, num);
		SPWebService contentService = SPWebService.ContentService;
		if (contentService == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.InvariantCulture, "DoesNotSupportWebTemplate"));
		}
		foreach (SPPersistedCustomWebTemplate galleryCustomTemplate in contentService.GalleryCustomTemplates)
		{
			if (galleryCustomTemplate.LocaleId == localeId)
			{
				Add(new SPCustomWebTemplate(galleryCustomTemplate));
			}
		}
		m_isDirty = false;
	}

	internal SPWebTemplateCollection(SPWeb web, uint localeId)
		: this()
	{
		if (web == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(864911u, ULSCat.msoulscat_WSS_General, "web", typeof(ArgumentNullException));
		}
		GetFeatureWebTemplatesFromWebSolutions(web, localeId);
		m_isDirty = false;
	}

	internal SPWebTemplateCollection(SPListItemCollection customTemplates, int itemCount, uint LCID)
		: this()
	{
		SPWebTemplateCollection sPWebTemplateCollection = null;
		if (itemCount > 0)
		{
			sPWebTemplateCollection = customTemplates.List.ParentWeb.Site.GetWebTemplates(LCID);
		}
		if (sPWebTemplateCollection == null)
		{
			return;
		}
		for (int i = 0; i < itemCount; i++)
		{
			try
			{
				SPListItem sPListItem = customTemplates[i];
				int num = 2;
				object value = sPListItem.GetValue("MajorVersion");
				if (value != null)
				{
					try
					{
						num = Convert.ToInt32(value, CultureInfo.InvariantCulture);
					}
					catch (InvalidCastException)
					{
					}
				}
				int templateId;
				bool bRootWebOnly;
				bool bSubWebOnly;
				string sFilterCategories;
				string sDisplayCategory;
				string strImageUrl;
				if (num >= 3)
				{
					templateId = Convert.ToInt32(sPListItem.GetValue("TemplateId"), CultureInfo.InvariantCulture);
					if (LCID == 0)
					{
						bRootWebOnly = false;
						bSubWebOnly = false;
						sFilterCategories = null;
						sDisplayCategory = null;
						strImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/custprev.png";
						goto IL_0104;
					}
					int config = 0;
					try
					{
						config = Convert.ToInt32(sPListItem.GetValue("Configuration"), CultureInfo.InvariantCulture);
					}
					catch
					{
					}
					SPWebTemplate webTemplateByIdConfiguration = sPWebTemplateCollection.GetWebTemplateByIdConfiguration(templateId, config);
					if (webTemplateByIdConfiguration != null)
					{
						bRootWebOnly = webTemplateByIdConfiguration.IsRootWebOnly;
						bSubWebOnly = webTemplateByIdConfiguration.IsSubWebOnly;
						sFilterCategories = webTemplateByIdConfiguration.DisplayCategory;
						sDisplayCategory = webTemplateByIdConfiguration.FilterCategories;
						strImageUrl = webTemplateByIdConfiguration.ImageUrl;
						goto IL_0104;
					}
				}
				goto end_IL_002e;
				IL_0104:
				if (LCID == 0 || LCID == Convert.ToUInt32(sPListItem.GetValue("Language"), CultureInfo.InvariantCulture))
				{
					SPCustomWebTemplate wt = new SPCustomWebTemplate(i, templateId, (string)sPListItem.GetValue("FileLeafRef"), (string)sPListItem.GetValue("TemplateTitle"), (string)sPListItem.GetValue("TemplateDescription"), strImageUrl, bUnique: false, Convert.ToBoolean(sPListItem.GetValue("Hidden"), CultureInfo.InvariantCulture), LCID, null, null, null, bRootWebOnly, bSubWebOnly, sFilterCategories, sDisplayCategory);
					Add(wt);
				}
				end_IL_002e:;
			}
			catch
			{
			}
		}
		m_isDirty = false;
	}

	private void GetFeatureWebTemplates(SPSite site, uint localeId, int compatibilityLevel)
	{
		SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
		CultureInfo cultureInfo = CultureInfo.GetCultureInfo((int)localeId);
		List<SPWebTemplateElement> list = null;
		list = availableProvider.QueryForWebTemplates(site, cultureInfo);
		if (list == null)
		{
			return;
		}
		foreach (SPWebTemplateElement item in list)
		{
			SPFeatureWebTemplate sPFeatureWebTemplate = SPWebTemplateElement.CreateFeatureWebTemplateFromFeatureWebTemplateElement(item, localeId);
			if (compatibilityLevel == sPFeatureWebTemplate.CompatibilityLevel)
			{
				Add(sPFeatureWebTemplate);
			}
		}
	}

	private void GetFeatureWebTemplatesFromWebSolutions(SPWeb web, uint localeId)
	{
		SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
		CultureInfo cultureInfo = CultureInfo.GetCultureInfo((int)localeId);
		List<SPWebTemplateElement> list = null;
		list = availableProvider.QueryWebSolutionsForWebTemplates(web, cultureInfo);
		if (list == null)
		{
			return;
		}
		foreach (SPWebTemplateElement item in list)
		{
			SPFeatureWebTemplate wt = SPWebTemplateElement.CreateFeatureWebTemplateFromFeatureWebTemplateElement(item, localeId);
			Add(wt);
		}
	}

	private void GetWebTemplatesFromXml(SPSite site, string xmlWebTemplates, uint localeId)
	{
		if (site == null && SPContext.Current != null)
		{
			site = SPContext.Current.Site;
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xmlWebTemplates)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlElement documentElement = xmlDocument.DocumentElement;
		foreach (XmlNode childNode in documentElement.ChildNodes)
		{
			int num = SPUtility.XmlAttrAsInt32(childNode, "Version", 0);
			string text = null;
			if (num >= 15)
			{
				text = SPUtility.XmlGetAttrVal(childNode, "UserLicensingId");
				if (!string.IsNullOrEmpty(text) && site != null && !site.WebApplication.IsUserLicensedForEntity(text))
				{
					continue;
				}
			}
			string strName = SPUtility.XmlGetAttrVal(childNode, "Name");
			string strTitle = SPUtility.XmlGetAttrVal(childNode, "Title");
			string strDescription = SPUtility.XmlGetAttrVal(childNode, "Description");
			string strImageUrl = SPUtility.XmlGetAttrVal(childNode, "ImageUrl");
			int nID = SPUtility.XmlAttrAsInt32(childNode, "ID", 0);
			string strSetupPath = SPUtility.XmlGetAttrVal(childNode, "SetupPath");
			bool bUnique = SPUtility.XmlIsAttrTrue(childNode, "Unique");
			bool bHidden = SPUtility.XmlIsAttrTrue(childNode, "Hidden");
			string strProvisionAssembly = null;
			string strProvisionClass = null;
			string strProvisionData = null;
			string strFilterCategories = null;
			string strDisplayCategory = null;
			bool bAllowGlobalFeatureAssociations = true;
			bool bSupportsMultilingualUI = true;
			Guid visibilityFeatureDependencyId = Guid.Empty;
			if (num >= 3)
			{
				strProvisionAssembly = SPUtility.XmlGetAttrVal(childNode, "ProvisionAssembly");
				strProvisionClass = SPUtility.XmlGetAttrVal(childNode, "ProvisionClass");
				strProvisionData = SPUtility.XmlGetAttrVal(childNode, "ProvisionData");
				strFilterCategories = SPUtility.XmlGetAttrVal(childNode, "FilterCategories");
				strDisplayCategory = SPUtility.XmlGetAttrVal(childNode, "DisplayCategory");
				bAllowGlobalFeatureAssociations = !SPUtility.XmlIsAttrFalse(childNode, "AllowGlobalFeatureAssociations");
				string text2 = SPUtility.XmlGetAttrVal(childNode, "VisibilityFeatureDependency");
				if (!string.IsNullOrEmpty(text2))
				{
					visibilityFeatureDependencyId = new Guid(text2);
				}
				bSupportsMultilingualUI = !SPUtility.XmlIsAttrFalse(childNode, "SupportsMultilingualUI");
			}
			bool bHideInSelfServiceCreation = SPUtility.XmlIsAttrTrue(childNode, "HideInSelfServiceCreation");
			string strDarkDeploymentFeatureId = SPUtility.XmlGetAttrVal(childNode, "DarkDeploymentFeatureId");
			bool bRootWebOnly = SPUtility.XmlIsAttrTrue(childNode, "RootWebOnly");
			bool bSubWebOnly = SPUtility.XmlIsAttrTrue(childNode, "SubWebOnly");
			SPWebTemplate wt = new SPWebTemplate(nID, strName, strTitle, strDescription, strImageUrl, num, bUnique, bHidden, localeId, strProvisionAssembly, strProvisionClass, strProvisionData, bRootWebOnly, bSubWebOnly, strFilterCategories, strDisplayCategory, strSetupPath, bAllowGlobalFeatureAssociations, visibilityFeatureDependencyId, bSupportsMultilingualUI, bHideInSelfServiceCreation, text, strDarkDeploymentFeatureId);
			Add(wt);
		}
	}

	internal override object ItemAtIndex(int i)
	{
		if (m_isDirty)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(1668167031u, ULSCat.msoulscat_WSS_General, "DirtyCollection");
		}
		return this[i];
	}

	internal void Add(SPWebTemplate wt)
	{
		string key = wt.ID.ToString(CultureInfo.InvariantCulture) + wt.Name + wt.Title + wt.Lcid.ToString(CultureInfo.InvariantCulture);
		if (!m_TemplateNameToIndex.ContainsKey(key))
		{
			m_TemplateNameToIndex.Add(key, m_Templates.Count);
			m_Templates.Add(wt);
			return;
		}
		throw new ArgumentException(SPResource.GetString("InvalidArgsToWebTemplate"));
	}

	private SPWebTemplate GetWebTemplateByIdConfiguration(int templateId, int config)
	{
		foreach (SPWebTemplate template in m_Templates)
		{
			if (template.ID == templateId && template.Configuration == config)
			{
				return template;
			}
		}
		return null;
	}

	internal override void Undirty()
	{
	}

	internal void Dirty()
	{
		m_isDirty = true;
	}

	internal SPWebTemplate TryGetByKey(string key)
	{
		if (m_isDirty)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(1668167034u, ULSCat.msoulscat_WSS_General, "DirtyCollection");
		}
		string str = key + "#0";
		string text = key;
		if (!text.EndsWith(".stp", StringComparison.OrdinalIgnoreCase))
		{
			text += ".stp";
		}
		foreach (SPWebTemplate template in m_Templates)
		{
			if (SPUtility.StsCompareStrings(template.Name, key) || SPUtility.StsCompareStrings(template.BaseName, key) || SPUtility.StsCompareStrings(template.Name, str))
			{
				return template;
			}
			if (template is SPCustomWebTemplate sPCustomWebTemplate && (SPUtility.StsCompareStrings(sPCustomWebTemplate.FileName, key) || SPUtility.StsCompareStrings(sPCustomWebTemplate.FileName, text) || SPUtility.StsCompareStrings(sPCustomWebTemplate.Title, key)))
			{
				return template;
			}
		}
		return null;
	}

	internal static Dictionary<int, string> GetWebTemplateNameDict()
	{
		Dictionary<int, string> dictionary = null;
		if (s_dictWebTemplates == null)
		{
			dictionary = new Dictionary<int, string>();
			using (SPSite sPSite = GetCentralAdminSite())
			{
				if (sPSite != null)
				{
					for (int num = 15; num >= 14; num--)
					{
						foreach (SPLanguage globalInstalledLanguage in SPLanguageSettings.GetGlobalInstalledLanguages(num))
						{
							uint lCID = (uint)globalInstalledLanguage.LCID;
							SPWebTemplateCollection webTemplates = sPSite.GetWebTemplates(lCID, num);
							foreach (SPWebTemplate item in webTemplates)
							{
								dictionary[item.ID] = item.BaseName;
							}
						}
					}
				}
			}
			Interlocked.CompareExchange(ref s_dictWebTemplates, dictionary, null);
		}
		else
		{
			dictionary = s_dictWebTemplates;
		}
		return dictionary;
	}

	private static SPSite GetCentralAdminSite()
	{
		SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
		if (local == null)
		{
			return null;
		}
		SPSite result = null;
		Uri responseUri = local.GetResponseUri(SPUrlZone.Default);
		if (responseUri != null)
		{
			result = local.Sites[responseUri.AbsoluteUri];
		}
		return result;
	}
}
