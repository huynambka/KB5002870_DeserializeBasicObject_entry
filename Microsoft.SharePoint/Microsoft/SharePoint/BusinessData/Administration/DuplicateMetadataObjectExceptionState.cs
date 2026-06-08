using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035C7 RID: 13767
	[DataContract(Name = "DuplicateMetadataObjectExceptionState", Namespace = "Microsoft.SharePoint.BusinessData")]
	internal class DuplicateMetadataObjectExceptionState : MetadataExceptionState
	{
		// Token: 0x1700A44B RID: 42059
		// (get) Token: 0x06020017 RID: 131095 RVA: 0x00B167DF File Offset: 0x00B149DF
		public override MetadataException ReconstructException
		{
			get
			{
				return new DuplicateMetadataObjectException(this);
			}
		}

		// Token: 0x0401A3DC RID: 107484
		[DataMember]
		public string DuplicateFieldName;

		// Token: 0x0401A3DD RID: 107485
		[DataMember]
		public string DuplicateMetadataObjectName;
	}
}
