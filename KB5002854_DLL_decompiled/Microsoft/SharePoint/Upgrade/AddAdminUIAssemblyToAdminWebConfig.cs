using System;
using System.Collections;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.11.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.2912.1000")]
internal class AddAdminUIAssemblyToAdminWebConfig : SPWebConfigIisSiteAction
{
	public override string Description => "Add the Microsoft.SharePoint.ApplicationPages.Administration.dll to the admin web.config";

	public override void Upgrade()
	{
		if (base.WebApplication is SPAdministrationWebApplication)
		{
			base.Log.InfoTag(2467171u, string.Format(CultureInfo.InvariantCulture, "Adding Microsoft.SharePoint.ApplicationPages.Administration.dll to web config file at {0}", new object[1] { base.AppWebConfigPath }));
			if (EnsureSafeControlEntries(base.AppWebConfig))
			{
				base.AppWebConfigModified = true;
			}
		}
	}

	private bool EnsureSafeControlEntries(XmlDocument xmlDoc)
	{
		bool bConfigChanged = false;
		try
		{
			XmlNode xmlNode = xmlDoc.SelectSingleNode("configuration/SharePoint/SafeControls");
			if (xmlNode != null)
			{
				XmlNodeList xmlNodeList = xmlNode.SelectNodes("SafeControl");
				Hashtable hashtable = new Hashtable();
				foreach (XmlNode item in xmlNodeList)
				{
					XmlAttribute xmlAttribute = item.Attributes["Assembly"];
					XmlAttribute xmlAttribute2 = item.Attributes["Namespace"];
					XmlAttribute xmlAttribute3 = item.Attributes["TypeName"];
					if (xmlAttribute != null && xmlAttribute2 != null && xmlAttribute3 != null && !string.IsNullOrEmpty(xmlAttribute.Value) && !string.IsNullOrEmpty(xmlAttribute2.Value) && !string.IsNullOrEmpty(xmlAttribute3.Value))
					{
						hashtable[BuildSafeControlEntryKey(xmlAttribute.Value, xmlAttribute2.Value, xmlAttribute3.Value)] = item;
					}
				}
				string assemblyAttrib = string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint.ApplicationPages.Administration, Version={0}, Culture=neutral, PublicKeyToken={1}", new object[2]
				{
					SPConstant.WSSCurrentStartBuildVersion.ToString(),
					"71e9bce111e9429c"
				});
				string namespaceAttrib = "Microsoft.SharePoint.ApplicationPages";
				string namespaceAttrib2 = "Microsoft.SharePoint.WebControls";
				EnsureSafeControlEntry(xmlNode, hashtable, assemblyAttrib, namespaceAttrib, "*", safeDefaultvalue: true, ref bConfigChanged);
				EnsureSafeControlEntry(xmlNode, hashtable, assemblyAttrib, namespaceAttrib2, "*", safeDefaultvalue: true, ref bConfigChanged);
			}
		}
		catch (Exception ex)
		{
			string output = string.Format(CultureInfo.InvariantCulture, "Unexpected error updating SafeControl entries. {0}", new object[1] { ex.Message });
			base.Log.ErrorTag(2467200u, output);
		}
		return bConfigChanged;
	}

	private void EnsureSafeControlEntry(XmlNode xnSafeControls, Hashtable safeEntries, string assemblyAttrib, string namespaceAttrib, string typeAttrib, bool safeDefaultvalue, ref bool bConfigChanged)
	{
		string text = BuildSafeControlEntryKey(assemblyAttrib, namespaceAttrib, typeAttrib);
		if (!(safeEntries[text] is XmlNode))
		{
			base.Log.InfoTag(2467201u, string.Format(CultureInfo.InvariantCulture, "Adding SafeControl entry for {0}", new object[1] { text }));
			Queue queue = new Queue();
			queue.Enqueue(new DictionaryEntry("Assembly", assemblyAttrib));
			queue.Enqueue(new DictionaryEntry("Namespace", namespaceAttrib));
			queue.Enqueue(new DictionaryEntry("TypeName", typeAttrib));
			queue.Enqueue(new DictionaryEntry("Safe", safeDefaultvalue.ToString()));
			queue.Enqueue(new DictionaryEntry("AllowRemoteDesigner", safeDefaultvalue.ToString()));
			queue.Enqueue(new DictionaryEntry("SafeAgainstScript", safeDefaultvalue.ToString()));
			XmlNode xmlNode2 = SPActionUtility.FillInXmlNode(xnSafeControls.OwnerDocument, "SafeControl", queue);
			xnSafeControls.AppendChild(xmlNode2);
			safeEntries[text] = xmlNode2;
			bConfigChanged = true;
		}
		else
		{
			base.Log.InfoTag(2467202u, string.Format(CultureInfo.InvariantCulture, "SafeControl entry already exists for {0}", new object[1] { text }));
		}
	}

	private string BuildSafeControlEntryKey(string assemblyAttrib, string namespaceAttrib, string typeAttrib)
	{
		string text = SPAssemblyLoader.AssemblyNameFromString(assemblyAttrib).ToString();
		string text2 = namespaceAttrib.Trim();
		string text3 = typeAttrib.Trim();
		return text + "|" + text2 + "|" + text3;
	}
}
