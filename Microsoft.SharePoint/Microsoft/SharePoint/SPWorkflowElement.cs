using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020024F4 RID: 9460
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPWorkflowElement : SPElementDefinition, IComparable<SPWorkflowElement>
	{
		// Token: 0x17006ED2 RID: 28370
		// (get) Token: 0x060172C1 RID: 94913 RVA: 0x008D7ED0 File Offset: 0x008D60D0
		internal static string RootTag
		{
			get
			{
				return "Workflow";
			}
		}

		// Token: 0x17006ED3 RID: 28371
		// (get) Token: 0x060172C2 RID: 94914 RVA: 0x008D7ED7 File Offset: 0x008D60D7
		internal string Name
		{
			get
			{
				return base.GetRootAttrVal("Name");
			}
		}

		// Token: 0x17006ED4 RID: 28372
		// (get) Token: 0x060172C3 RID: 94915 RVA: 0x008D7EE4 File Offset: 0x008D60E4
		internal string Description
		{
			get
			{
				return base.GetRootAttrVal("Description");
			}
		}

		// Token: 0x17006ED5 RID: 28373
		// (get) Token: 0x060172C4 RID: 94916 RVA: 0x008D7EF1 File Offset: 0x008D60F1
		internal string AssociationUrl
		{
			get
			{
				return base.GetRootAttrVal("AssociationUrl");
			}
		}

		// Token: 0x17006ED6 RID: 28374
		// (get) Token: 0x060172C5 RID: 94917 RVA: 0x008D7EFE File Offset: 0x008D60FE
		internal string InstantiationUrl
		{
			get
			{
				return base.GetRootAttrVal("InstantiationUrl");
			}
		}

		// Token: 0x17006ED7 RID: 28375
		// (get) Token: 0x060172C6 RID: 94918 RVA: 0x008D7F0B File Offset: 0x008D610B
		internal string ModificationUrl
		{
			get
			{
				return base.GetRootAttrVal("ModificationUrl");
			}
		}

		// Token: 0x17006ED8 RID: 28376
		// (get) Token: 0x060172C7 RID: 94919 RVA: 0x008D7F18 File Offset: 0x008D6118
		internal string StatusUrl
		{
			get
			{
				return base.GetRootAttrVal("StatusUrl");
			}
		}

		// Token: 0x17006ED9 RID: 28377
		// (get) Token: 0x060172C8 RID: 94920 RVA: 0x008D7F25 File Offset: 0x008D6125
		internal string TaskListContentTypeId
		{
			get
			{
				return base.GetRootAttrVal("TaskListContentTypeId");
			}
		}

		// Token: 0x17006EDA RID: 28378
		// (get) Token: 0x060172C9 RID: 94921 RVA: 0x008D7F32 File Offset: 0x008D6132
		internal string CodeBesideClass
		{
			get
			{
				return base.GetRootAttrVal("CodeBesideClass");
			}
		}

		// Token: 0x17006EDB RID: 28379
		// (get) Token: 0x060172CA RID: 94922 RVA: 0x008D7F3F File Offset: 0x008D613F
		internal string CodeBesideAssembly
		{
			get
			{
				return base.GetRootAttrVal("CodeBesideAssembly");
			}
		}

		// Token: 0x17006EDC RID: 28380
		// (get) Token: 0x060172CB RID: 94923 RVA: 0x008D7F4C File Offset: 0x008D614C
		internal string AssociationData
		{
			get
			{
				string text = SPElementDefinition.WssPrefix + "AssociationData";
				XmlNode xmlNode = base.XmlDefinition.SelectSingleNode(text, base.NamespaceManager);
				if (xmlNode != null)
				{
					return xmlNode.InnerXml;
				}
				return null;
			}
		}

		// Token: 0x17006EDD RID: 28381
		// (get) Token: 0x060172CC RID: 94924 RVA: 0x008D7F88 File Offset: 0x008D6188
		internal XmlNode Metadata
		{
			get
			{
				string text = SPElementDefinition.WssPrefix + "MetaData";
				return base.XmlDefinition.SelectSingleNode(text, base.NamespaceManager);
			}
		}

		// Token: 0x17006EDE RID: 28382
		// (get) Token: 0x060172CD RID: 94925 RVA: 0x008D7FBC File Offset: 0x008D61BC
		internal XmlNode Categories
		{
			get
			{
				string text = SPElementDefinition.WssPrefix + "Categories";
				return base.XmlDefinition.SelectSingleNode(text, base.NamespaceManager);
			}
		}

		// Token: 0x060172CE RID: 94926 RVA: 0x008D7FED File Offset: 0x008D61ED
		int IComparable<SPWorkflowElement>.CompareTo(SPWorkflowElement other)
		{
			return this.Name.CompareTo(other.Name);
		}

		// Token: 0x060172CF RID: 94927 RVA: 0x008D8000 File Offset: 0x008D6200
		internal override void ElementDeactivating(SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb web, bool fForce)
		{
			string id = base.Id;
			sqlcmdAppendOnly.AppendQuery("EXEC proc_DisableAssociationsForTemplate ");
			sqlcmdAppendOnly.AppendGuid(site.ID, true);
			sqlcmdAppendOnly.AppendQuotedIdentifier(id);
			sqlcmdAppendOnly.AppendQuery("\n");
		}
	}
}
