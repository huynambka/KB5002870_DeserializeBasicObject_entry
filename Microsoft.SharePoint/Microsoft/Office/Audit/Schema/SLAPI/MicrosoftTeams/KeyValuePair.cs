using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.MicrosoftTeams
{
	// Token: 0x02000359 RID: 857
	[DataContract]
	public class KeyValuePair : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x060028A8 RID: 10408 RVA: 0x001EB799 File Offset: 0x001E9999
		// (set) Token: 0x060028A9 RID: 10409 RVA: 0x001EB7A1 File Offset: 0x001E99A1
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string Key { get; set; }

		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x060028AA RID: 10410 RVA: 0x001EB7AA File Offset: 0x001E99AA
		// (set) Token: 0x060028AB RID: 10411 RVA: 0x001EB7B2 File Offset: 0x001E99B2
		[DataMember(EmitDefaultValue = false, Name = "<Value>")]
		public string Value { get; set; }

		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x060028AC RID: 10412 RVA: 0x001EB7BB File Offset: 0x001E99BB
		// (set) Token: 0x060028AD RID: 10413 RVA: 0x001EB7C3 File Offset: 0x001E99C3
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x060028AE RID: 10414 RVA: 0x001EB7CC File Offset: 0x001E99CC
		public virtual void Initialize()
		{
		}

		// Token: 0x060028AF RID: 10415 RVA: 0x001EB7CE File Offset: 0x001E99CE
		public virtual void Validate()
		{
		}

		// Token: 0x060028B0 RID: 10416 RVA: 0x001EB7D0 File Offset: 0x001E99D0
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
