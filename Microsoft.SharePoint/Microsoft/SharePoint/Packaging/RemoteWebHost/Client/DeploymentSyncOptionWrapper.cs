using System;

namespace Microsoft.SharePoint.Packaging.RemoteWebHost.Client
{
	// Token: 0x02000CE4 RID: 3300
	internal class DeploymentSyncOptionWrapper
	{
		// Token: 0x17002A68 RID: 10856
		// (get) Token: 0x06008DAC RID: 36268 RVA: 0x003E19AC File Offset: 0x003DFBAC
		public static Type Type
		{
			get
			{
				if (DeploymentSyncOptionWrapper._type == null)
				{
					DeploymentSyncOptionWrapper._type = WebDeploymentWrapper.WebDeployAssembly.GetType(WebDeploymentWrapper.WebDeployAssemblyName + ".DeploymentSyncOptions");
				}
				return DeploymentSyncOptionWrapper._type;
			}
		}

		// Token: 0x06008DAD RID: 36269 RVA: 0x003E19DE File Offset: 0x003DFBDE
		public static object CreateDeploymentSyncOptions()
		{
			return Activator.CreateInstance(DeploymentSyncOptionWrapper.Type);
		}

		// Token: 0x04004F32 RID: 20274
		private static Type _type;
	}
}
