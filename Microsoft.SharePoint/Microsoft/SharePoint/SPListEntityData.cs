using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001522 RID: 5410
	[ClientCallableType(Name = "ListEntityData", ServerTypeId = "{c2bb2cd4-16ac-485b-8dbd-10c8f856af27}", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, ValueObject = true)]
	internal class SPListEntityData
	{
		// Token: 0x17004420 RID: 17440
		// (get) Token: 0x0600DD7A RID: 56698 RVA: 0x00572A32 File Offset: 0x00570C32
		// (set) Token: 0x0600DD7B RID: 56699 RVA: 0x00572A3A File Offset: 0x00570C3A
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public string Title { get; set; }

		// Token: 0x17004421 RID: 17441
		// (get) Token: 0x0600DD7C RID: 56700 RVA: 0x00572A43 File Offset: 0x00570C43
		// (set) Token: 0x0600DD7D RID: 56701 RVA: 0x00572A4B File Offset: 0x00570C4B
		[ClientCallable]
		public string Description { get; set; }

		// Token: 0x17004422 RID: 17442
		// (get) Token: 0x0600DD7E RID: 56702 RVA: 0x00572A54 File Offset: 0x00570C54
		// (set) Token: 0x0600DD7F RID: 56703 RVA: 0x00572A5C File Offset: 0x00570C5C
		[ClientCallable]
		public Guid TemplateFeatureId { get; set; }

		// Token: 0x17004423 RID: 17443
		// (get) Token: 0x0600DD80 RID: 56704 RVA: 0x00572A65 File Offset: 0x00570C65
		// (set) Token: 0x0600DD81 RID: 56705 RVA: 0x00572A6D File Offset: 0x00570C6D
		[ClientCallable]
		public int BaseTemplate { get; set; }

		// Token: 0x17004424 RID: 17444
		// (get) Token: 0x0600DD82 RID: 56706 RVA: 0x00572A76 File Offset: 0x00570C76
		// (set) Token: 0x0600DD83 RID: 56707 RVA: 0x00572A7E File Offset: 0x00570C7E
		[ClientCallable]
		public string SchemaXml { get; set; }
	}
}
