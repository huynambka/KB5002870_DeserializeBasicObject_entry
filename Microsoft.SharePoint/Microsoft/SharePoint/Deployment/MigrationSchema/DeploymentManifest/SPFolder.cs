using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001942 RID: 6466
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SPFolder
	{
		// Token: 0x1700503C RID: 20540
		// (get) Token: 0x06010462 RID: 66658 RVA: 0x00655893 File Offset: 0x00653A93
		// (set) Token: 0x06010463 RID: 66659 RVA: 0x0065589B File Offset: 0x00653A9B
		[XmlArrayItem("Property", IsNullable = false)]
		public DictionaryEntry[] Properties
		{
			get
			{
				return this.propertiesField;
			}
			set
			{
				this.propertiesField = value;
			}
		}

		// Token: 0x1700503D RID: 20541
		// (get) Token: 0x06010464 RID: 66660 RVA: 0x006558A4 File Offset: 0x00653AA4
		// (set) Token: 0x06010465 RID: 66661 RVA: 0x006558AC File Offset: 0x00653AAC
		[XmlAttribute]
		public string Id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x1700503E RID: 20542
		// (get) Token: 0x06010466 RID: 66662 RVA: 0x006558B5 File Offset: 0x00653AB5
		// (set) Token: 0x06010467 RID: 66663 RVA: 0x006558BD File Offset: 0x00653ABD
		[XmlAttribute]
		public string Name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x1700503F RID: 20543
		// (get) Token: 0x06010468 RID: 66664 RVA: 0x006558C6 File Offset: 0x00653AC6
		// (set) Token: 0x06010469 RID: 66665 RVA: 0x006558CE File Offset: 0x00653ACE
		[XmlAttribute]
		public string Url
		{
			get
			{
				return this.urlField;
			}
			set
			{
				this.urlField = value;
			}
		}

		// Token: 0x17005040 RID: 20544
		// (get) Token: 0x0601046A RID: 66666 RVA: 0x006558D7 File Offset: 0x00653AD7
		// (set) Token: 0x0601046B RID: 66667 RVA: 0x006558DF File Offset: 0x00653ADF
		[XmlAttribute]
		public string ParentFolderId
		{
			get
			{
				return this.parentFolderIdField;
			}
			set
			{
				this.parentFolderIdField = value;
			}
		}

		// Token: 0x17005041 RID: 20545
		// (get) Token: 0x0601046C RID: 66668 RVA: 0x006558E8 File Offset: 0x00653AE8
		// (set) Token: 0x0601046D RID: 66669 RVA: 0x006558F0 File Offset: 0x00653AF0
		[XmlAttribute]
		public string ParentWebId
		{
			get
			{
				return this.parentWebIdField;
			}
			set
			{
				this.parentWebIdField = value;
			}
		}

		// Token: 0x17005042 RID: 20546
		// (get) Token: 0x0601046E RID: 66670 RVA: 0x006558F9 File Offset: 0x00653AF9
		// (set) Token: 0x0601046F RID: 66671 RVA: 0x00655901 File Offset: 0x00653B01
		[XmlAttribute]
		public string ParentWebUrl
		{
			get
			{
				return this.parentWebUrlField;
			}
			set
			{
				this.parentWebUrlField = value;
			}
		}

		// Token: 0x17005043 RID: 20547
		// (get) Token: 0x06010470 RID: 66672 RVA: 0x0065590A File Offset: 0x00653B0A
		// (set) Token: 0x06010471 RID: 66673 RVA: 0x00655912 File Offset: 0x00653B12
		[XmlAttribute]
		public string ContainingDocumentLibrary
		{
			get
			{
				return this.containingDocumentLibraryField;
			}
			set
			{
				this.containingDocumentLibraryField = value;
			}
		}

		// Token: 0x17005044 RID: 20548
		// (get) Token: 0x06010472 RID: 66674 RVA: 0x0065591B File Offset: 0x00653B1B
		// (set) Token: 0x06010473 RID: 66675 RVA: 0x00655923 File Offset: 0x00653B23
		[XmlAttribute]
		public string WelcomePageUrl
		{
			get
			{
				return this.welcomePageUrlField;
			}
			set
			{
				this.welcomePageUrlField = value;
			}
		}

		// Token: 0x17005045 RID: 20549
		// (get) Token: 0x06010474 RID: 66676 RVA: 0x0065592C File Offset: 0x00653B2C
		// (set) Token: 0x06010475 RID: 66677 RVA: 0x00655934 File Offset: 0x00653B34
		[XmlAttribute]
		public string WelcomePageParameters
		{
			get
			{
				return this.welcomePageParametersField;
			}
			set
			{
				this.welcomePageParametersField = value;
			}
		}

		// Token: 0x17005046 RID: 20550
		// (get) Token: 0x06010476 RID: 66678 RVA: 0x0065593D File Offset: 0x00653B3D
		// (set) Token: 0x06010477 RID: 66679 RVA: 0x00655945 File Offset: 0x00653B45
		[XmlAttribute]
		public int ListItemIntId
		{
			get
			{
				return this.listItemIntIdField;
			}
			set
			{
				this.listItemIntIdField = value;
			}
		}

		// Token: 0x17005047 RID: 20551
		// (get) Token: 0x06010478 RID: 66680 RVA: 0x0065594E File Offset: 0x00653B4E
		// (set) Token: 0x06010479 RID: 66681 RVA: 0x00655956 File Offset: 0x00653B56
		[XmlIgnore]
		public bool ListItemIntIdSpecified
		{
			get
			{
				return this.listItemIntIdFieldSpecified;
			}
			set
			{
				this.listItemIntIdFieldSpecified = value;
			}
		}

		// Token: 0x17005048 RID: 20552
		// (get) Token: 0x0601047A RID: 66682 RVA: 0x0065595F File Offset: 0x00653B5F
		// (set) Token: 0x0601047B RID: 66683 RVA: 0x00655967 File Offset: 0x00653B67
		[XmlAttribute]
		public string Author
		{
			get
			{
				return this.authorField;
			}
			set
			{
				this.authorField = value;
			}
		}

		// Token: 0x17005049 RID: 20553
		// (get) Token: 0x0601047C RID: 66684 RVA: 0x00655970 File Offset: 0x00653B70
		// (set) Token: 0x0601047D RID: 66685 RVA: 0x00655978 File Offset: 0x00653B78
		[XmlAttribute]
		public string ModifiedBy
		{
			get
			{
				return this.modifiedByField;
			}
			set
			{
				this.modifiedByField = value;
			}
		}

		// Token: 0x1700504A RID: 20554
		// (get) Token: 0x0601047E RID: 66686 RVA: 0x00655981 File Offset: 0x00653B81
		// (set) Token: 0x0601047F RID: 66687 RVA: 0x00655989 File Offset: 0x00653B89
		[XmlAttribute]
		public DateTime TimeCreated
		{
			get
			{
				return this.timeCreatedField;
			}
			set
			{
				this.timeCreatedField = value;
			}
		}

		// Token: 0x1700504B RID: 20555
		// (get) Token: 0x06010480 RID: 66688 RVA: 0x00655992 File Offset: 0x00653B92
		// (set) Token: 0x06010481 RID: 66689 RVA: 0x0065599A File Offset: 0x00653B9A
		[XmlIgnore]
		public bool TimeCreatedSpecified
		{
			get
			{
				return this.timeCreatedFieldSpecified;
			}
			set
			{
				this.timeCreatedFieldSpecified = value;
			}
		}

		// Token: 0x1700504C RID: 20556
		// (get) Token: 0x06010482 RID: 66690 RVA: 0x006559A3 File Offset: 0x00653BA3
		// (set) Token: 0x06010483 RID: 66691 RVA: 0x006559AB File Offset: 0x00653BAB
		[XmlAttribute]
		public DateTime TimeLastModified
		{
			get
			{
				return this.timeLastModifiedField;
			}
			set
			{
				this.timeLastModifiedField = value;
			}
		}

		// Token: 0x1700504D RID: 20557
		// (get) Token: 0x06010484 RID: 66692 RVA: 0x006559B4 File Offset: 0x00653BB4
		// (set) Token: 0x06010485 RID: 66693 RVA: 0x006559BC File Offset: 0x00653BBC
		[XmlIgnore]
		public bool TimeLastModifiedSpecified
		{
			get
			{
				return this.timeLastModifiedFieldSpecified;
			}
			set
			{
				this.timeLastModifiedFieldSpecified = value;
			}
		}

		// Token: 0x1700504E RID: 20558
		// (get) Token: 0x06010486 RID: 66694 RVA: 0x006559C5 File Offset: 0x00653BC5
		// (set) Token: 0x06010487 RID: 66695 RVA: 0x006559CD File Offset: 0x00653BCD
		[XmlAttribute]
		public string ProgId
		{
			get
			{
				return this.progIdField;
			}
			set
			{
				this.progIdField = value;
			}
		}

		// Token: 0x1700504F RID: 20559
		// (get) Token: 0x06010488 RID: 66696 RVA: 0x006559D6 File Offset: 0x00653BD6
		// (set) Token: 0x06010489 RID: 66697 RVA: 0x006559DE File Offset: 0x00653BDE
		[XmlAttribute]
		public string SortBehavior
		{
			get
			{
				return this.sortBehaviorField;
			}
			set
			{
				this.sortBehaviorField = value;
			}
		}

		// Token: 0x0400A6A5 RID: 42661
		private DictionaryEntry[] propertiesField;

		// Token: 0x0400A6A6 RID: 42662
		private string idField;

		// Token: 0x0400A6A7 RID: 42663
		private string nameField;

		// Token: 0x0400A6A8 RID: 42664
		private string urlField;

		// Token: 0x0400A6A9 RID: 42665
		private string parentFolderIdField;

		// Token: 0x0400A6AA RID: 42666
		private string parentWebIdField;

		// Token: 0x0400A6AB RID: 42667
		private string parentWebUrlField;

		// Token: 0x0400A6AC RID: 42668
		private string containingDocumentLibraryField;

		// Token: 0x0400A6AD RID: 42669
		private string welcomePageUrlField;

		// Token: 0x0400A6AE RID: 42670
		private string welcomePageParametersField;

		// Token: 0x0400A6AF RID: 42671
		private int listItemIntIdField;

		// Token: 0x0400A6B0 RID: 42672
		private bool listItemIntIdFieldSpecified;

		// Token: 0x0400A6B1 RID: 42673
		private string authorField;

		// Token: 0x0400A6B2 RID: 42674
		private string modifiedByField;

		// Token: 0x0400A6B3 RID: 42675
		private DateTime timeCreatedField;

		// Token: 0x0400A6B4 RID: 42676
		private bool timeCreatedFieldSpecified;

		// Token: 0x0400A6B5 RID: 42677
		private DateTime timeLastModifiedField;

		// Token: 0x0400A6B6 RID: 42678
		private bool timeLastModifiedFieldSpecified;

		// Token: 0x0400A6B7 RID: 42679
		private string progIdField;

		// Token: 0x0400A6B8 RID: 42680
		private string sortBehaviorField;
	}
}
