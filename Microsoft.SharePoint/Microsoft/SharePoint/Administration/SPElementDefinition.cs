using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Threading;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000878 RID: 2168
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPElementDefinition
	{
		// Token: 0x170018EF RID: 6383
		// (get) Token: 0x0600590B RID: 22795 RVA: 0x002ACA7A File Offset: 0x002AAC7A
		public string ElementType
		{
			get
			{
				return this.XmlDefinition.Name;
			}
		}

		// Token: 0x170018F0 RID: 6384
		// (get) Token: 0x0600590C RID: 22796 RVA: 0x002ACA87 File Offset: 0x002AAC87
		public string Id
		{
			get
			{
				return this.GetRootAttrVal("Id");
			}
		}

		// Token: 0x170018F1 RID: 6385
		// (get) Token: 0x0600590D RID: 22797 RVA: 0x002ACA94 File Offset: 0x002AAC94
		// (set) Token: 0x0600590E RID: 22798 RVA: 0x002ACA9C File Offset: 0x002AAC9C
		public XmlNode XmlDefinition
		{
			get
			{
				return this.m_xnDefinition;
			}
			internal set
			{
				this.m_xnDefinition = value;
				this.m_xnDefinitionFixedUp = null;
			}
		}

		// Token: 0x170018F2 RID: 6386
		// (get) Token: 0x0600590F RID: 22799 RVA: 0x002ACAAC File Offset: 0x002AACAC
		// (set) Token: 0x06005910 RID: 22800 RVA: 0x002ACAB4 File Offset: 0x002AACB4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		internal XmlNode XmlDefinitionWithResourceTokens
		{
			get
			{
				return this.m_xnDefinitionUnlocalized;
			}
			set
			{
				this.m_xnDefinitionUnlocalized = value;
			}
		}

		// Token: 0x170018F3 RID: 6387
		// (get) Token: 0x06005911 RID: 22801 RVA: 0x002ACABD File Offset: 0x002AACBD
		// (set) Token: 0x06005912 RID: 22802 RVA: 0x002ACAC5 File Offset: 0x002AACC5
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		internal XmlNode XmlDefinitionWithListIds
		{
			get
			{
				return this.m_xnDefinitionFixedUp;
			}
			set
			{
				this.m_xnDefinitionFixedUp = value;
			}
		}

		// Token: 0x170018F4 RID: 6388
		// (get) Token: 0x06005913 RID: 22803 RVA: 0x002ACACE File Offset: 0x002AACCE
		// (set) Token: 0x06005914 RID: 22804 RVA: 0x002ACAD6 File Offset: 0x002AACD6
		public SPFeatureDefinition FeatureDefinition
		{
			get
			{
				return this.m_featdef;
			}
			internal set
			{
				this.m_featdef = value;
			}
		}

		// Token: 0x170018F5 RID: 6389
		// (get) Token: 0x06005915 RID: 22805 RVA: 0x002ACADF File Offset: 0x002AACDF
		// (set) Token: 0x06005916 RID: 22806 RVA: 0x002ACAE7 File Offset: 0x002AACE7
		internal SPElementManifest ElementManifest
		{
			get
			{
				return this.m_mfst;
			}
			set
			{
				this.m_mfst = value;
			}
		}

		// Token: 0x170018F6 RID: 6390
		// (get) Token: 0x06005917 RID: 22807 RVA: 0x002ACAF0 File Offset: 0x002AACF0
		public virtual string UIVersion
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170018F7 RID: 6391
		// (get) Token: 0x06005918 RID: 22808 RVA: 0x002ACAF3 File Offset: 0x002AACF3
		protected XmlNamespaceManager NamespaceManager
		{
			get
			{
				this.EnsureNamespaceManager();
				return this.m_nsmgr;
			}
		}

		// Token: 0x170018F8 RID: 6392
		// (get) Token: 0x06005919 RID: 22809 RVA: 0x002ACB01 File Offset: 0x002AAD01
		protected static string WssPrefix
		{
			get
			{
				return SPFeatureDefinition.WssPrefix;
			}
		}

		// Token: 0x170018F9 RID: 6393
		// (get) Token: 0x0600591A RID: 22810 RVA: 0x002ACB08 File Offset: 0x002AAD08
		internal static Dictionary<string, Type> ElementTypesDict
		{
			get
			{
				SPElementDefinition.EnsureElementTypeDict();
				return SPElementDefinition.s_dictElementTypes;
			}
		}

		// Token: 0x0600591B RID: 22811 RVA: 0x002ACB14 File Offset: 0x002AAD14
		internal virtual bool SupportsAppLogicUpgrade(SPWeb web)
		{
			return false;
		}

		// Token: 0x0600591C RID: 22812 RVA: 0x002ACB17 File Offset: 0x002AAD17
		protected string GetRootAttrVal(string attrName)
		{
			return SPUtility.XmlGetAttrVal(this.XmlDefinition, attrName);
		}

		// Token: 0x0600591D RID: 22813 RVA: 0x002ACB25 File Offset: 0x002AAD25
		protected int GetRootAttrAsInt32(string attrName, int nDefault)
		{
			return SPUtility.XmlAttrAsInt32(this.XmlDefinition, attrName, nDefault);
		}

		// Token: 0x0600591E RID: 22814 RVA: 0x002ACB34 File Offset: 0x002AAD34
		protected SPBasePermissions GetRootAttrAsPermissions(string attrName)
		{
			return SPUtility.XmlAttrAsPermissions(this.XmlDefinition, attrName);
		}

		// Token: 0x0600591F RID: 22815 RVA: 0x002ACB42 File Offset: 0x002AAD42
		protected bool GetRootAttrIsTrue(string attrName)
		{
			return SPUtility.XmlIsAttrTrue(this.XmlDefinition, attrName);
		}

		// Token: 0x06005920 RID: 22816 RVA: 0x002ACB50 File Offset: 0x002AAD50
		protected bool GetRootAttrIsFalse(string attrName)
		{
			return SPUtility.XmlIsAttrFalse(this.XmlDefinition, attrName);
		}

		// Token: 0x06005921 RID: 22817 RVA: 0x002ACB60 File Offset: 0x002AAD60
		internal static SPElementDefinition CreateAppropriateElementType(XmlNode xnElementDefinition, XmlNode xnElementDefinitionUnlocalized, SPFeatureDefinition featdef, SPElementManifest mfst)
		{
			SPElementDefinition spelementDefinition = null;
			Dictionary<string, Type> elementTypesDict = SPElementDefinition.ElementTypesDict;
			if (elementTypesDict.ContainsKey(xnElementDefinition.Name))
			{
				Type type = elementTypesDict[xnElementDefinition.Name];
				spelementDefinition = (SPElementDefinition)Activator.CreateInstance(type);
				spelementDefinition.XmlDefinition = xnElementDefinition;
				spelementDefinition.XmlDefinitionWithResourceTokens = xnElementDefinitionUnlocalized;
				spelementDefinition.FeatureDefinition = featdef;
				spelementDefinition.ElementManifest = mfst;
			}
			return spelementDefinition;
		}

		// Token: 0x06005922 RID: 22818 RVA: 0x002ACBB9 File Offset: 0x002AADB9
		internal SPElementDefinition()
		{
		}

		// Token: 0x06005923 RID: 22819 RVA: 0x002ACBC1 File Offset: 0x002AADC1
		internal virtual void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webapp, SPSite site, SPWeb web, bool fForce)
		{
		}

		// Token: 0x06005924 RID: 22820 RVA: 0x002ACBC3 File Offset: 0x002AADC3
		internal virtual void ElementDeactivating(SPSqlCommand sqlcmdAppendOnly, SPWebApplication webapp, SPSite site, SPWeb web, bool fForce)
		{
		}

		// Token: 0x06005925 RID: 22821 RVA: 0x002ACBC8 File Offset: 0x002AADC8
		internal virtual void Validate()
		{
			Type type = base.GetType();
			SPFeatureDefinition featureDefinition = this.FeatureDefinition;
			SPFeatureScope scope = this.FeatureDefinition.Scope;
			bool flag;
			if (type == typeof(SPContentTypeBindingElement) || type == typeof(SPEventElement) || type == typeof(SPListInstanceElement) || type == typeof(SPListTemplateElement) || type == typeof(SPModuleElement) || type == typeof(SPFieldElement) || type == typeof(SPPropertyBagElement) || type == typeof(SPWorkflowActionsElement) || type == typeof(SPWorkflowActions4Element) || type == typeof(SPContentTypeElement))
			{
				flag = scope == SPFeatureScope.Web || scope == SPFeatureScope.Site;
			}
			else if (type == typeof(SPWorkflowElement))
			{
				flag = scope == SPFeatureScope.Site;
			}
			else if (type == typeof(SPCustomViewElement) || type == typeof(SPBdcModelElement))
			{
				flag = scope == SPFeatureScope.Web;
			}
			else if (type == typeof(SPDocumentConverterElement))
			{
				flag = scope == SPFeatureScope.WebApplication;
			}
			else if (type == typeof(SPTemplateAssociationElement))
			{
				flag = scope == SPFeatureScope.Site || scope == SPFeatureScope.WebApplication || scope == SPFeatureScope.Farm;
			}
			else if (type == typeof(SPControlElement) || type == typeof(SPCustomActionElement) || type == typeof(SPCustomActionGroupElement) || type == typeof(SPHideCustomActionElement) || type == typeof(WebPartAdderExtensionElement) || type == typeof(SPClientWebPartElement))
			{
				flag = true;
			}
			else if (type == typeof(SPWebTemplateElement))
			{
				flag = SPFeatureScope.Site == scope || scope == SPFeatureScope.Farm || SPFeatureScope.Web == scope;
			}
			else if (type == typeof(SPWorkflowAssociationElement))
			{
				flag = SPFeatureScope.Web == scope;
			}
			else
			{
				flag = !(type == typeof(SPEmailTemplateElement)) || scope == SPFeatureScope.Farm || scope == SPFeatureScope.WebApplication;
			}
			if (!flag)
			{
				string name = this.m_xnDefinition.Name;
				string text = scope.ToString();
				ULS.SendTraceTag(895840631U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Element with type '{0}' occurring in Feature '{1}' (id '{2}'), manifest '{3}' has invalid scope '{4}'.", new object[]
				{
					name,
					featureDefinition.DisplayName,
					featureDefinition.Id,
					this.ElementManifest.FeatureRelativePath,
					text
				});
				throw new InvalidOperationException(SPResource.GetString("InvalidFeatureElementScope", new object[] { name, text }));
			}
		}

		// Token: 0x06005926 RID: 22822 RVA: 0x002ACEB8 File Offset: 0x002AB0B8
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

		// Token: 0x06005927 RID: 22823 RVA: 0x002ACEF4 File Offset: 0x002AB0F4
		private static void EnsureElementTypeDict()
		{
			if (SPElementDefinition.s_dictElementTypes == null)
			{
				Interlocked.CompareExchange<Dictionary<string, Type>>(ref SPElementDefinition.s_dictElementTypes, new Dictionary<string, Type>
				{
					{
						SPClientWebPartElement.RootTag,
						typeof(SPClientWebPartElement)
					},
					{
						SPContentTypeBindingElement.RootTag,
						typeof(SPContentTypeBindingElement)
					},
					{
						SPContentTypeElement.RootTag,
						typeof(SPContentTypeElement)
					},
					{
						SPControlElement.RootTag,
						typeof(SPControlElement)
					},
					{
						SPCustomActionElement.RootTag,
						typeof(SPCustomActionElement)
					},
					{
						SPCustomActionGroupElement.RootTag,
						typeof(SPCustomActionGroupElement)
					},
					{
						SPCustomViewElement.RootTag,
						typeof(SPCustomViewElement)
					},
					{
						SPDocumentConverterElement.RootTag,
						typeof(SPDocumentConverterElement)
					},
					{
						SPEventElement.RootTag,
						typeof(SPEventElement)
					},
					{
						SPFieldElement.RootTag,
						typeof(SPFieldElement)
					},
					{
						SPHideCustomActionElement.RootTag,
						typeof(SPHideCustomActionElement)
					},
					{
						SPListInstanceElement.RootTag,
						typeof(SPListInstanceElement)
					},
					{
						SPListTemplateElement.RootTag,
						typeof(SPListTemplateElement)
					},
					{
						SPModuleElement.RootTag,
						typeof(SPModuleElement)
					},
					{
						SPPropertyBagElement.RootTag,
						typeof(SPPropertyBagElement)
					},
					{
						SPWorkflowActionsElement.RootTag,
						typeof(SPWorkflowActionsElement)
					},
					{
						SPWorkflowActions4Element.RootTag,
						typeof(SPWorkflowActions4Element)
					},
					{
						SPTemplateAssociationElement.RootTag,
						typeof(SPTemplateAssociationElement)
					},
					{
						SPUserMigratorElement.RootTag,
						typeof(SPUserMigratorElement)
					},
					{
						SPGroupMigratorElement.RootTag,
						typeof(SPGroupMigratorElement)
					},
					{
						SPWorkflowElement.RootTag,
						typeof(SPWorkflowElement)
					},
					{
						WebPartAdderExtensionElement.RootTag,
						typeof(WebPartAdderExtensionElement)
					},
					{
						SPWebTemplateElement.RootTag,
						typeof(SPWebTemplateElement)
					},
					{
						SPWorkflowAssociationElement.RootTag,
						typeof(SPWorkflowAssociationElement)
					},
					{
						SPBdcModelElement.RootTag,
						typeof(SPBdcModelElement)
					},
					{
						SPEmailTemplateElement.RootTag,
						typeof(SPEmailTemplateElement)
					}
				}, null);
			}
		}

		// Token: 0x04003621 RID: 13857
		internal const string c_tagElements = "Elements";

		// Token: 0x04003622 RID: 13858
		internal const string c_attrId = "Id";

		// Token: 0x04003623 RID: 13859
		internal const string c_attrLocation = "Location";

		// Token: 0x04003624 RID: 13860
		internal const string c_attrGroupId = "GroupId";

		// Token: 0x04003625 RID: 13861
		internal const string c_attrMenuGroupId = "MenuGroupId";

		// Token: 0x04003626 RID: 13862
		private SPElementManifest m_mfst;

		// Token: 0x04003627 RID: 13863
		private XmlNode m_xnDefinition;

		// Token: 0x04003628 RID: 13864
		private XmlNode m_xnDefinitionUnlocalized;

		// Token: 0x04003629 RID: 13865
		private XmlNode m_xnDefinitionFixedUp;

		// Token: 0x0400362A RID: 13866
		private SPFeatureDefinition m_featdef;

		// Token: 0x0400362B RID: 13867
		private XmlNamespaceManager m_nsmgr;

		// Token: 0x0400362C RID: 13868
		private static Dictionary<string, Type> s_dictElementTypes;
	}
}
