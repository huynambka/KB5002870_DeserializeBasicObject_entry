using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.PolicyFeatures;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.InformationPolicy;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ListPolicySettings
{
	private const ushort CacheCount = 5;

	private const string PolicyDataFileName = "RetentionPolicy.Xml";

	private const string UpdateStatusProcessing = "processing";

	private const string UpdateStatusFailed = "failed";

	private const string UpdateStatusSuccess = "updated";

	private const string UpdateStatusDeleted = "deleted";

	private const string strEmptyPolicy = "<RetentionItems/>";

	private const string ScheduleSelectExprFormat = "RetentionItems/a[@href=\"{0}\"]";

	private const string DirtyItemsSelectExprFormat = "RetentionItems/a[@Dirty=\"true\"]";

	private const string ProcessingItemsSelectExprFormat = "RetentionItems/a[@Dirty=\"processing\"]";

	private SPList m_list;

	private XmlDocument m_retnschedule;

	private XmlNamespaceManager m_nsmgr;

	private SPFile m_policyDataFile;

	private bool? m_listhasdirtypolicy;

	private bool? m_useslistpolicy;

	private bool m_listhasdirtysetting;

	private Hashtable m_retentionItemCache = new Hashtable(5);

	private uint m_itemsProcessed;

	internal static string PolicyTrumpSchedule = "<data><location>no schedule</location></data>";

	internal static string PolicyInheritSchedule = "<data><location>inherit schedule</location></data>";

	internal static string AllowsListPolicySiteKey = "AllowsListPolicy";

	internal static string UseListPolicyUserKey = "UseListPolicy";

	internal static string UsesListPolicySystemKey = "SystemUsesListPolicy";

	private static string HasDirtyPolicyListProperty = "HasDirtyPolicy";

	private static string NextExpirationDateListProperty = "dlc_NextExpirationDate";

	private static string LocationPolicyStartIdName = "LocationPolicyStartId";

	private static int maxLoopSize = 200;

	private int m_perfMonHandle = -1;

	private SPExecutionTimeCounter m_Counter;

	internal uint ItemsProcessed => m_itemsProcessed;

	internal int PerfMonHandle
	{
		get
		{
			return m_perfMonHandle;
		}
		set
		{
			m_perfMonHandle = value;
		}
	}

	internal SPExecutionTimeCounter ExecutionCounter
	{
		get
		{
			if (m_Counter == null)
			{
				SPMonitoredScope current = SPMonitoredScope.Current;
				if (current != null)
				{
					m_Counter = current.GetMonitor<SPExecutionTimeCounter>();
				}
			}
			return m_Counter;
		}
		set
		{
			m_Counter = value;
		}
	}

	internal DateTime? NextExpirationDateUTC
	{
		get
		{
			object obj = m_list.RootFolder.Properties[NextExpirationDateListProperty];
			if (obj is DateTime)
			{
				return (DateTime)obj;
			}
			return null;
		}
		private set
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Invalid comparison between Unknown and I8
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Expected O, but got Unknown
			ElevatedSiteAndWebProcessor val = null;
			ULS.SendTraceTag(4011744u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Attempting to set {0} property in root folder of list [{1}] to [{2}]", NextExpirationDateListProperty, m_list.RootFolder.ServerRelativePath, value);
			DateTime? nextExpirationDateUTC = NextExpirationDateUTC;
			if (nextExpirationDateUTC.HasValue && value.HasValue && nextExpirationDateUTC.Value == value.Value)
			{
				return;
			}
			object newValue = (value.HasValue ? ((object)value.Value) : null);
			if ((long)(m_list.RootFolder.EffectiveRawPermissions & 4) == 4)
			{
				UpdateNextExpirationDateUTCCore(m_list, newValue);
				return;
			}
			SPSite site = m_list.ParentWeb.Site;
			SPWeb parentWeb = m_list.ParentWeb;
			if (val == null)
			{
				val = (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
				{
					UpdateNextExpirationDateUTCCore(webElev.Lists[m_list.ID], newValue);
				};
			}
			CommonUtilities.RunWithElevatedSiteAndWebEx(site, parentWeb, true, false, val);
		}
	}

	public bool UseListPolicy
	{
		get
		{
			if (!m_useslistpolicy.HasValue)
			{
				Hashtable properties = m_list.RootFolder.Properties;
				m_useslistpolicy = string.Compare(bool.TrueString, (string)properties[UseListPolicyUserKey], StringComparison.OrdinalIgnoreCase) == 0;
			}
			return m_useslistpolicy.Value;
		}
		set
		{
			bool needUpdate = false;
			Records.SetBoolIprPropertyCore(m_list, UseListPolicyUserKey, value, updateNow: false, ref needUpdate);
			if (needUpdate)
			{
				if (m_list.ItemCount == 0)
				{
					Records.SetBoolIprProperty(m_list, UsesListPolicySystemKey, value, updateNow: false);
				}
				m_listhasdirtysetting = true;
			}
			m_useslistpolicy = value;
		}
	}

	internal bool ListPolicySystemSetting
	{
		get
		{
			Hashtable properties = m_list.RootFolder.Properties;
			return string.Compare(bool.TrueString, (string)properties[UsesListPolicySystemKey], StringComparison.OrdinalIgnoreCase) == 0;
		}
		set
		{
			Hashtable properties = m_list.RootFolder.Properties;
			bool flag = string.Compare(bool.TrueString, (string)properties[UsesListPolicySystemKey], StringComparison.OrdinalIgnoreCase) == 0;
			if (flag != value)
			{
				properties[UsesListPolicySystemKey] = (value ? bool.TrueString : bool.FalseString);
				m_listhasdirtysetting = true;
			}
		}
	}

	internal bool ListHasDirtyPolicySaved
	{
		get
		{
			Hashtable properties = m_list.RootFolder.Properties;
			return string.Compare(bool.TrueString, (string)properties[HasDirtyPolicyListProperty], StringComparison.OrdinalIgnoreCase) == 0;
		}
	}

	public bool ListHasPolicy
	{
		get
		{
			if (RetentionSchedule.DocumentElement.ChildNodes != null)
			{
				return m_retnschedule.DocumentElement.ChildNodes.Count > 0;
			}
			return false;
		}
	}

	private bool ListHasDirtyPolicy
	{
		get
		{
			if (!m_listhasdirtypolicy.HasValue)
			{
				m_listhasdirtypolicy = ListHasDirtyPolicySaved;
			}
			return m_listhasdirtypolicy.Value;
		}
	}

	internal XmlDocument RetentionSchedule
	{
		get
		{
			if (m_retnschedule == null)
			{
				RefreshDataFile();
			}
			return m_retnschedule;
		}
	}

	internal int ListPolicyCount
	{
		get
		{
			XmlNode xmlNode = RetentionSchedule.SelectSingleNode("RetentionItems");
			return xmlNode.ChildNodes.Count;
		}
	}

	private byte[] PolicyXmlAsByteArray
	{
		get
		{
			UTF8Encoding uTF8Encoding = new UTF8Encoding();
			return uTF8Encoding.GetBytes(RetentionSchedule.OuterXml);
		}
	}

	public ListPolicySettings(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentException(PolicyResourceManager.GetString(PolicyResourceManager.Ids.LocationBasedPolicyNullList, CultureInfo.CurrentCulture));
		}
		m_list = list;
	}

	public string GetRetentionSchedule(SPResourcePath folderPath)
	{
		return GetRetentionSchedule(SPResourcePath.GetDecodedUrlOrDefault(folderPath));
	}

	public string GetRetentionSchedule(string folderUrl)
	{
		string result = null;
		if (!ListHasPolicy)
		{
			return result;
		}
		if (string.IsNullOrEmpty(folderUrl))
		{
			folderUrl = SPResourcePath.GetDecodedUrlOrDefault(m_list.RootFolder.ServerRelativePath);
		}
		XmlNode xmlNode = RetentionSchedule.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "RetentionItems/a[@href=\"{0}\"]", new object[1] { folderUrl }), m_nsmgr);
		if (xmlNode == null)
		{
			return result;
		}
		return xmlNode.InnerXml;
	}

	public void SetRetentionSchedule(string retentionXml, string description)
	{
		SetRetentionSchedule(m_list.RootFolder.ServerRelativePath, retentionXml, description);
	}

	public void SetRetentionSchedule(SPResourcePath folderPath, string retentionXml, string description)
	{
		SetRetentionSchedule(SPResourcePath.GetDecodedUrlOrDefault(folderPath), retentionXml, description);
	}

	public void SetRetentionSchedule(string folderUrl, string retentionXml, string description)
	{
		if (string.IsNullOrEmpty(folderUrl))
		{
			throw new ArgumentNullException("folderUrl");
		}
		XmlNode xmlNode = RetentionSchedule.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "RetentionItems/a[@href=\"{0}\"]", new object[1] { folderUrl }), m_nsmgr);
		XmlAttribute xmlAttribute = null;
		XmlAttribute xmlAttribute2 = null;
		if (xmlNode == null)
		{
			if (string.IsNullOrEmpty(retentionXml))
			{
				return;
			}
			xmlNode = RetentionSchedule.CreateNode(XmlNodeType.Element, "a", m_nsmgr.DefaultNamespace);
			RetentionSchedule.DocumentElement.AppendChild(xmlNode);
			XmlAttribute xmlAttribute3 = RetentionSchedule.CreateAttribute("href");
			xmlAttribute3.Value = folderUrl;
			xmlNode.Attributes.Append(xmlAttribute3);
			xmlAttribute2 = RetentionSchedule.CreateAttribute("Dirty");
			xmlNode.Attributes.Append(xmlAttribute2);
		}
		else
		{
			xmlAttribute2 = xmlNode.Attributes["Dirty"];
			if (xmlAttribute2 == null)
			{
				xmlAttribute2 = RetentionSchedule.CreateAttribute("Dirty");
				xmlNode.Attributes.Append(xmlAttribute2);
			}
			else if (xmlAttribute2.Value == "processing")
			{
				xmlAttribute2 = xmlNode.Attributes["Dirty2"];
				if (xmlAttribute2 == null)
				{
					xmlAttribute2 = RetentionSchedule.CreateAttribute("Dirty2");
					xmlNode.Attributes.Append(xmlAttribute2);
				}
			}
			xmlAttribute = xmlNode.Attributes["Desc"];
		}
		xmlAttribute2.Value = Utility.AttributeTrueValue;
		if (xmlAttribute == null)
		{
			xmlAttribute = RetentionSchedule.CreateAttribute("Desc");
			xmlNode.Attributes.Append(xmlAttribute);
		}
		xmlAttribute.Value = description;
		xmlNode.InnerXml = retentionXml;
		if (m_retentionItemCache.ContainsKey(folderUrl))
		{
			m_retentionItemCache.Remove(folderUrl);
		}
		m_listhasdirtypolicy = true;
	}

	public void SetRetentionScheduleInherit(SPResourcePath folder)
	{
		SetRetentionScheduleInherit(SPResourcePath.GetDecodedUrlOrDefault(folder));
	}

	public void SetRetentionScheduleInherit(string folder)
	{
		if (string.Compare(folder, SPResourcePath.GetDecodedUrlOrDefault(m_list.RootFolder.ServerRelativePath), StringComparison.OrdinalIgnoreCase) == 0)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, PolicyResourceManager.GetString(PolicyResourceManager.Ids.LocationBasedPolicyCannotInheritOnList, CultureInfo.CurrentCulture), new object[1] { m_list.Title }));
		}
		SetRetentionSchedule(folder, PolicyInheritSchedule, null);
	}

	public void SetRetentionScheduleNone(SPResourcePath folder)
	{
		SetRetentionScheduleNone(SPResourcePath.GetDecodedUrlOrDefault(folder));
	}

	public void SetRetentionScheduleNone(string folder)
	{
		if (string.Compare(folder, SPResourcePath.GetDecodedUrlOrDefault(m_list.RootFolder.ServerRelativePath), StringComparison.OrdinalIgnoreCase) == 0)
		{
			SetRetentionSchedule(folder, string.Empty, null);
		}
		else
		{
			SetRetentionSchedule(folder, PolicyTrumpSchedule, null);
		}
	}

	internal static bool CanItemsOfThisContentTypeExpire(SPContentType ct)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (ct == null)
		{
			return false;
		}
		SPContentTypeId documentSet = DlcContentTypeIds.DocumentSet;
		SPContentTypeId id = ct.Id;
		if (((SPContentTypeId)(ref id)).IsChildOf(SPBuiltInContentTypeId.Folder))
		{
			return ((SPContentTypeId)(ref id)).IsChildOf(documentSet);
		}
		return true;
	}

	internal bool PrepareListForRetentionAction(string actionID)
	{
		if (!string.IsNullOrEmpty(actionID))
		{
			return Expiration.PrepareListForRetentionAction(RetentionSchedule.InnerXml, actionID);
		}
		return false;
	}

	internal static bool IsListPolicyFeatureEnabled(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		SPFeature val = null;
		try
		{
			val = site.Features[DlcFeatureIds.ListPolicy];
		}
		catch (ArgumentException)
		{
		}
		return val != null;
	}

	internal static bool GetSavedListPolicyFeatureStatus(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		string text = ((StringDictionary)(object)site.RootWeb.Properties)[AllowsListPolicySiteKey];
		if (!string.IsNullOrEmpty(text))
		{
			return string.Compare(text, bool.TrueString, StringComparison.OrdinalIgnoreCase) == 0;
		}
		return false;
	}

	internal static void SaveListPolicyFeatureStatus(SPSite site, bool status)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		string text = ((StringDictionary)(object)site.RootWeb.Properties)[AllowsListPolicySiteKey];
		if (string.IsNullOrEmpty(text) || string.Compare(text, status.ToString(), StringComparison.OrdinalIgnoreCase) != 0)
		{
			((StringDictionary)(object)site.RootWeb.Properties)[AllowsListPolicySiteKey] = status.ToString();
			site.RootWeb.Properties.Update();
		}
	}

	internal bool IsRootFolder(string folderUrl)
	{
		return string.Compare(SPResourcePath.GetDecodedUrlOrDefault(m_list.RootFolder.ServerRelativePath), folderUrl, StringComparison.OrdinalIgnoreCase) == 0;
	}

	internal bool IsRootFolder(SPResourcePath folderPath)
	{
		return IsRootFolder(SPResourcePath.GetDecodedUrlOrDefault(folderPath));
	}

	private void UpdateNextExpirationDateUTCCore(SPList list, object newValue)
	{
		try
		{
			Hashtable properties = list.RootFolder.Properties;
			if (properties.ContainsKey(NextExpirationDateListProperty) || newValue != null)
			{
				if (newValue == null)
				{
					ULS.SendTraceTag(4011745u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Removing {0} property in root folder of list [{1}]", NextExpirationDateListProperty, m_list.RootFolder.ServerRelativePath);
					properties.Remove(NextExpirationDateListProperty);
				}
				else
				{
					ULS.SendTraceTag(4011746u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Setting {0} property in root folder of list [{1}] to [{2}]", NextExpirationDateListProperty, m_list.RootFolder.ServerRelativePath, newValue);
					properties[NextExpirationDateListProperty] = newValue;
				}
				list.Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4011747u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error updating {0} property in root folder of list [{1}] to [{2}]: {3}", NextExpirationDateListProperty, m_list.RootFolder.ServerRelativePath, newValue, ex);
			throw;
		}
	}

	internal void ClearNextExpirationDate()
	{
		try
		{
			if (NextExpirationDateUTC.HasValue)
			{
				NextExpirationDateUTC = null;
			}
		}
		catch
		{
		}
	}

	private void RefreshDataFile()
	{
		try
		{
			m_policyDataFile = m_list.ParentWeb.GetFile(SPUrlUtility.CombineUrl(m_list.RootFolder.Path, SPResourcePath.FromDecodedUrl("Forms/RetentionPolicy.Xml")));
			if (m_policyDataFile != null)
			{
				UTF8Encoding uTF8Encoding = new UTF8Encoding();
				string s = uTF8Encoding.GetString(m_policyDataFile.OpenBinary());
				m_retnschedule = new XmlDocument();
				using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				m_retnschedule.Load(xmlTextReader);
			}
		}
		catch (Exception)
		{
			m_policyDataFile = null;
			m_retnschedule = null;
		}
		if (m_retnschedule == null)
		{
			m_retnschedule = new XmlDocument();
			Microsoft.Office.DocumentManagement.CommonUtility.LoadXmlString(m_retnschedule, "<RetentionItems/>");
		}
		m_nsmgr = new XmlNamespaceManager(m_retnschedule.NameTable);
		m_nsmgr.AddNamespace("p", "office.server.policy");
	}

	public bool FolderHasUniquePolicy(SPResourcePath folderPath)
	{
		return FolderHasUniquePolicy(SPResourcePath.GetDecodedUrlOrDefault(folderPath));
	}

	public bool FolderHasUniquePolicy(string folderUrl)
	{
		if (!ListHasPolicy)
		{
			return false;
		}
		if (string.IsNullOrEmpty(folderUrl))
		{
			folderUrl = SPResourcePath.GetDecodedUrlOrDefault(m_list.RootFolder.ServerRelativePath);
		}
		XmlNode xmlNode = RetentionSchedule.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "RetentionItems/a[@href=\"{0}\"]", new object[1] { folderUrl }), m_nsmgr);
		return xmlNode != null;
	}

	public bool RemoveRetentionSchedule()
	{
		return RemoveRetentionSchedule(m_list.RootFolder.ServerRelativePath);
	}

	public bool RemoveRetentionSchedule(SPResourcePath folderPath)
	{
		return RemoveRetentionSchedule(SPResourcePath.GetDecodedUrlOrDefault(folderPath));
	}

	public bool RemoveRetentionSchedule(string folderUrl)
	{
		if (!ListHasPolicy)
		{
			return true;
		}
		if (string.IsNullOrEmpty(folderUrl))
		{
			return false;
		}
		XmlNode xmlNode = RetentionSchedule.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "RetentionItems/a[@href=\"{0}\"]", new object[1] { folderUrl }), m_nsmgr);
		if (xmlNode != null)
		{
			RetentionSchedule.DocumentElement.RemoveChild(xmlNode);
			m_listhasdirtypolicy = true;
		}
		return true;
	}

	internal bool ProcessChanges(ContentIterator ciParent, bool processAllItems, bool isDirtyPreservationList)
	{
		if ((!UseListPolicy || !ListHasPolicy) && !isDirtyPreservationList)
		{
			return true;
		}
		XmlNodeList xmlNodeList = null;
		if (processAllItems)
		{
			XmlNode xmlNode = RetentionSchedule.SelectSingleNode("RetentionItems");
			xmlNodeList = (xmlNode.HasChildNodes ? xmlNode.ChildNodes : null);
		}
		else
		{
			if (!ListHasDirtyPolicy)
			{
				ULS.SendTraceTag(1633775412u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Skipping processing for list {0} on web {1} because there are no updates to process.", m_list.Title, m_list.ParentWeb.Url);
				return true;
			}
			xmlNodeList = RetentionSchedule.SelectNodes("RetentionItems/a[@Dirty=\"true\"]", m_nsmgr);
		}
		if (xmlNodeList == null || xmlNodeList.Count <= 0)
		{
			if (ListHasDirtyPolicy)
			{
				m_listhasdirtypolicy = false;
				Update();
			}
			return true;
		}
		PolicyFeature feature = null;
		IPolicyFeature policyFeatureImplementation = PolicyFeature.GetPolicyFeatureImplementation(Expiration.PolicyId, out feature);
		if (feature == null || policyFeatureImplementation == null)
		{
			return false;
		}
		bool flag = true;
		SPFolderHierarchy sPFolderHierarchy = new SPFolderHierarchy(m_list, fIncludeDocsets: true);
		Hashtable hashtable = new Hashtable();
		UpdateDirtyFolderStatus(xmlNodeList, "processing");
		foreach (XmlNode item in xmlNodeList)
		{
			XmlAttribute xmlAttribute = item.Attributes["href"];
			if (xmlAttribute == null)
			{
				RetentionSchedule.DocumentElement.RemoveChild(item);
				continue;
			}
			string value = xmlAttribute.Value;
			bool flag2 = string.IsNullOrEmpty(item.InnerXml);
			PolicyItem retentionItem = (flag2 ? null : CreatePolicyItemForSchemaXml(item.InnerXml, value));
			SPFolder folder = null;
			if (sPFolderHierarchy.TryGetFolder(value, out folder))
			{
				flag = ProcessChangesCore(sPFolderHierarchy, folder, value, policyFeatureImplementation, retentionItem);
			}
			else
			{
				flag2 = true;
			}
			if (flag)
			{
				if (flag2)
				{
					hashtable.Add(value, "deleted");
				}
				else
				{
					hashtable.Add(value, "updated");
				}
			}
			else
			{
				hashtable.Add(value, "failed");
				ULSEvent.eventDlcPolUpdProcessingFailedSite_ss.Send(m_list.ParentWeb.Site.Url, value);
			}
			if (!ciParent.ShouldCancel(IterationGranularity.List))
			{
				continue;
			}
			break;
		}
		MergeAndUpdate(hashtable);
		return flag;
	}

	internal bool HandleFolderRename(string beforeUrl, string oldFileName, string newFileName, bool bUpdate)
	{
		bool flag = false;
		if (string.IsNullOrEmpty(beforeUrl) || string.IsNullOrEmpty(oldFileName) || string.IsNullOrEmpty(newFileName))
		{
			return flag;
		}
		if (!beforeUrl.EndsWith(oldFileName, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(1647927918u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "HandleFolderRename: Bad input. oldFileName {0} is not the file name in {1}", oldFileName, beforeUrl);
			return flag;
		}
		string text = beforeUrl.Substring(0, beforeUrl.LastIndexOf(oldFileName, StringComparison.OrdinalIgnoreCase));
		string text2 = SPUrlUtility.CombineUrl(text, newFileName);
		XmlNode xmlNode = RetentionSchedule.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "RetentionItems/a[@href=\"{0}\"]", new object[1] { beforeUrl }), m_nsmgr);
		if (xmlNode != null)
		{
			XmlAttribute xmlAttribute = xmlNode.Attributes["href"];
			if (xmlAttribute != null)
			{
				xmlAttribute.Value = text2;
				flag = true;
			}
		}
		XmlNodeList xmlNodeList = RetentionSchedule.SelectNodes("RetentionItems/a");
		if (xmlNodeList != null)
		{
			foreach (XmlNode item in xmlNodeList)
			{
				XmlAttribute xmlAttribute2 = item.Attributes["href"];
				if (xmlAttribute2 != null && xmlAttribute2.Value.StartsWith(beforeUrl + "/", StringComparison.OrdinalIgnoreCase))
				{
					string text3 = xmlAttribute2.Value.Substring(beforeUrl.Length);
					xmlAttribute2.Value = SPUrlUtility.CombineUrl(text2, text3);
					flag = true;
				}
			}
		}
		if (bUpdate && flag)
		{
			UpdateCore(bForcePolicyUpdate: true, bCreatePolicyFile: false);
		}
		return flag;
	}

	private void UpdateDirtyFolderStatus(XmlNodeList dirtyFolderCollection, string status)
	{
		if (dirtyFolderCollection == null || dirtyFolderCollection.Count <= 0)
		{
			return;
		}
		foreach (XmlNode item in dirtyFolderCollection)
		{
			XmlAttribute xmlAttribute = item.Attributes["Dirty"];
			if (xmlAttribute == null)
			{
				xmlAttribute = RetentionSchedule.CreateAttribute("Dirty");
				item.Attributes.Append(xmlAttribute);
			}
			XmlAttribute xmlAttribute2 = item.Attributes["Dirty2"];
			if (xmlAttribute2 != null && CaseInsensitiveComparer.DefaultInvariant.Compare(xmlAttribute2.Value, bool.TrueString) == 0)
			{
				xmlAttribute2.Value = string.Empty;
			}
			xmlAttribute.Value = status;
		}
		UpdateCore(bForcePolicyUpdate: true, bCreatePolicyFile: false);
	}

	internal PolicyItem GetRetentionSchedulePolicyItem(string leafUrl)
	{
		if (string.IsNullOrEmpty(leafUrl))
		{
			return null;
		}
		string retentionPolicy = string.Empty;
		string uniquePolicyParentUrl = GetUniquePolicyParentUrl(leafUrl, out retentionPolicy);
		if (string.IsNullOrEmpty(uniquePolicyParentUrl))
		{
			return null;
		}
		PolicyItem policyItem = null;
		if (m_retentionItemCache.ContainsKey(uniquePolicyParentUrl))
		{
			policyItem = (PolicyItem)m_retentionItemCache[uniquePolicyParentUrl];
		}
		else if (!string.IsNullOrEmpty(retentionPolicy))
		{
			policyItem = CreatePolicyItemForSchemaXml(retentionPolicy, uniquePolicyParentUrl);
			m_retentionItemCache.Add(uniquePolicyParentUrl, policyItem);
		}
		return policyItem;
	}

	private bool ProcessChangesCore(SPFolderHierarchy folders, SPFolder updateFolder, string rootDirtyFolderUrl, IPolicyFeature retentionFeature, PolicyItem retentionItem)
	{
		if (updateFolder == null || string.IsNullOrEmpty(rootDirtyFolderUrl))
		{
			return true;
		}
		bool flag = true;
		SPResourcePath serverRelativePath = updateFolder.ServerRelativePath;
		bool flag2 = string.Equals(SPResourcePath.GetDecodedUrlOrDefault(serverRelativePath), rootDirtyFolderUrl, StringComparison.OrdinalIgnoreCase);
		bool flag3 = flag2 || FolderHasUniquePolicy(serverRelativePath);
		if (!flag2 && flag3)
		{
			return true;
		}
		bool flag4 = flag3 && (retentionItem == null || string.IsNullOrEmpty(retentionItem.CustomData));
		if (flag4)
		{
			retentionItem = GetRetentionSchedulePolicyItem(SPResourcePath.GetDecodedUrlOrDefault(serverRelativePath));
		}
		try
		{
			ULS.SendTraceTag(1633775413u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Processing dirty retention policy for folder {0} on web {1}.", updateFolder.Path, updateFolder.ParentWeb.Url);
			flag = ProcessListItems(updateFolder, retentionFeature, retentionItem);
			if (flag)
			{
				SPFolderHierarchy subFolders = folders.GetSubFolders(serverRelativePath);
				foreach (SPFolder item in (IEnumerable<SPFolder>)subFolders)
				{
					if (!ProcessChangesCore(folders, item, rootDirtyFolderUrl, retentionFeature, retentionItem))
					{
						flag = false;
						break;
					}
				}
			}
			if (flag4)
			{
				RemoveRetentionSchedule(serverRelativePath);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1986815085u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Location Based policy updates job for folder {0} failed at subfolder {1} with exception {2}", rootDirtyFolderUrl, updateFolder.ServerRelativePath, ex.Message);
			flag = false;
		}
		return flag;
	}

	private bool ProcessListItems(SPFolder updateFolder, IPolicyFeature retentionFeature, PolicyItem retentionItem)
	{
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Expected O, but got Unknown
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Expected O, but got Unknown
		bool bSuccess = true;
		if (updateFolder == null)
		{
			return bSuccess;
		}
		bool bDeleted = retentionItem == null || string.IsNullOrEmpty(retentionItem.CustomData);
		if (SPComplianceUtility.IsCleanUpExpiredItemsFlightEnabled(m_list.ParentWeb.Site))
		{
			ContentIterator cleanUpContentIterator = new ContentIterator();
			string listRootFolderProperty = SPComplianceUtility.GetListRootFolderProperty(updateFolder, LocationPolicyStartIdName);
			int result = 0;
			if (listRootFolderProperty != null && int.TryParse(listRootFolderProperty, out result))
			{
				ULS.SendTraceTag(25449792u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Processing update starting from ID {0} on folder {1} on web {2}.", result, updateFolder.Name, updateFolder.ParentWeb.Url);
			}
			else
			{
				ULS.SendTraceTag(25449793u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Processing update starting from beginning on folder {0} on web {1}.", updateFolder.Name, updateFolder.ParentWeb.Url);
				result = 0;
			}
			string query = "<Where><Geq><FieldRef Name='ID' /><Value Type='Integer'>" + result + "</Value></Geq></Where><OrderBy Override='TRUE'><FieldRef Name='ID' /></OrderBy>";
			SPQuery val = new SPQuery();
			val.Folder = updateFolder;
			val.RowLimit = 5000u;
			val.Query = query;
			if (Expiration.RestrictViewFields(retentionItem.CustomData))
			{
				val.ViewFields = Expiration.GetRetentionViewFields(m_list.Fields);
			}
			val.ViewAttributes = "Scope=\"Recursive\"";
			int num = 0;
			uint num2 = 0u;
			string text = "Whole list is not done yet. Will keep processing in next run";
			int currentItemId = -1;
			do
			{
				SPListItemCollection items = m_list.GetItems(val);
				cleanUpContentIterator.ProcessItems(items, fIncludeFolderItems: true, delegate(SPListItem listItem)
				{
					currentItemId = ((SPItem)listItem).ID;
					if (CanItemsOfThisContentTypeExpire(listItem.ContentType))
					{
						ULS.SendTraceTag(21858196u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Cleaning up expired items: item {0} on web {1}.", listItem.Url, updateFolder.ParentWeb.Url);
						if (!ProcessListItem(listItem, retentionFeature, retentionItem, bDeleted))
						{
							ULS.SendTraceTag(1718235443u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Retention CI cancelled when processing dirty retention policy for item {0} on web {1} because of failure of propagating a policy update to the item.", listItem.Url, updateFolder.ParentWeb.Url);
							bSuccess = false;
							cleanUpContentIterator.Cancel = true;
						}
					}
				}, null);
				val.ListItemCollectionPosition = items.ListItemCollectionPosition;
				num++;
				num2 += Convert.ToUInt32(((SPBaseCollection)items).Count);
				try
				{
					if (val.ListItemCollectionPosition == null)
					{
						text = "Whole list is finished!";
						SPComplianceUtility.SetListRootFolderProperty(updateFolder, LocationPolicyStartIdName, "0");
					}
					else
					{
						bSuccess = false;
						int num3 = currentItemId + 1;
						SPComplianceUtility.SetListRootFolderProperty(updateFolder, LocationPolicyStartIdName, num3.ToString());
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(25449794u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Failed to update LocationPolicyStartId, will not throw exception here. Exception: {0}", ex.Message);
				}
			}
			while (val.ListItemCollectionPosition != null && num < maxLoopSize);
			ULS.SendTraceTag(21858197u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Stamp expiration date by paging on web {0}. Total items processed: {1}. {2}", updateFolder.ParentWeb.Url, num2, text);
			return bSuccess;
		}
		ContentIterator ci = new ContentIterator();
		SPQuery val2 = new SPQuery();
		val2.Query = ((!m_list.HasExternalDataSource) ? ContentIterator.ItemEnumerationOrderByPath : null);
		if (Expiration.RestrictViewFields(retentionItem.CustomData))
		{
			val2.ViewFields = Expiration.GetRetentionViewFields(m_list.Fields);
		}
		val2.Folder = updateFolder;
		ci.ProcessListItems(m_list, val2, delegate(SPListItemCollection items2)
		{
			ci.ProcessItems(items2, fIncludeFolderItems: true, delegate(SPListItem listItem)
			{
				if (CanItemsOfThisContentTypeExpire(listItem.ContentType))
				{
					ULS.SendTraceTag(1633775414u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Processing dirty retention policy for item {0} on web {1}.", listItem.Url, updateFolder.ParentWeb.Url);
					if (!ProcessListItem(listItem, retentionFeature, retentionItem, bDeleted))
					{
						ULS.SendTraceTag(21858198u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Retention CI cancelled when processing dirty retention policy for item {0} on web {1} because of failure of propagating a policy update to the item.", listItem.Url, updateFolder.ParentWeb.Url);
						bSuccess = false;
						ci.Cancel = true;
					}
				}
			}, null);
		}, null);
		return bSuccess;
	}

	internal bool ProcessListItem(SPListItem listItem, IPolicyFeature retentionFeature, PolicyItem retentionItem, bool bDeleted)
	{
		bool flag = true;
		if (listItem == null || retentionFeature == null)
		{
			return true;
		}
		SPSite site = m_list.ParentWeb.Site;
		if (bDeleted)
		{
			flag = retentionFeature.ProcessListItemOnRemove(site, listItem);
		}
		else
		{
			flag = retentionFeature.ProcessListItem(site, retentionItem, listItem);
			m_itemsProcessed++;
			if (m_perfMonHandle > 0)
			{
				ULS.PerfmonInstanceIncrement(m_perfMonHandle, PCID.DlcRecordsProcessed_Total, 1L);
				if (m_Counter != null)
				{
					ULS.PerfmonInstanceIncrement(m_perfMonHandle, PCID.DlcRecordsProcessed_RawFraction, 1L);
					ULS.PerfmonInstanceSet(m_perfMonHandle, PCID.DlcRecordsProcessed_RawFractionBase, (long)(m_Counter.ElapsedTime.TotalSeconds * 100.0));
				}
			}
		}
		return flag;
	}

	public string GetUniquePolicyParentUrl(string leafUrl, out string retentionPolicy)
	{
		string text = string.Empty;
		retentionPolicy = string.Empty;
		try
		{
			Uri uri = new Uri(leafUrl, UriKind.RelativeOrAbsolute);
			if (uri == null)
			{
				return string.Empty;
			}
		}
		catch (UriFormatException)
		{
			return string.Empty;
		}
		string empty = string.Empty;
		XmlNodeList xmlNodeList = RetentionSchedule.SelectNodes("RetentionItems/a", m_nsmgr);
		foreach (XmlNode item in xmlNodeList)
		{
			XmlAttribute xmlAttribute = item.Attributes["href"];
			if (!string.IsNullOrEmpty(xmlAttribute.Value))
			{
				empty = CommonUtilities.EnsureEndsWithPathSeparator(xmlAttribute.Value);
				if (leafUrl.StartsWith(empty, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(item.InnerXml) && (string.IsNullOrEmpty(text) || empty.StartsWith(CommonUtilities.EnsureEndsWithPathSeparator(text), StringComparison.OrdinalIgnoreCase)))
				{
					text = xmlAttribute.Value;
					retentionPolicy = item.InnerXml;
				}
			}
		}
		return text;
	}

	public void Update()
	{
		UpdateCore(bForcePolicyUpdate: false, bCreatePolicyFile: true);
	}

	internal void UpdateCore(bool bForcePolicyUpdate, bool bCreatePolicyFile)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		if (bForcePolicyUpdate || ListHasDirtyPolicy)
		{
			byte[] policyXmlAsByteArray = PolicyXmlAsByteArray;
			if (m_policyDataFile == null && bCreatePolicyFile)
			{
				SPFolder val = Utility.EnsureListSubFolder(m_list.RootFolder, "Forms");
				if (val == null)
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, PolicyResourceManager.GetString(PolicyResourceManager.Ids.LocationBasedPolicyInvalidList, CultureInfo.CurrentCulture), new object[1] { m_list.Title }));
				}
				SPFileCollectionAddParameters val2 = new SPFileCollectionAddParameters();
				using MemoryStream memoryStream = new MemoryStream(policyXmlAsByteArray);
				m_policyDataFile = val.Files.Add(SPResourcePath.FromDecodedUrl("RetentionPolicy.Xml"), (Stream)memoryStream, val2);
			}
			else
			{
				UpdateCurrentPolicyFile(policyXmlAsByteArray);
			}
		}
		if (m_listhasdirtysetting)
		{
			Expiration.Register(m_list);
		}
		if (ListHasDirtyPolicy != ListHasDirtyPolicySaved)
		{
			m_list.RootFolder.Properties[HasDirtyPolicyListProperty] = ListHasDirtyPolicy.ToString().ToUpperInvariant();
			m_listhasdirtysetting = true;
		}
		if (m_listhasdirtysetting)
		{
			m_list.RootFolder.Update();
			m_listhasdirtysetting = false;
		}
	}

	private void MergeAndUpdate(Hashtable nodeTable)
	{
		RefreshDataFile();
		XmlNodeList xmlNodeList = RetentionSchedule.SelectNodes("RetentionItems/a[@Dirty=\"processing\"]", m_nsmgr);
		if (xmlNodeList == null || xmlNodeList.Count <= 0)
		{
			return;
		}
		foreach (XmlNode item in xmlNodeList)
		{
			XmlAttribute xmlAttribute = item.Attributes["Dirty"];
			XmlAttribute xmlAttribute2 = item.Attributes["Dirty2"];
			string value = item.Attributes["href"].Value;
			if (nodeTable.ContainsKey(value))
			{
				switch (nodeTable[value] as string)
				{
				case "updated":
					if (xmlAttribute2 == null || string.IsNullOrEmpty(xmlAttribute2.Value))
					{
						xmlAttribute.Value = string.Empty;
						break;
					}
					xmlAttribute.Value = xmlAttribute2.Value;
					xmlAttribute2.Value = string.Empty;
					break;
				case "failed":
					if (xmlAttribute2 != null)
					{
						xmlAttribute2.Value = string.Empty;
					}
					xmlAttribute.Value = Utility.AttributeTrueValue;
					break;
				case "deleted":
					if (!string.IsNullOrEmpty(item.InnerXml) && xmlAttribute2 != null && CaseInsensitiveComparer.DefaultInvariant.Compare(xmlAttribute2.Value, bool.TrueString) == 0)
					{
						xmlAttribute2.Value = string.Empty;
						xmlAttribute.Value = Utility.AttributeTrueValue;
					}
					else
					{
						RetentionSchedule.DocumentElement.RemoveChild(item);
					}
					break;
				}
			}
			else
			{
				if (xmlAttribute2 != null)
				{
					xmlAttribute2.Value = string.Empty;
				}
				xmlAttribute.Value = Utility.AttributeTrueValue;
			}
		}
		XmlNodeList xmlNodeList2 = RetentionSchedule.SelectNodes("RetentionItems/a[@Dirty=\"true\"]", m_nsmgr);
		m_listhasdirtypolicy = xmlNodeList2 != null && xmlNodeList2.Count > 0;
		UpdateCore(bForcePolicyUpdate: true, bCreatePolicyFile: false);
	}

	private void UpdateCurrentPolicyFile(byte[] policyXml)
	{
		if (m_policyDataFile != null && policyXml != null)
		{
			m_policyDataFile.SaveBinary(policyXml);
		}
	}

	internal string GetScheduleFormula(string folderUrl)
	{
		string result = string.Empty;
		XmlNode xmlNode = m_retnschedule.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "RetentionItems/a[@href=\"{0}\"]", new object[1] { folderUrl }), m_nsmgr);
		if (xmlNode != null)
		{
			XmlNode xmlNode2 = xmlNode.SelectSingleNode("data/formula", m_nsmgr);
			if (xmlNode2 != null)
			{
				result = xmlNode2.OuterXml;
			}
		}
		return result;
	}

	internal string GetScheduleDescription(SPResourcePath folderPath)
	{
		return GetScheduleDescription(SPResourcePath.GetDecodedUrlOrDefault(folderPath));
	}

	internal string GetScheduleDescription(string folderUrl)
	{
		if (string.IsNullOrEmpty(folderUrl))
		{
			if (m_list == null)
			{
				return string.Empty;
			}
			folderUrl = SPResourcePath.GetDecodedUrlOrDefault(m_list.RootFolder.ServerRelativePath);
		}
		string result = string.Empty;
		XmlNode xmlNode = RetentionSchedule.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "RetentionItems/a[@href=\"{0}\"]", new object[1] { folderUrl }), m_nsmgr);
		if (xmlNode != null && xmlNode.Attributes != null)
		{
			XmlAttribute xmlAttribute = xmlNode.Attributes["Desc"];
			if (xmlAttribute != null)
			{
				result = xmlAttribute.Value;
			}
		}
		return result;
	}

	internal static string GetRetentionPolicyConfigPage(SPList list)
	{
		if (list == null)
		{
			return string.Empty;
		}
		return SPUtility.GetWebLayoutsFolder(list.ParentWeb) + "expirationconfig.aspx?List=" + list.ID.ToString();
	}

	internal static string GetRetentionPolicyConfigPage(SPFolder folder)
	{
		try
		{
			if (folder == null || folder.Item == null)
			{
				return string.Empty;
			}
			string retentionPolicyConfigPage = GetRetentionPolicyConfigPage(folder.Item.ParentList);
			if (!string.IsNullOrEmpty(retentionPolicyConfigPage))
			{
				return retentionPolicyConfigPage + "&ID=" + ((SPItem)folder.Item).ID.ToString(CultureInfo.InvariantCulture);
			}
		}
		catch (SPException)
		{
			ULS.SendTraceTag(1986815089u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "{0}", "Don't know how to form expiration config page url for non-folder");
		}
		return string.Empty;
	}

	internal static bool ExemptFromPolicy(string expirationItemPolicy, ScheduleType sType)
	{
		if (string.IsNullOrEmpty(expirationItemPolicy))
		{
			return false;
		}
		string scheduleXml = Expiration.GetScheduleXml(expirationItemPolicy, sType);
		return ExemptFromPolicy(scheduleXml);
	}

	internal static bool ExemptFromPolicy(string expirationItemPolicy)
	{
		if (string.IsNullOrEmpty(expirationItemPolicy))
		{
			return false;
		}
		return expirationItemPolicy.Equals(PolicyTrumpSchedule);
	}

	internal static PolicyItem CreatePolicyItemForSchemaXml(string retentionXml, string folderUrl)
	{
		if (string.IsNullOrEmpty(retentionXml))
		{
			return null;
		}
		string strXml = "<p:Policy xmlns:p='office.server.policy' id='' local='true' />";
		XmlDocument xmlDocument = new XmlDocument();
		Microsoft.Office.DocumentManagement.CommonUtility.LoadXmlString(xmlDocument, strXml);
		XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, "p", "PolicyItems", "office.server.policy");
		xmlDocument.DocumentElement.AppendChild(xmlNode);
		XmlNode xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, "p", "PolicyItem", "office.server.policy");
		xmlNode.AppendChild(xmlNode2);
		XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("featureId");
		xmlNode2.Attributes.Append(xmlAttribute);
		xmlAttribute.Value = Expiration.PolicyId;
		XmlAttribute xmlAttribute2 = xmlDocument.CreateAttribute("staticId");
		xmlNode2.Attributes.Append(xmlAttribute2);
		xmlAttribute2.Value = folderUrl;
		XmlNode xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Element, "p", "Name", "office.server.policy");
		xmlNode2.AppendChild(xmlNode3);
		xmlNode3.InnerText = string.Empty;
		xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Element, "p", "Description", "office.server.policy");
		xmlNode2.AppendChild(xmlNode3);
		xmlNode3.InnerText = string.Empty;
		xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Element, "p", "CustomData", "office.server.policy");
		xmlNode2.AppendChild(xmlNode3);
		xmlNode3.InnerXml = retentionXml;
		return new PolicyItem(null, xmlNode2);
	}
}
