using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.Compliance.DLP
{
	// Token: 0x020002ED RID: 749
	[DataContract]
	public class ClassificationInfo : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x06002480 RID: 9344 RVA: 0x001E8F4E File Offset: 0x001E714E
		// (set) Token: 0x06002481 RID: 9345 RVA: 0x001E8F56 File Offset: 0x001E7156
		[DataMember(EmitDefaultValue = false)]
		public List<SensitiveInformationInfo> SensitiveInformation { get; set; }

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x06002482 RID: 9346 RVA: 0x001E8F5F File Offset: 0x001E715F
		// (set) Token: 0x06002483 RID: 9347 RVA: 0x001E8F67 File Offset: 0x001E7167
		[DataMember(EmitDefaultValue = false)]
		public List<NameValuePair> DocumentProperties { get; set; }

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x06002484 RID: 9348 RVA: 0x001E8F70 File Offset: 0x001E7170
		// (set) Token: 0x06002485 RID: 9349 RVA: 0x001E8F78 File Offset: 0x001E7178
		[DataMember(EmitDefaultValue = false)]
		public List<NameValuePair> OtherConditions { get; set; }

		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x06002486 RID: 9350 RVA: 0x001E8F81 File Offset: 0x001E7181
		// (set) Token: 0x06002487 RID: 9351 RVA: 0x001E8F89 File Offset: 0x001E7189
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x06002488 RID: 9352 RVA: 0x001E8F92 File Offset: 0x001E7192
		public virtual void Initialize()
		{
		}

		// Token: 0x06002489 RID: 9353 RVA: 0x001E8F94 File Offset: 0x001E7194
		public virtual void Validate()
		{
		}

		// Token: 0x0600248A RID: 9354 RVA: 0x001E8F96 File Offset: 0x001E7196
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
