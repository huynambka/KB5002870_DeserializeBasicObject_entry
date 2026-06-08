using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema
{
	// Token: 0x020002CB RID: 715
	[DataContract]
	public class NameValuePair : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x06002366 RID: 9062 RVA: 0x001E85A7 File Offset: 0x001E67A7
		// (set) Token: 0x06002367 RID: 9063 RVA: 0x001E85AF File Offset: 0x001E67AF
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string Name { get; set; }

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x06002368 RID: 9064 RVA: 0x001E85B8 File Offset: 0x001E67B8
		// (set) Token: 0x06002369 RID: 9065 RVA: 0x001E85C0 File Offset: 0x001E67C0
		[DataMember(EmitDefaultValue = false)]
		public string Value { get; set; }

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x0600236A RID: 9066 RVA: 0x001E85C9 File Offset: 0x001E67C9
		// (set) Token: 0x0600236B RID: 9067 RVA: 0x001E85D1 File Offset: 0x001E67D1
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x0600236C RID: 9068 RVA: 0x001E85DA File Offset: 0x001E67DA
		public virtual void Initialize()
		{
		}

		// Token: 0x0600236D RID: 9069 RVA: 0x001E85DC File Offset: 0x001E67DC
		public virtual void Validate()
		{
		}

		// Token: 0x0600236E RID: 9070 RVA: 0x001E85DE File Offset: 0x001E67DE
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
