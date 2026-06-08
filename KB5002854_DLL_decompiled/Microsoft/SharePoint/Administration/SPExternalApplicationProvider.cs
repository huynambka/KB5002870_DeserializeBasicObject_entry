using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPExternalApplicationProvider : SPAutoSerializingObject
{
	private class SPDefaultExternalApplicationProvider : SPExternalApplicationProvider
	{
		public override SPExternalApplicationRegistrationInformation GetRegistrationInformation(SPWeb web)
		{
			string text = web.ServerRelativeUrl;
			if (!text.EndsWith("/"))
			{
				text += "/";
			}
			text = text + SPUtility.GetLayoutsFolder(web) + "/newslwp.aspx";
			string hyperlinkText = SPResource.GetString("ConfigSilverlightWebPartHyperlinkText");
			int result;
			int result2;
			if (SPWebService.ContentService.ExternalApplicationSettings.Enabled)
			{
				if (!int.TryParse(SPResource.GetString("ConfigSilverlightWebPartDialogWidthWithAppXml"), out result))
				{
					result = 750;
				}
				if (!int.TryParse(SPResource.GetString("ConfigSilverlightWebPartDialogHeightWithAppXml"), out result2))
				{
					result2 = 500;
				}
			}
			else
			{
				if (!int.TryParse(SPResource.GetString("ConfigSilverlightWebPartDialogWidth"), out result))
				{
					result = 550;
				}
				if (!int.TryParse(SPResource.GetString("ConfigSilverlightWebPartDialogHeight"), out result2))
				{
					result2 = 350;
				}
			}
			SPExternalApplicationRegistrationInformation sPExternalApplicationRegistrationInformation = new SPExternalApplicationRegistrationInformation();
			sPExternalApplicationRegistrationInformation.DialogHeight = result2;
			sPExternalApplicationRegistrationInformation.DialogWidth = result;
			sPExternalApplicationRegistrationInformation.HyperlinkText = hyperlinkText;
			sPExternalApplicationRegistrationInformation.HyperlinkUrl = text;
			sPExternalApplicationRegistrationInformation.Description = SPResource.GetString("ConfigSilverlightWebPartDescription");
			return sPExternalApplicationRegistrationInformation;
		}

		public override SPExternalApplicationRequestResult OnApplicationWebPartCreateChildControls(SPExternalApplicationRequestProperties requestProperties)
		{
			return null;
		}
	}

	private static SPExternalApplicationProvider s_defaultProvider = new SPDefaultExternalApplicationProvider();

	internal static SPExternalApplicationProvider Provider
	{
		get
		{
			SPExternalApplicationProvider provider = SPWebService.ContentService.ExternalApplicationSettings.Provider;
			if (!SPWebService.ContentService.ExternalApplicationSettings.Enabled || provider == null)
			{
				provider = s_defaultProvider;
			}
			return provider;
		}
	}

	public abstract SPExternalApplicationRegistrationInformation GetRegistrationInformation(SPWeb web);

	public abstract SPExternalApplicationRequestResult OnApplicationWebPartCreateChildControls(SPExternalApplicationRequestProperties requestProperties);
}
