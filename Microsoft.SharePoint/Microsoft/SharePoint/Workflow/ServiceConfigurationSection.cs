using System;
using System.Configuration;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024E4 RID: 9444
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	internal sealed class ServiceConfigurationSection : ConfigurationSection
	{
		// Token: 0x17006E84 RID: 28292
		// (get) Token: 0x06017203 RID: 94723 RVA: 0x008D4853 File Offset: 0x008D2A53
		[ConfigurationProperty("", IsDefaultCollection = true)]
		public ServiceConfigurationElements PluggedServices
		{
			get
			{
				return (ServiceConfigurationElements)base[""];
			}
		}
	}
}
