using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class CachedListByRequest : CachedObjectByRequest, ICachedList, ICachedObject, IDisposable, ICacheAble
{
	private string parentID;

	private ICachedObject parent;

	private SPWeb web;

	private SPResourcePath path;

	private Guid? uniqueId = null;

	private Guid? scopeId = null;

	private string title;

	private string descrption;

	private DateTime? lastModifiedDate = null;

	private DateTime? createdDate = null;

	private string id;

	private CachedUserResource titleResource;

	private int? workflowAssociationsCount = null;

	private bool? enableFolderCreation = null;

	private SPBaseType? baseType = null;

	private SPListTemplateType? listTemplateType = null;

	private SPResourcePath rootFolderPath;

	private SPResourcePath newFormPath;

	private SPResourcePath editFormPath;

	private SPResourcePath displayFormPath;

	private bool? allowDeletion = null;

	private IDictionary<Guid, string> viewQueries;

	private string metadataNavSettingsXmlString;

	private bool? recordsUseListSetting = null;

	private bool? recordsAllowManualDeclareSetting = null;

	private SPBasePermissions? draftViewRightsRequired = null;

	private bool beingDisposed;

	private static readonly Guid CheckCurrentListOptimizationKillSwitch = new Guid("4A11364A-F939-4927-9B8F-41504163C49E");

	internal SPList List { get; private set; }

	internal SPWeb Web
	{
		get
		{
			if (web == null)
			{
				web = List.ParentWeb;
			}
			return web;
		}
	}

	public override string ParentID
	{
		get
		{
			if (parentID == null)
			{
				parentID = CachedAreaUtils.GetAreaId(Web);
			}
			return parentID;
		}
	}

	public override ICachedObject Parent
	{
		get
		{
			if (parent == null)
			{
				parent = base.ObjectFactory.CreateWebFromWebId(Web.ID);
			}
			return parent;
		}
	}

	public override SPResourcePath Path
	{
		get
		{
			if (path == (SPResourcePath)null)
			{
				path = List.DefaultViewPath;
			}
			return path;
		}
	}

	public override Guid UniqueId
	{
		get
		{
			if (!uniqueId.HasValue)
			{
				uniqueId = List.ID;
			}
			return uniqueId.Value;
		}
	}

	public override Guid ScopeId
	{
		get
		{
			if (!scopeId.HasValue)
			{
				scopeId = ((SPSecurableObject)List).RoleAssignments.Id;
			}
			return scopeId.Value;
		}
	}

	public override string Title
	{
		get
		{
			if (title == null)
			{
				title = List.Title;
			}
			return title;
		}
	}

	public override NodeTypes Type => NodeTypes.List;

	public override string Description
	{
		get
		{
			if (descrption == null)
			{
				descrption = List.Description;
			}
			return descrption;
		}
	}

	public override DateTime LastModifiedDate
	{
		get
		{
			if (!lastModifiedDate.HasValue)
			{
				lastModifiedDate = List.LastItemModifiedDate;
			}
			return lastModifiedDate.Value;
		}
	}

	public override string ID
	{
		get
		{
			if (id == null)
			{
				id = GenerateCachedListId();
			}
			return id;
		}
	}

	public override DateTime CreatedDate
	{
		get
		{
			if (!createdDate.HasValue)
			{
				createdDate = List.Created;
			}
			return createdDate.Value;
		}
	}

	public override CachedUserResource TitleResource
	{
		get
		{
			if (titleResource == null)
			{
				titleResource = new CachedUserResource(List.TitleResource, List.ParentWeb.UICulture, string.Empty);
			}
			return titleResource;
		}
	}

	public Guid ListID => UniqueId;

	public SPResourcePath DefaultViewPath => Path;

	public int WorkflowAssociationsCount
	{
		get
		{
			if (!workflowAssociationsCount.HasValue)
			{
				workflowAssociationsCount = ((SPBaseCollection)List.WorkflowAssociations).Count;
			}
			return workflowAssociationsCount.Value;
		}
	}

	public bool EnableFolderCreation
	{
		get
		{
			if (!enableFolderCreation.HasValue)
			{
				enableFolderCreation = List.EnableFolderCreation;
			}
			return enableFolderCreation.Value;
		}
	}

	public SPBaseType BaseType
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (!baseType.HasValue)
			{
				baseType = List.BaseType;
			}
			return baseType.Value;
		}
	}

	public SPListTemplateType ListTemplateType
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (!listTemplateType.HasValue)
			{
				listTemplateType = List.BaseTemplate;
			}
			return listTemplateType.Value;
		}
	}

	public SPResourcePath RootFolderPath
	{
		get
		{
			if (rootFolderPath == (SPResourcePath)null)
			{
				rootFolderPath = List.RootFolder.ServerRelativePath;
			}
			return rootFolderPath;
		}
	}

	public SPResourcePath DisplayFormPath
	{
		get
		{
			if (displayFormPath == (SPResourcePath)null)
			{
				PopulateFormPaths();
			}
			return displayFormPath;
		}
	}

	public SPResourcePath EditFormPath
	{
		get
		{
			if (editFormPath == (SPResourcePath)null)
			{
				PopulateFormPaths();
			}
			return editFormPath;
		}
	}

	public SPResourcePath NewFormPath
	{
		get
		{
			if (newFormPath == (SPResourcePath)null)
			{
				PopulateFormPaths();
			}
			return newFormPath;
		}
	}

	public SPBasePermissions DraftVisibility
	{
		get
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Expected I4, but got Unknown
			if (!draftViewRightsRequired.HasValue)
			{
				DraftVisibilityType draftVersionVisibility = List.DraftVersionVisibility;
				DraftVisibilityType val = draftVersionVisibility;
				switch ((int)val)
				{
				case 2:
					draftViewRightsRequired = (SPBasePermissions)16;
					break;
				case 1:
					draftViewRightsRequired = (SPBasePermissions)4;
					break;
				case 0:
					draftViewRightsRequired = (SPBasePermissions)1;
					break;
				default:
					draftViewRightsRequired = (SPBasePermissions)4;
					break;
				}
			}
			return draftViewRightsRequired.Value;
		}
	}

	public bool AllowDeletion
	{
		get
		{
			if (!allowDeletion.HasValue)
			{
				allowDeletion = List.AllowDeletion;
			}
			return allowDeletion.Value;
		}
	}

	public bool RecordsUseListSetting
	{
		get
		{
			if (!recordsUseListSetting.HasValue)
			{
				recordsUseListSetting = GetBoolListProperty(List, "ecm_IPRListUseListSpecific");
			}
			return recordsUseListSetting.Value;
		}
	}

	public bool RecordsAllowManualDeclareSetting
	{
		get
		{
			if (!recordsAllowManualDeclareSetting.HasValue)
			{
				recordsAllowManualDeclareSetting = GetBoolListProperty(List, "ecm_AllowManualDeclaration");
			}
			return recordsAllowManualDeclareSetting.Value;
		}
	}

	public CachedListByRequest(ICachedObjectFactory factory, SPList list)
		: base(factory, list.ParentWeb)
	{
		List = list;
	}

	private string GenerateCachedListId()
	{
		return List.Lists.Web.ServerRelativeUrl + "|" + List.ID.ToString();
	}

	public override void Dispose()
	{
		if (!beingDisposed)
		{
			beingDisposed = true;
			if (web != null)
			{
				web.Dispose();
				web = null;
			}
			if (parent != null)
			{
				parent.Dispose();
				parent = null;
			}
		}
	}

	public override PortalSiteMapNode CreateSiteMapNode(PortalSiteMapProvider provider, PortalWebSiteMapNode webNode)
	{
		return new PortalListSiteMapNode(webNode, this);
	}

	private void PopulateFormPaths()
	{
		CachedListUtils.PopulateListForms(List, out newFormPath, out editFormPath, out displayFormPath);
	}

	public override bool UserHasRights(SPWeb contextWeb, SPBasePermissions permMask = (SPBasePermissions)1uL)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (!SPKillSwitch.IsActivated(CheckCurrentListOptimizationKillSwitch, "7/19/2017", "CheckCurrentListOptimizationKillSwitch"))
		{
			if (SPContext.IsCurrentContextInitialized && SPContext.Current != null && ListID == SPContext.Current.ListId)
			{
				return ((SPSecurableObject)SPContext.Current.List).DoesUserHavePermissions(permMask);
			}
			return base.UserHasRights(contextWeb, permMask);
		}
		return base.UserHasRights(contextWeb, permMask);
	}

	public string GetQueryForView(Guid guid)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		if (viewQueries == null)
		{
			viewQueries = new Dictionary<Guid, string>(((SPBaseCollection)List.Views).Count);
			foreach (SPView item in (SPBaseCollection)List.Views)
			{
				SPView val = item;
				try
				{
					viewQueries.Add(val.ID, val.Query);
				}
				catch (ArgumentException)
				{
				}
			}
		}
		string value = null;
		if (viewQueries.TryGetValue(guid, out value))
		{
			return value;
		}
		return null;
	}

	public string GetMetadataNavSettingsXml()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		if (metadataNavSettingsXmlString == null)
		{
			SPMonitoredScope val = new SPMonitoredScope("CachedListByRequest.GetMetadataNavSettingsXml.", 0u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
			try
			{
				IDictionary<Guid, CachedUserResource> dictionary = new Dictionary<Guid, CachedUserResource>();
				string metadataNavSettingsXmlCacheRes = GetMetadataNavSettingsXmlCacheRes(List, dictionary, GetViewUrls(), GetDefaultViewId());
				if (string.IsNullOrEmpty(metadataNavSettingsXmlCacheRes))
				{
					metadataNavSettingsXmlString = string.Empty;
				}
				else
				{
					XmlDocument xmlDocument = new XmlDocument();
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(metadataNavSettingsXmlCacheRes)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
					foreach (XmlNode item in xmlDocument.SelectNodes("//MetadataField"))
					{
						Guid key = new Guid(item.Attributes["FieldID"].Value);
						if (dictionary.ContainsKey(key))
						{
							CachedUserResource cachedUserResource = dictionary[key];
							((XmlElement)item).SetAttribute("CachedDisplayName", cachedUserResource.Resource);
						}
						else
						{
							XmlNode parentNode = item.ParentNode;
							parentNode.RemoveChild(item);
						}
					}
					metadataNavSettingsXmlString = xmlDocument.OuterXml;
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return metadataNavSettingsXmlString;
	}

	internal Guid GetDefaultViewId()
	{
		Guid result = Guid.Empty;
		if (List.DefaultView != null)
		{
			result = List.DefaultView.ID;
		}
		return result;
	}

	internal IDictionary<Guid, string> GetViewUrls()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		IDictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
		foreach (SPView item in (SPBaseCollection)List.Views)
		{
			SPView val = item;
			try
			{
				dictionary.Add(val.ID, val.Url);
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(6369492u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Invalid View Url found in list {0}. Skipping this view: {1}", Title, ex.Message);
			}
		}
		return dictionary;
	}

	internal static string GetMetadataNavSettingsXmlCacheRes(SPList sourceList, IDictionary<Guid, CachedUserResource> resCache, IDictionary<Guid, string> listViewsData, Guid defaultViewId)
	{
		SPFolder rootFolder = sourceList.RootFolder;
		string text = rootFolder.Properties["client_MOSS_MetadataNavigationSettings"] as string;
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		ULS.SendTraceTag(6369493u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "<!-- Raw MDN and PLV settings from DB before field and views cleanup -->{0}", text);
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		foreach (XmlNode item in xmlDocument.SelectNodes("//MetadataField"))
		{
			try
			{
				Guid guid = new Guid(item.Attributes["FieldID"].Value);
				SPField val = sourceList.Fields[(guid == SPBuiltInFieldId.ContentTypeId) ? SPBuiltInFieldId.ContentType : guid];
				if (resCache != null)
				{
					if (!resCache.ContainsKey(guid))
					{
						CachedUserResource value = new CachedUserResource(val.TitleResource, sourceList.ParentWeb.UICulture, val.Title);
						resCache.Add(guid, value);
					}
				}
				else
				{
					((XmlElement)item).SetAttribute("CachedDisplayName", val.Title);
				}
			}
			catch (ArgumentException)
			{
				XmlNode parentNode = item.ParentNode;
				parentNode.RemoveChild(item);
			}
		}
		ReconcileViewSettingsWithListViews(xmlDocument, listViewsData, defaultViewId);
		ULS.SendTraceTag(6369494u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "<!-- Reconciled and fixed up MDN and PLV settings cached after field and views cleanup -->{0}", xmlDocument.OuterXml);
		return xmlDocument.OuterXml;
	}

	private static void ReconcileViewSettingsWithListViews(XmlDocument xmlDoc, IDictionary<Guid, string> listViewsData, Guid defaultViewId)
	{
		foreach (XmlNode item in xmlDoc.SelectNodes("//ViewSettings"))
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			XmlNode xmlNode2 = null;
			if (item.ParentNode != null && item.ParentNode.ParentNode is XmlDocument)
			{
				xmlNode2 = item;
				flag = true;
			}
			foreach (XmlNode item2 in item.SelectNodes("View"))
			{
				Guid guidValue = Guid.Empty;
				int intValue = int.MinValue;
				if (TryGetGuidFromXmlNode(item2, "ViewId", out guidValue) && TryGetIntFromXmlNode(item2, "Index", out intValue) && listViewsData.ContainsKey(guidValue))
				{
					if (flag && guidValue == defaultViewId)
					{
						item2.Attributes["Index"].Value = "0";
						flag2 = true;
						flag3 = true;
					}
					else if (flag && intValue >= 0)
					{
						item2.Attributes["Index"].Value = checked(intValue + 1).ToString(CultureInfo.InvariantCulture);
						flag2 = true;
					}
					else if (!flag && intValue >= 0)
					{
						flag2 = true;
					}
					item2.Attributes["CachedUrl"].Value = listViewsData[guidValue];
				}
				else
				{
					item.RemoveChild(item2);
				}
			}
			if (flag && xmlNode2 != null && !flag3 && listViewsData.ContainsKey(defaultViewId))
			{
				XmlElement xmlElement = xmlDoc.CreateElement("View");
				xmlElement.SetAttribute("ViewId", defaultViewId.ToString());
				xmlElement.SetAttribute("CachedName", "Default");
				xmlElement.SetAttribute("Index", "0");
				xmlElement.SetAttribute("CachedUrl", listViewsData[defaultViewId]);
				xmlNode2.AppendChild(xmlElement);
				flag2 = true;
			}
			if (!flag2)
			{
				item.ParentNode.RemoveChild(item);
			}
		}
	}

	private static bool TryGetGuidFromXmlNode(XmlNode node, string propName, out Guid guidValue)
	{
		guidValue = Guid.Empty;
		if (node != null && node.Attributes[propName] != null)
		{
			try
			{
				guidValue = new Guid(node.Attributes[propName].Value);
				return true;
			}
			catch (FormatException)
			{
			}
		}
		return false;
	}

	private static bool TryGetIntFromXmlNode(XmlNode node, string propName, out int intValue)
	{
		intValue = int.MinValue;
		if (node != null && node.Attributes[propName] != null)
		{
			return int.TryParse(node.Attributes[propName].Value, out intValue);
		}
		return false;
	}

	private static bool GetBoolListProperty(SPList sourceList, string propName)
	{
		bool result = false;
		if (sourceList != null && sourceList.RootFolder != null && sourceList.RootFolder.Properties != null)
		{
			Hashtable properties = sourceList.RootFolder.Properties;
			object obj = properties[propName];
			if (obj != null)
			{
				result = obj.ToString().Equals(bool.TrueString, StringComparison.OrdinalIgnoreCase);
			}
		}
		return result;
	}

	internal static string GetMetadataNavSettingsXmlNoCache(SPList sourceList)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		IDictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
		foreach (SPView item in (SPBaseCollection)sourceList.Views)
		{
			SPView val = item;
			dictionary.Add(val.ID, val.Url);
		}
		Guid defaultViewId = Guid.Empty;
		if (sourceList.DefaultView != null)
		{
			defaultViewId = sourceList.DefaultView.ID;
		}
		return GetMetadataNavSettingsXmlCacheRes(sourceList, null, dictionary, defaultViewId);
	}
}
