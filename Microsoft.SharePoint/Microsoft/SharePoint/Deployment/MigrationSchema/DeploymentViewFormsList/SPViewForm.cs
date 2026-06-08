using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentViewFormsList
{
	// Token: 0x02001986 RID: 6534
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:deployment-viewformlist-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public class SPViewForm
	{
		// Token: 0x17005225 RID: 21029
		// (get) Token: 0x06010868 RID: 67688 RVA: 0x00657AAC File Offset: 0x00655CAC
		// (set) Token: 0x06010869 RID: 67689 RVA: 0x00657AB4 File Offset: 0x00655CB4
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

		// Token: 0x17005226 RID: 21030
		// (get) Token: 0x0601086A RID: 67690 RVA: 0x00657ABD File Offset: 0x00655CBD
		// (set) Token: 0x0601086B RID: 67691 RVA: 0x00657AC5 File Offset: 0x00655CC5
		[XmlAttribute]
		public string Type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x0400A8F6 RID: 43254
		private string idField;

		// Token: 0x0400A8F7 RID: 43255
		private string typeField;
	}
}
