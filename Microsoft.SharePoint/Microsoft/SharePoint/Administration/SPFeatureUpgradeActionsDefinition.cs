using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008C7 RID: 2247
	internal sealed class SPFeatureUpgradeActionsDefinition
	{
		// Token: 0x06005D2B RID: 23851 RVA: 0x002C9408 File Offset: 0x002C7608
		internal SPFeatureUpgradeActionsDefinition(SPFeatureDefinition featdef, XmlNode xnUpgradeActionsDef)
		{
			if (null == featdef)
			{
				throw new ArgumentNullException("featdef");
			}
			this.m_featdef = featdef;
			this.m_xnUpgradeActionsDef = xnUpgradeActionsDef;
		}

		// Token: 0x17001A10 RID: 6672
		// (get) Token: 0x06005D2C RID: 23852 RVA: 0x002C9432 File Offset: 0x002C7632
		internal static IDictionary<string, Type> ActionTypesDict
		{
			get
			{
				SPFeatureUpgradeActionsDefinition.EnsureActionTypeDict();
				return SPFeatureUpgradeActionsDefinition.s_dictActionTypes;
			}
		}

		// Token: 0x17001A11 RID: 6673
		// (get) Token: 0x06005D2D RID: 23853 RVA: 0x002C943E File Offset: 0x002C763E
		internal SPFeatureDefinition FeatureDefinition
		{
			get
			{
				return this.m_featdef;
			}
		}

		// Token: 0x17001A12 RID: 6674
		// (get) Token: 0x06005D2E RID: 23854 RVA: 0x002C9446 File Offset: 0x002C7646
		internal string ReceiverAssembly
		{
			get
			{
				this.EnsureReceiver();
				return this.m_receiverAssembly;
			}
		}

		// Token: 0x17001A13 RID: 6675
		// (get) Token: 0x06005D2F RID: 23855 RVA: 0x002C9454 File Offset: 0x002C7654
		internal string ReceiverClass
		{
			get
			{
				this.EnsureReceiver();
				return this.m_receiverClass;
			}
		}

		// Token: 0x06005D30 RID: 23856 RVA: 0x002C9464 File Offset: 0x002C7664
		private void EnsureReceiver()
		{
			if (!this.m_receiverInitialized)
			{
				if (this.m_xnUpgradeActionsDef != null)
				{
					this.m_receiverAssembly = SPUtility.XmlGetAttrVal(this.m_xnUpgradeActionsDef, "ReceiverAssembly");
					this.m_receiverClass = SPUtility.XmlGetAttrVal(this.m_xnUpgradeActionsDef, "ReceiverClass");
				}
				if (null == this.m_receiverAssembly != (null == this.m_receiverClass))
				{
					throw new ArgumentException(SPResource.GetString("FeatureCreateUpgradeReceiverFailed", new object[]
					{
						this.m_receiverAssembly,
						this.m_receiverClass,
						this.FeatureDefinition.DisplayName,
						this.FeatureDefinition.FeatureId
					}));
				}
				if (this.m_receiverAssembly == null)
				{
					this.m_receiverAssembly = this.FeatureDefinition.ReceiverAssembly;
					this.m_receiverClass = this.FeatureDefinition.ReceiverClass;
				}
				this.m_receiverInitialized = true;
			}
		}

		// Token: 0x06005D31 RID: 23857 RVA: 0x002C9540 File Offset: 0x002C7740
		internal IList<SPFeatureUpgradeAction> GetUpgradeActions(bool fForce)
		{
			IList<SPFeatureUpgradeAction> list = null;
			if (this.m_upgradeActions == null)
			{
				list = new List<SPFeatureUpgradeAction>();
				if (this.m_xnUpgradeActionsDef != null)
				{
					foreach (object obj in this.m_xnUpgradeActionsDef)
					{
						XmlNode xmlNode = (XmlNode)obj;
						if (xmlNode.NodeType != XmlNodeType.Comment)
						{
							SPFeatureUpgradeAction spfeatureUpgradeAction;
							if ("VersionRange" == xmlNode.Name)
							{
								SPVersionRange spversionRange = new SPVersionRange(xmlNode);
								using (IEnumerator enumerator2 = xmlNode.GetEnumerator())
								{
									while (enumerator2.MoveNext())
									{
										object obj2 = enumerator2.Current;
										XmlNode xmlNode2 = (XmlNode)obj2;
										spfeatureUpgradeAction = this.CreateAndValidateAction(xmlNode2, spversionRange, fForce);
										if (spfeatureUpgradeAction != null)
										{
											list.Add(spfeatureUpgradeAction);
										}
									}
									continue;
								}
							}
							spfeatureUpgradeAction = this.CreateAndValidateAction(xmlNode, null, fForce);
							if (spfeatureUpgradeAction != null)
							{
								list.Add(spfeatureUpgradeAction);
							}
						}
					}
				}
			}
			this.m_upgradeActions = list;
			return this.m_upgradeActions;
		}

		// Token: 0x06005D32 RID: 23858 RVA: 0x002C965C File Offset: 0x002C785C
		private SPFeatureUpgradeAction CreateAndValidateAction(XmlNode xnActionDef, SPVersionRange versionRange, bool fForce)
		{
			SPFeatureUpgradeAction spfeatureUpgradeAction = null;
			try
			{
				spfeatureUpgradeAction = this.CreateAppropriateActionType(xnActionDef, versionRange);
				if (spfeatureUpgradeAction != null)
				{
					spfeatureUpgradeAction.Validate();
				}
			}
			catch (Exception ex)
			{
				string text;
				try
				{
					text = ((spfeatureUpgradeAction == null) ? xnActionDef.Name : spfeatureUpgradeAction.ActionName);
				}
				catch
				{
					text = "Unknown";
				}
				ULS.SendTraceTag(963014248U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Feature upgrade action '{0}' for {1} threw an exception during creation and validation of the action: {2}", new object[]
				{
					text,
					this.FeatureDefinition.NameAndIdString,
					ex.Message
				}));
				if (!fForce)
				{
					throw;
				}
			}
			return spfeatureUpgradeAction;
		}

		// Token: 0x06005D33 RID: 23859 RVA: 0x002C9704 File Offset: 0x002C7904
		private SPFeatureUpgradeAction CreateAppropriateActionType(XmlNode xnActionDef, SPVersionRange versionRange)
		{
			IDictionary<string, Type> actionTypesDict = SPFeatureUpgradeActionsDefinition.ActionTypesDict;
			if (actionTypesDict.ContainsKey(xnActionDef.Name))
			{
				Type type = actionTypesDict[xnActionDef.Name];
				SPFeatureUpgradeAction spfeatureUpgradeAction = (SPFeatureUpgradeAction)Activator.CreateInstance(type);
				spfeatureUpgradeAction.UpgradeActionsDefinition = this;
				spfeatureUpgradeAction.XmlDefinition = xnActionDef;
				spfeatureUpgradeAction.VersionRange = versionRange;
				spfeatureUpgradeAction.ActionId = this.m_uniqueId++;
				return spfeatureUpgradeAction;
			}
			throw new SPException(SPResource.GetString("UnknownFeatureUpgradeAction", new object[]
			{
				xnActionDef.Name,
				this.FeatureDefinition.NameAndIdString
			}));
		}

		// Token: 0x06005D34 RID: 23860 RVA: 0x002C97A4 File Offset: 0x002C79A4
		private static void EnsureActionTypeDict()
		{
			if (SPFeatureUpgradeActionsDefinition.s_dictActionTypes == null)
			{
				Interlocked.CompareExchange<IDictionary<string, Type>>(ref SPFeatureUpgradeActionsDefinition.s_dictActionTypes, new Dictionary<string, Type>
				{
					{
						SPCustomFeatureUpgradeAction.RootTag,
						typeof(SPCustomFeatureUpgradeAction)
					},
					{
						SPApplyElementManifestsUpgradeAction.RootTag,
						typeof(SPApplyElementManifestsUpgradeAction)
					},
					{
						SPMapFileUpgradeAction.RootTag,
						typeof(SPMapFileUpgradeAction)
					},
					{
						SPAddContentTypeFieldUpgradeAction.RootTag,
						typeof(SPAddContentTypeFieldUpgradeAction)
					}
				}, null);
			}
		}

		// Token: 0x06005D35 RID: 23861 RVA: 0x002C9820 File Offset: 0x002C7A20
		internal static List<XmlNodeList> BuildUpgradeManifestList(XmlNode xnGlobalDefinition)
		{
			List<XmlNodeList> list = new List<XmlNodeList>();
			XmlNamespaceManager xmlNamespaceManager = SPFeatureDefinition.CreateNamespaceManager();
			XmlNode upgradeActionsDefinition = SPFeatureDefinition.GetUpgradeActionsDefinition(xnGlobalDefinition, xmlNamespaceManager);
			string text = SPFeatureDefinition.WssPrefix + "ElementManifest";
			if (upgradeActionsDefinition != null)
			{
				foreach (object obj in upgradeActionsDefinition)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if ("VersionRange" == xmlNode.Name)
					{
						using (IEnumerator enumerator2 = xmlNode.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								object obj2 = enumerator2.Current;
								XmlNode xmlNode2 = (XmlNode)obj2;
								if ("ApplyElementManifests" == xmlNode2.Name)
								{
									XmlNodeList xmlNodeList = xmlNode2.SelectNodes(text, xmlNamespaceManager);
									list.Add(xmlNodeList);
								}
							}
							continue;
						}
					}
					if ("ApplyElementManifests" == xmlNode.Name)
					{
						XmlNodeList xmlNodeList2 = xmlNode.SelectNodes(text, xmlNamespaceManager);
						list.Add(xmlNodeList2);
					}
				}
			}
			return list;
		}

		// Token: 0x04003828 RID: 14376
		internal const string m_tagApplyElementManifests = "ApplyElementManifests";

		// Token: 0x04003829 RID: 14377
		internal const string m_tagVersionRange = "VersionRange";

		// Token: 0x0400382A RID: 14378
		private bool m_receiverInitialized;

		// Token: 0x0400382B RID: 14379
		private string m_receiverAssembly;

		// Token: 0x0400382C RID: 14380
		private string m_receiverClass;

		// Token: 0x0400382D RID: 14381
		private SPFeatureDefinition m_featdef;

		// Token: 0x0400382E RID: 14382
		private XmlNode m_xnUpgradeActionsDef;

		// Token: 0x0400382F RID: 14383
		private int m_uniqueId;

		// Token: 0x04003830 RID: 14384
		private IList<SPFeatureUpgradeAction> m_upgradeActions;

		// Token: 0x04003831 RID: 14385
		private static IDictionary<string, Type> s_dictActionTypes;
	}
}
