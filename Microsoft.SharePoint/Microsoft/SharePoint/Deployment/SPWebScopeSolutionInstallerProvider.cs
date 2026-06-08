using System;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200182C RID: 6188
	internal sealed class SPWebScopeSolutionInstallerProvider
	{
		// Token: 0x0600FFBD RID: 65469 RVA: 0x00649A36 File Offset: 0x00647C36
		public static ISPWebScopeSolutionInstaller GetInstaller(SPWeb web)
		{
			return new SPWebScopeSolutionInstaller(web);
		}
	}
}
