using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000752 RID: 1874
	[Guid("9B0E7DE4-847D-42cf-A84F-99CD76D4F1E6")]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal class SPWebConfigFileChanges : SPPersistedObject
	{
		// Token: 0x0600490E RID: 18702 RVA: 0x0023D465 File Offset: 0x0023B665
		internal static string GenerateName(Guid serverId)
		{
			return SPWebConfigFileChanges.s_BaseName + serverId.ToString();
		}

		// Token: 0x0600490F RID: 18703 RVA: 0x0023D47E File Offset: 0x0023B67E
		public SPWebConfigFileChanges()
		{
		}

		// Token: 0x06004910 RID: 18704 RVA: 0x0023D486 File Offset: 0x0023B686
		public SPWebConfigFileChanges(Guid serverId, SPWebApplication web)
			: base(SPWebConfigFileChanges.GenerateName(serverId), web)
		{
			this.WebConfigChildNodes = new SortedList();
			this.WebConfigAttrChanges = new SortedList();
			this.WebConfigSections = new SortedList();
		}

		// Token: 0x06004911 RID: 18705 RVA: 0x0023D4B8 File Offset: 0x0023B6B8
		public bool Equals(SPWebConfigFileChanges webcfg)
		{
			return !(webcfg == null) && this.SortedListCompare(this.WebConfigSections, webcfg.WebConfigSections) && this.SortedListCompare(this.WebConfigChildNodes, webcfg.WebConfigChildNodes) && this.SortedListCompare(this.WebConfigAttrChanges, webcfg.WebConfigAttrChanges);
		}

		// Token: 0x06004912 RID: 18706 RVA: 0x0023D514 File Offset: 0x0023B714
		public void RemoveModificationsWebConfigXmlDocument(XmlDocument xdWebConfig)
		{
			if (this.WebConfigChildNodes != null)
			{
				IList valueList = this.WebConfigChildNodes.GetValueList();
				int count = this.WebConfigChildNodes.Count;
				for (int i = count - 1; i >= 0; i--)
				{
					SPWebConfigModification spwebConfigModification = (SPWebConfigModification)valueList[i];
					XmlNode xmlNode = xdWebConfig.SelectSingleNode(spwebConfigModification.Path);
					if (xmlNode != null)
					{
						XmlNode xmlNode2 = xmlNode.SelectSingleNode(spwebConfigModification.Name);
						if (xmlNode2 != null)
						{
							ULS.SendTraceTag(943208290U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Removing web config node - Path {0} Node name {1} ", new object[] { spwebConfigModification.Path, spwebConfigModification.Name });
							xmlNode.RemoveChild(xmlNode2);
						}
					}
				}
			}
			if (this.WebConfigAttrChanges != null)
			{
				foreach (object obj in this.WebConfigAttrChanges.Values)
				{
					SPWebConfigModification spwebConfigModification2 = (SPWebConfigModification)obj;
					XmlNode xmlNode3 = xdWebConfig.SelectSingleNode(spwebConfigModification2.Path);
					XmlElement xmlElement = xmlNode3 as XmlElement;
					if (xmlElement != null)
					{
						if (spwebConfigModification2.PreviousAttrValue.Length != 0)
						{
							ULS.SendTraceTag(943208291U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Changing web config attribute - Path {0} Attr name {1} Attr value {2}", new object[] { spwebConfigModification2.Path, spwebConfigModification2.Name, spwebConfigModification2.PreviousAttrValue });
							xmlElement.SetAttribute(spwebConfigModification2.Name, spwebConfigModification2.PreviousAttrValue);
						}
						else
						{
							ULS.SendTraceTag(943208292U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Removing web config attribute - Path {0} Attribute name {1} ", new object[] { spwebConfigModification2.Path, spwebConfigModification2.Name });
							xmlElement.RemoveAttribute(spwebConfigModification2.Name);
						}
					}
				}
			}
		}

		// Token: 0x06004913 RID: 18707 RVA: 0x0023D6F0 File Offset: 0x0023B8F0
		public void RebuildListModifications(Collection<SPWebConfigModification> changes)
		{
			this.WebConfigChildNodes.Clear();
			this.WebConfigAttrChanges.Clear();
			this.AddListModifications(changes);
		}

		// Token: 0x06004914 RID: 18708 RVA: 0x0023D710 File Offset: 0x0023B910
		public void AddListModifications(Collection<SPWebConfigModification> changes)
		{
			foreach (SPWebConfigModification spwebConfigModification in changes)
			{
				string text = spwebConfigModification.Path + "/" + spwebConfigModification.Name;
				switch (spwebConfigModification.Type)
				{
				case SPWebConfigModification.SPWebConfigModificationType.EnsureChildNode:
				{
					SPWebConfigModification spwebConfigModification2;
					if ((spwebConfigModification2 = (SPWebConfigModification)this.WebConfigChildNodes[text]) != null)
					{
						if (spwebConfigModification.Sequence >= spwebConfigModification2.Sequence)
						{
							this.WebConfigChildNodes[text] = spwebConfigModification;
						}
					}
					else
					{
						this.WebConfigChildNodes.Add(text, spwebConfigModification);
					}
					break;
				}
				case SPWebConfigModification.SPWebConfigModificationType.EnsureAttribute:
				{
					SPWebConfigModification spwebConfigModification2;
					if ((spwebConfigModification2 = (SPWebConfigModification)this.WebConfigAttrChanges[text]) != null)
					{
						if (spwebConfigModification.Sequence >= spwebConfigModification2.Sequence)
						{
							this.WebConfigAttrChanges[text] = spwebConfigModification;
						}
					}
					else
					{
						this.WebConfigAttrChanges.Add(text, spwebConfigModification);
					}
					break;
				}
				case SPWebConfigModification.SPWebConfigModificationType.EnsureSection:
					if ((SPWebConfigModification)this.WebConfigSections[text] == null)
					{
						this.WebConfigSections.Add(text, spwebConfigModification);
					}
					break;
				}
			}
		}

		// Token: 0x06004915 RID: 18709 RVA: 0x0023D838 File Offset: 0x0023BA38
		public void ApplyModificationsWebConfigXmlDocument(XmlDocument xdWebConfig, string filepath)
		{
			SPAspConfigurationFile.EnsureSystemWebServerSection(xdWebConfig);
			foreach (object obj in this.WebConfigSections.Values)
			{
				SPWebConfigModification spwebConfigModification = (SPWebConfigModification)obj;
				XmlNode xmlNode = xdWebConfig.SelectSingleNode(spwebConfigModification.Path);
				if (xmlNode == null)
				{
					ULS.SendTraceTag(1714842467U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "WebConfigModification: Error when adding web config Section - Path {0} Node name {1}. Path NOT FOUND in web.config file {2}.", new object[] { spwebConfigModification.Path, spwebConfigModification.Name, filepath });
					throw new SPException(SPResource.GetString("WebConfigModNodeNotFound", new object[] { filepath, spwebConfigModification.Path }));
				}
				if (xmlNode != null && xmlNode.SelectSingleNode(spwebConfigModification.Name) == null)
				{
					ULS.SendTraceTag(943208302U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "WebConfigModification: Adding web config Section - Path {0} Node name {1} in web.config file {2}", new object[] { spwebConfigModification.Path, spwebConfigModification.Name, filepath });
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("<");
					stringBuilder.Append(spwebConfigModification.Name);
					stringBuilder.Append("></");
					stringBuilder.Append(spwebConfigModification.Name);
					stringBuilder.Append(">");
					XmlNode xmlNode2 = xmlNode;
					xmlNode2.InnerXml += stringBuilder.ToString();
				}
			}
			foreach (object obj2 in this.WebConfigChildNodes.Values)
			{
				SPWebConfigModification spwebConfigModification2 = (SPWebConfigModification)obj2;
				XmlNode xmlNode3 = xdWebConfig.SelectSingleNode(spwebConfigModification2.Path);
				if (xmlNode3 == null)
				{
					ULS.SendTraceTag(1714842468U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "WebConfigModification: Error setting web.config node value Path - {0} Node name - {1} Node value - {2}. Path NOT FOUND in web.config file {3}", new object[] { spwebConfigModification2.Path, spwebConfigModification2.Name, spwebConfigModification2.Value, filepath });
					throw new SPException(SPResource.GetString("WebConfigModNodeNotFound", new object[] { filepath, spwebConfigModification2.Path }));
				}
				if (xmlNode3.SelectSingleNode(spwebConfigModification2.Name) == null)
				{
					if (spwebConfigModification2.Value.Length == 0)
					{
						ULS.SendTraceTag(1714842469U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "WebConfigModification: Empty node value in WebConfigModification for update node. Path - {0} Name - {1}", new object[] { spwebConfigModification2.Path, spwebConfigModification2.Name });
						throw new SPException(SPResource.GetString("WebConfigEmptyChildNodeValue", new object[] { spwebConfigModification2.Name }));
					}
					ULS.SendTraceTag(946303032U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "WebConfigModification: Adding web config node - Path - {0} Node name - {1} Node value - {2} in web.config file {3}", new object[] { spwebConfigModification2.Path, spwebConfigModification2.Name, spwebConfigModification2.Value, filepath });
					XmlNode xmlNode4 = xmlNode3;
					xmlNode4.InnerXml += spwebConfigModification2.Value;
				}
				else
				{
					ULS.SendTraceTag(946303033U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebConfigModification: Node already exists in web.config file {0} Path - {1} Node name - {2}", new object[] { filepath, spwebConfigModification2.Path, spwebConfigModification2.Name });
				}
			}
			foreach (object obj3 in this.WebConfigAttrChanges.Values)
			{
				SPWebConfigModification spwebConfigModification3 = (SPWebConfigModification)obj3;
				XmlNode xmlNode5 = xdWebConfig.SelectSingleNode(spwebConfigModification3.Path);
				XmlElement xmlElement = xmlNode5 as XmlElement;
				if (xmlElement == null)
				{
					ULS.SendTraceTag(1714842470U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "WebConfigModification: Error setting web.config attribute value. Path - {0} Attribute name - {1} Attribute value - {2}. Path NOT FOUND in web.config file {3}", new object[] { spwebConfigModification3.Path, spwebConfigModification3.Name, spwebConfigModification3.Value, filepath });
					throw new SPException(SPResource.GetString("WebConfigModNodeNotFound", new object[] { filepath, spwebConfigModification3.Path }));
				}
				if (xmlElement != null)
				{
					spwebConfigModification3.PreviousAttrValue = xmlElement.GetAttribute(spwebConfigModification3.Name);
					ULS.SendTraceTag(943208304U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "WebConfigModification: Setting web config Attribute - Path - {0} Attribute name - {1} Attribute value - {2} in web.config file {3}", new object[] { spwebConfigModification3.Path, spwebConfigModification3.Name, spwebConfigModification3.Value, filepath });
					xmlElement.SetAttribute(spwebConfigModification3.Name, spwebConfigModification3.Value);
				}
			}
		}

		// Token: 0x06004916 RID: 18710 RVA: 0x0023DD1C File Offset: 0x0023BF1C
		private bool SortedListCompare(SortedList lst1, SortedList lst2)
		{
			if (lst1.Count != lst2.Count)
			{
				return false;
			}
			IList valueList = lst1.GetValueList();
			IList valueList2 = lst2.GetValueList();
			for (int i = 0; i < lst1.Count; i++)
			{
				SPWebConfigModification spwebConfigModification = (SPWebConfigModification)valueList[i];
				SPWebConfigModification spwebConfigModification2 = (SPWebConfigModification)valueList2[i];
				if (!spwebConfigModification.Equals(spwebConfigModification2))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04002DAD RID: 11693
		[Persisted]
		private SortedList WebConfigChildNodes;

		// Token: 0x04002DAE RID: 11694
		[Persisted]
		private SortedList WebConfigAttrChanges;

		// Token: 0x04002DAF RID: 11695
		[Persisted]
		private SortedList WebConfigSections;

		// Token: 0x04002DB0 RID: 11696
		private static string s_BaseName = "WebConfigChanges - ";
	}
}
