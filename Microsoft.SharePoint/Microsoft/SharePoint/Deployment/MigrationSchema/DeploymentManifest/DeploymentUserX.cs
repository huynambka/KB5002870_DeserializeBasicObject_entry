using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200195A RID: 6490
	[DesignerCategory("code")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[Serializable]
	public class DeploymentUserX
	{
		// Token: 0x170050B7 RID: 20663
		// (get) Token: 0x0601056F RID: 66927 RVA: 0x00656176 File Offset: 0x00654376
		// (set) Token: 0x06010570 RID: 66928 RVA: 0x0065617E File Offset: 0x0065437E
		[XmlAttribute]
		public SecurityModificationType Operation
		{
			get
			{
				return this.operationField;
			}
			set
			{
				this.operationField = value;
			}
		}

		// Token: 0x170050B8 RID: 20664
		// (get) Token: 0x06010571 RID: 66929 RVA: 0x00656187 File Offset: 0x00654387
		// (set) Token: 0x06010572 RID: 66930 RVA: 0x0065618F File Offset: 0x0065438F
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

		// Token: 0x170050B9 RID: 20665
		// (get) Token: 0x06010573 RID: 66931 RVA: 0x00656198 File Offset: 0x00654398
		// (set) Token: 0x06010574 RID: 66932 RVA: 0x006561A0 File Offset: 0x006543A0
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

		// Token: 0x170050BA RID: 20666
		// (get) Token: 0x06010575 RID: 66933 RVA: 0x006561A9 File Offset: 0x006543A9
		// (set) Token: 0x06010576 RID: 66934 RVA: 0x006561B1 File Offset: 0x006543B1
		[XmlAttribute]
		public string Login
		{
			get
			{
				return this.loginField;
			}
			set
			{
				this.loginField = value;
			}
		}

		// Token: 0x170050BB RID: 20667
		// (get) Token: 0x06010577 RID: 66935 RVA: 0x006561BA File Offset: 0x006543BA
		// (set) Token: 0x06010578 RID: 66936 RVA: 0x006561C2 File Offset: 0x006543C2
		[XmlAttribute]
		public string Email
		{
			get
			{
				return this.emailField;
			}
			set
			{
				this.emailField = value;
			}
		}

		// Token: 0x170050BC RID: 20668
		// (get) Token: 0x06010579 RID: 66937 RVA: 0x006561CB File Offset: 0x006543CB
		// (set) Token: 0x0601057A RID: 66938 RVA: 0x006561D3 File Offset: 0x006543D3
		[XmlAttribute]
		public string SystemId
		{
			get
			{
				return this.systemIdField;
			}
			set
			{
				this.systemIdField = value;
			}
		}

		// Token: 0x170050BD RID: 20669
		// (get) Token: 0x0601057B RID: 66939 RVA: 0x006561DC File Offset: 0x006543DC
		// (set) Token: 0x0601057C RID: 66940 RVA: 0x006561E4 File Offset: 0x006543E4
		[XmlAttribute]
		public bool IsDomainGroup
		{
			get
			{
				return this.isDomainGroupField;
			}
			set
			{
				this.isDomainGroupField = value;
			}
		}

		// Token: 0x170050BE RID: 20670
		// (get) Token: 0x0601057D RID: 66941 RVA: 0x006561ED File Offset: 0x006543ED
		// (set) Token: 0x0601057E RID: 66942 RVA: 0x006561F5 File Offset: 0x006543F5
		[XmlIgnore]
		public bool IsDomainGroupSpecified
		{
			get
			{
				return this.isDomainGroupFieldSpecified;
			}
			set
			{
				this.isDomainGroupFieldSpecified = value;
			}
		}

		// Token: 0x170050BF RID: 20671
		// (get) Token: 0x0601057F RID: 66943 RVA: 0x006561FE File Offset: 0x006543FE
		// (set) Token: 0x06010580 RID: 66944 RVA: 0x00656206 File Offset: 0x00654406
		[XmlAttribute]
		public bool IsSiteAdmin
		{
			get
			{
				return this.isSiteAdminField;
			}
			set
			{
				this.isSiteAdminField = value;
			}
		}

		// Token: 0x170050C0 RID: 20672
		// (get) Token: 0x06010581 RID: 66945 RVA: 0x0065620F File Offset: 0x0065440F
		// (set) Token: 0x06010582 RID: 66946 RVA: 0x00656217 File Offset: 0x00654417
		[XmlIgnore]
		public bool IsSiteAdminSpecified
		{
			get
			{
				return this.isSiteAdminFieldSpecified;
			}
			set
			{
				this.isSiteAdminFieldSpecified = value;
			}
		}

		// Token: 0x170050C1 RID: 20673
		// (get) Token: 0x06010583 RID: 66947 RVA: 0x00656220 File Offset: 0x00654420
		// (set) Token: 0x06010584 RID: 66948 RVA: 0x00656228 File Offset: 0x00654428
		[XmlAttribute]
		public bool IsDeleted
		{
			get
			{
				return this.isDeletedField;
			}
			set
			{
				this.isDeletedField = value;
			}
		}

		// Token: 0x170050C2 RID: 20674
		// (get) Token: 0x06010585 RID: 66949 RVA: 0x00656231 File Offset: 0x00654431
		// (set) Token: 0x06010586 RID: 66950 RVA: 0x00656239 File Offset: 0x00654439
		[XmlIgnore]
		public bool IsDeletedSpecified
		{
			get
			{
				return this.isDeletedFieldSpecified;
			}
			set
			{
				this.isDeletedFieldSpecified = value;
			}
		}

		// Token: 0x170050C3 RID: 20675
		// (get) Token: 0x06010587 RID: 66951 RVA: 0x00656242 File Offset: 0x00654442
		// (set) Token: 0x06010588 RID: 66952 RVA: 0x0065624A File Offset: 0x0065444A
		[XmlAttribute]
		public string MobilePhone
		{
			get
			{
				return this.mobilePhoneField;
			}
			set
			{
				this.mobilePhoneField = value;
			}
		}

		// Token: 0x170050C4 RID: 20676
		// (get) Token: 0x06010589 RID: 66953 RVA: 0x00656253 File Offset: 0x00654453
		// (set) Token: 0x0601058A RID: 66954 RVA: 0x0065625B File Offset: 0x0065445B
		[XmlAttribute]
		public string Flags
		{
			get
			{
				return this.flagsField;
			}
			set
			{
				this.flagsField = value;
			}
		}

		// Token: 0x0400A72D RID: 42797
		private SecurityModificationType operationField;

		// Token: 0x0400A72E RID: 42798
		private string idField;

		// Token: 0x0400A72F RID: 42799
		private string nameField;

		// Token: 0x0400A730 RID: 42800
		private string loginField;

		// Token: 0x0400A731 RID: 42801
		private string emailField;

		// Token: 0x0400A732 RID: 42802
		private string systemIdField;

		// Token: 0x0400A733 RID: 42803
		private bool isDomainGroupField;

		// Token: 0x0400A734 RID: 42804
		private bool isDomainGroupFieldSpecified;

		// Token: 0x0400A735 RID: 42805
		private bool isSiteAdminField;

		// Token: 0x0400A736 RID: 42806
		private bool isSiteAdminFieldSpecified;

		// Token: 0x0400A737 RID: 42807
		private bool isDeletedField;

		// Token: 0x0400A738 RID: 42808
		private bool isDeletedFieldSpecified;

		// Token: 0x0400A739 RID: 42809
		private string mobilePhoneField;

		// Token: 0x0400A73A RID: 42810
		private string flagsField;
	}
}
