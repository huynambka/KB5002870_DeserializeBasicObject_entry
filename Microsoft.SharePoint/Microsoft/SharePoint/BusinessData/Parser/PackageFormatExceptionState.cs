using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.BusinessData.Administration;

namespace Microsoft.SharePoint.BusinessData.Parser
{
	// Token: 0x020036C4 RID: 14020
	[DataContract(Name = "PackageFormatExceptionState", Namespace = "Microsoft.SharePoint.BusinessData")]
	internal class PackageFormatExceptionState
	{
		// Token: 0x1700A5C6 RID: 42438
		// (get) Token: 0x0602076C RID: 132972 RVA: 0x00B3EB10 File Offset: 0x00B3CD10
		public virtual PackageFormatException ReconstructException
		{
			get
			{
				if (this.SerializedInnerSystemException != null)
				{
					MetadataException reconstructException = this.SerializedInnerSystemException.ReconstructException;
					return new PackageFormatException(this, reconstructException);
				}
				return new PackageFormatException(this);
			}
		}

		// Token: 0x0401A8C9 RID: 108745
		[DataMember]
		public string[] ParseErrors;

		// Token: 0x0401A8CA RID: 108746
		[DataMember]
		public string ServerStackTrace;

		// Token: 0x0401A8CB RID: 108747
		[DataMember]
		public string Message;

		// Token: 0x0401A8CC RID: 108748
		[DataMember]
		public MetadataExceptionState SerializedInnerSystemException;
	}
}
