using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.DLC.Upgrade;

internal abstract class FixupWebConfigFilesBase : DlcIisWebSiteAction
{
	private XmlDocument _xDoc;

	private XmlNamespaceManager _nsmgr;

	internal abstract string RootNodeName { get; }

	internal abstract string MiddleNodeName { get; }

	internal abstract string CollectionNodeName { get; }

	internal abstract string ActionGuid { get; }

	internal virtual string CollectionNodeNamespace => string.Empty;

	internal virtual string CollectionNodeNamespacePrefix => string.Empty;

	private XmlDocument WebConfigDoc
	{
		get
		{
			return _xDoc;
		}
		set
		{
			_xDoc = value;
		}
	}

	private string WebConfigPath
	{
		get
		{
			string path = base.AppWebConfigPath;
			return Path.Combine(path, "web.config");
		}
	}

	protected XmlNamespaceManager WebConfigNSMgr
	{
		get
		{
			return _nsmgr;
		}
		set
		{
			_nsmgr = value;
		}
	}

	public override void Upgrade()
	{
		try
		{
			((SPAction)this).Log.DebugTag(2467463u, "Upgrading web.config files for iis web site");
			if ((SPPersistedObject)null != (SPPersistedObject)(object)((SPIisWebSiteSequence)base.DlcIisWebSiteSequence).WebApplication)
			{
				AddTypesToWebConfig();
			}
			else
			{
				((SPAction)this).Log.DebugTag(2467464u, "Skipping upgrade, not a wss web site");
			}
		}
		catch (Exception ex)
		{
			((SPAction)this).Log.DebugTag(2467465u, ex.ToString());
			throw;
		}
		finally
		{
			((SPAction)this).Log.DebugTag(2467466u, "Finished FixupWebConfigFiles.Upgrade");
		}
	}

	private void SetupWebConfigDoc()
	{
		((SPAction)this).Log.DebugTag(2467467u, string.Format(CultureInfo.CurrentCulture, "Fixing up {0}", new object[1] { WebConfigPath }));
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(WebConfigPath))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		WebConfigDoc = xmlDocument;
		XmlNamespaceManager webConfigNSMgr = new XmlNamespaceManager(WebConfigDoc.NameTable);
		WebConfigNSMgr = webConfigNSMgr;
	}

	private void AddTypesToWebConfig()
	{
		((SPAction)this).Log.DebugTag(2467468u, "Entering AddTypesToWebConfig()");
		bool fModified = false;
		SetupWebConfigDoc();
		XmlNode xConfigurationSharepointNode = null;
		XmlNode xSafeControls = null;
		EnsurePathExists(RootNodeName, MiddleNodeName, CollectionNodeName, CollectionNodeNamespacePrefix, CollectionNodeNamespace, out xConfigurationSharepointNode, out xSafeControls);
		((SPAction)this).Log.DebugTag(2467469u, "Ensuring the required inner node is present");
		EnsureInnerNode(WebConfigDoc, xSafeControls, ref fModified);
		((SPAction)this).Log.DebugTag(2467470u, "Get merged actions node");
		XmlNode xConfigurationSharepointNode2 = null;
		XmlNode xSafeControls2 = null;
		EnsurePathExists("configuration", "SharePoint", null, null, null, out xConfigurationSharepointNode2, out xSafeControls2);
		XmlNode mergedActionsNode = GetMergedActionsNode(WebConfigDoc, xConfigurationSharepointNode2);
		((SPAction)this).Log.DebugTag(2467471u, "Got merged actions node");
		((SPAction)this).Log.DebugTag(2467472u, "Ensure Office Server merge action Id exists");
		if (fModified | EnsureMergedActionId(WebConfigDoc, mergedActionsNode, ActionGuid))
		{
			WebConfigDoc.Save(WebConfigPath);
		}
		((SPAction)this).Log.DebugTag(2467473u, "Exiting AddTypesToWebConfig()");
	}

	internal XmlNode EnsureNode(string node, string nsPrefix, string ns, XmlDocument doc, XmlNode xnParent)
	{
		XmlNode xmlNode = null;
		XmlNamespaceManager xmlNamespaceManager = null;
		if (!string.IsNullOrEmpty(nsPrefix) && !string.IsNullOrEmpty(ns))
		{
			xmlNamespaceManager = WebConfigNSMgr;
			if (!xmlNamespaceManager.HasNamespace(nsPrefix))
			{
				xmlNamespaceManager.AddNamespace(nsPrefix, ns);
			}
		}
		xmlNode = ((xmlNamespaceManager != null) ? xnParent.SelectSingleNode(nsPrefix + ":" + node, xmlNamespaceManager) : xnParent.SelectSingleNode(node));
		if (xmlNode == null)
		{
			Queue attributes = new Queue();
			xmlNode = UpgradeUtility.FillInXmlNode(doc, node, ns, attributes);
			xnParent.AppendChild(xmlNode);
		}
		return xmlNode;
	}

	private void EnsurePathExists(string node1, string node2, string node3, string node3nsPrefix, string node3ns, out XmlNode xConfigurationSharepointNode, out XmlNode xSafeControls)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		XmlNode xmlNode = WebConfigDoc.SelectSingleNode(node1);
		xConfigurationSharepointNode = null;
		xSafeControls = null;
		if (xmlNode == null)
		{
			throw new SPUpgradeException(string.Format(CultureInfo.CurrentCulture, "Unable to get <{0}> xml node in {1}", new object[2] { node1, WebConfigPath }));
		}
		if (!string.IsNullOrEmpty(node2))
		{
			string xpath = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { node1, node2 });
			xConfigurationSharepointNode = WebConfigDoc.SelectSingleNode(xpath);
			if (xConfigurationSharepointNode == null)
			{
				xConfigurationSharepointNode = WebConfigDoc.CreateElement(node2);
				xConfigurationSharepointNode = xmlNode.AppendChild(xConfigurationSharepointNode);
			}
			if (!string.IsNullOrEmpty(node3))
			{
				xSafeControls = EnsureNode(node3, node3nsPrefix, node3ns, WebConfigDoc, xConfigurationSharepointNode);
			}
		}
	}

	private XmlNode GetMergedActionsNode(XmlDocument xDoc, XmlNode xSharepointNode)
	{
		((SPAction)this).Log.DebugTag(2467474u, "Looking for MergedActions node in web.config");
		XmlNode xmlNode = xSharepointNode.SelectSingleNode("MergedActions");
		if (xmlNode == null)
		{
			((SPAction)this).Log.DebugTag(2467475u, "MergedActions node not found. Creating it...");
			xmlNode = xDoc.CreateElement("MergedActions");
			xmlNode = xSharepointNode.AppendChild(xmlNode);
			((SPAction)this).Log.DebugTag(2467476u, "MergedActions node created");
		}
		return xmlNode;
	}

	private bool EnsureMergedActionId(XmlDocument xDoc, XmlNode xMergedActionsNode, string mergedActionId)
	{
		string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("config\\webconfig.dlc.xml");
		((SPAction)this).Log.DebugTag(2467477u, string.Format(CultureInfo.CurrentCulture, "Looking for {0} under MergedActions", new object[1] { mergedActionId }));
		XmlNode xmlNode = xMergedActionsNode.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "Action[@id='{0}']", new object[1] { mergedActionId }));
		if (xmlNode == null)
		{
			((SPAction)this).Log.DebugTag(2467478u, string.Format(CultureInfo.CurrentCulture, "{0} not found. Creating it...", new object[1] { mergedActionId }));
			xmlNode = xDoc.CreateElement("Action");
			xmlNode = xMergedActionsNode.AppendChild(xmlNode);
			XmlAttribute xmlAttribute = xDoc.CreateAttribute("id");
			xmlAttribute.Value = mergedActionId;
			xmlNode.Attributes.Append(xmlAttribute);
			xmlAttribute = xDoc.CreateAttribute("sourceFile");
			xmlAttribute.Value = currentGenericSetupPath;
			xmlNode.Attributes.Append(xmlAttribute);
			((SPAction)this).Log.DebugTag(2467479u, string.Format(CultureInfo.CurrentCulture, "Node {0} created under MergedActions", new object[1] { mergedActionId }));
			return true;
		}
		return false;
	}

	internal abstract void EnsureInnerNode(XmlDocument WebConfigDoc, XmlNode xSafeControls, ref bool fModified);
}
