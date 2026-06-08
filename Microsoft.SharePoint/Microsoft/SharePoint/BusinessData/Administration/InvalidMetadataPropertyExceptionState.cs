using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035D7 RID: 13783
	[DataContract(Name = "InvalidMetadataPropertyExceptionState", Namespace = "Microsoft.SharePoint.BusinessData")]
	internal class InvalidMetadataPropertyExceptionState : MetadataExceptionState
	{
		// Token: 0x1700A475 RID: 42101
		// (get) Token: 0x060200BF RID: 131263 RVA: 0x00B19C4E File Offset: 0x00B17E4E
		public override MetadataException ReconstructException
		{
			get
			{
				return new InvalidMetadataPropertyException(this);
			}
		}

		// Token: 0x0401A41C RID: 107548
		[DataMember]
		public string InvalidPropertyName;

		// Token: 0x0401A41D RID: 107549
		[DataMember]
		public string MetadataObjectName;
	}
}
