using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema
{
	// Token: 0x020002D1 RID: 721
	[DataContract]
	public class AuditRecord : BaseAuditRecord
	{
		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x06002370 RID: 9072 RVA: 0x001E85EE File Offset: 0x001E67EE
		// (set) Token: 0x06002371 RID: 9073 RVA: 0x001E85F6 File Offset: 0x001E67F6
		[DataMember(EmitDefaultValue = false)]
		public string ObjectId { get; set; }

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x06002372 RID: 9074 RVA: 0x001E85FF File Offset: 0x001E67FF
		// (set) Token: 0x06002373 RID: 9075 RVA: 0x001E8607 File Offset: 0x001E6807
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string UserId { get; set; }

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x06002374 RID: 9076 RVA: 0x001E8610 File Offset: 0x001E6810
		// (set) Token: 0x06002375 RID: 9077 RVA: 0x001E8618 File Offset: 0x001E6818
		[DataMember(EmitDefaultValue = false)]
		public string ClientIP { get; set; }

		// Token: 0x06002376 RID: 9078 RVA: 0x001E8621 File Offset: 0x001E6821
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002377 RID: 9079 RVA: 0x001E8629 File Offset: 0x001E6829
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x06002378 RID: 9080 RVA: 0x001E8631 File Offset: 0x001E6831
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x06002379 RID: 9081 RVA: 0x001E863A File Offset: 0x001E683A
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
