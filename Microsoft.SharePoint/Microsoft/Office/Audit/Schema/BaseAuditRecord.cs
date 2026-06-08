using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema
{
	// Token: 0x02000280 RID: 640
	[DataContract]
	public abstract class BaseAuditRecord : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x0600200E RID: 8206 RVA: 0x001D6339 File Offset: 0x001D4539
		public static int CurrentSchemaVersion
		{
			get
			{
				return BaseAuditRecord.schemaVersion;
			}
		}

		// Token: 0x0600200F RID: 8207 RVA: 0x001D6340 File Offset: 0x001D4540
		public virtual void Visit(IAuditRecordVisitor visitor)
		{
			throw new NotImplementedException("'Visit' method");
		}

		// Token: 0x06002010 RID: 8208 RVA: 0x001D634C File Offset: 0x001D454C
		private void Ctor()
		{
			this.Id = CombGuidGenerator.NewGuid();
			this.CreationTime = DateTime.UtcNow;
			this.Version = new int?(BaseAuditRecord.schemaVersion);
		}

		// Token: 0x06002011 RID: 8209 RVA: 0x001D6374 File Offset: 0x001D4574
		protected BaseAuditRecord()
		{
			this.Ctor();
		}

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x06002012 RID: 8210 RVA: 0x001D6382 File Offset: 0x001D4582
		// (set) Token: 0x06002013 RID: 8211 RVA: 0x001D638A File Offset: 0x001D458A
		[DataMember(IsRequired = true)]
		public Guid Id { get; set; }

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x06002014 RID: 8212 RVA: 0x001D6393 File Offset: 0x001D4593
		// (set) Token: 0x06002015 RID: 8213 RVA: 0x001D639B File Offset: 0x001D459B
		[DataMember(IsRequired = true)]
		public AuditLogRecordType RecordType { get; set; }

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x06002016 RID: 8214 RVA: 0x001D63A4 File Offset: 0x001D45A4
		// (set) Token: 0x06002017 RID: 8215 RVA: 0x001D63AC File Offset: 0x001D45AC
		[DataMember(IsRequired = true)]
		public DateTime CreationTime { get; set; }

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x06002018 RID: 8216 RVA: 0x001D63B5 File Offset: 0x001D45B5
		// (set) Token: 0x06002019 RID: 8217 RVA: 0x001D63BD File Offset: 0x001D45BD
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string Operation { get; set; }

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x0600201A RID: 8218 RVA: 0x001D63C6 File Offset: 0x001D45C6
		// (set) Token: 0x0600201B RID: 8219 RVA: 0x001D63CE File Offset: 0x001D45CE
		[DataMember(IsRequired = true)]
		public Guid OrganizationId { get; set; }

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x0600201C RID: 8220 RVA: 0x001D63D7 File Offset: 0x001D45D7
		// (set) Token: 0x0600201D RID: 8221 RVA: 0x001D63DF File Offset: 0x001D45DF
		[DataMember(IsRequired = true)]
		public UserType UserType { get; set; }

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x0600201E RID: 8222 RVA: 0x001D63E8 File Offset: 0x001D45E8
		// (set) Token: 0x0600201F RID: 8223 RVA: 0x001D63F0 File Offset: 0x001D45F0
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string UserKey { get; set; }

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x06002020 RID: 8224 RVA: 0x001D63F9 File Offset: 0x001D45F9
		// (set) Token: 0x06002021 RID: 8225 RVA: 0x001D6401 File Offset: 0x001D4601
		[DataMember(EmitDefaultValue = false)]
		public string Workload { get; set; }

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x06002022 RID: 8226 RVA: 0x001D640A File Offset: 0x001D460A
		// (set) Token: 0x06002023 RID: 8227 RVA: 0x001D6412 File Offset: 0x001D4612
		[DataMember(EmitDefaultValue = false)]
		public string ResultStatus { get; set; }

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x06002024 RID: 8228 RVA: 0x001D641B File Offset: 0x001D461B
		// (set) Token: 0x06002025 RID: 8229 RVA: 0x001D6423 File Offset: 0x001D4623
		[DataMember(EmitDefaultValue = false)]
		public int? Version { get; set; }

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x06002026 RID: 8230 RVA: 0x001D642C File Offset: 0x001D462C
		// (set) Token: 0x06002027 RID: 8231 RVA: 0x001D6434 File Offset: 0x001D4634
		[DataMember(EmitDefaultValue = false)]
		public ScopeType Scope { get; set; }

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x06002028 RID: 8232 RVA: 0x001D643D File Offset: 0x001D463D
		// (set) Token: 0x06002029 RID: 8233 RVA: 0x001D6445 File Offset: 0x001D4645
		[DataMember(EmitDefaultValue = false)]
		public PurposeType Purpose { get; set; }

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x0600202A RID: 8234 RVA: 0x001D644E File Offset: 0x001D464E
		// (set) Token: 0x0600202B RID: 8235 RVA: 0x001D6456 File Offset: 0x001D4656
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x0600202C RID: 8236 RVA: 0x001D645F File Offset: 0x001D465F
		public virtual void Initialize()
		{
		}

		// Token: 0x0600202D RID: 8237 RVA: 0x001D6461 File Offset: 0x001D4661
		public virtual void Validate()
		{
		}

		// Token: 0x040015DD RID: 5597
		private static int schemaVersion = 1;
	}
}
