using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02002452 RID: 9298
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPWikiWelcomeFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x06016E0A RID: 93706 RVA: 0x008BCD14 File Offset: 0x008BAF14
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			SPWeb spweb = (SPWeb)properties.Feature.Parent;
			SPFolder rootFolder = spweb.RootFolder;
			rootFolder.WelcomePage = SPUtility.GetLocalizedString("$Resources:core,WikiWebLibPages_Folder;/$Resources:core,WikiPageHomePageName;.aspx", "core", spweb.Language);
			rootFolder.Update();
		}

		// Token: 0x06016E0B RID: 93707 RVA: 0x008BCD5A File Offset: 0x008BAF5A
		public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
		{
		}

		// Token: 0x06016E0C RID: 93708 RVA: 0x008BCD5C File Offset: 0x008BAF5C
		public override void FeatureInstalled(SPFeatureReceiverProperties properties)
		{
		}

		// Token: 0x06016E0D RID: 93709 RVA: 0x008BCD5E File Offset: 0x008BAF5E
		public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
		{
		}
	}
}
