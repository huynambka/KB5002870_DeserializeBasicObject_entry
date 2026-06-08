using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Portal.SiteDirectory;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class SitesListFeatureHandler : SPFeatureReceiver
{
	private const string MicrosoftPortalAssembly = "Microsoft.SharePoint.Portal, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	private static Guid featureGuid = new Guid("{A311BF68-C990-4da3-89B3-88989A3D7721}");

	public static Guid FeatureGuid => featureGuid;

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)7065), "properties");
		}
		if (properties.Feature == null)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)7065), "properties.Feature");
		}
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			return;
		}
		SPListCollection lists = val.Lists;
		SPList val2 = null;
		bool flag = false;
		val2 = SiteDirectoryUtil.GetSiteDirectoryList(val);
		if (val2 == null)
		{
			string localizedString = SPUtility.GetLocalizedString("$Resources:spscore,SitesOnet_SitesList_Title;", (string)null, val.Language);
			string localizedString2 = SPUtility.GetLocalizedString("$Resources:spscore,SitesOnet_SitesList_Description;", (string)null, val.Language);
			Guid guid = lists.Add(localizedString, localizedString2, "SitesList", "", 300, "");
			val2 = lists[guid];
		}
		try
		{
			if (val2 != null)
			{
				string localizedString3 = SPUtility.GetLocalizedString("$Resources:spscore,SetupMySite;", (string)null, val.Language);
				string text = StringUtils.ConcatUrls(val.ServerRelativeUrl, "_layouts/mysite.aspx?Redirect=1") + ", " + SPUtility.GetLocalizedString("$Resources:spscore,SetupMySite;", (string)null, val.Language);
				string localizedString4 = SPUtility.GetLocalizedString("$Resources:spscore,SitesList_TopTasks_Text;", (string)null, val.Language);
				SPListItem val3 = val2.AddItem();
				((SPItem)val3)["Title"] = localizedString3;
				((SPItem)val3)["URL"] = text;
				((SPItem)val3)["TasksAndTools"] = localizedString4;
				if (((SPSecurableObject)val2).DoesUserHavePermissions((SPBasePermissions)16))
				{
					val3.ModerationInformation.Status = (SPModerationStatusType)0;
				}
				((SPItem)val3).Update();
				SPEventReceiverDefinitionCollection eventReceivers = val2.EventReceivers;
				SPEventReceiverDefinition val4 = eventReceivers.Add();
				val4.Name = "Sites List Event Reciever";
				val4.Type = (SPEventReceiverType)10101;
				val4.Assembly = "Microsoft.SharePoint.Portal, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
				val4.Class = "Microsoft.SharePoint.Portal.SitesListEventReciever";
				val4.SequenceNumber = 1100;
				val4.Update();
			}
		}
		catch (ArgumentException)
		{
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}
}
