using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001937 RID: 6455
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SPFieldCollection
	{
		// Token: 0x17004FBE RID: 20414
		// (get) Token: 0x0601035D RID: 66397 RVA: 0x00654FD0 File Offset: 0x006531D0
		// (set) Token: 0x0601035E RID: 66398 RVA: 0x00654FD8 File Offset: 0x006531D8
		[XmlElement("FieldRef")]
		public SPFieldLink[] FieldRef
		{
			get
			{
				return this.fieldRefField;
			}
			set
			{
				this.fieldRefField = value;
			}
		}

		// Token: 0x17004FBF RID: 20415
		// (get) Token: 0x0601035F RID: 66399 RVA: 0x00654FE1 File Offset: 0x006531E1
		// (set) Token: 0x06010360 RID: 66400 RVA: 0x00654FE9 File Offset: 0x006531E9
		[XmlElement("Field")]
		public SPField[] Field
		{
			get
			{
				return this.fieldField;
			}
			set
			{
				this.fieldField = value;
			}
		}

		// Token: 0x17004FC0 RID: 20416
		// (get) Token: 0x06010361 RID: 66401 RVA: 0x00654FF2 File Offset: 0x006531F2
		// (set) Token: 0x06010362 RID: 66402 RVA: 0x00654FFA File Offset: 0x006531FA
		[XmlText]
		public string[] Text
		{
			get
			{
				return this.textField;
			}
			set
			{
				this.textField = value;
			}
		}

		// Token: 0x0400A5F5 RID: 42485
		private SPFieldLink[] fieldRefField;

		// Token: 0x0400A5F6 RID: 42486
		private SPField[] fieldField;

		// Token: 0x0400A5F7 RID: 42487
		private string[] textField;
	}
}
