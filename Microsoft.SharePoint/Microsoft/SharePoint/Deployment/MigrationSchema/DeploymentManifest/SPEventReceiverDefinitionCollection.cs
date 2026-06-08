using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001932 RID: 6450
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public class SPEventReceiverDefinitionCollection
	{
		// Token: 0x17004FAA RID: 20394
		// (get) Token: 0x06010333 RID: 66355 RVA: 0x00654E6C File Offset: 0x0065306C
		// (set) Token: 0x06010334 RID: 66356 RVA: 0x00654E74 File Offset: 0x00653074
		[XmlElement("EventReceiver")]
		public SPEventReceiverDefinition[] EventReceiver
		{
			get
			{
				return this.eventReceiverField;
			}
			set
			{
				this.eventReceiverField = value;
			}
		}

		// Token: 0x0400A58F RID: 42383
		private SPEventReceiverDefinition[] eventReceiverField;
	}
}
