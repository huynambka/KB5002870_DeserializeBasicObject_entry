using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.PolicyFeatures;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.InformationPolicy;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PolicyItem
{
	private const string attrUniqueIdKey = "UniqueId";

	private const string noneRetentionPolicyStartIdName = "NoneRetentionPolicyStartId";

	private const int maxLoopSize = 200;

	private XmlNode m_xmlItem;

	private Policy m_container;

	public string Id => m_xmlItem.Attributes["featureId"].Value;

	public bool BlockPreview
	{
		get
		{
			XmlAttribute xmlAttribute = m_xmlItem.Attributes["BlockPreview"];
			if (xmlAttribute == null)
			{
				return false;
			}
			return bool.Parse(xmlAttribute.Value);
		}
		set
		{
			XmlAttribute xmlAttribute = m_xmlItem.Attributes["BlockPreview"];
			if (xmlAttribute == null)
			{
				xmlAttribute = m_xmlItem.OwnerDocument.CreateAttribute("BlockPreview");
				m_xmlItem.Attributes.Append(xmlAttribute);
			}
			xmlAttribute.Value = (value ? Utility.AttributeTrueValue : Utility.AttributeFalseValue);
			m_container.Update();
		}
	}

	public string Name
	{
		get
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(m_xmlItem.OwnerDocument.NameTable);
			xmlNamespaceManager.AddNamespace("p", "office.server.policy");
			return m_xmlItem.SelectSingleNode("descendant::p:Name", xmlNamespaceManager).InnerText;
		}
	}

	public string Statement
	{
		get
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(m_xmlItem.OwnerDocument.NameTable);
			xmlNamespaceManager.AddNamespace("p", "office.server.policy");
			XmlNode xmlNode = m_xmlItem.SelectSingleNode("descendant::p:Statement", xmlNamespaceManager);
			if (xmlNode == null)
			{
				return "";
			}
			return xmlNode.InnerText;
		}
	}

	public string Description
	{
		get
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(m_xmlItem.OwnerDocument.NameTable);
			xmlNamespaceManager.AddNamespace("p", "office.server.policy");
			XmlNode xmlNode = m_xmlItem.SelectSingleNode("descendant::p:Description", xmlNamespaceManager);
			if (xmlNode == null)
			{
				return "";
			}
			return xmlNode.InnerText;
		}
	}

	public string CustomData
	{
		get
		{
			XmlNode customDataNode = GetCustomDataNode(fEnsure: false);
			return ResetCustomDataNodeNamespace(customDataNode);
		}
		set
		{
			XmlNode customDataNode = GetCustomDataNode(fEnsure: true);
			customDataNode.InnerXml = (string.IsNullOrEmpty(value) ? string.Empty : value);
		}
	}

	internal string StaticId
	{
		get
		{
			string result = string.Empty;
			XmlAttribute xmlAttribute = m_xmlItem.Attributes["staticId"];
			if (xmlAttribute != null)
			{
				result = xmlAttribute.Value;
			}
			return result;
		}
	}

	internal PolicyItem(Policy parentPolicy, XmlNode xmlPolicyItem)
	{
		m_xmlItem = xmlPolicyItem;
		m_container = parentPolicy;
	}

	internal XmlNode GetCustomDataNode(bool fEnsure)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(m_xmlItem.OwnerDocument.NameTable);
		xmlNamespaceManager.AddNamespace("p", "office.server.policy");
		XmlNode xmlNode = m_xmlItem.SelectSingleNode("descendant::p:CustomData", xmlNamespaceManager);
		if (xmlNode == null && fEnsure)
		{
			xmlNode = m_xmlItem.OwnerDocument.CreateNode(XmlNodeType.Element, "p", "CustomData", "office.server.policy");
			m_xmlItem.AppendChild(xmlNode);
		}
		return xmlNode;
	}

	private static string ResetCustomDataNodeNamespace(XmlNode node)
	{
		if (node == null)
		{
			return null;
		}
		string text = node.InnerXml;
		if (!string.IsNullOrEmpty(text))
		{
			text = text.Replace(" xmlns=\"office.server.policy\"", null);
		}
		return text;
	}

	public void Update()
	{
		Update(DirtyItemOp.Change);
	}

	internal void Update(DirtyItemOp op)
	{
		UpdateGuid();
		if (m_container.m_ct != null)
		{
			PolicyFeature feature;
			IPolicyFeature policyFeatureImplementation = PolicyFeature.GetPolicyFeatureImplementation(Id, out feature);
			policyFeatureImplementation.OnCustomDataChange(this, m_container.m_ct);
		}
		m_container.Update();
		DirtyThisPolicy(op, skipOnConflict: false);
	}

	internal void DirtyThisPolicy(DirtyItemOp op, bool skipOnConflict)
	{
		PolicyDirtyItemCollection policyDirtyItemCollection = new PolicyDirtyItemCollection(m_container);
		policyDirtyItemCollection.Init(bCreateIfEmpty: true);
		DirtyPolicyItem(Id, policyDirtyItemCollection, op, skipOnConflict);
	}

	internal static void DirtyPolicyItem(string policyItemId, PolicyDirtyItemCollection dirtyCol, DirtyItemOp op, bool skipOnConflict)
	{
		if (skipOnConflict)
		{
			DirtyItemOp dirtyItemOp = dirtyCol[policyItemId];
			if (dirtyItemOp != DirtyItemOp.None && dirtyItemOp != op)
			{
				return;
			}
		}
		dirtyCol.AddItem(policyItemId, op);
		dirtyCol.Update();
	}

	internal bool ProcessChanges(bool bOnDelete, int pmh, SPExecutionTimeCounter executionCounter)
	{
		PolicyFeature feature = null;
		IPolicyFeature policyFeature = null;
		try
		{
			policyFeature = PolicyFeature.GetPolicyFeatureImplementation(Id, out feature);
			if (m_container.m_ct != null && !Policy.InheritsPolicy(m_container.m_ct))
			{
				policyFeature.Register(m_container.m_ct);
			}
		}
		catch (Exception ex)
		{
			ULSEvent.eventDlcPolFeatureClassNA_ss.Send(Id, ex.ToString());
			return false;
		}
		if (m_container.m_ct == null)
		{
			ProcessChangesForGlobalPolicy(bOnDelete);
		}
		else
		{
			if (m_container.m_ct.ParentList != null)
			{
				return ProcessChangesForListCT(policyFeature, bOnDelete, pmh, executionCounter);
			}
			ProcessChangesForWebCT(bOnDelete);
		}
		return true;
	}

	private void ProcessChangesForGlobalPolicy(bool bOnDelete)
	{
		if (m_container.m_ct != null)
		{
			return;
		}
		ContentIterator ci = new ContentIterator();
		ci.ProcessSite(m_container.Site, delegate(SPWeb web)
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Expected O, but got Unknown
			ULS.SendTraceTag(1633775669u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Processing global policy updates for policy feature {0} on web {1}.", Id, web.Url);
			foreach (SPContentType item in (SPBaseCollection)web.ContentTypes)
			{
				SPContentType val = item;
				if (!Policy.InheritsPolicy(val))
				{
					Policy policy = Policy.GetPolicy(val, overwriteStaleSiteCollectionPolicy: false);
					if (policy != null && !policy.IsLocal && policy.Id == m_container.Id)
					{
						ULS.SendTraceTag(1633775670u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Pushing down global policy dirty state for policy feature {0} to content type {1} on web {2}.", Id, val.Name, web.Url);
						ProcessGlobalPolicyChange(policy, bOnDelete);
					}
				}
			}
			ci.ProcessLists(web.Lists, delegate(SPList list)
			{
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Expected O, but got Unknown
				foreach (SPContentType item2 in (SPBaseCollection)list.ContentTypes)
				{
					SPContentType val2 = item2;
					if (!Policy.InheritsPolicy(val2))
					{
						Policy policy2 = Policy.GetPolicy(val2, overwriteStaleSiteCollectionPolicy: false);
						if (policy2 != null && !policy2.IsLocal && policy2.Id == m_container.Id)
						{
							ULS.SendTraceTag(1633775671u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Pushing down global policy dirty state for policy feature {0} to content type {1} on list {2} on web {3}.", Id, val2.Name, list.Title, web.Url);
							ProcessGlobalPolicyChange(policy2, bOnDelete);
						}
					}
				}
			}, delegate(SPList list, Exception e)
			{
				ULSEvent.eventDlcPolUpdProcessingFailedItemList_ssss.Send(web.Url, Id, list.Title, e.ToString());
				return false;
			});
		}, delegate(SPWeb web, Exception e)
		{
			ULSEvent.eventDlcPolUpdProcessingFailedItem_sss.Send(web.Url, Id, e.ToString());
			return false;
		});
	}

	private void ProcessChangesForWebCT(bool bOnDelete)
	{
		if (m_container.m_ct != null && m_container.m_ct.ParentList == null)
		{
			PushDownPolicyChanges(m_container.m_ct, Id, bOnDelete);
		}
	}

	internal static void PushDownPolicyChanges(SPContentType parentCT, string policyItemId, bool bOnDelete)
	{
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		if (parentCT == null)
		{
			throw new ArgumentNullException("parentCT");
		}
		IList<SPContentTypeUsage> usages = SPContentTypeUsage.GetUsages(parentCT);
		SortedList<string, List<SPContentTypeUsage>> sortedList = new SortedList<string, List<SPContentTypeUsage>>(usages.Count);
		List<SPContentTypeUsage> list = null;
		foreach (SPContentTypeUsage item in usages)
		{
			if (item.IsUrlToList)
			{
				if (!sortedList.ContainsKey(item.Url))
				{
					list = new List<SPContentTypeUsage>(usages.Count);
					list.Add(item);
					sortedList.Add(item.Url, list);
				}
				else
				{
					list = sortedList[item.Url];
					list.Add(item);
				}
			}
		}
		SPWeb val = null;
		string serverRelativeUrl = parentCT.ParentWeb.ServerRelativeUrl;
		bool flag = false;
		bool flag2 = false;
		foreach (string key in sortedList.Keys)
		{
			list = sortedList[key];
			try
			{
				flag2 = false;
				string text = CommonUtilities.EnsureUrlStartsWithSlash(key.Substring(0, key.LastIndexOf('/')));
				if (val == null || string.Compare(val.ServerRelativeUrl, text, StringComparison.OrdinalIgnoreCase) != 0)
				{
					if (val != null && !flag)
					{
						val.Close();
					}
					flag = string.Compare(serverRelativeUrl, text, StringComparison.OrdinalIgnoreCase) == 0;
					val = (flag ? parentCT.ParentWeb : parentCT.ParentWeb.Site.OpenWeb(key, false));
					if (val == null)
					{
						ULS.SendTraceTag(1630828650u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Update Timer Job: There is no web called {0}. Skipping usage list {1} for content type {2}", text, key, parentCT.Name);
					}
				}
				SPWeb parentWeb = parentCT.ParentWeb;
				SPList val2 = null;
				try
				{
					val2 = val.GetList(key);
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(1630828651u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Update Timer Job: There is no list called {0} in site {1}. Skipping usage list {0} for content type {2}", key, text, parentCT.Name);
					throw;
				}
				foreach (SPContentTypeUsage item2 in list)
				{
					SPContentType val3 = val2.ContentTypes[item2.Id];
					Policy policy = Policy.GetPolicy(val3, overwriteStaleSiteCollectionPolicy: false);
					if (policy != null)
					{
						ULS.SendTraceTag(1633775672u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Pushing down policy dirty state for policy feature {0} from web content type {1} to list {2} on web {3}.", policyItemId, val3.Name, val2.Title, parentWeb.Url);
						PolicyItem policyItem = policy.Items[policyItemId];
						if (policyItem != null)
						{
							policyItem.DirtyThisPolicy(bOnDelete ? DirtyItemOp.Delete : DirtyItemOp.Change, bOnDelete);
						}
						else if (bOnDelete)
						{
							PolicyDirtyItemCollection policyDirtyItemCollection = new PolicyDirtyItemCollection(policy);
							policyDirtyItemCollection.Init(bCreateIfEmpty: true);
							DirtyPolicyItem(policyItemId, policyDirtyItemCollection, DirtyItemOp.Delete, skipOnConflict: true);
						}
					}
				}
				flag2 = true;
			}
			finally
			{
				if (!flag2)
				{
					ULS.SendTraceTag(1630828652u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Update Timer Job: Usage list {0} could not be updated for changes in content type {1}", key, parentCT.Name);
					if (val != null && !flag)
					{
						val.Close();
						val = null;
					}
				}
			}
		}
	}

	private bool ProcessChangesForListCT(IPolicyFeature policyFeature, bool bOnDelete, int pmh, SPExecutionTimeCounter executionCounter)
	{
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Expected O, but got Unknown
		SPContentType ct = m_container.m_ct;
		SPWeb web = ct.ParentWeb;
		SPList list = ct.ParentList;
		if (Id == Expiration.PolicyId)
		{
			ListPolicySettings listPolicySettings = new ListPolicySettings(list);
			if (ListPolicySettings.IsListPolicyFeatureEnabled(m_container.Site) && listPolicySettings.UseListPolicy)
			{
				ULS.SendTraceTag(1633775673u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Skipping processing for dirty retention policy on content type {0} because the list {1} on web {2} is deferring to location.", ct.Name, list.Title, web.Url);
				return true;
			}
		}
		ULS.SendTraceTag(1633775920u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Processing update for policy feature {0} from list content type {1} on list {2} on web {3}.", Id, ct.Name, list.Title, web.Url);
		ContentIterator.EnsureContentTypeIndexed(list);
		bool bSuccess = true;
		uint totalItemCount = 0u;
		if (SPComplianceUtility.IsCleanUpExpiredItemsFlightEnabled(list.ParentWeb.Site) && string.Compare(ct.Name, "Document", StringComparison.OrdinalIgnoreCase) == 0)
		{
			ContentIterator cleanUpContentIterator = new ContentIterator();
			string listRootFolderProperty = SPComplianceUtility.GetListRootFolderProperty(list, "NoneRetentionPolicyStartId");
			int result = 0;
			if (listRootFolderProperty != null && int.TryParse(listRootFolderProperty, out result))
			{
				ULS.SendTraceTag(25449795u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Processing update starting from ID {0} on list {1} on web {2}.", result, list.Title, web.Url);
			}
			else
			{
				ULS.SendTraceTag(25449796u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Processing update starting from beginning on list {0} on web {1}.", list.Title, web.Url);
				result = 0;
			}
			string query = "<Where><Geq><FieldRef Name='ID' /><Value Type='Integer'>" + result + "</Value></Geq></Where><OrderBy Override='TRUE'><FieldRef Name='ID' /></OrderBy>";
			SPQuery val = new SPQuery();
			val.RowLimit = 5000u;
			val.Query = query;
			val.ViewAttributes = "Scope=\"Recursive\"";
			int num = 0;
			string text = "Whole list is not done yet. Will keep processing in next run";
			int currentItemId = -1;
			do
			{
				bool isItemProcessed = false;
				SPListItemCollection items = list.GetItems(val);
				cleanUpContentIterator.ProcessItems(items, fIncludeFolderItems: true, delegate(SPListItem listItem)
				{
					currentItemId = ((SPItem)listItem).ID;
					if (bOnDelete)
					{
						isItemProcessed = policyFeature.ProcessListItemOnRemove(m_container.Site, listItem);
					}
					else
					{
						isItemProcessed = policyFeature.ProcessListItem(m_container.Site, this, listItem);
					}
					if (!isItemProcessed)
					{
						ULS.SendTraceTag(21858200u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "PolicyItem CI cancelled when processing update (under cleanUpExipredItems) for policy feature {0} for item {1} because policy feature process failed.", Id, listItem.Url);
						cleanUpContentIterator.Cancel = true;
						bSuccess = false;
					}
					else
					{
						ULS.PerfmonInstanceIncrement(pmh, PCID.DlcRecordsProcessed_Total, 1L);
						if (executionCounter != null)
						{
							ULS.PerfmonInstanceIncrement(pmh, PCID.DlcRecordsProcessed_RawFraction, 1L);
							ULS.PerfmonInstanceSet(pmh, PCID.DlcRecordsProcessed_RawFractionBase, (long)(executionCounter.ElapsedTime.TotalSeconds * 100.0));
						}
						totalItemCount++;
					}
				}, null);
				val.ListItemCollectionPosition = items.ListItemCollectionPosition;
				num++;
				try
				{
					if (val.ListItemCollectionPosition == null)
					{
						text = "Whole list is finished!";
						SPComplianceUtility.SetListRootFolderProperty(list, "NoneRetentionPolicyStartId", "0");
					}
					else
					{
						bSuccess = false;
						int num2 = currentItemId + 1;
						SPComplianceUtility.SetListRootFolderProperty(list, "NoneRetentionPolicyStartId", num2.ToString());
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(25449797u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Failed to update noneRetentionPolicyStartId, will not throw exception here. Exception: {0}", ex.Message);
				}
			}
			while (val.ListItemCollectionPosition != null && num < 200);
			ULS.SendTraceTag(21858201u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Stamp expiration date by paging on web {0}. Total items processed: {1}. {2}", list.ParentWeb.Url, totalItemCount, text);
			return bSuccess;
		}
		string strQuery = ContentIterator.ItemsOfContentTypeQuery(ct.Name);
		ContentIterator ci = new ContentIterator();
		ci.ProcessListItems(list, strQuery, fRecursive: true, delegate(SPListItemCollection val2)
		{
			ULS.SendTraceTag(20046416u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Processing update for policy feature {0} from list content type {1} on list {2} on web {3}. Total items {4}.", Id, ct.Name, list.Title, web.Url, (val2 != null) ? ((SPBaseCollection)val2).Count : 0);
			ci.ProcessItems(val2, fIncludeFolderItems: true, delegate(SPListItem listItem)
			{
				bool flag = false;
				ULS.SendTraceTag(1633775921u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Processing update for policy feature {0} for item {1}.", Id, listItem.Url);
				if (!((!bOnDelete) ? policyFeature.ProcessListItem(m_container.Site, this, listItem) : policyFeature.ProcessListItemOnRemove(m_container.Site, listItem)))
				{
					ULS.SendTraceTag(1718235445u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "PolicyItem CI cancelled when processing update for policy feature {0} for item {1} because policy feature process failed.", Id, listItem.Url);
					ci.Cancel = true;
					bSuccess = false;
				}
				else
				{
					ULS.PerfmonInstanceIncrement(pmh, PCID.DlcRecordsProcessed_Total, 1L);
					if (executionCounter != null)
					{
						ULS.PerfmonInstanceIncrement(pmh, PCID.DlcRecordsProcessed_RawFraction, 1L);
						ULS.PerfmonInstanceSet(pmh, PCID.DlcRecordsProcessed_RawFractionBase, (long)(executionCounter.ElapsedTime.TotalSeconds * 100.0));
					}
					totalItemCount++;
				}
			}, delegate(SPListItem listItem, Exception e)
			{
				ULS.SendTraceTag(20046417u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Error occurred while processing update for policy feature {0} for item {1}. Exception: {2}", Id, listItem.Url, e.ToString());
				bSuccess = false;
				return false;
			});
		}, delegate(SPListItemCollection val2, Exception e)
		{
			ULS.SendTraceTag(20046418u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Error occurred while processing update for policy feature {0} from list content type {1} on list {2} on web {3}. Items processed: {4}. Exception: {5}", Id, ct.Name, list.Title, web.Url, totalItemCount, e.ToString());
			bSuccess = false;
			return false;
		});
		return bSuccess;
	}

	private void ProcessGlobalPolicyChange(Policy localPolicy, bool bDeleted)
	{
		if (localPolicy != null)
		{
			PolicyItem policyItem = localPolicy.Items[Id];
			if (policyItem == null)
			{
				localPolicy.Items.Add(Id, CustomData);
			}
			else if (bDeleted)
			{
				localPolicy.Items.Delete(Id);
			}
			else if (policyItem.CustomData != CustomData)
			{
				policyItem.CustomData = CustomData;
				policyItem.Update();
			}
		}
	}

	private void UpdateGuid()
	{
		string value = Guid.NewGuid().ToString();
		XmlAttribute xmlAttribute = m_xmlItem.Attributes["UniqueId"];
		if (xmlAttribute == null)
		{
			xmlAttribute = m_xmlItem.OwnerDocument.CreateAttribute("UniqueId");
			m_xmlItem.Attributes.Append(xmlAttribute);
		}
		xmlAttribute.Value = value;
	}
}
