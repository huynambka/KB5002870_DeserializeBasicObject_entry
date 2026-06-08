using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("4011FE03-0881-4211-8709-4BABC8A50EA2")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPWebDMSRefreshJobDefinition : SPJobDefinition
{
	internal const string DefaultName = "job-webdms-refresh";

	public override string DisplayName => SPResource.GetString("TimerJobTitleWebDMSRefresh");

	public override string Description => SPResource.GetString("SPWebDMSRefreshJobDefinitionJobDescription");

	public SPWebDMSRefreshJobDefinition()
	{
	}

	public SPWebDMSRefreshJobDefinition(SPWebApplication webapp)
		: base("job-webdms-refresh", webapp, null, SPJobLockType.Job)
	{
	}

	public override void Execute(Guid targetInstanceId)
	{
		using (SecurityContext.RevertToSelf())
		{
			foreach (SPSite site in base.WebApplication.Sites)
			{
				try
				{
					site.RefreshEmailEnabledObjects();
				}
				finally
				{
					site.Dispose();
				}
			}
		}
	}
}
