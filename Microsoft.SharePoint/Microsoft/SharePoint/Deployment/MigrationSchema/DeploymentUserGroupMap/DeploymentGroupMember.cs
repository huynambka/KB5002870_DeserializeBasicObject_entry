using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentUserGroupMap
{
	// Token: 0x02001983 RID: 6531
	[XmlType(Namespace = "urn:deployment-usergroupmap-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class DeploymentGroupMember
	{
		// Token: 0x17005214 RID: 21012
		// (get) Token: 0x06010843 RID: 67651 RVA: 0x00657973 File Offset: 0x00655B73
		// (set) Token: 0x06010844 RID: 67652 RVA: 0x0065797B File Offset: 0x00655B7B
		[XmlAttribute]
		public string UserId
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

		// Token: 0x0400A8E5 RID: 43237
		private string userIdField;
	}
}
