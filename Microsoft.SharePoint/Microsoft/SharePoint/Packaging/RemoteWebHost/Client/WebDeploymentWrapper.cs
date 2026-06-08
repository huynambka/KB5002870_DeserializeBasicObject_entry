using System;
using System.Reflection;

namespace Microsoft.SharePoint.Packaging.RemoteWebHost.Client
{
	// Token: 0x02000CE6 RID: 3302
	internal class WebDeploymentWrapper
	{
		// Token: 0x17002A6B RID: 10859
		// (get) Token: 0x06008DB5 RID: 36277 RVA: 0x003E1AD8 File Offset: 0x003DFCD8
		public static Assembly WebDeployAssembly
		{
			get
			{
				if (WebDeploymentWrapper._webDeployAssembly == null)
				{
					WebDeploymentWrapper._webDeployAssembly = Assembly.Load(WebDeploymentWrapper.WebDeployFullAssemblyName);
				}
				return WebDeploymentWrapper._webDeployAssembly;
			}
		}

		// Token: 0x04004F35 RID: 20277
		public static string WebDeployAssemblyName = "Microsoft.Web.Deployment";

		// Token: 0x04004F36 RID: 20278
		public static string WebDeployFullAssemblyName = "Microsoft.Web.Deployment, Version=8.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35, processorArchitecture=MSIL";

		// Token: 0x04004F37 RID: 20279
		private static Assembly _webDeployAssembly;
	}
}
