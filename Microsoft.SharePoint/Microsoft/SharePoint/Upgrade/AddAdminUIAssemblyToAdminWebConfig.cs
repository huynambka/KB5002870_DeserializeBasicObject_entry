using System;
using System.Collections;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031FA RID: 12794
	[TargetSchemaVersion("4.0.11.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.2912.1000")]
	internal class AddAdminUIAssemblyToAdminWebConfig : SPWebConfigIisSiteAction
	{
		// Token: 0x17009D83 RID: 40323
		// (get) Token: 0x0601E7DA RID: 124890 RVA: 0x00A808D6 File Offset: 0x00A7EAD6
		public override string Description
		{
			get
			{
				return "Add the Microsoft.SharePoint.ApplicationPages.Administration.dll to the admin web.config";
			}
		}

		// Token: 0x0601E7DB RID: 124891 RVA: 0x00A808E0 File Offset: 0x00A7EAE0
		public override void Upgrade()
		{
			if (base.WebApplication is SPAdministrationWebApplication)
			{
				base.Log.InfoTag(2467171U, string.Format(CultureInfo.InvariantCulture, "Adding Microsoft.SharePoint.ApplicationPages.Administration.dll to web config file at {0}", new object[] { base.AppWebConfigPath }));
				if (this.EnsureSafeControlEntries(base.AppWebConfig))
				{
					base.AppWebConfigModified = true;
				}
			}
		}

		// Token: 0x0601E7DC RID: 124892 RVA: 0x00A80940 File Offset: 0x00A7EB40
		private bool EnsureSafeControlEntries(XmlDocument xmlDoc)
		{
			bool flag = false;
			try
			{
				XmlNode xmlNode = xmlDoc.SelectSingleNode("configuration/SharePoint/SafeControls");
				if (xmlNode != null)
				{
					XmlNodeList xmlNodeList = xmlNode.SelectNodes("SafeControl");
					Hashtable hashtable = new Hashtable();
					foreach (object obj in xmlNodeList)
					{
						XmlNode xmlNode2 = (XmlNode)obj;
						XmlAttribute xmlAttribute = xmlNode2.Attributes["Assembly"];
						XmlAttribute xmlAttribute2 = xmlNode2.Attributes["Namespace"];
						XmlAttribute xmlAttribute3 = xmlNode2.Attributes["TypeName"];
						if (xmlAttribute != null && xmlAttribute2 != null && xmlAttribute3 != null && !string.IsNullOrEmpty(xmlAttribute.Value) && !string.IsNullOrEmpty(xmlAttribute2.Value) && !string.IsNullOrEmpty(xmlAttribute3.Value))
						{
							hashtable[this.BuildSafeControlEntryKey(xmlAttribute.Value, xmlAttribute2.Value, xmlAttribute3.Value)] = xmlNode2;
						}
					}
					string text = string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint.ApplicationPages.Administration, Version={0}, Culture=neutral, PublicKeyToken={1}", new object[]
					{
						SPConstant.WSSCurrentStartBuildVersion.ToString(),
						"71e9bce111e9429c"
					});
					string text2 = "Microsoft.SharePoint.ApplicationPages";
					string text3 = "Microsoft.SharePoint.WebControls";
					this.EnsureSafeControlEntry(xmlNode, hashtable, text, text2, "*", true, ref flag);
					this.EnsureSafeControlEntry(xmlNode, hashtable, text, text3, "*", true, ref flag);
				}
			}
			catch (Exception ex)
			{
				string text4 = string.Format(CultureInfo.InvariantCulture, "Unexpected error updating SafeControl entries. {0}", new object[] { ex.Message });
				base.Log.ErrorTag(2467200U, text4);
			}
			return flag;
		}

		// Token: 0x0601E7DD RID: 124893 RVA: 0x00A80B20 File Offset: 0x00A7ED20
		private void EnsureSafeControlEntry(XmlNode xnSafeControls, Hashtable safeEntries, string assemblyAttrib, string namespaceAttrib, string typeAttrib, bool safeDefaultvalue, ref bool bConfigChanged)
		{
			string text = this.BuildSafeControlEntryKey(assemblyAttrib, namespaceAttrib, typeAttrib);
			if (!(safeEntries[text] is XmlNode))
			{
				base.Log.InfoTag(2467201U, string.Format(CultureInfo.InvariantCulture, "Adding SafeControl entry for {0}", new object[] { text }));
				Queue queue = new Queue();
				queue.Enqueue(new DictionaryEntry("Assembly", assemblyAttrib));
				queue.Enqueue(new DictionaryEntry("Namespace", namespaceAttrib));
				queue.Enqueue(new DictionaryEntry("TypeName", typeAttrib));
				queue.Enqueue(new DictionaryEntry("Safe", safeDefaultvalue.ToString()));
				queue.Enqueue(new DictionaryEntry("AllowRemoteDesigner", safeDefaultvalue.ToString()));
				queue.Enqueue(new DictionaryEntry("SafeAgainstScript", safeDefaultvalue.ToString()));
				XmlNode xmlNode = SPActionUtility.FillInXmlNode(xnSafeControls.OwnerDocument, "SafeControl", queue);
				xnSafeControls.AppendChild(xmlNode);
				safeEntries[text] = xmlNode;
				bConfigChanged = true;
				return;
			}
			base.Log.InfoTag(2467202U, string.Format(CultureInfo.InvariantCulture, "SafeControl entry already exists for {0}", new object[] { text }));
		}

		// Token: 0x0601E7DE RID: 124894 RVA: 0x00A80C6C File Offset: 0x00A7EE6C
		private string BuildSafeControlEntryKey(string assemblyAttrib, string namespaceAttrib, string typeAttrib)
		{
			string text = SPAssemblyLoader.AssemblyNameFromString(assemblyAttrib).ToString();
			string text2 = namespaceAttrib.Trim();
			string text3 = typeAttrib.Trim();
			return string.Concat(new string[] { text, "|", text2, "|", text3 });
		}
	}
}
