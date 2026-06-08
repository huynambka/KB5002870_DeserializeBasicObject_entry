using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.RecordsManagement.Holds;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.PolicyFeatures;
using Microsoft.Office.RecordsManagement.Preservation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.Utilities.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.InformationPolicy;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class Policy : IDisposable
{
	private const string s_strPolicyEventReceiverName = "ProtectInternalFields";

	private const string strPolicyEventData = "<data ContentTypeId='{0}' ContentTypeName='{1}'>{2}</data>";

	internal const string strPolicyTemplateEventData = "<data>{0}</data>";

	internal const string s_strWebHasPolicy = "dlc_webHasPolicy";

	internal const string s_strSiteHasPolicy = "dlc_siteHasPolicy";

	internal XmlDocument m_xmlPolicy;

	private XmlNamespaceManager m_nsmgr;

	private SPSite m_site;

	internal SPContentType m_ct;

	private SPFile m_file;

	private PolicyItemCollection m_items;

	public static string ExemptFieldInternalName => "_dlc_Exempt";

	internal SPSite Site => m_site;

	private XmlNamespaceManager NamespaceManager
	{
		get
		{
			if (m_nsmgr == null)
			{
				m_nsmgr = new XmlNamespaceManager(m_xmlPolicy.NameTable);
				m_nsmgr.AddNamespace("p", "office.server.policy");
			}
			return m_nsmgr;
		}
	}

	public string Id => m_xmlPolicy.SelectSingleNode("p:Policy", NamespaceManager).Attributes["id"].Value;

	public bool BlockPreview
	{
		get
		{
			XmlNode xmlNode = m_xmlPolicy.SelectSingleNode("descendant::p:PolicyItem[@BlockPreview='true']", NamespaceManager);
			if (xmlNode != null)
			{
				return true;
			}
			return false;
		}
	}

	public bool IsLocal
	{
		get
		{
			XmlAttribute xmlAttribute = m_xmlPolicy.SelectSingleNode("p:Policy", NamespaceManager).Attributes["local"];
			if (xmlAttribute != null)
			{
				return bool.Parse(xmlAttribute.Value);
			}
			return true;
		}
	}

	public string Name
	{
		get
		{
			return m_xmlPolicy.SelectSingleNode("descendant::p:Name", NamespaceManager)?.InnerText;
		}
		set
		{
			XmlNode xmlNode = m_xmlPolicy.SelectSingleNode("descendant::p:Name", NamespaceManager);
			if (xmlNode == null)
			{
				xmlNode = m_xmlPolicy.CreateNode(XmlNodeType.Element, "p", "Name", "office.server.policy");
				m_xmlPolicy.DocumentElement.AppendChild(xmlNode);
			}
			xmlNode.InnerText = (string.IsNullOrEmpty(value) ? "" : value);
		}
	}

	public string Statement
	{
		get
		{
			return m_xmlPolicy.SelectSingleNode("descendant::p:Statement", NamespaceManager)?.InnerText;
		}
		set
		{
			XmlNode xmlNode = m_xmlPolicy.SelectSingleNode("descendant::p:Statement", NamespaceManager);
			if (xmlNode == null)
			{
				xmlNode = m_xmlPolicy.CreateNode(XmlNodeType.Element, "p", "Statement", "office.server.policy");
				m_xmlPolicy.DocumentElement.AppendChild(xmlNode);
			}
			xmlNode.InnerText = (string.IsNullOrEmpty(value) ? "" : value);
		}
	}

	public string Description
	{
		get
		{
			return m_xmlPolicy.SelectSingleNode("descendant::p:Description", NamespaceManager)?.InnerText;
		}
		set
		{
			XmlNode xmlNode = m_xmlPolicy.SelectSingleNode("descendant::p:Description", NamespaceManager);
			if (xmlNode == null)
			{
				xmlNode = m_xmlPolicy.CreateNode(XmlNodeType.Element, "p", "Description", "office.server.policy");
				m_xmlPolicy.DocumentElement.AppendChild(xmlNode);
			}
			xmlNode.InnerText = (string.IsNullOrEmpty(value) ? "" : value);
		}
	}

	public PolicyItemCollection Items
	{
		get
		{
			if (m_items == null)
			{
				m_items = new PolicyItemCollection(this);
			}
			return m_items;
		}
	}

	public string ModifiedBy
	{
		get
		{
			SPUser fileModifiedBy = Utility.GetFileModifiedBy(m_file);
			if (fileModifiedBy == null)
			{
				return string.Empty;
			}
			return ((SPPrincipal)fileModifiedBy).Name;
		}
	}

	public DateTime ModifiedDate => m_file.TimeLastModified;

	public void Dispose()
	{
	}

	private static string GetContentTypePolicyXml(SPContentType ct)
	{
		if (ct == null)
		{
			return null;
		}
		return ct.XmlDocuments["office.server.policy"];
	}

	public static Policy GetPolicy(SPContentType ct)
	{
		return GetPolicy(ct, overwriteStaleSiteCollectionPolicy: true);
	}

	internal static Policy GetPolicy(SPContentType ct, bool overwriteStaleSiteCollectionPolicy)
	{
		string contentTypePolicyXml = GetContentTypePolicyXml(ct);
		if (string.IsNullOrEmpty(contentTypePolicyXml))
		{
			return null;
		}
		SPSite site = ct.ParentWeb.Site;
		Policy policy = new Policy(site, contentTypePolicyXml, ct);
		if (overwriteStaleSiteCollectionPolicy && !policy.IsLocal && SecurityUtilities.DoesUserHaveAccessToRootwebProperties(site))
		{
			Policy siteCollectionPolicy = GetSiteCollectionPolicy(site, policy.Id);
			if (siteCollectionPolicy == null)
			{
				return null;
			}
		}
		return policy;
	}

	internal static Policy GetSiteCollectionPolicy(SPSite site, string policyId)
	{
		PolicyCatalog policyCatalog = new PolicyCatalog(site);
		PolicyCollection policyList = policyCatalog.PolicyList;
		foreach (Policy item in policyList)
		{
			if (item.Id == policyId)
			{
				return item;
			}
		}
		return null;
	}

	public static bool InheritsPolicy(SPContentType ct)
	{
		return InheritsPolicy(ct, overwriteStaleSiteCollectionPolicy: true);
	}

	internal static bool InheritsPolicy(SPContentType ct, bool overwriteStaleSiteCollectionPolicy)
	{
		Policy parentPolicy;
		return InheritsPolicy(ct, out parentPolicy, overwriteStaleSiteCollectionPolicy);
	}

	internal static bool InheritsPolicy(SPContentType ct, out Policy parentPolicy)
	{
		return InheritsPolicy(ct, out parentPolicy, overwriteStaleSiteCollectionPolicy: true);
	}

	internal static bool InheritsPolicy(SPContentType ct, out Policy parentPolicy, bool overwriteStaleSiteCollectionPolicy)
	{
		parentPolicy = null;
		if (ct == null)
		{
			return false;
		}
		SPContentType val = null;
		val = ct.Parent;
		while (val != null && (val.Sealed || val.ReadOnly) && parentPolicy == null && val != val.Parent)
		{
			parentPolicy = GetPolicy(val, overwriteStaleSiteCollectionPolicy);
			val = val.Parent;
		}
		if (parentPolicy == null)
		{
			parentPolicy = GetPolicy(val, overwriteStaleSiteCollectionPolicy);
		}
		return parentPolicy != null;
	}

	internal static SPContentType FindPolicyParent(SPContentType ct)
	{
		SPContentType val = ct;
		Policy parentPolicy;
		while (InheritsPolicy(val, out parentPolicy))
		{
			val = parentPolicy.m_ct;
		}
		return val;
	}

	public static bool CanHavePolicy(SPContentType ct)
	{
		if (ct == null)
		{
			throw new ArgumentNullException("ct");
		}
		return true;
	}

	public static void CreatePolicy(SPContentType ct, Policy globalPolicy)
	{
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		if (ct == null)
		{
			throw new ArgumentNullException("ct");
		}
		if (!CanHavePolicy(ct))
		{
			throw new InvalidOperationException(Utility.GetResourceString(PolicyResourceManager.Ids.NoPolicyOnThisCT));
		}
		if (GetPolicy(ct) != null)
		{
			throw new InvalidOperationException(Utility.GetResourceString(PolicyResourceManager.Ids.NoNewPolicyOnCTWithPolicy));
		}
		string text = ((globalPolicy == null) ? "" : globalPolicy.Id);
		string text2 = "<p:Policy xmlns:p='office.server.policy' id='" + text + "'" + ((globalPolicy == null) ? " local='true'" : " local='false'") + " />";
		using Policy policy = new Policy(ct.ParentWeb.Site, text2, ct);
		if (globalPolicy == null)
		{
			policy.Name = ct.Name;
			policy.Description = string.Empty;
			policy.Statement = string.Empty;
			policy.Update();
		}
		else
		{
			policy.Name = globalPolicy.Name;
			policy.Description = globalPolicy.Description;
			policy.Statement = globalPolicy.Statement;
			policy.Update();
			foreach (PolicyItem item in globalPolicy.Items)
			{
				policy.Items.Add(item.Id, item.CustomData);
			}
		}
		if (EnsurePolicyFields(ct))
		{
			UpdateContentTypeForPolicy(ct);
		}
		MarkAsHavingPolicy(ct);
		if (ct.ParentList == null)
		{
			Utility.WriteAuditEventUnlimitedData(ct.ParentWeb.Audit, PolicyResourceManager.Ids.AuditEvent_PolicyCreated, PolicyResourceManager.Ids.AuditSource_Policy, string.Format(CultureInfo.InvariantCulture, "<data ContentTypeId='{0}' ContentTypeName='{1}'>{2}</data>", new object[3] { ct.Id, ct.Name, text2 }));
		}
		else
		{
			Utility.WriteAuditEventUnlimitedData(ct.ParentList.Audit, PolicyResourceManager.Ids.AuditEvent_PolicyCreated, PolicyResourceManager.Ids.AuditSource_Policy, string.Format(CultureInfo.InvariantCulture, "<data ContentTypeId='{0}' ContentTypeName='{1}'>{2}</data>", new object[3] { ct.Id, ct.Name, text2 }));
		}
	}

	public static void DeletePolicy(SPContentType ct)
	{
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		if (ct == null)
		{
			throw new ArgumentException();
		}
		Policy policy = GetPolicy(ct, overwriteStaleSiteCollectionPolicy: false);
		if (policy == null)
		{
			throw new InvalidOperationException("Object does not have a policy.");
		}
		int count = policy.Items.Count;
		for (int num = count - 1; num >= 0; num--)
		{
			policy.Items.Delete(policy.Items[num].Id);
		}
		ct.FieldLinks.Delete(FieldId.ExemptFromPolicy);
		ct.XmlDocuments.Delete("office.server.policy");
		UpdateContentTypeForPolicy(ct);
		if (ct.ParentList == null)
		{
			Utility.WriteAuditEventUnlimitedData(ct.ParentWeb.Audit, PolicyResourceManager.Ids.AuditEvent_PolicyDeleted, PolicyResourceManager.Ids.AuditSource_Policy, string.Format(CultureInfo.InvariantCulture, "<data ContentTypeId='{0}' ContentTypeName='{1}'>{2}</data>", new object[3]
			{
				ct.Id,
				ct.Name,
				policy.m_xmlPolicy.OuterXml
			}));
		}
		else
		{
			Utility.WriteAuditEventUnlimitedData(ct.ParentList.Audit, PolicyResourceManager.Ids.AuditEvent_PolicyDeleted, PolicyResourceManager.Ids.AuditSource_Policy, string.Format(CultureInfo.InvariantCulture, "<data ContentTypeId='{0}' ContentTypeName='{1}'>{2}</data>", new object[3]
			{
				ct.Id,
				ct.Name,
				policy.m_xmlPolicy.OuterXml
			}));
		}
	}

	internal Policy(SPSite site, string strXmlPolicy, SPContentType ct)
	{
		LoadFromXml(strXmlPolicy);
		m_site = site;
		m_ct = ct;
	}

	internal Policy(SPSite site, SPFile tempStorage, SPContentType ct)
	{
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		string strXmlPolicy = uTF8Encoding.GetString(tempStorage.OpenBinary());
		LoadFromXml(strXmlPolicy);
		m_file = tempStorage;
		m_site = site;
		m_ct = ct;
	}

	private void LoadFromXml(string strXmlPolicy)
	{
		m_xmlPolicy = new XmlDocument();
		Microsoft.Office.DocumentManagement.CommonUtility.LoadXmlString(m_xmlPolicy, strXmlPolicy);
		if (!string.Equals(m_xmlPolicy.DocumentElement.NamespaceURI, "office.server.policy", StringComparison.Ordinal) && string.IsNullOrEmpty(m_xmlPolicy.DocumentElement.Prefix))
		{
			m_xmlPolicy.DocumentElement.SetAttribute("xmlns", "office.server.policy");
			Microsoft.Office.DocumentManagement.CommonUtility.LoadXmlString(m_xmlPolicy, m_xmlPolicy.OuterXml);
		}
	}

	internal void SetLocal(bool bLocal)
	{
		XmlAttribute xmlAttribute = m_xmlPolicy.SelectSingleNode("p:Policy", NamespaceManager).Attributes["local"];
		if (xmlAttribute == null)
		{
			xmlAttribute = m_xmlPolicy.CreateAttribute("local");
			m_xmlPolicy.DocumentElement.Attributes.Append(xmlAttribute);
		}
		xmlAttribute.Value = (bLocal ? bool.TrueString : bool.FalseString).ToLower(CultureInfo.InvariantCulture);
	}

	private static void UpdateContentTypeForPolicy(SPContentType ct)
	{
		if (ct == null)
		{
			throw new ArgumentNullException("ct");
		}
		ct.UpdateIncludingSealedAndReadOnly(ct.ParentList == null);
	}

	public void Update()
	{
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		if (m_file == null)
		{
			if (InheritsPolicy(m_ct))
			{
				throw new InvalidOperationException("Policy cannot be updated because the parent content type has a policy.");
			}
			m_ct.XmlDocuments.Delete("office.server.policy");
			m_ct.XmlDocuments.Add(m_xmlPolicy);
			UpdateContentTypeForPolicy(m_ct);
			if (m_ct.ParentList == null)
			{
				Utility.WriteAuditEventUnlimitedData(m_ct.ParentWeb.Audit, PolicyResourceManager.Ids.AuditEvent_PolicyChanged, PolicyResourceManager.Ids.AuditSource_Policy, string.Format(CultureInfo.InvariantCulture, "<data ContentTypeId='{0}' ContentTypeName='{1}'>{2}</data>", new object[3] { m_ct.Id, m_ct.Name, m_xmlPolicy.OuterXml }));
			}
			else
			{
				Utility.WriteAuditEventUnlimitedData(m_ct.ParentList.Audit, PolicyResourceManager.Ids.AuditEvent_PolicyChanged, PolicyResourceManager.Ids.AuditSource_Policy, string.Format(CultureInfo.InvariantCulture, "<data ContentTypeId='{0}' ContentTypeName='{1}'>{2}</data>", new object[3] { m_ct.Id, m_ct.Name, m_xmlPolicy.OuterXml }));
			}
		}
		else
		{
			UTF8Encoding uTF8Encoding = new UTF8Encoding();
			m_file.SaveBinary(uTF8Encoding.GetBytes(m_xmlPolicy.OuterXml));
			Utility.WriteAuditEventUnlimitedData(m_file.ParentFolder.ParentWeb.Site.Audit, PolicyResourceManager.Ids.AuditEvent_PolicyTemplateChanged, PolicyResourceManager.Ids.AuditSource_Policy, string.Format(CultureInfo.InvariantCulture, "<data>{0}</data>", new object[1] { m_xmlPolicy.OuterXml }));
		}
	}

	public XmlDocument Export()
	{
		return (XmlDocument)m_xmlPolicy.Clone();
	}

	[Obsolete("This method is intended for internal use")]
	public static void ProcessChanges(SPSite site)
	{
		ProcessChanges(null, site);
	}

	internal static void ProcessChanges(ContentIterator ci, SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (!HasPolicy(site))
		{
			ULS.SendTraceTag(1633775415u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Policy Update: Skipping policy update for site {0} because it is not using policy.", site.Url);
			return;
		}
		if (site.IsSiteMaster)
		{
			ULS.SendTraceTag(17047820u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Policy Update: Skipping policy update for site {0} because it is a site master having no customer data.", site.Url);
			return;
		}
		if (site.IsReadLocked)
		{
			ULS.SendTraceTag(17047821u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Policy Update: Skipping policy update for site {0} because it is read-locked.", site.Url);
			return;
		}
		int pmh = PolicyUpdatesJobDefinition.PerfmonManager.PerfmonGetInstance(((SPPersistedObject)site.WebApplication).Id);
		SPExecutionTimeCounter executionTimeCounter = null;
		if (SPMonitoredScope.Current != null)
		{
			executionTimeCounter = SPMonitoredScope.Current.GetMonitor<SPExecutionTimeCounter>();
		}
		else
		{
			ULS.SendTraceTag(1647927919u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Policy Update: No monitored scope was found. Counters will not be updated");
		}
		if (ci == null)
		{
			ci = new ContentIterator();
		}
		PolicyCatalog policyCatalog = new PolicyCatalog(site);
		Hashtable globalPolicies = ProcessGlobalPolicies(ci, site, policyCatalog.PolicyList, pmh, executionTimeCounter);
		bool bListPolicyFeatureEnabled = ListPolicySettings.IsListPolicyFeatureEnabled(site);
		ci.ProcessSite(site, delegate(SPWeb web)
		{
			ProcessWeb(ci, site, web, globalPolicies, pmh, executionTimeCounter, bListPolicyFeatureEnabled);
		}, delegate(SPWeb web, Exception e)
		{
			ULSEvent.eventDlcPolUpdProcessingFailedWeb_ss.Send(web.Url, e.ToString());
			return false;
		});
		ListPolicySettings.SaveListPolicyFeatureStatus(site, bListPolicyFeatureEnabled);
	}

	private static Hashtable ProcessGlobalPolicies(ContentIterator ci, SPSite site, PolicyCollection policyList, int pmh, SPExecutionTimeCounter executionTimeCounter)
	{
		Hashtable hashtable = new Hashtable();
		foreach (Policy policy in policyList)
		{
			hashtable.Add(policy.Id, policy);
			policy.ProcessPolicyItemChanges(ci, site, bForceProcessRetention: false, skipRetention: false, pmh, executionTimeCounter);
		}
		return hashtable;
	}

	private static void ProcessWeb(ContentIterator ci, SPSite site, SPWeb web, Hashtable globalPolicies, int pmh, SPExecutionTimeCounter executionTimeCounter, bool bListPolicyFeatureEnabled)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		if (!HasPolicy(web))
		{
			ULS.SendTraceTag(1633775416u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Policy Update: Skipping policy update for web {0} because it is not using policy.", web.Url);
			return;
		}
		ULS.SendTraceTag(1633775417u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Processing policy updates for web {0}.", web.Url);
		foreach (SPContentType item in (SPBaseCollection)web.ContentTypes)
		{
			SPContentType ct = item;
			Policy policy = GetPolicy(ct, overwriteStaleSiteCollectionPolicy: false);
			if (policy != null)
			{
				if (!policy.IsLocal && !globalPolicies.ContainsKey(policy.Id) && !InheritsPolicy(ct, overwriteStaleSiteCollectionPolicy: false))
				{
					DeletePolicy(ct);
					ProcessChangesForDeletedPolicy(site, ct);
				}
				else
				{
					policy.ProcessPolicyItemChanges(ci, site, bForceProcessRetention: false, skipRetention: false, pmh, executionTimeCounter);
				}
			}
			else
			{
				ProcessChangesForDeletedPolicy(site, ct);
			}
		}
		ci.ProcessLists(web.Lists, delegate(SPList list)
		{
			ProcessList(ci, site, list, web, bListPolicyFeatureEnabled, pmh, executionTimeCounter);
		}, delegate(SPList list, Exception e)
		{
			ULSEvent.eventDlcPolUpdProcessingFailedList_sss.Send(web.Url, list.Title, e.ToString());
			return false;
		});
	}

	private static void ProcessList(ContentIterator ci, SPSite site, SPList list, SPWeb web, bool bListPolicyFeatureEnabled, int pmh, SPExecutionTimeCounter executionTimeCounter)
	{
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected O, but got Unknown
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Expected O, but got Unknown
		ULS.SendTraceTag(1633775664u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Policy Update: Processing policy updates for list {0} on web {1}.", list.Title, web.Url);
		ListPolicySettings listPolicySettings = new ListPolicySettings(list);
		bool flag = PreservationUtility.IsPreservationList(list);
		bool flag2 = (bListPolicyFeatureEnabled || flag) && listPolicySettings.UseListPolicy;
		if (SPListComplianceItemContainer.HasMarkedPolicy(list))
		{
			ULS.SendTraceTag(4206804u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Policy Update: Skip Processing policy updates for list {0} on web {1} since Site Level Policy is enabled.", list.Title, web.Url);
			return;
		}
		if ((ListHasContentTypePolicy(list) || (flag2 && listPolicySettings.ListHasPolicy)) && ContentIterator.EnsureContentTypeIndexed(list) == false)
		{
			ULS.SendTraceTag(1647323u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Policy Update: Skipping processing of policy updates for list {0} on web {1} because the content type id field could not be indexed.", list.Title, web.Url);
		}
		foreach (SPContentType item in (SPBaseCollection)list.ContentTypes)
		{
			SPContentType ct = item;
			Policy policy = GetPolicy(ct, overwriteStaleSiteCollectionPolicy: false);
			if (policy != null)
			{
				policy.ProcessPolicyItemChanges(ci, site, !flag2 && listPolicySettings.ListPolicySystemSetting, flag2, pmh, executionTimeCounter);
			}
			else
			{
				ProcessChangesForDeletedPolicy(site, ct);
			}
		}
		if (flag2)
		{
			bool flag3 = false;
			foreach (SPContentType item2 in (SPBaseCollection)list.ContentTypes)
			{
				SPContentType ct2 = item2;
				if (ListPolicySettings.CanItemsOfThisContentTypeExpire(ct2))
				{
					flag3 = Expiration.EnsureRetentionFields(ct2);
					if (flag3)
					{
						UpdateContentTypeForPolicy(ct2);
					}
				}
			}
			Expiration.Register(list);
			listPolicySettings.PerfMonHandle = pmh;
			listPolicySettings.ExecutionCounter = executionTimeCounter;
			bool flag4 = flag && Utility.IsDirtyPreservationList(site);
			bool flag5 = listPolicySettings.ProcessChanges(ci, !listPolicySettings.ListPolicySystemSetting || flag3 || flag4, flag4);
			if (flag4 && flag5)
			{
				updateDirtyPreservationListProperty(site);
			}
			ULS.SendTraceTag(1630828649u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Policy Update: Update Timer Job: {0} items were updated in list (uses Location Based Policy) {1} in web {2}", listPolicySettings.ItemsProcessed.ToString(NumberFormatInfo.InvariantInfo), list.Title, web.Url);
		}
		listPolicySettings.ListPolicySystemSetting = flag2;
		listPolicySettings.Update();
	}

	[Obsolete("This method is intended for internal use")]
	public void ProcessChangesForDeletedGlobalPolicyItem(SPSite site, string featureId)
	{
		Microsoft.Office.Server.Utilities.CommonUtility.ConfirmNotNull(site, "site");
		if (string.IsNullOrEmpty(featureId) || m_ct != null)
		{
			return;
		}
		ContentIterator ci = new ContentIterator();
		ci.ProcessSite(site, delegate(SPWeb web)
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Expected O, but got Unknown
			foreach (SPContentType item in (SPBaseCollection)web.ContentTypes)
			{
				SPContentType ct = item;
				if (!InheritsPolicy(ct))
				{
					Policy policy = GetPolicy(ct, overwriteStaleSiteCollectionPolicy: false);
					if (policy != null && !policy.IsLocal && policy.Id == Id)
					{
						policy.Items.Delete(featureId);
					}
				}
			}
			ci.ProcessLists(web.Lists, delegate(SPList list)
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Expected O, but got Unknown
				foreach (SPContentType item2 in (SPBaseCollection)list.ContentTypes)
				{
					SPContentType ct2 = item2;
					if (!InheritsPolicy(ct2))
					{
						Policy policy2 = GetPolicy(ct2, overwriteStaleSiteCollectionPolicy: false);
						if (policy2 != null && !policy2.IsLocal && policy2.Id == Id)
						{
							policy2.Items.Delete(featureId);
						}
					}
				}
			}, delegate(SPList list, Exception e)
			{
				ULSEvent.eventDlcPolUpdProcessingFailedList_sss.Send(web.Url, list.Title, e.ToString());
				return false;
			});
		}, delegate(SPWeb web, Exception e)
		{
			ULSEvent.eventDlcPolUpdProcessingFailedWeb_ss.Send(web.Url, e.ToString());
			return false;
		});
	}

	[Obsolete("This method is intended for internal use")]
	public static void ProcessChangesForDeletedPolicy(SPSite site, SPContentType ct)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (ct == null)
		{
			throw new ArgumentNullException("ct");
		}
		PolicyDirtyItemCollection policyDirtyItemCollection = new PolicyDirtyItemCollection(ct);
		if (!policyDirtyItemCollection.Init(bCreateIfEmpty: false))
		{
			return;
		}
		for (int num = policyDirtyItemCollection.Count - 1; num >= 0; num--)
		{
			string text = policyDirtyItemCollection[num];
			try
			{
				DirtyItemOp dirtyItemOp = policyDirtyItemCollection[text];
				DirtyItemOp dirtyItemOp2 = dirtyItemOp;
				if (dirtyItemOp2 == DirtyItemOp.Delete)
				{
					ProcessItemChangesForDeletedPolicy(site, ct, text);
				}
			}
			catch (Exception ex)
			{
				ULSEvent.eventDlcPolUpdProcessingFailedSiteDelPolicy_sss.Send(site.Url, text, ex.ToString());
				continue;
			}
			policyDirtyItemCollection.DeleteItem(text);
		}
		policyDirtyItemCollection.Update();
	}

	[Obsolete("This method is intended for internal use")]
	public static void ProcessItemChangesForDeletedPolicy(SPSite site, SPContentType ct, string featureId)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (ct == null)
		{
			throw new ArgumentNullException("ct");
		}
		if (string.IsNullOrEmpty(featureId))
		{
			throw new ArgumentNullException("featureId");
		}
		PolicyFeature feature = null;
		IPolicyFeature policyFeature = null;
		try
		{
			policyFeature = PolicyFeature.GetPolicyFeatureImplementation(featureId, out feature);
		}
		catch (Exception ex)
		{
			ULSEvent.eventDlcPolUpdProcessingFailedSiteDelPolicy_sss.Send(site.Url, featureId, ex.ToString());
			return;
		}
		if (ct.ParentList != null)
		{
			ProcessDeletedPolicyChangesForListCT(featureId, policyFeature, site, ct.ParentList, ct);
		}
		else if (!InheritsPolicy(ct))
		{
			PolicyItem.PushDownPolicyChanges(ct, featureId, bOnDelete: true);
		}
	}

	internal static bool EnsurePolicyFields(SPContentType ct)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		if (ct == null)
		{
			return false;
		}
		bool result = false;
		if (ct.FieldLinks[FieldId.ExemptFromPolicy] == null)
		{
			ct.FieldLinks.Add(new SPFieldLink(ct.ParentWeb.AvailableFields[FieldId.ExemptFromPolicy]));
			result = true;
		}
		return result;
	}

	private static void ProcessDeletedPolicyChangesForListCT(string featureId, IPolicyFeature policyFeature, SPSite site, SPList list, SPContentType ct)
	{
		ULS.SendTraceTag(1633775665u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Policy Update: Removing policy feature {0} for list {1} on web {2}.", featureId, list.Title, list.ParentWeb.Url);
		string strQuery = ContentIterator.ItemsOfContentTypeQuery(ct.Name);
		ContentIterator ci = new ContentIterator();
		ci.ProcessListItems(list, strQuery, fRecursive: true, delegate(SPListItemCollection items)
		{
			ci.ProcessItems(items, delegate(SPListItem listItem)
			{
				ULS.SendTraceTag(1633775666u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Removing policy feature {0} for item {1} on web {2}.", featureId, listItem.Url, listItem.Web.Url);
				if (!policyFeature.ProcessListItemOnRemove(site, listItem))
				{
					ULS.SendTraceTag(1718235444u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Policy CI cancelled when removing policy feature {0} for item {1} on web {2}, because policy feature does not process list item on remove.", featureId, listItem.Url, listItem.Web.Url);
					ci.Cancel = true;
				}
			}, null);
		}, null);
	}

	internal void ProcessPolicyItemChanges(ContentIterator ci, SPSite site, bool bForceProcessRetention, bool skipRetention, int pmh, SPExecutionTimeCounter executionTimeCounter)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (!HasPolicy(site))
		{
			return;
		}
		ULS.SendTraceTag(1633775667u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Policy update processing has started for policy {0} ({1}) on site {2}", Name, Id, site.Url);
		PolicyDirtyItemCollection policyDirtyItemCollection = new PolicyDirtyItemCollection(this);
		if (!policyDirtyItemCollection.Init(bForceProcessRetention))
		{
			return;
		}
		if (bForceProcessRetention)
		{
			policyDirtyItemCollection.AddItem(Expiration.PolicyId, DirtyItemOp.Change);
		}
		for (int num = policyDirtyItemCollection.Count - 1; num >= 0; num--)
		{
			string text = policyDirtyItemCollection[num];
			DirtyItemOp dirtyItemOp = policyDirtyItemCollection[text];
			PolicyItem policyItem = Items[text];
			bool flag = dirtyItemOp == DirtyItemOp.Delete;
			ULS.SendTraceTag(1633775668u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Policy update processing has started for policy {0} ({1}) on site {2}: policy feature {3}, operation {4}.", Name, Id, site.Url, text, dirtyItemOp);
			if (policyItem != null && policyItem.Id == Expiration.PolicyId && skipRetention)
			{
				continue;
			}
			bool flag2 = true;
			try
			{
				if (flag)
				{
					if (m_ct == null)
					{
						ProcessChangesForDeletedGlobalPolicyItem(site, text);
					}
					else
					{
						ProcessItemChangesForDeletedPolicy(site, m_ct, text);
					}
				}
				else if (dirtyItemOp != DirtyItemOp.None)
				{
					flag2 = policyItem.ProcessChanges(flag, pmh, executionTimeCounter);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20226971u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Policy update failed on site {0}, policyName {1}, polciyId {2}, operation {3}. Exception {4}", site.Url, Name, Id, dirtyItemOp.ToString(), ex.ToString());
				ULSEvent.eventDlcPolicyUpdateFailed_ssssss.Send(Name, Id, site.Url, text, dirtyItemOp.ToString(), ex.ToString());
				continue;
			}
			if (flag2)
			{
				policyDirtyItemCollection.DeleteItem(text);
			}
			if (ci.ShouldCancel(IterationGranularity.List))
			{
				ULS.SendTraceTag(1664579706u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Policy update job was paused. Completed processing policy item {0} in site {1} for content type {2}", text, site.Url, (m_ct == null) ? string.Empty : m_ct.Name);
				break;
			}
		}
		policyDirtyItemCollection.Update();
	}

	public static void ValidateManifest(string xmlManifest)
	{
		StringReader input = new StringReader("<xsd:schema xmlns:xsd='http://www.w3.org/2001/XMLSchema' xmlns='office.server.policy' elementFormDefault='qualified' targetNamespace='office.server.policy'><xsd:element name='Policy' type='policy' /><xsd:complexType name='policy'><xsd:sequence><xsd:element name='Name' type='xsd:string' /><xsd:element name='Description' type='xsd:string' minOccurs='0' /><xsd:element name='Statement' type='xsd:string' minOccurs='0' /><xsd:element name='PolicyItems' type='policyItems' minOccurs='0' /></xsd:sequence><xsd:attribute name='id' type='xsd:string' use='required' /><xsd:attribute name='local' type='xsd:boolean' /></xsd:complexType><xsd:complexType name='policyItems'><xsd:sequence><xsd:element name='PolicyItem' type='policyItem' minOccurs='0' maxOccurs='unbounded' /></xsd:sequence></xsd:complexType><xsd:complexType name='policyItem'><xsd:sequence><xsd:element name='Name' type='xsd:string' /><xsd:element name='Statement' type='xsd:string' minOccurs='0' /><xsd:element name='Description' type='xsd:string' minOccurs='0' /><xsd:element name='CustomData' type='customData' minOccurs='0' /></xsd:sequence><xsd:attribute name='featureId' type='xsd:string' use='required' /><xsd:attribute name='BlockPreview' type='xsd:boolean'  /><xsd:attribute name='UniqueId' type='xsd:string'  /></xsd:complexType><xsd:complexType name='customData'><xsd:sequence><xsd:any processContents='skip' minOccurs='0' maxOccurs='unbounded' /></xsd:sequence></xsd:complexType></xsd:schema>");
		XmlTextReader xmlTextReader = new XmlTextReader(input);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		XmlSchema schema = XmlSchema.Read(xmlTextReader, null);
		XmlSchemaSet xmlSchemaSet = new XmlSchemaSet();
		xmlSchemaSet.Add(schema);
		xmlSchemaSet.Compile();
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.Schemas = xmlSchemaSet;
		xmlReaderSettings.ValidationType = ValidationType.Schema;
		StringReader input2 = new StringReader(xmlManifest);
		XmlTextReader xmlTextReader2 = new XmlTextReader(input2);
		xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
		XmlReader xmlReader = XmlReader.Create(xmlTextReader2, xmlReaderSettings);
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(xmlReader);
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("p", "office.server.policy");
			xmlNamespaceManager.AddNamespace("", "office.server.policy");
			XmlNode xmlNode = xmlDocument.SelectSingleNode("p:Policy", xmlNamespaceManager);
			if (xmlNode == null)
			{
				throw new XmlSchemaValidationException("Namespace required");
			}
		}
		catch
		{
			xmlTextReader.Close();
			xmlReader.Close();
			throw;
		}
		xmlTextReader.Close();
		xmlReader.Close();
	}

	internal static bool SetExemptionInternal(ref SPListItem item)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		if (item == null)
		{
			throw new ArgumentException();
		}
		if (!IsItemExempt(item))
		{
			if (item.File != null && (int)item.File.CheckOutType != 2)
			{
				throw new ArgumentException(Utility.GetResourceString(PolicyResourceManager.Ids.PolicyExemptionItemCheckedOut));
			}
			if (item.ParentList.Fields.ContainsField(Expiration.ExpirationDateSavedFieldInternalName) && ((SPItem)item)[Expiration.ExpirationDateFieldInternalName] != null && (!Hold.IsHoldEnabled(item.ParentList) || !Hold.IsItemOnHold(item)))
			{
				((SPItem)item)[Expiration.ExpirationDateSavedFieldInternalName] = ((SPItem)item)[Expiration.ExpirationDateFieldInternalName];
				((SPItem)item)[Expiration.ExpirationDateFieldInternalName] = null;
			}
			((SPItem)item)[ExemptFieldInternalName] = true;
			return true;
		}
		return false;
	}

	internal static bool RemoveExemptionInternal(ref SPListItem item)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		if (item == null)
		{
			throw new ArgumentException();
		}
		if (IsItemExempt(item))
		{
			if (item.File != null && (int)item.File.CheckOutType != 2)
			{
				throw new ArgumentException(Utility.GetResourceString(PolicyResourceManager.Ids.PolicyExemptionItemCheckedOut));
			}
			if (item.ParentList.Fields.ContainsField(Expiration.ExpirationDateSavedFieldInternalName) && ((SPItem)item)[Expiration.ExpirationDateSavedFieldInternalName] != null && (!Hold.IsHoldEnabled(item.ParentList) || !Hold.IsItemOnHold(item)))
			{
				((SPItem)item)[Expiration.ExpirationDateFieldInternalName] = ((SPItem)item)[Expiration.ExpirationDateSavedFieldInternalName];
				((SPItem)item)[Expiration.ExpirationDateSavedFieldInternalName] = null;
			}
			((SPItem)item)[ExemptFieldInternalName] = null;
			return true;
		}
		return false;
	}

	public static void SetExemption(SPListItem item)
	{
		if (item == null)
		{
			throw new ArgumentException();
		}
		((SPSecurableObject)item).CheckPermissions((SPBasePermissions)2048);
		if (SetExemptionInternal(ref item))
		{
			item.SystemUpdate();
			Utility.WriteAuditEvent(item.Audit, PolicyResourceManager.Ids.AuditEvent_PolicyExemptionApplied, PolicyResourceManager.Ids.AuditSource_Policy, string.Empty);
		}
	}

	public static void RemoveExemption(SPListItem item)
	{
		if (item == null)
		{
			throw new ArgumentException();
		}
		((SPSecurableObject)item).CheckPermissions((SPBasePermissions)2048);
		if (RemoveExemptionInternal(ref item))
		{
			item.SystemUpdate();
			Utility.WriteAuditEvent(item.Audit, PolicyResourceManager.Ids.AuditEvent_PolicyExemptionRemoved, PolicyResourceManager.Ids.AuditSource_Policy, string.Empty);
		}
	}

	public static bool IsItemExempt(SPListItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		object obj = ((SPItem)item)[ExemptFieldInternalName];
		if (obj != null)
		{
			if (obj is bool)
			{
				return (bool)obj;
			}
			return "1" == obj.ToString();
		}
		return false;
	}

	internal static bool HasPolicy(SPWeb web)
	{
		return true;
	}

	internal static bool HasPolicy(SPSite site)
	{
		object obj = ((StringDictionary)(object)site.RootWeb.Properties)["dlc_siteHasPolicy"];
		if (obj != null)
		{
			return 0 == CaseInsensitiveComparer.DefaultInvariant.Compare(bool.TrueString, obj);
		}
		return false;
	}

	private static bool ListHasContentTypePolicy(SPList list)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		foreach (SPContentType item in (SPBaseCollection)list.ContentTypes)
		{
			SPContentType ct = item;
			if (!string.IsNullOrEmpty(GetContentTypePolicyXml(ct)))
			{
				return true;
			}
		}
		return false;
	}

	internal static void MarkAsHavingPolicy(SPContentType ct)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		if (HasPolicy(ct.ParentWeb) && HasPolicy(ct.ParentWeb.Site))
		{
			return;
		}
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected O, but got Unknown
			SPSite val = new SPSite(ct.ParentWeb.Site.ID);
			try
			{
				MarkAsHavingPolicy(val, null);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
	}

	internal static void MarkAsHavingPolicy(SPSite siteElev, SPWeb webElev)
	{
		if (siteElev == null)
		{
			throw new ArgumentNullException("siteElev");
		}
		if (!HasPolicy(siteElev))
		{
			siteElev.AllowUnsafeUpdates = true;
			SPWeb rootWeb = siteElev.RootWeb;
			rootWeb.AllowUnsafeUpdates = true;
			((StringDictionary)(object)rootWeb.Properties)["dlc_siteHasPolicy"] = bool.TrueString;
			rootWeb.Properties.Update();
		}
		if (webElev != null)
		{
			webElev.AllowUnsafeUpdates = true;
			((StringDictionary)(object)webElev.Properties)["dlc_webHasPolicy"] = bool.TrueString;
			webElev.Properties.Update();
		}
	}

	internal static void updateDirtyPreservationListProperty(SPSite site)
	{
		try
		{
			if (Utility.IsDirtyPreservationList(site))
			{
				site.RootWeb.AllProperties["dlc_isDirtyPreservationList"] = bool.FalseString;
				site.RootWeb.Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24126609u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Update Dirty Preservation list property: Unable to update property of site [{0}].  Exception: {1}", site.Url, ex);
		}
	}
}
