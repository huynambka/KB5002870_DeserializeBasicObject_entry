using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Social;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal;

internal sealed class AnnouncementTilesFeatureReceiver : SPFeatureReceiver
{
	private const int MySiteHostWebTemplateID = 54;

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(2961760u, ULSCat.msoulscat_SPS_AnnouncementTiles, ULSTraceLevel.High, "FeatureActivated: START: AnnouncementTilesFeatureReceiver");
		if (properties.Feature.Parent == null || !(properties.Feature.Parent is SPWeb))
		{
			throw new ArgumentException("AnnouncementTilesFeatureReceiver: the parent of the feature is not an SPWeb as expected.");
		}
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			ULS.SendTraceTag(2961761u, ULSCat.msoulscat_SPS_AnnouncementTiles, ULSTraceLevel.High, "FeatureActivating: AnnouncementTilesReceiver could not resolve the scope of the activated feature to a web.");
			throw new InvalidOperationException("AnnouncementTilesReceiver.FeatureActivated: Web not found.");
		}
		try
		{
			int webTemplateId = val.WebTemplateId;
			if (webTemplateId != 54)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "FeatureUnsupportedInCurrentCompatibilityLevel", new object[0]));
			}
			ULS.SendTraceTag(2961762u, ULSCat.msoulscat_SPS_AnnouncementTiles, ULSTraceLevel.Monitorable, "AnnouncementTilesFeatureReceiver: Updating default page on MySite host to add AnnouncementTiles webpart on Web = [{0}]", val.Url);
			AddAnnouncementTilesWebPartToMySiteHostDefaultPage(val, CreateAnnouncementTilesWebPart());
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2961763u, ULSCat.msoulscat_SPS_AnnouncementTiles, ULSTraceLevel.High, "FeatureActivating: AnnouncementTilesFeatureReceiver Error: AnnouncementTilesFeature Activation - Exception [" + ex.ToString() + "]");
			throw;
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(2961792u, ULSCat.msoulscat_SPS_AnnouncementTiles, ULSTraceLevel.High, "FeatureDeactivating: START: AnnouncementTilesFeatureReceiver");
		if (properties.Feature.Parent == null || !(properties.Feature.Parent is SPWeb))
		{
			throw new ArgumentException("AnnouncementTilesFeatureReceiver: the parent of the feature is not an SPWeb as expected.");
		}
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			ULS.SendTraceTag(2961793u, ULSCat.msoulscat_SPS_AnnouncementTiles, ULSTraceLevel.High, "FeatureDeactivating: AnnouncementTilesReceiver could not resolve the scope of the activated feature to a web.");
			throw new InvalidOperationException("AnnouncementTilesReceiver.FeatureDeactivating: Web not found.");
		}
		try
		{
			DeleteAnnouncementTilesList(val);
			ULS.SendTraceTag(2961794u, ULSCat.msoulscat_SPS_AnnouncementTiles, ULSTraceLevel.Monitorable, "AnnouncementTilesFeatureReceiver: Removing AnnouncementTiles webpart from the default page on MySite host on Web = [{0}]", val.Url);
			RemoveAnnouncementTilesWebPartFromMySiteHostDefaultPage(val);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2961795u, ULSCat.msoulscat_SPS_AnnouncementTiles, ULSTraceLevel.High, "FeatureDeactivating: AnnouncementTilesFeatureReceiver Error: AnnouncementTilesFeature DeActivation - Exception [" + ex.ToString() + "]");
			throw;
		}
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
		((SPFeatureReceiver)this).FeatureInstalled(properties);
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
		((SPFeatureReceiver)this).FeatureUninstalling(properties);
	}

	private static AnnouncementTilesWebPart CreateAnnouncementTilesWebPart()
	{
		AnnouncementTilesWebPart announcementTilesWebPart = new AnnouncementTilesWebPart();
		((Part)(object)announcementTilesWebPart).ChromeType = PartChromeType.TitleOnly;
		((Part)(object)announcementTilesWebPart).Title = "$Resources:spscore,AnnouncementTiles_WebPart_DisplayName;";
		((Part)(object)announcementTilesWebPart).Description = "";
		return announcementTilesWebPart;
	}

	internal static void AddAnnouncementTilesWebPartToMySiteHostDefaultPage(SPWeb web, AnnouncementTilesWebPart webpart)
	{
		SPFile file = web.GetFile("default.aspx");
		AddAnnouncementTilesWebPartToHomePage(web, file, webpart);
	}

	internal static void AddAnnouncementTilesWebPartToHomePage(SPWeb web, SPFile homePage, AnnouncementTilesWebPart webpart)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		if (homePage == null || !homePage.Exists)
		{
			return;
		}
		if ((int)homePage.CheckOutType != 2)
		{
			homePage.UndoCheckOut();
		}
		homePage.CheckOut();
		try
		{
			ULS.SendTraceTag(2961796u, ULSCat.msoulscat_SPS_AnnouncementTiles, ULSTraceLevel.Verbose, "Adding AnnouncementTiles webpart to homepage on web: {0}", web.Url);
			SPLimitedWebPartManager limitedWebPartManager = homePage.GetLimitedWebPartManager(PersonalizationScope.Shared);
			try
			{
				limitedWebPartManager.AddWebPart((WebPart)(object)webpart, "MiddleRightZone", 10);
				homePage.Update();
			}
			finally
			{
				((IDisposable)limitedWebPartManager)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(2961797u, ULSCat.msoulscat_SPS_AnnouncementTiles, ex, "AnnouncementTilesFeatureReceiver: exception thrown while trying to add AnnouncementTiles webpart to homepage on web: {0}.", web.Url);
			throw;
		}
		finally
		{
			homePage.CheckIn(string.Empty);
		}
	}

	internal static void RemoveAnnouncementTilesWebPartFromMySiteHostDefaultPage(SPWeb web)
	{
		SPFile file = web.GetFile("default.aspx");
		RemoveAnnouncementTilesWebPartFromHomePage(file, web);
	}

	private static void RemoveAnnouncementTilesWebPartFromHomePage(SPFile file, SPWeb web)
	{
		try
		{
			if (file == null || !file.Exists)
			{
				return;
			}
			ULS.SendTraceTag(2961798u, ULSCat.msoulscat_SPS_AnnouncementTiles, ULSTraceLevel.Verbose, "Removing AnnouncementTiles webpart on web: {0}", web.Url);
			SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
			try
			{
				List<WebPart> list = new List<WebPart>();
				foreach (WebPart item in (ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts)
				{
					if (item.GetType().ToString() == "Microsoft.SharePoint.Portal.WebControls.AnnouncementTilesWebPart")
					{
						list.Add(item);
					}
				}
				foreach (WebPart item2 in list)
				{
					ULS.SendTraceTag(2961799u, ULSCat.msoulscat_SPS_AnnouncementTiles, ULSTraceLevel.High, "AnnouncementTilesFeatureReceiver: Deleting AnnouncementTiles webpart on web: {0}", web.Url);
					limitedWebPartManager.DeleteWebPart(item2);
				}
			}
			finally
			{
				((IDisposable)limitedWebPartManager)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(2961800u, ULSCat.msoulscat_SPS_AnnouncementTiles, ex, "AnnouncementTilesFeatureReceiver: exception thrown while trying to remove AnnouncementTiles webpart  on web: {0}.", web.Url);
			throw;
		}
	}

	private static void DeleteAnnouncementTilesList(SPWeb web)
	{
		string announcementTilesListUrl = SPSocialAnnouncementManager.GetAnnouncementTilesListUrl(web);
		SPList list = web.GetList(announcementTilesListUrl);
		if (list != null)
		{
			ULS.SendTraceTag(2961801u, ULSCat.msoulscat_SPS_AnnouncementTiles, ULSTraceLevel.Verbose, "FeatureDeactivating: AnnouncementTilesFeatureReceiver About to Delete List [" + announcementTilesListUrl + "], on Web = [" + web.Url.ToString() + "]");
			if (!list.AllowDeletion)
			{
				ULS.SendTraceTag(2961802u, ULSCat.msoulscat_SPS_AnnouncementTiles, ULSTraceLevel.Verbose, "AnnouncementTilesFeatureReceiver.DeleteMBList: Setting AllowDeletion to true on List [" + announcementTilesListUrl + "], on Web = [" + web.Url.ToString() + "]");
				list.AllowDeletion = true;
				list.Update();
			}
			list.Delete();
			ULS.SendTraceTag(2961803u, ULSCat.msoulscat_SPS_AnnouncementTiles, ULSTraceLevel.Verbose, "FeatureDeactivating: AnnouncementTilesFeatureReceiver Deleted List [" + announcementTilesListUrl + "], on Web = [" + web.Url.ToString() + "]");
		}
	}
}
