using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Dispatcher;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B45 RID: 2885
	internal sealed class SPIisWebServiceInstanceProvider : IInstanceProvider
	{
		// Token: 0x06007B7C RID: 31612 RVA: 0x0038BCEA File Offset: 0x00389EEA
		public object GetInstance(InstanceContext instanceContext, Message message)
		{
			return SPIisWebServiceApplication.Current;
		}

		// Token: 0x06007B7D RID: 31613 RVA: 0x0038BCF1 File Offset: 0x00389EF1
		public object GetInstance(InstanceContext instanceContext)
		{
			return this.GetInstance(instanceContext, null);
		}

		// Token: 0x06007B7E RID: 31614 RVA: 0x0038BCFB File Offset: 0x00389EFB
		public void ReleaseInstance(InstanceContext instanceContext, object instance)
		{
		}
	}
}
