using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035C4 RID: 13764
	[DataContract(Name = "ConcurrentModificationExceptionState", Namespace = "Microsoft.SharePoint.BusinessData")]
	internal class ConcurrentModificationExceptionState : MetadataExceptionState
	{
		// Token: 0x1700A442 RID: 42050
		// (get) Token: 0x0601FFF2 RID: 131058 RVA: 0x00B15F10 File Offset: 0x00B14110
		public override MetadataException ReconstructException
		{
			get
			{
				return new ConcurrentModificationException(this);
			}
		}

		// Token: 0x0401A3D6 RID: 107478
		[DataMember]
		public uint MetadataObjectId;
	}
}
