using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035DF RID: 13791
	[DataContract(Name = "MetadataObjectNotFoundExceptionState", Namespace = "Microsoft.SharePoint.BusinessData")]
	internal class MetadataObjectNotFoundExceptionState : MetadataExceptionState
	{
		// Token: 0x1700A48B RID: 42123
		// (get) Token: 0x0602011E RID: 131358 RVA: 0x00B1B765 File Offset: 0x00B19965
		public override MetadataException ReconstructException
		{
			get
			{
				return new MetadataObjectNotFoundException(this);
			}
		}

		// Token: 0x0401A433 RID: 107571
		[DataMember]
		public string SearchCriteria;
	}
}
