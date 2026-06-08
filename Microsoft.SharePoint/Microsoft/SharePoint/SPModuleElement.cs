using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001547 RID: 5447
	internal class SPModuleElement : SPElementDefinition
	{
		// Token: 0x17004473 RID: 17523
		// (get) Token: 0x0600DF20 RID: 57120 RVA: 0x0057F440 File Offset: 0x0057D640
		public static string RootTag
		{
			get
			{
				return "Module";
			}
		}

		// Token: 0x17004474 RID: 17524
		// (get) Token: 0x0600DF21 RID: 57121 RVA: 0x0057F447 File Offset: 0x0057D647
		public string Name
		{
			get
			{
				return base.GetRootAttrVal("Name");
			}
		}

		// Token: 0x17004475 RID: 17525
		// (get) Token: 0x0600DF22 RID: 57122 RVA: 0x0057F454 File Offset: 0x0057D654
		public string Url
		{
			get
			{
				return base.GetRootAttrVal("Url");
			}
		}

		// Token: 0x17004476 RID: 17526
		// (get) Token: 0x0600DF23 RID: 57123 RVA: 0x0057F461 File Offset: 0x0057D661
		public string Path
		{
			get
			{
				return base.GetRootAttrVal("Path");
			}
		}

		// Token: 0x0600DF24 RID: 57124 RVA: 0x0057F470 File Offset: 0x0057D670
		internal override bool SupportsAppLogicUpgrade(SPWeb web)
		{
			return base.XmlDefinition.Attributes["IncludeFolders"] == null;
		}

		// Token: 0x17004477 RID: 17527
		// (get) Token: 0x0600DF25 RID: 57125 RVA: 0x0057F49C File Offset: 0x0057D69C
		internal List<string> ModuleFiles
		{
			get
			{
				if (this.m_ModuleFilesList == null)
				{
					this.m_ModuleFilesList = new List<string>();
					XmlNodeList xmlNodeList = base.XmlDefinition.SelectNodes(SPElementDefinition.WssPrefix + "File", base.NamespaceManager);
					foreach (object obj in xmlNodeList)
					{
						XmlNode xmlNode = (XmlNode)obj;
						if (xmlNode.Attributes["Url"] == null)
						{
							SPUtility.ThrowSPExceptionWithTraceTag(3768898U, ULSCat.msoulscat_WSS_General, "InvalidXMLInModuleElement", new object[0]);
						}
						else
						{
							this.m_ModuleFilesList.Add(xmlNode.Attributes["Url"].Value);
						}
					}
				}
				return this.m_ModuleFilesList;
			}
		}

		// Token: 0x0600DF26 RID: 57126 RVA: 0x0057F57C File Offset: 0x0057D77C
		internal override void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb web, bool fForce)
		{
			SPWeb spweb;
			if (web != null)
			{
				spweb = web;
			}
			else
			{
				spweb = site.RootWeb;
			}
			SPModule.ActivateFromFeature(base.FeatureDefinition, (base.XmlDefinitionWithListIds != null) ? base.XmlDefinitionWithListIds : base.XmlDefinitionWithResourceTokens, spweb);
		}

		// Token: 0x04008C4A RID: 35914
		private List<string> m_ModuleFilesList;
	}
}
