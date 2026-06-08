using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Compliance.DLP
{
	// Token: 0x0200031F RID: 799
	[DataContract]
	public class ConditionMatchInfo : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x0600264D RID: 9805 RVA: 0x001EA0D3 File Offset: 0x001E82D3
		// (set) Token: 0x0600264E RID: 9806 RVA: 0x001EA0DB File Offset: 0x001E82DB
		[DataMember(EmitDefaultValue = false)]
		public List<SensitiveInformationInfo> SensitiveInformation { get; set; }

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x0600264F RID: 9807 RVA: 0x001EA0E4 File Offset: 0x001E82E4
		// (set) Token: 0x06002650 RID: 9808 RVA: 0x001EA0EC File Offset: 0x001E82EC
		[DataMember(EmitDefaultValue = false, Name = "<DocumentProperties>")]
		public List<NameValuePair> DocumentProperties { get; set; }

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x06002651 RID: 9809 RVA: 0x001EA0F5 File Offset: 0x001E82F5
		// (set) Token: 0x06002652 RID: 9810 RVA: 0x001EA0FD File Offset: 0x001E82FD
		[DataMember(EmitDefaultValue = false)]
		public List<NameValuePair> OtherConditions { get; set; }

		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x06002653 RID: 9811 RVA: 0x001EA106 File Offset: 0x001E8306
		// (set) Token: 0x06002654 RID: 9812 RVA: 0x001EA10E File Offset: 0x001E830E
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x06002655 RID: 9813 RVA: 0x001EA117 File Offset: 0x001E8317
		public virtual void Initialize()
		{
		}

		// Token: 0x06002656 RID: 9814 RVA: 0x001EA119 File Offset: 0x001E8319
		public virtual void Validate()
		{
		}

		// Token: 0x06002657 RID: 9815 RVA: 0x001EA11B File Offset: 0x001E831B
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
