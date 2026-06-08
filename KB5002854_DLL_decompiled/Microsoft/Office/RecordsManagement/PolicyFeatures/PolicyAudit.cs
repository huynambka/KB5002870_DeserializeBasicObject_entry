using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PolicyAudit : IPolicyFeature
{
	internal class Configuration
	{
		public bool afView;

		public bool afUpdate;

		public bool afCheckInOut;

		public bool afMoveCopy;

		public bool afDeleteRestore;

		public Configuration()
		{
			afView = (afUpdate = (afCheckInOut = (afMoveCopy = (afDeleteRestore = false))));
		}
	}

	private const string strXmlRootNode = "Audit";

	private const string strXmlViewNode = "View";

	private const string strXmlUpdateNode = "Update";

	private const string strXmlCheckInOutNode = "CheckInOut";

	private const string strXmlMoveCopyNode = "MoveCopy";

	private const string strXmlDeleteRestoreNode = "DeleteRestore";

	private const string strGuidValue = "Audit Item Guid";

	private const string strHandlerName = "Policy Auditing";

	public static string PolicyId => "Microsoft.Office.RecordsManagement.PolicyFeatures.PolicyAudit";

	public void OnGlobalCustomDataChange(PolicyFeature feature)
	{
	}

	public void OnCustomDataChange(PolicyItem policyItem, SPContentType ct)
	{
	}

	public void Register(SPContentType ct)
	{
		CommonUtility.AddEventHandler(ct, "Policy Auditing", typeof(AuditHandler), (SPEventReceiverType)10001, 1100, (SPEventReceiverSynchronization)1);
		CommonUtility.AddEventHandler(ct, "Policy Auditing", typeof(AuditHandler), (SPEventReceiverType)10002, 1101, (SPEventReceiverSynchronization)1);
		CommonUtility.AddEventHandler(ct, "Policy Auditing", typeof(AuditHandler), (SPEventReceiverType)10004, 1102, (SPEventReceiverSynchronization)1);
		CommonUtility.AddEventHandler(ct, "Policy Auditing", typeof(AuditHandler), (SPEventReceiverType)10006, 1103, (SPEventReceiverSynchronization)1);
	}

	public void UnRegister(SPContentType ct)
	{
		CommonUtility.RemoveEventHandler(ct, "Policy Auditing", (SPEventReceiverType)10001);
		CommonUtility.RemoveEventHandler(ct, "Policy Auditing", (SPEventReceiverType)10002);
		CommonUtility.RemoveEventHandler(ct, "Policy Auditing", (SPEventReceiverType)10004);
		CommonUtility.RemoveEventHandler(ct, "Policy Auditing", (SPEventReceiverType)10006);
	}

	internal static Configuration ConfigurationFromPolicy(string strPolicy)
	{
		Configuration configuration = new Configuration();
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(strPolicy)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		configuration.afUpdate = AuditFlagFromNodeName(xmlDocument, "Update");
		configuration.afView = AuditFlagFromNodeName(xmlDocument, "View");
		configuration.afCheckInOut = AuditFlagFromNodeName(xmlDocument, "CheckInOut");
		configuration.afMoveCopy = AuditFlagFromNodeName(xmlDocument, "MoveCopy");
		configuration.afDeleteRestore = AuditFlagFromNodeName(xmlDocument, "DeleteRestore");
		return configuration;
	}

	internal static string PolicyFromConfiguration(Configuration config)
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, "Audit", "");
		xmlDocument.AppendChild(xmlNode);
		if (config.afUpdate)
		{
			xmlNode.AppendChild(NodeFromAuditFlag(xmlDocument, "Update"));
		}
		if (config.afView)
		{
			xmlNode.AppendChild(NodeFromAuditFlag(xmlDocument, "View"));
		}
		if (config.afCheckInOut)
		{
			xmlNode.AppendChild(NodeFromAuditFlag(xmlDocument, "CheckInOut"));
		}
		if (config.afMoveCopy)
		{
			xmlNode.AppendChild(NodeFromAuditFlag(xmlDocument, "MoveCopy"));
		}
		if (config.afDeleteRestore)
		{
			xmlNode.AppendChild(NodeFromAuditFlag(xmlDocument, "DeleteRestore"));
		}
		return xmlDocument.InnerXml;
	}

	private static SPAuditMaskType AuditMaskFromConfiguration(Configuration config)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		SPAuditMaskType val = (SPAuditMaskType)0;
		if (config.afUpdate)
		{
			val = (SPAuditMaskType)(val | 0x10);
		}
		if (config.afView)
		{
			val = (SPAuditMaskType)(val | 4);
		}
		if (config.afCheckInOut)
		{
			val = (SPAuditMaskType)(val | 3);
		}
		if (config.afMoveCopy)
		{
			val = (SPAuditMaskType)(val | 0x1800);
		}
		if (config.afDeleteRestore)
		{
			val = (SPAuditMaskType)(val | 0x208);
		}
		return val;
	}

	private static XmlNode NodeFromAuditFlag(XmlDocument xmld, string strNode)
	{
		return xmld.CreateNode(XmlNodeType.Element, strNode, "");
	}

	private static bool AuditFlagFromNodeName(XmlDocument xmld, string strNode)
	{
		bool result = false;
		XmlNode xmlNode = xmld.SelectSingleNode("Audit/" + strNode);
		if (xmlNode != null)
		{
			result = true;
		}
		return result;
	}

	public bool ProcessListItem(SPSite site, PolicyItem policyItem, SPListItem listItem)
	{
		return SetAuditMaskOnListItem(policyItem, listItem);
	}

	internal static bool SetAuditMaskOnListItem(PolicyItem policyItem, SPListItem listItem)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		if (!string.IsNullOrEmpty(policyItem.CustomData))
		{
			ElevatedSiteAndWebProcessor val = null;
			SPAuditMaskType maskPolicy = AuditMaskFromConfiguration(ConfigurationFromPolicy(policyItem.CustomData));
			if (maskPolicy != listItem.Audit.AuditFlags)
			{
				SPSite site = listItem.Web.Site;
				SPWeb web = listItem.Web;
				if (val == null)
				{
					val = (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
					{
						//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
						if (isNewUserToken)
						{
							try
							{
								SPList val2 = webElev.Lists[listItem.ParentList.ID];
								listItem = val2.GetItemById(((SPItem)listItem).ID);
							}
							catch (ArgumentException)
							{
								ULS.SendTraceTag(1955613u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Unable to set audit flags for item because it has not been checked in yet: {0} in list {1}", ((SPItem)listItem).ID.ToString(CultureInfo.InvariantCulture), listItem.ParentList.RootFolder.ServerRelativeUrl);
								return;
							}
						}
						listItem.Audit.AuditFlags = maskPolicy;
						listItem.Audit.Update();
					};
				}
				CommonUtilities.RunWithElevatedSiteAndWebEx(site, web, true, true, val);
			}
		}
		return true;
	}

	public bool ProcessListItemOnRemove(SPSite site, SPListItem listItem)
	{
		return false;
	}
}
