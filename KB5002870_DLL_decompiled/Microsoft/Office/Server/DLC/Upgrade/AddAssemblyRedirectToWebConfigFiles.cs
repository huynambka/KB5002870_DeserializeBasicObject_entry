using System.Collections;
using System.Xml;

namespace Microsoft.Office.Server.DLC.Upgrade;

internal abstract class AddAssemblyRedirectToWebConfigFiles : FixupWebConfigFilesBase
{
	internal override string RootNodeName => "configuration";

	internal override string MiddleNodeName => "runtime";

	internal override string CollectionNodeName => "assemblyBinding";

	internal override string CollectionNodeNamespace => "urn:schemas-microsoft-com:asm.v1";

	internal override string CollectionNodeNamespacePrefix => "msasm";

	internal abstract string AssemblyName { get; }

	internal abstract string OldVersion { get; }

	internal abstract string NewVersion { get; }

	internal override void EnsureInnerNode(XmlDocument xConfigDoc, XmlNode xnCollection, ref bool fModified)
	{
		bool flag = true;
		XmlNode xmlNode = null;
		XmlNode xmlNode2 = null;
		string collectionNodeNamespace = CollectionNodeNamespace;
		string collectionNodeNamespacePrefix = CollectionNodeNamespacePrefix;
		string xpath = "//" + collectionNodeNamespacePrefix + ":dependentAssembly";
		string xpath2 = collectionNodeNamespacePrefix + ":bindingRedirect";
		XmlNamespaceManager webConfigNSMgr = base.WebConfigNSMgr;
		if (!webConfigNSMgr.HasNamespace(collectionNodeNamespacePrefix))
		{
			webConfigNSMgr.AddNamespace(collectionNodeNamespacePrefix, collectionNodeNamespace);
		}
		string xpath3 = collectionNodeNamespacePrefix + ":assemblyIdentity[@name='" + AssemblyName + "']";
		XmlNodeList xmlNodeList = xnCollection.SelectNodes(xpath, webConfigNSMgr);
		foreach (XmlNode item in xmlNodeList)
		{
			xmlNode = item.SelectSingleNode(xpath3, webConfigNSMgr);
			if (xmlNode == null || xmlNode.ParentNode == null)
			{
				continue;
			}
			xmlNode2 = xmlNode.ParentNode.SelectSingleNode(xpath2, webConfigNSMgr);
			if (xmlNode2 != null)
			{
				XmlAttribute xmlAttribute = xmlNode2.Attributes["newVersion"];
				XmlAttribute xmlAttribute2 = xmlNode2.Attributes["oldVersion"];
				if (xmlAttribute != null && xmlAttribute.Value != NewVersion)
				{
					xmlAttribute.Value = NewVersion;
					fModified = true;
				}
				if (xmlAttribute2 != null && xmlAttribute2.Value == OldVersion && xmlAttribute != null && xmlAttribute.Value == NewVersion)
				{
					flag = false;
				}
			}
		}
		if (flag)
		{
			Queue queue = new Queue();
			queue.Clear();
			XmlNode xmlNode4 = UpgradeUtility.FillInXmlNode(xConfigDoc, "dependentAssembly", collectionNodeNamespace, queue);
			queue.Clear();
			queue.Enqueue(new DictionaryEntry("name", AssemblyName));
			queue.Enqueue(new DictionaryEntry("publicKeyToken", "71e9bce111e9429c"));
			queue.Enqueue(new DictionaryEntry("culture", "neutral"));
			XmlNode newChild = UpgradeUtility.FillInXmlNode(xConfigDoc, "assemblyIdentity", collectionNodeNamespace, queue);
			queue.Clear();
			queue.Enqueue(new DictionaryEntry("oldVersion", OldVersion));
			queue.Enqueue(new DictionaryEntry("newVersion", NewVersion));
			XmlNode newChild2 = UpgradeUtility.FillInXmlNode(xConfigDoc, "bindingRedirect", collectionNodeNamespace, queue);
			xmlNode4.AppendChild(newChild);
			xmlNode4.AppendChild(newChild2);
			xnCollection.AppendChild(xmlNode4);
			fModified = true;
		}
	}
}
