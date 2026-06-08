using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.AppManagement
{
	// Token: 0x020038AC RID: 14508
	[DataContract(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
	internal class AppManagementServiceFault
	{
		// Token: 0x060219E6 RID: 137702 RVA: 0x00BBB2EC File Offset: 0x00BB94EC
		public AppManagementServiceFault(AppManagementServiceException appManagementServiceException)
		{
			this.Message = appManagementServiceException.Message;
		}

		// Token: 0x1700A8E5 RID: 43237
		// (get) Token: 0x060219E7 RID: 137703 RVA: 0x00BBB300 File Offset: 0x00BB9500
		// (set) Token: 0x060219E8 RID: 137704 RVA: 0x00BBB308 File Offset: 0x00BB9508
		[DataMember]
		public string Message { get; set; }

		// Token: 0x060219E9 RID: 137705 RVA: 0x00BBB311 File Offset: 0x00BB9511
		public AppManagementServiceException GetAppManagementServiceException()
		{
			return new AppManagementServiceException(this.Message);
		}
	}
}
