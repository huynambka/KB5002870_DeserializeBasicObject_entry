using System;

namespace Microsoft.SharePoint
{
	// Token: 0x0200124D RID: 4685
	internal sealed class AccessRequestsSecurityEventReceiver : SPSecurityEventReceiver
	{
		// Token: 0x0600B9D9 RID: 47577 RVA: 0x004B71EC File Offset: 0x004B53EC
		public override void InheritanceReset(SPSecurityEventProperties properties)
		{
			base.InheritanceReset(properties);
			if (properties.ObjectType == SPObjectType.Web)
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					using (SPSite spsite = new SPSite(properties.Web.Site.ID))
					{
						using (SPWeb spweb = spsite.OpenWeb(properties.Web.ServerRelativeUrl))
						{
							bool allowUnsafeUpdates = spweb.AllowUnsafeUpdates;
							spweb.AllowUnsafeUpdates = true;
							SPAccessRequestsUtility.DeleteAccessRequestsList(spweb);
							spweb.AllowUnsafeUpdates = allowUnsafeUpdates;
						}
					}
				});
			}
		}
	}
}
