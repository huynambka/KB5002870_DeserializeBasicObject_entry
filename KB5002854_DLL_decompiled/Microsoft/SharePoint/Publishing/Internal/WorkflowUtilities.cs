using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.Publishing.Internal;

internal static class WorkflowUtilities
{
	internal const string EditCancelsO12WorkflowNodeName = "ItemChangeStop";

	internal const string EditCancelsNoCodeWorkflowNodeName = "CancelonChange";

	internal static string GetTaskNavigationUrl(ICachedWorkflowTask task)
	{
		ICachedList parentList = task.ParentList;
		return SiteAdminUrls.GetUrl(SiteAdminPages.WorkflowTask) + "?List=" + SPHttpUtility.UrlKeyValueEncode(parentList.UniqueId.ToString()) + "&ID=" + SPHttpUtility.UrlKeyValueEncode(task.ListItemId.ToString(CultureInfo.InvariantCulture)) + "&Source=" + SPHttpUtility.UrlKeyValueEncode(ConsoleUtilities.RemoveAuthoringErrors(ConsoleUtilities.CleanDisplayModeUrl(CommonUtilities.CurrentUri.PathAndQuery)));
	}

	internal static void AddElementsRecursively(ref Hashtable ht, XmlNode node)
	{
		foreach (XmlNode childNode in node.ChildNodes)
		{
			string key = XmlConvert.DecodeName(childNode.LocalName);
			if (childNode.HasChildNodes)
			{
				if (childNode.ChildNodes.Count == 1 && !childNode.FirstChild.HasChildNodes)
				{
					ht[key] = childNode.InnerText;
				}
				else
				{
					AddElementsRecursively(ref ht, childNode);
				}
			}
			else
			{
				ht[key] = childNode.InnerText;
			}
		}
	}

	internal static Hashtable FlattenXmlToHashtable(string strXml)
	{
		Hashtable ht = new Hashtable();
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(strXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNode firstChild = xmlDocument.FirstChild;
		AddElementsRecursively(ref ht, firstChild);
		return ht;
	}

	internal static bool DoesWorkflowCancelWhenItemEdited(string associationXml)
	{
		bool result = false;
		if (!string.IsNullOrEmpty(associationXml))
		{
			Hashtable hashtable = FlattenXmlToHashtable(associationXml);
			string value = string.Empty;
			if (hashtable.Contains("CancelonChange"))
			{
				value = (string)hashtable["CancelonChange"];
			}
			else if (hashtable.Contains("ItemChangeStop"))
			{
				value = (string)hashtable["ItemChangeStop"];
			}
			if (!string.IsNullOrEmpty(value))
			{
				result = bool.Parse(value);
			}
		}
		return result;
	}

	internal static bool DoesWorkflowCancelWhenItemEdited(CachedWorkflow wf)
	{
		return DoesWorkflowCancelWhenItemEdited(wf.ParentAssociationData);
	}

	internal static bool DoesWorkflowCancelWhenItemEdited(SPWorkflowAssociation wf)
	{
		return DoesWorkflowCancelWhenItemEdited(wf.AssociationData);
	}

	internal static ICachedWorkflowTask GetCurrentUserApprovalTask(ICachedListItem listItem)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		ICachedWorkflowTask result = null;
		SPUser contextualUser = ConsoleUtilities.ContextualUser;
		if (contextualUser != null && listItem.DefaultApprovalWorkflowId != Guid.Empty)
		{
			int iD = ((SPMember)contextualUser).ID;
			foreach (CachedWorkflow workflow in listItem.Workflows)
			{
				if (!(workflow.AssociationId == listItem.DefaultApprovalWorkflowId) || (workflow.InternalState & 2) != 2)
				{
					continue;
				}
				foreach (ICachedWorkflowTask task in workflow.Tasks)
				{
					if (!task.IsCompleted && GetIsTaskAssignedToUserOrGroup(task, iD))
					{
						result = task;
						break;
					}
				}
			}
		}
		return result;
	}

	internal static List<ICachedWorkflowTask> GetCurrentUserWorkflowTasks(ICachedListItem listItem)
	{
		List<ICachedWorkflowTask> list = new List<ICachedWorkflowTask>();
		SPUser contextualUser = ConsoleUtilities.ContextualUser;
		if (contextualUser != null)
		{
			int iD = ((SPMember)contextualUser).ID;
			try
			{
				foreach (CachedWorkflow workflow in listItem.Workflows)
				{
					foreach (ICachedWorkflowTask task in workflow.Tasks)
					{
						if (!task.IsCompleted && GetIsTaskAssignedToUserOrGroup(task, iD))
						{
							list.Add(task);
						}
					}
				}
			}
			catch (NullReferenceException)
			{
			}
		}
		return list;
	}

	internal static SPWorkflow GetRunningDefaultApprovalWorkflow(SPListItem item)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		Guid defaultContentApprovalWorkflowId = item.ParentList.DefaultContentApprovalWorkflowId;
		SPWorkflow result = null;
		if (defaultContentApprovalWorkflowId != Guid.Empty)
		{
			foreach (SPWorkflow item2 in (SPBaseCollection)item.Workflows)
			{
				SPWorkflow val = item2;
				if ((val.InternalState & 2) == 2 && val.AssociationId == defaultContentApprovalWorkflowId)
				{
					result = val;
					break;
				}
			}
		}
		return result;
	}

	internal static CachedWorkflow GetRunningDefaultApprovalWorkflow(ICachedListItem item)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		CachedWorkflow result = null;
		if (item.DefaultApprovalWorkflowId != Guid.Empty)
		{
			foreach (CachedWorkflow workflow in item.Workflows)
			{
				if ((workflow.InternalState & 2) == 2 && workflow.AssociationId == item.DefaultApprovalWorkflowId)
				{
					result = workflow;
					break;
				}
			}
		}
		return result;
	}

	internal static bool IsDefaultApprovalWorkflowConfigured(ICachedListItem listItem)
	{
		return listItem.DefaultApprovalWorkflowId != Guid.Empty;
	}

	internal static bool IsDefaultApprovalWorkflowRunning(ICachedListItem item)
	{
		return null != GetRunningDefaultApprovalWorkflow(item);
	}

	internal static bool IsApprovalWorkflowTaskActiveForUser(ICachedListItem listItem)
	{
		return GetCurrentUserApprovalTask(listItem) != null;
	}

	internal static void SetApprovalWorkflowAssociationData(SPWorkflowAssociation approvalWorkflow, SPWeb rootWeb)
	{
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(approvalWorkflow.AssociationData)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNode documentElement = xmlDocument.DocumentElement;
		XmlNode xmlNode = CommonUtilities.FindChildXmlNodeByName(documentElement, "dataFields");
		if (xmlNode == null)
		{
			ULS.SendTraceTag(1668899895u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "SetApprovalWorkflowAssociationData: could not find node {0} in parent node {1}", "dataFields", documentElement.Name);
			return;
		}
		XmlNode xmlNode2 = CommonUtilities.FindChildXmlNodeByName(xmlNode, "SharePointListItem_RW");
		if (xmlNode2 == null)
		{
			ULS.SendTraceTag(1668899896u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "SetApprovalWorkflowAssociationData: could not find node {0} in parent node {1}", "SharePointListItem_RW", xmlNode.Name);
			return;
		}
		XmlNode xmlNode3 = CommonUtilities.FindChildXmlNodeByName(xmlNode2, "Approvers");
		if (xmlNode3 == null)
		{
			ULS.SendTraceTag(1668899897u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "SetApprovalWorkflowAssociationData: could not find node {0} in parent node {1}", "Approvers", xmlNode2.Name);
			return;
		}
		XmlNode xmlNode4 = CommonUtilities.FindChildXmlNodeByName(xmlNode3, "Assignment");
		if (xmlNode4 == null)
		{
			ULS.SendTraceTag(1668900144u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "SetApprovalWorkflowAssociationData: could not find node {0} in parent node {1}", "Assignment", xmlNode3.Name);
			return;
		}
		XmlNode xmlNode5 = CommonUtilities.FindChildXmlNodeByName(xmlNode4, "Assignee");
		if (xmlNode5 == null)
		{
			ULS.SendTraceTag(1668900145u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "SetApprovalWorkflowAssociationData: could not find node {0} in parent node {1}", "Assignee", xmlNode4.Name);
			return;
		}
		string approverGroupName = string.Empty;
		CmsSecurityUtilities.RunWithWebCulture(rootWeb, delegate
		{
			approverGroupName = Resources.GetString("GroupNameApprovers");
		});
		XmlNode xmlNode6 = xmlDocument.CreateNode(XmlNodeType.Element, "pc", "Person", "http://schemas.microsoft.com/office/infopath/2007/PartnerControls");
		XmlNode xmlNode7 = xmlDocument.CreateNode(XmlNodeType.Element, "pc", "DisplayName", "http://schemas.microsoft.com/office/infopath/2007/PartnerControls");
		xmlNode7.InnerText = approverGroupName;
		XmlNode xmlNode8 = xmlDocument.CreateNode(XmlNodeType.Element, "pc", "AccountId", "http://schemas.microsoft.com/office/infopath/2007/PartnerControls");
		xmlNode8.InnerText = approverGroupName;
		XmlNode xmlNode9 = xmlDocument.CreateNode(XmlNodeType.Element, "pc", "AccountType", "http://schemas.microsoft.com/office/infopath/2007/PartnerControls");
		xmlNode9.InnerText = "SpUser";
		xmlNode6.AppendChild(xmlNode7);
		xmlNode6.AppendChild(xmlNode8);
		xmlNode6.AppendChild(xmlNode9);
		xmlNode5.AppendChild(xmlNode6);
		SetAssociationDataXmlNode(xmlNode4, "AssignmentType", "Parallel");
		SetAssociationDataXmlNode(xmlNode2, "EnableContentApproval", "true");
		SetAssociationDataXmlNode(xmlNode2, "CancelonChange", "true");
		SetAssociationDataXmlNode(xmlNode2, "CancelonRejection", "true");
		SetAssociationDataXmlNode(xmlNode2, "ExpandGroups", "false");
		approvalWorkflow.AssociationData = documentElement.OuterXml;
	}

	internal static void SetAssociationDataXmlNode(XmlNode parentNode, string xmlNodeName, string xmlNodeInnerText)
	{
		XmlNode xmlNode = CommonUtilities.FindChildXmlNodeByName(parentNode, xmlNodeName);
		if (xmlNode != null)
		{
			xmlNode.InnerText = xmlNodeInnerText;
			XmlAttribute xmlAttribute = xmlNode.Attributes["xsi:nil"];
			if (xmlAttribute != null)
			{
				xmlNode.Attributes.Remove(xmlAttribute);
			}
		}
		else
		{
			ULS.SendTraceTag(1668900146u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "SetAssociationDataXmlNode: could not find requested node {0} in parent node {1}", xmlNodeName, parentNode.Name);
		}
	}

	private static bool GetIsTaskAssignedToUserOrGroup(ICachedWorkflowTask task, int userId)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		bool flag = false;
		SPFieldLookupValue val = new SPFieldLookupValue(task[SPBuiltInFieldId.AssignedTo].ToString());
		int lookupId = val.LookupId;
		if (lookupId == userId)
		{
			return true;
		}
		return ConsoleUtilities.ContextualWeb.IsCurrentUserMemberOfGroup(lookupId);
	}

	internal static void CancelApprovalWorkflowsOnCurrentItem()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		SPListItem contextualListItem = ConsoleUtilities.ContextualListItem;
		if (contextualListItem == null)
		{
			return;
		}
		foreach (SPWorkflow item in (SPBaseCollection)contextualListItem.Workflows)
		{
			SPWorkflow val = item;
			if ((val.InternalState & 2) != 2 || !DoesWorkflowCancelWhenItemEdited(val.ParentAssociation))
			{
				continue;
			}
			SuppressAccessDeniedRedirectInScope val2 = new SuppressAccessDeniedRedirectInScope();
			try
			{
				ConsoleUtilities.CancelWorkflowAppropriately(val, ConsoleUtilities.ContextualSite);
			}
			catch (UnauthorizedAccessException)
			{
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
	}
}
