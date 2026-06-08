using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

internal class CachedList : CachedObject, ICachedList, ICachedObject, IDisposable, ICacheAble
{
	private SPListTemplateType listTemplateType;

	private SPResourcePath rootFolderPath;

	private string metadataNavSettingsXml;

	private bool recordsAllowManualDeclareSetting;

	private bool recordsAutoDeclareSetting;

	private bool recordsUseListSetting;

	private SPResourcePath newFormPath;

	private SPResourcePath editFormPath;

	private SPResourcePath displayFormPath;

	private SPBaseType listBaseType;

	private SPResourcePath defaultViewPath;

	private Dictionary<Guid, string> viewQueries;

	private Dictionary<Guid, CachedUserResource> mdnFieldNames;

	private Guid listGuid;

	private bool enableFolderCreation;

	private bool allowDeletion;

	private int workflowAssociationsCount;

	private bool isWorkflowAssociationsCountValid;

	private bool forceCheckout;

	public bool AllowDeletion => allowDeletion;

	public int WorkflowAssociationsCount
	{
		get
		{
			if (!isWorkflowAssociationsCountValid)
			{
				PopulateWorkflowAssociationsCount();
			}
			return workflowAssociationsCount;
		}
	}

	public bool ForceCheckout => forceCheckout;

	public Guid ListID => listGuid;

	public bool EnableFolderCreation => enableFolderCreation;

	public SPListTemplateType ListTemplateType => listTemplateType;

	public SPResourcePath RootFolderPath => rootFolderPath;

	public bool RecordsAllowManualDeclareSetting => recordsAllowManualDeclareSetting;

	public bool RecordsAutoDeclareSetting => recordsAutoDeclareSetting;

	public bool RecordsUseListSetting => recordsUseListSetting;

	public SPResourcePath NewFormPath => newFormPath;

	public SPResourcePath EditFormPath => editFormPath;

	public SPResourcePath DisplayFormPath => displayFormPath;

	public SPBaseType BaseType => listBaseType;

	public SPResourcePath DefaultViewPath => defaultViewPath;

	public SPBasePermissions DraftVisibility
	{
		get
		{
			throw new NotImplementedException("This method is only supported in CachedListByRequest");
		}
	}

	public CachedList(SPList list, ICachedObjectFactory factory)
		: base(factory, list.Lists.Web, NodeTypes.List, CachedObjectFactory.GenerateCachedListId(list), CachedAreaUtils.GetAreaId(list.Lists.Web), new CachedUserResource(list.TitleResource, list.ParentWeb.UICulture, string.Empty), list.DefaultViewPath, new CachedUserResource(list.DescriptionResource, list.ParentWeb.Locale, string.Empty))
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected O, but got Unknown
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ICachedList:" + list.Title, 10u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
		try
		{
			createdDate = list.Created;
			lastModifiedDate = list.LastItemModifiedDate;
			uniqueId = list.ID;
			scopeId = ((SPSecurableObject)list).RoleAssignments.Id;
			listTemplateType = list.BaseTemplate;
			AdjustEstimatedSize(listTemplateType);
			rootFolderPath = list.RootFolder.ServerRelativePath;
			AdjustEstimatedSize(rootFolderPath);
			Dictionary<Guid, SPResourcePath> dictionary = new Dictionary<Guid, SPResourcePath>();
			foreach (SPView item in (SPBaseCollection)list.Views)
			{
				SPView val2 = item;
				try
				{
					dictionary.Add(val2.ID, val2.Path);
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(6369611u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.High, "Invalid View Url found in list {0}. Skipping this view: {1}", list.Title, ex.Message);
				}
			}
			mdnFieldNames = new Dictionary<Guid, CachedUserResource>();
			AdjustEstimatedSize(50L, updateCacheTotal: false);
			Guid defaultViewId = Guid.Empty;
			if (list.DefaultView != null)
			{
				defaultViewId = list.DefaultView.ID;
			}
			metadataNavSettingsXml = GetMetadataNavSettingsXmlCacheRes(list, mdnFieldNames, dictionary, defaultViewId);
			AdjustEstimatedSize(metadataNavSettingsXml);
			foreach (KeyValuePair<Guid, CachedUserResource> mdnFieldName in mdnFieldNames)
			{
				AdjustEstimatedSize(mdnFieldName.Value.EstimatedSize, updateCacheTotal: false);
				AdjustEstimatedSize(Marshal.SizeOf(typeof(Guid)), updateCacheTotal: false);
			}
			AdjustEstimatedSize(checked(mdnFieldNames.Count * 30), updateCacheTotal: false);
			recordsAllowManualDeclareSetting = GetBoolListProperty(list, "ecm_AllowManualDeclaration");
			AdjustEstimatedSize(recordsAllowManualDeclareSetting);
			recordsAutoDeclareSetting = GetBoolListProperty(list, "ecm_AutoDeclareRecords");
			AdjustEstimatedSize(recordsAutoDeclareSetting);
			recordsUseListSetting = GetBoolListProperty(list, "ecm_IPRListUseListSpecific");
			AdjustEstimatedSize(recordsUseListSetting);
			enableFolderCreation = list.EnableFolderCreation;
			AdjustEstimatedSize(enableFolderCreation);
			allowDeletion = list.AllowDeletion;
			AdjustEstimatedSize(allowDeletion);
			forceCheckout = list.ForceCheckout;
			AdjustEstimatedSize(forceCheckout);
			try
			{
				CachedListUtils.PopulateListForms(list, out newFormPath, out editFormPath, out displayFormPath);
			}
			catch (SPException)
			{
			}
			AdjustEstimatedSize(newFormPath);
			AdjustEstimatedSize(editFormPath);
			AdjustEstimatedSize(displayFormPath);
			listBaseType = list.BaseType;
			defaultViewPath = list.DefaultViewPath;
			AdjustEstimatedSize(listBaseType);
			listGuid = list.ID;
			viewQueries = new Dictionary<Guid, string>();
			foreach (SPView item2 in (SPBaseCollection)list.Views)
			{
				SPView val3 = item2;
				try
				{
					viewQueries.Add(val3.ID, val3.Query);
				}
				catch (ArgumentException)
				{
				}
			}
			listGuid = list.ID;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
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
		Dictionary<Guid, SPResourcePath> dictionary = new Dictionary<Guid, SPResourcePath>();
		foreach (SPView item in (SPBaseCollection)sourceList.Views)
		{
			SPView val = item;
			dictionary.Add(val.ID, val.Path);
		}
		Guid defaultViewId = Guid.Empty;
		if (sourceList.DefaultView != null)
		{
			defaultViewId = sourceList.DefaultView.ID;
		}
		return GetMetadataNavSettingsXmlCacheRes(sourceList, null, dictionary, defaultViewId);
	}

	internal static string GetMetadataNavSettingsXmlCacheRes(SPList sourceList, Dictionary<Guid, CachedUserResource> resCache, Dictionary<Guid, SPResourcePath> listViewsData, Guid defaultViewId)
	{
		SPFolder rootFolder = sourceList.RootFolder;
		string text = rootFolder.Properties["client_MOSS_MetadataNavigationSettings"] as string;
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		ULS.SendTraceTag(6369612u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "<!-- Raw MDN and PLV settings from DB before field and views cleanup -->{0}", text);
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
		ULS.SendTraceTag(6369613u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "<!-- Reconciled and fixed up MDN and PLV settings cached after field and views cleanup -->{0}", xmlDocument.OuterXml);
		return xmlDocument.OuterXml;
	}

	private static void ReconcileViewSettingsWithListViews(XmlDocument xmlDoc, Dictionary<Guid, SPResourcePath> listViewsData, Guid defaultViewId)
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
					item2.Attributes["CachedUrl"].Value = listViewsData[guidValue].DecodedUrl;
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
				xmlElement.SetAttribute("CachedUrl", listViewsData[defaultViewId].DecodedUrl);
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

	public string GetMetadataNavSettingsXml()
	{
		if (string.IsNullOrEmpty(metadataNavSettingsXml))
		{
			return string.Empty;
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(metadataNavSettingsXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		foreach (XmlNode item in xmlDocument.SelectNodes("//MetadataField"))
		{
			Guid key = new Guid(item.Attributes["FieldID"].Value);
			if (mdnFieldNames.ContainsKey(key))
			{
				CachedUserResource cachedUserResource = mdnFieldNames[key];
				((XmlElement)item).SetAttribute("CachedDisplayName", cachedUserResource.Resource);
			}
			else
			{
				XmlNode parentNode = item.ParentNode;
				parentNode.RemoveChild(item);
			}
		}
		return xmlDocument.OuterXml;
	}

	public string GetQueryForView(Guid guid)
	{
		string value = null;
		if (!viewQueries.TryGetValue(guid, out value))
		{
			value = null;
		}
		return value;
	}

	private void PopulateWorkflowAssociationsCount()
	{
		SPSite val = null;
		SPWeb val2 = null;
		SPList val3 = null;
		try
		{
			val = base.ObjectFactory.SuperUserSite;
			val2 = CachedArea.GetIdentityWeb(base.WebId, val, isSuperUser: true);
			val3 = val2.Lists[ListID];
			PopulateWorkflowAssociationsCount(val3);
		}
		finally
		{
			if (val2 != null)
			{
				CachedObjectFactoryUtils.DisposeOfWebIfNecessary(val2);
			}
			if (val != null)
			{
				CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(val);
			}
		}
	}

	private void PopulateWorkflowAssociationsCount(SPList list)
	{
		lock (objectLock)
		{
			workflowAssociationsCount = ((SPBaseCollection)list.WorkflowAssociations).Count;
			isWorkflowAssociationsCountValid = true;
		}
	}

	public override PortalSiteMapNode CreateSiteMapNode(PortalSiteMapProvider provider, PortalWebSiteMapNode webNode)
	{
		return new PortalListSiteMapNode(webNode, this);
	}
}
