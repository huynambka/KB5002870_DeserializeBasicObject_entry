using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200089C RID: 2204
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPExternalApplicationProvider : SPAutoSerializingObject
	{
		// Token: 0x06005A1D RID: 23069
		public abstract SPExternalApplicationRegistrationInformation GetRegistrationInformation(SPWeb web);

		// Token: 0x06005A1E RID: 23070
		public abstract SPExternalApplicationRequestResult OnApplicationWebPartCreateChildControls(SPExternalApplicationRequestProperties requestProperties);

		// Token: 0x17001926 RID: 6438
		// (get) Token: 0x06005A1F RID: 23071 RVA: 0x002B3774 File Offset: 0x002B1974
		internal static SPExternalApplicationProvider Provider
		{
			get
			{
				SPExternalApplicationProvider provider = SPWebService.ContentService.ExternalApplicationSettings.Provider;
				if (!SPWebService.ContentService.ExternalApplicationSettings.Enabled || provider == null)
				{
					provider = SPExternalApplicationProvider.s_defaultProvider;
				}
				return provider;
			}
		}

		// Token: 0x04003695 RID: 13973
		private static SPExternalApplicationProvider s_defaultProvider = new SPExternalApplicationProvider.SPDefaultExternalApplicationProvider();

		// Token: 0x0200089D RID: 2205
		private class SPDefaultExternalApplicationProvider : SPExternalApplicationProvider
		{
			// Token: 0x06005A22 RID: 23074 RVA: 0x002B37C0 File Offset: 0x002B19C0
			public override SPExternalApplicationRegistrationInformation GetRegistrationInformation(SPWeb web)
			{
				string text = web.ServerRelativeUrl;
				if (!text.EndsWith("/"))
				{
					text += "/";
				}
				text = text + SPUtility.GetLayoutsFolder(web) + "/newslwp.aspx";
				string @string = SPResource.GetString("ConfigSilverlightWebPartHyperlinkText", new object[0]);
				int num;
				int num2;
				if (SPWebService.ContentService.ExternalApplicationSettings.Enabled)
				{
					if (!int.TryParse(SPResource.GetString("ConfigSilverlightWebPartDialogWidthWithAppXml", new object[0]), out num))
					{
						num = 750;
					}
					if (!int.TryParse(SPResource.GetString("ConfigSilverlightWebPartDialogHeightWithAppXml", new object[0]), out num2))
					{
						num2 = 500;
					}
				}
				else
				{
					if (!int.TryParse(SPResource.GetString("ConfigSilverlightWebPartDialogWidth", new object[0]), out num))
					{
						num = 550;
					}
					if (!int.TryParse(SPResource.GetString("ConfigSilverlightWebPartDialogHeight", new object[0]), out num2))
					{
						num2 = 350;
					}
				}
				return new SPExternalApplicationRegistrationInformation
				{
					DialogHeight = num2,
					DialogWidth = num,
					HyperlinkText = @string,
					HyperlinkUrl = text,
					Description = SPResource.GetString("ConfigSilverlightWebPartDescription", new object[0])
				};
			}

			// Token: 0x06005A23 RID: 23075 RVA: 0x002B38DF File Offset: 0x002B1ADF
			public override SPExternalApplicationRequestResult OnApplicationWebPartCreateChildControls(SPExternalApplicationRequestProperties requestProperties)
			{
				return null;
			}
		}
	}
}
