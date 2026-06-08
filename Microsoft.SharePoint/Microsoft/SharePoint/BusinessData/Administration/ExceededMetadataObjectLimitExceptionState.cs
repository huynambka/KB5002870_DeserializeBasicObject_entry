using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035CD RID: 13773
	[DataContract(Name = "ExceededMetadataObjectLimitExceptionState", Namespace = "Microsoft.SharePoint.BusinessData")]
	internal class ExceededMetadataObjectLimitExceptionState : MetadataExceptionState
	{
		// Token: 0x1700A463 RID: 42083
		// (get) Token: 0x06020069 RID: 131177 RVA: 0x00B1844C File Offset: 0x00B1664C
		public override MetadataException ReconstructException
		{
			get
			{
				return new ExceededMetadataObjectLimitException(this);
			}
		}

		// Token: 0x0401A3FF RID: 107519
		[DataMember]
		public int Limit;
	}
}
