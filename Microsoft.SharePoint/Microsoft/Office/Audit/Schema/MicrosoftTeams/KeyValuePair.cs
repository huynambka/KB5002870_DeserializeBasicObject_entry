using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.MicrosoftTeams
{
	// Token: 0x02000355 RID: 853
	[DataContract]
	public class KeyValuePair : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x0600288E RID: 10382 RVA: 0x001EB6D8 File Offset: 0x001E98D8
		// (set) Token: 0x0600288F RID: 10383 RVA: 0x001EB6E0 File Offset: 0x001E98E0
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string Key { get; set; }

		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x06002890 RID: 10384 RVA: 0x001EB6E9 File Offset: 0x001E98E9
		// (set) Token: 0x06002891 RID: 10385 RVA: 0x001EB6F1 File Offset: 0x001E98F1
		[DataMember(EmitDefaultValue = false)]
		public string Value { get; set; }

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x06002892 RID: 10386 RVA: 0x001EB6FA File Offset: 0x001E98FA
		// (set) Token: 0x06002893 RID: 10387 RVA: 0x001EB702 File Offset: 0x001E9902
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x06002894 RID: 10388 RVA: 0x001EB70B File Offset: 0x001E990B
		public virtual void Initialize()
		{
		}

		// Token: 0x06002895 RID: 10389 RVA: 0x001EB70D File Offset: 0x001E990D
		public virtual void Validate()
		{
		}

		// Token: 0x06002896 RID: 10390 RVA: 0x001EB70F File Offset: 0x001E990F
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
