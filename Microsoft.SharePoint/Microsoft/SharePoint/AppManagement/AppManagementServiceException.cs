using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.AppManagement
{
	// Token: 0x020038A4 RID: 14500
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public class AppManagementServiceException : Exception
	{
		// Token: 0x060219A2 RID: 137634 RVA: 0x00BBA197 File Offset: 0x00BB8397
		public AppManagementServiceException()
		{
		}

		// Token: 0x060219A3 RID: 137635 RVA: 0x00BBA19F File Offset: 0x00BB839F
		public AppManagementServiceException(string message)
			: base(message)
		{
		}

		// Token: 0x060219A4 RID: 137636 RVA: 0x00BBA1A8 File Offset: 0x00BB83A8
		public AppManagementServiceException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x060219A5 RID: 137637 RVA: 0x00BBA1B2 File Offset: 0x00BB83B2
		protected AppManagementServiceException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x060219A6 RID: 137638 RVA: 0x00BBA1BC File Offset: 0x00BB83BC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
		}

		// Token: 0x060219A7 RID: 137639 RVA: 0x00BBA1C8 File Offset: 0x00BB83C8
		internal FaultException<AppManagementServiceFault> GetFaultException()
		{
			AppManagementServiceFault appManagementServiceFault = new AppManagementServiceFault(this);
			return new FaultException<AppManagementServiceFault>(appManagementServiceFault, appManagementServiceFault.Message);
		}
	}
}
