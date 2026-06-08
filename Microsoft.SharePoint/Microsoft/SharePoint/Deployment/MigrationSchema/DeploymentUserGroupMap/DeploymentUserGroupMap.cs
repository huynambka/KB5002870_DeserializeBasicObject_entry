using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentUserGroupMap
{
	// Token: 0x02001981 RID: 6529
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlRoot("UserGroupMap", Namespace = "urn:deployment-usergroupmap-schema", IsNullable = false)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:deployment-usergroupmap-schema")]
	[Serializable]
	public class DeploymentUserGroupMap
	{
		// Token: 0x17005205 RID: 20997
		// (get) Token: 0x06010823 RID: 67619 RVA: 0x00657864 File Offset: 0x00655A64
		// (set) Token: 0x06010824 RID: 67620 RVA: 0x0065786C File Offset: 0x00655A6C
		[XmlArrayItem("User", IsNullable = false)]
		public DeploymentUser[] Users
		{
			get
			{
				return this.usersField;
			}
			set
			{
				this.usersField = value;
			}
		}

		// Token: 0x17005206 RID: 20998
		// (get) Token: 0x06010825 RID: 67621 RVA: 0x00657875 File Offset: 0x00655A75
		// (set) Token: 0x06010826 RID: 67622 RVA: 0x0065787D File Offset: 0x00655A7D
		[XmlArrayItem("Group", IsNullable = false)]
		public DeploymentGroup[] Groups
		{
			get
			{
				return this.groupsField;
			}
			set
			{
				this.groupsField = value;
			}
		}

		// Token: 0x0400A8D6 RID: 43222
		private DeploymentUser[] usersField;

		// Token: 0x0400A8D7 RID: 43223
		private DeploymentGroup[] groupsField;
	}
}
