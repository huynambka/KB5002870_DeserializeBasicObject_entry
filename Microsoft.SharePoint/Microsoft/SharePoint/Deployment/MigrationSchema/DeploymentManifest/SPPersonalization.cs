using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001940 RID: 6464
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SPPersonalization
	{
		// Token: 0x1700502D RID: 20525
		// (get) Token: 0x06010442 RID: 66626 RVA: 0x00655779 File Offset: 0x00653979
		// (set) Token: 0x06010443 RID: 66627 RVA: 0x00655781 File Offset: 0x00653981
		[XmlAttribute]
		public string WebPartId
		{
			get
			{
				return this.webPartIdField;
			}
			set
			{
				this.webPartIdField = value;
			}
		}

		// Token: 0x1700502E RID: 20526
		// (get) Token: 0x06010444 RID: 66628 RVA: 0x0065578A File Offset: 0x0065398A
		// (set) Token: 0x06010445 RID: 66629 RVA: 0x00655792 File Offset: 0x00653992
		[XmlAttribute]
		public int UserId
		{
			get
			{
				return this.userIdField;
			}
			set
			{
				this.userIdField = value;
			}
		}

		// Token: 0x1700502F RID: 20527
		// (get) Token: 0x06010446 RID: 66630 RVA: 0x0065579B File Offset: 0x0065399B
		// (set) Token: 0x06010447 RID: 66631 RVA: 0x006557A3 File Offset: 0x006539A3
		[XmlAttribute]
		public string WebPartOrder
		{
			get
			{
				return this.webPartOrderField;
			}
			set
			{
				this.webPartOrderField = value;
			}
		}

		// Token: 0x17005030 RID: 20528
		// (get) Token: 0x06010448 RID: 66632 RVA: 0x006557AC File Offset: 0x006539AC
		// (set) Token: 0x06010449 RID: 66633 RVA: 0x006557B4 File Offset: 0x006539B4
		[XmlAttribute]
		public string WebPartZoneId
		{
			get
			{
				return this.webPartZoneIdField;
			}
			set
			{
				this.webPartZoneIdField = value;
			}
		}

		// Token: 0x17005031 RID: 20529
		// (get) Token: 0x0601044A RID: 66634 RVA: 0x006557BD File Offset: 0x006539BD
		// (set) Token: 0x0601044B RID: 66635 RVA: 0x006557C5 File Offset: 0x006539C5
		[XmlAttribute]
		public string IsIncluded
		{
			get
			{
				return this.isIncludedField;
			}
			set
			{
				this.isIncludedField = value;
			}
		}

		// Token: 0x17005032 RID: 20530
		// (get) Token: 0x0601044C RID: 66636 RVA: 0x006557CE File Offset: 0x006539CE
		// (set) Token: 0x0601044D RID: 66637 RVA: 0x006557D6 File Offset: 0x006539D6
		[XmlAttribute]
		public string FrameState
		{
			get
			{
				return this.frameStateField;
			}
			set
			{
				this.frameStateField = value;
			}
		}

		// Token: 0x17005033 RID: 20531
		// (get) Token: 0x0601044E RID: 66638 RVA: 0x006557DF File Offset: 0x006539DF
		// (set) Token: 0x0601044F RID: 66639 RVA: 0x006557E7 File Offset: 0x006539E7
		[XmlAttribute]
		public string UserProperties
		{
			get
			{
				return this.userPropertiesField;
			}
			set
			{
				this.userPropertiesField = value;
			}
		}

		// Token: 0x0400A696 RID: 42646
		private string webPartIdField;

		// Token: 0x0400A697 RID: 42647
		private int userIdField;

		// Token: 0x0400A698 RID: 42648
		private string webPartOrderField;

		// Token: 0x0400A699 RID: 42649
		private string webPartZoneIdField;

		// Token: 0x0400A69A RID: 42650
		private string isIncludedField;

		// Token: 0x0400A69B RID: 42651
		private string frameStateField;

		// Token: 0x0400A69C RID: 42652
		private string userPropertiesField;
	}
}
