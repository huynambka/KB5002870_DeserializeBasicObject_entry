using System;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001251 RID: 4689
	internal class SPFeatureUpgradeAction
	{
		// Token: 0x17003798 RID: 14232
		// (get) Token: 0x0600B9FE RID: 47614 RVA: 0x004B9307 File Offset: 0x004B7507
		internal virtual string ActionName
		{
			get
			{
				return this.XmlDefinition.Name;
			}
		}

		// Token: 0x17003799 RID: 14233
		// (get) Token: 0x0600B9FF RID: 47615 RVA: 0x004B9314 File Offset: 0x004B7514
		// (set) Token: 0x0600BA00 RID: 47616 RVA: 0x004B931C File Offset: 0x004B751C
		internal SPFeatureUpgradeActionsDefinition UpgradeActionsDefinition
		{
			get
			{
				return this.m_upgradeActionsDef;
			}
			set
			{
				this.m_upgradeActionsDef = value;
				this.m_featdef = this.m_upgradeActionsDef.FeatureDefinition;
			}
		}

		// Token: 0x1700379A RID: 14234
		// (get) Token: 0x0600BA01 RID: 47617 RVA: 0x004B9336 File Offset: 0x004B7536
		// (set) Token: 0x0600BA02 RID: 47618 RVA: 0x004B933E File Offset: 0x004B753E
		internal SPVersionRange VersionRange
		{
			get
			{
				return this.m_versionRange;
			}
			set
			{
				this.m_versionRange = value;
			}
		}

		// Token: 0x1700379B RID: 14235
		// (get) Token: 0x0600BA03 RID: 47619 RVA: 0x004B9347 File Offset: 0x004B7547
		// (set) Token: 0x0600BA04 RID: 47620 RVA: 0x004B934F File Offset: 0x004B754F
		internal XmlNode XmlDefinition
		{
			get
			{
				return this.m_xnActionDef;
			}
			set
			{
				this.m_xnActionDef = value;
			}
		}

		// Token: 0x1700379C RID: 14236
		// (get) Token: 0x0600BA05 RID: 47621 RVA: 0x004B9358 File Offset: 0x004B7558
		internal SPFeatureDefinition FeatureDefinition
		{
			get
			{
				return this.m_featdef;
			}
		}

		// Token: 0x1700379D RID: 14237
		// (get) Token: 0x0600BA06 RID: 47622 RVA: 0x004B9360 File Offset: 0x004B7560
		protected XmlNamespaceManager NamespaceManager
		{
			get
			{
				this.EnsureNamespaceManager();
				return this.m_nsmgr;
			}
		}

		// Token: 0x1700379E RID: 14238
		// (get) Token: 0x0600BA07 RID: 47623 RVA: 0x004B936E File Offset: 0x004B756E
		// (set) Token: 0x0600BA08 RID: 47624 RVA: 0x004B9376 File Offset: 0x004B7576
		internal int ActionId
		{
			get
			{
				return this.m_actionId;
			}
			set
			{
				this.m_actionId = value;
			}
		}

		// Token: 0x1700379F RID: 14239
		// (get) Token: 0x0600BA09 RID: 47625 RVA: 0x004B937F File Offset: 0x004B757F
		protected static string WssPrefix
		{
			get
			{
				return SPFeatureDefinition.WssPrefix;
			}
		}

		// Token: 0x0600BA0A RID: 47626 RVA: 0x004B9386 File Offset: 0x004B7586
		protected string GetRootAttrVal(string attrName)
		{
			return SPUtility.XmlGetAttrVal(this.XmlDefinition, attrName);
		}

		// Token: 0x0600BA0B RID: 47627 RVA: 0x004B9394 File Offset: 0x004B7594
		internal virtual void Upgrading(SPFeatureReceiverProperties props, SPWebApplication webapp, SPSite site, SPWeb web, bool fForce)
		{
		}

		// Token: 0x0600BA0C RID: 47628 RVA: 0x004B9398 File Offset: 0x004B7598
		internal virtual void Validate()
		{
			Type type = base.GetType();
			SPFeatureDefinition featureDefinition = this.FeatureDefinition;
			SPFeatureScope scope = this.FeatureDefinition.Scope;
			if (!(type == typeof(SPCustomFeatureUpgradeAction)) && !(type == typeof(SPApplyElementManifestsUpgradeAction)) && (type == typeof(SPMapFileUpgradeAction) || type == typeof(SPAddContentTypeFieldUpgradeAction)) && scope != SPFeatureScope.Site && scope != SPFeatureScope.Web)
			{
				string name = this.m_xnActionDef.Name;
				string text = scope.ToString();
				ULS.SendTraceTag(963014455U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Feature Upgrade Action '{0}' in {1}, has invalid scope '{2}'.", new object[] { name, featureDefinition.NameAndIdString, text });
				throw new InvalidOperationException(SPResource.GetString("InvalidFeatureUpgradeActionScope", new object[] { name, text }));
			}
		}

		// Token: 0x170037A0 RID: 14240
		// (get) Token: 0x0600BA0D RID: 47629 RVA: 0x004B9496 File Offset: 0x004B7696
		internal bool SkipForGhostedViews
		{
			get
			{
				return this.m_xnActionDef != null && string.CompareOrdinal(SPUtility.XmlGetAttrVal(this.m_xnActionDef, "MayExcludeGhostedViews"), bool.TrueString) == 0;
			}
		}

		// Token: 0x0600BA0E RID: 47630 RVA: 0x004B94C0 File Offset: 0x004B76C0
		private void EnsureNamespaceManager()
		{
			if (this.m_nsmgr == null)
			{
				XmlNameTable xmlNameTable = new NameTable();
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlNameTable);
				xmlNamespaceManager.AddNamespace("wss", "http://schemas.microsoft.com/sharepoint/");
				this.m_nsmgr = xmlNamespaceManager;
			}
		}

		// Token: 0x04006DB9 RID: 28089
		private SPVersionRange m_versionRange;

		// Token: 0x04006DBA RID: 28090
		private XmlNode m_xnActionDef;

		// Token: 0x04006DBB RID: 28091
		private SPFeatureDefinition m_featdef;

		// Token: 0x04006DBC RID: 28092
		private XmlNamespaceManager m_nsmgr;

		// Token: 0x04006DBD RID: 28093
		private SPFeatureUpgradeActionsDefinition m_upgradeActionsDef;

		// Token: 0x04006DBE RID: 28094
		private int m_actionId;
	}
}
