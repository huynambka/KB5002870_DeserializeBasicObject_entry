using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035D5 RID: 13781
	[DataContract(Name = "InvalidMetadataObjectExceptionState", Namespace = "Microsoft.SharePoint.BusinessData")]
	internal class InvalidMetadataObjectExceptionState : MetadataExceptionState
	{
		// Token: 0x1700A46F RID: 42095
		// (get) Token: 0x060200A9 RID: 131241 RVA: 0x00B1964C File Offset: 0x00B1784C
		public override MetadataException ReconstructException
		{
			get
			{
				return new InvalidMetadataObjectException(this);
			}
		}

		// Token: 0x0401A416 RID: 107542
		[DataMember]
		public string InvalidFieldName;

		// Token: 0x0401A417 RID: 107543
		[DataMember]
		public string InvalidMetadataObjectName;

		// Token: 0x0401A418 RID: 107544
		[DataMember]
		public uint InvalidMetadataObjectId;
	}
}
