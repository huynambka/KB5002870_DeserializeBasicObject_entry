using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001933 RID: 6451
	[DebuggerStepThrough]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DesignerCategory("code")]
	[Serializable]
	public class SPEventReceiverDefinition
	{
		// Token: 0x17004FAB RID: 20395
		// (get) Token: 0x06010336 RID: 66358 RVA: 0x00654E85 File Offset: 0x00653085
		// (set) Token: 0x06010337 RID: 66359 RVA: 0x00654E8D File Offset: 0x0065308D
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

		// Token: 0x17004FAC RID: 20396
		// (get) Token: 0x06010338 RID: 66360 RVA: 0x00654E96 File Offset: 0x00653096
		// (set) Token: 0x06010339 RID: 66361 RVA: 0x00654E9E File Offset: 0x0065309E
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

		// Token: 0x17004FAD RID: 20397
		// (get) Token: 0x0601033A RID: 66362 RVA: 0x00654EA7 File Offset: 0x006530A7
		// (set) Token: 0x0601033B RID: 66363 RVA: 0x00654EAF File Offset: 0x006530AF
		[XmlAttribute]
		public string WebId
		{
			get
			{
				return this.webIdField;
			}
			set
			{
				this.webIdField = value;
			}
		}

		// Token: 0x17004FAE RID: 20398
		// (get) Token: 0x0601033C RID: 66364 RVA: 0x00654EB8 File Offset: 0x006530B8
		// (set) Token: 0x0601033D RID: 66365 RVA: 0x00654EC0 File Offset: 0x006530C0
		[XmlAttribute]
		public string HostId
		{
			get
			{
				return this.hostIdField;
			}
			set
			{
				this.hostIdField = value;
			}
		}

		// Token: 0x17004FAF RID: 20399
		// (get) Token: 0x0601033E RID: 66366 RVA: 0x00654EC9 File Offset: 0x006530C9
		// (set) Token: 0x0601033F RID: 66367 RVA: 0x00654ED1 File Offset: 0x006530D1
		[XmlAttribute]
		public SPEventHostType HostType
		{
			get
			{
				return this.hostTypeField;
			}
			set
			{
				this.hostTypeField = value;
			}
		}

		// Token: 0x17004FB0 RID: 20400
		// (get) Token: 0x06010340 RID: 66368 RVA: 0x00654EDA File Offset: 0x006530DA
		// (set) Token: 0x06010341 RID: 66369 RVA: 0x00654EE2 File Offset: 0x006530E2
		[XmlAttribute]
		public SPEventReceiverSynchronization Synchronization
		{
			get
			{
				return this.synchronizationField;
			}
			set
			{
				this.synchronizationField = value;
			}
		}

		// Token: 0x17004FB1 RID: 20401
		// (get) Token: 0x06010342 RID: 66370 RVA: 0x00654EEB File Offset: 0x006530EB
		// (set) Token: 0x06010343 RID: 66371 RVA: 0x00654EF3 File Offset: 0x006530F3
		[XmlIgnore]
		public bool SynchronizationSpecified
		{
			get
			{
				return this.synchronizationFieldSpecified;
			}
			set
			{
				this.synchronizationFieldSpecified = value;
			}
		}

		// Token: 0x17004FB2 RID: 20402
		// (get) Token: 0x06010344 RID: 66372 RVA: 0x00654EFC File Offset: 0x006530FC
		// (set) Token: 0x06010345 RID: 66373 RVA: 0x00654F04 File Offset: 0x00653104
		[XmlAttribute]
		public SPEventReceiverType Type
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

		// Token: 0x17004FB3 RID: 20403
		// (get) Token: 0x06010346 RID: 66374 RVA: 0x00654F0D File Offset: 0x0065310D
		// (set) Token: 0x06010347 RID: 66375 RVA: 0x00654F15 File Offset: 0x00653115
		[XmlAttribute]
		public int SequenceNumber
		{
			get
			{
				return this.sequenceNumberField;
			}
			set
			{
				this.sequenceNumberField = value;
			}
		}

		// Token: 0x17004FB4 RID: 20404
		// (get) Token: 0x06010348 RID: 66376 RVA: 0x00654F1E File Offset: 0x0065311E
		// (set) Token: 0x06010349 RID: 66377 RVA: 0x00654F26 File Offset: 0x00653126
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

		// Token: 0x17004FB5 RID: 20405
		// (get) Token: 0x0601034A RID: 66378 RVA: 0x00654F2F File Offset: 0x0065312F
		// (set) Token: 0x0601034B RID: 66379 RVA: 0x00654F37 File Offset: 0x00653137
		[XmlAttribute]
		public string Assembly
		{
			get
			{
				return this.assemblyField;
			}
			set
			{
				this.assemblyField = value;
			}
		}

		// Token: 0x17004FB6 RID: 20406
		// (get) Token: 0x0601034C RID: 66380 RVA: 0x00654F40 File Offset: 0x00653140
		// (set) Token: 0x0601034D RID: 66381 RVA: 0x00654F48 File Offset: 0x00653148
		[XmlAttribute]
		public string Class
		{
			get
			{
				return this.classField;
			}
			set
			{
				this.classField = value;
			}
		}

		// Token: 0x17004FB7 RID: 20407
		// (get) Token: 0x0601034E RID: 66382 RVA: 0x00654F51 File Offset: 0x00653151
		// (set) Token: 0x0601034F RID: 66383 RVA: 0x00654F59 File Offset: 0x00653159
		[XmlAttribute]
		public string SolutionId
		{
			get
			{
				return this.solutionIdField;
			}
			set
			{
				this.solutionIdField = value;
			}
		}

		// Token: 0x17004FB8 RID: 20408
		// (get) Token: 0x06010350 RID: 66384 RVA: 0x00654F62 File Offset: 0x00653162
		// (set) Token: 0x06010351 RID: 66385 RVA: 0x00654F6A File Offset: 0x0065316A
		[XmlAttribute]
		public string Data
		{
			get
			{
				return this.dataField;
			}
			set
			{
				this.dataField = value;
			}
		}

		// Token: 0x17004FB9 RID: 20409
		// (get) Token: 0x06010352 RID: 66386 RVA: 0x00654F73 File Offset: 0x00653173
		// (set) Token: 0x06010353 RID: 66387 RVA: 0x00654F7B File Offset: 0x0065317B
		[XmlAttribute]
		public string Filter
		{
			get
			{
				return this.filterField;
			}
			set
			{
				this.filterField = value;
			}
		}

		// Token: 0x17004FBA RID: 20410
		// (get) Token: 0x06010354 RID: 66388 RVA: 0x00654F84 File Offset: 0x00653184
		// (set) Token: 0x06010355 RID: 66389 RVA: 0x00654F8C File Offset: 0x0065318C
		[XmlAttribute]
		public int Credential
		{
			get
			{
				return this.credentialField;
			}
			set
			{
				this.credentialField = value;
			}
		}

		// Token: 0x17004FBB RID: 20411
		// (get) Token: 0x06010356 RID: 66390 RVA: 0x00654F95 File Offset: 0x00653195
		// (set) Token: 0x06010357 RID: 66391 RVA: 0x00654F9D File Offset: 0x0065319D
		[XmlIgnore]
		public bool CredentialSpecified
		{
			get
			{
				return this.credentialFieldSpecified;
			}
			set
			{
				this.credentialFieldSpecified = value;
			}
		}

		// Token: 0x17004FBC RID: 20412
		// (get) Token: 0x06010358 RID: 66392 RVA: 0x00654FA6 File Offset: 0x006531A6
		// (set) Token: 0x06010359 RID: 66393 RVA: 0x00654FAE File Offset: 0x006531AE
		[XmlAttribute]
		public int ItemId
		{
			get
			{
				return this.itemIdField;
			}
			set
			{
				this.itemIdField = value;
			}
		}

		// Token: 0x17004FBD RID: 20413
		// (get) Token: 0x0601035A RID: 66394 RVA: 0x00654FB7 File Offset: 0x006531B7
		// (set) Token: 0x0601035B RID: 66395 RVA: 0x00654FBF File Offset: 0x006531BF
		[XmlIgnore]
		public bool ItemIdSpecified
		{
			get
			{
				return this.itemIdFieldSpecified;
			}
			set
			{
				this.itemIdFieldSpecified = value;
			}
		}

		// Token: 0x0400A590 RID: 42384
		private string idField;

		// Token: 0x0400A591 RID: 42385
		private string nameField;

		// Token: 0x0400A592 RID: 42386
		private string webIdField;

		// Token: 0x0400A593 RID: 42387
		private string hostIdField;

		// Token: 0x0400A594 RID: 42388
		private SPEventHostType hostTypeField;

		// Token: 0x0400A595 RID: 42389
		private SPEventReceiverSynchronization synchronizationField;

		// Token: 0x0400A596 RID: 42390
		private bool synchronizationFieldSpecified;

		// Token: 0x0400A597 RID: 42391
		private SPEventReceiverType typeField;

		// Token: 0x0400A598 RID: 42392
		private int sequenceNumberField;

		// Token: 0x0400A599 RID: 42393
		private string urlField;

		// Token: 0x0400A59A RID: 42394
		private string assemblyField;

		// Token: 0x0400A59B RID: 42395
		private string classField;

		// Token: 0x0400A59C RID: 42396
		private string solutionIdField;

		// Token: 0x0400A59D RID: 42397
		private string dataField;

		// Token: 0x0400A59E RID: 42398
		private string filterField;

		// Token: 0x0400A59F RID: 42399
		private int credentialField;

		// Token: 0x0400A5A0 RID: 42400
		private bool credentialFieldSpecified;

		// Token: 0x0400A5A1 RID: 42401
		private int itemIdField;

		// Token: 0x0400A5A2 RID: 42402
		private bool itemIdFieldSpecified;
	}
}
