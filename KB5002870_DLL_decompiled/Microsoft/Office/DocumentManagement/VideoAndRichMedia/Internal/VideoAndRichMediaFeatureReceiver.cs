using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.DocumentManagement.DocumentSets;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.DocumentManagement.VideoSets;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.DocumentManagement.VideoAndRichMedia.Internal;

public class VideoAndRichMediaFeatureReceiver : SPFeatureReceiver
{
	private const string VideoPlayerPage = "VideoPlayerPage";

	private const string AsyncItemUpdatedEvent = "AddAsyncItemUpdatedEvent";

	private const int VideoPlayerWidth = 700;

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)properties, "properties");
		ULS.SendTraceTag(1832412017u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "VideoAndRichMedia FeatureActivating: start");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			ULS.SendTraceTag(1835742320u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "VideoAndRichMedia FeatureActivating: early return because the site is null.");
			return;
		}
		try
		{
			Guid iD = val.ID;
			val.ScriptSafePages.Add("videoembedplayer.aspx");
			ULS.SendTraceTag(82526u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "VideoAndRichMedia FeatureActivating: successfully added video embed player page to ScriptSafePages.");
			SPFeatureCollection features = val.Features;
			if (features != null)
			{
				if (features[DlcFeatureIds.DocSet] == null)
				{
					features.Add(DlcFeatureIds.DocSet);
					ULS.SendTraceTag(1835742321u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "VideoAndRichMedia FeatureActivating: successfully activate DocSet feature.");
				}
				else
				{
					ULS.SendTraceTag(1835742825u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "VideoAndRichMedia FeatureActivating: no need to activate DocSet feature since it is already on.");
				}
				EnableMediaWebPart(val.RootWeb, features);
			}
			SPSite val2 = new SPSite(iD);
			try
			{
				SPWeb rootWeb = val2.RootWeb;
				try
				{
					SPContentTypeCollection contentTypes = rootWeb.ContentTypes;
					SPContentType val3 = contentTypes[DlcContentTypeIds.VideoSet];
					if (val3 != null)
					{
						if (SPImportContext.Current.IsRunning)
						{
							ULS.SendTraceTag(1835742322u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "VideoAndRichMedia FeatureActivating: early return because the content deployment is importing.");
							return;
						}
						AddVideoPlayerPage(val3, val2);
						DocumentSetTemplate documentSetTemplate = DocumentSetTemplate.GetDocumentSetTemplate(val3);
						documentSetTemplate.AllowedContentTypes.Add(SPBuiltInContentTypeId.Document);
						documentSetTemplate.AllowedContentTypes.Add(ContentTypeId.Video);
						documentSetTemplate.AllowedContentTypes.Add(ContentTypeId.Audio);
						documentSetTemplate.AllowedContentTypes.Add(ContentTypeId.Image);
						documentSetTemplate.Update(bPushDown: true);
						ULS.SendTraceTag(1835742826u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "VideoAndRichMedia FeatureActivating: successfully adding allowed content types.");
						CommonUtility.AddEventHandler(val2.EventReceivers, AssetLibraryVideoEventReceiver.ReceiverName, typeof(AssetLibraryVideoEventReceiver), (SPEventReceiverType)10104, AssetLibraryVideoEventReceiver.SequenceNumber, (SPEventReceiverSynchronization)1);
						ULS.SendTraceTag(106529u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "VideoAndRichMedia FeatureActivating: successfully add ListAdded Event Receiver.");
						CommonUtility.AddEventHandler(val2.EventReceivers, VideoSetEventReceiver.ReceiverName, typeof(VideoSetEventReceiver), (SPEventReceiverType)10001, VideoSetEventReceiver.SequenceNumber, (SPEventReceiverSynchronization)1);
						ULS.SendTraceTag(1835742827u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "VideoAndRichMedia FeatureActivating: successfully add ItemAdded Event Receiver.");
						AddAsyncItemUpdatedEvent(val2);
					}
				}
				finally
				{
					((IDisposable)rootWeb)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			SPSite val4 = new SPSite(iD);
			try
			{
				SPWeb rootWeb2 = val4.RootWeb;
				try
				{
					VideoSetUtility.RemoveVideoRenditionFromNewItemDropDownForAssetLibraries(rootWeb2, throwOnException: false);
				}
				finally
				{
					((IDisposable)rootWeb2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val4)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1832412018u, ULSCat.msoulscat_DLC_DocumentSets, ex, "VideoAndRichMedia FeatureActivating: throws exception: {0}. Stacktrace: {1}.", ex.Message, ex.StackTrace);
			throw;
		}
		ULS.SendTraceTag(1832412019u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "VideoAndRichMedia FeatureActivating: end");
	}

	private static void EnableMediaWebPart(SPWeb rootWeb, SPFeatureCollection features)
	{
		ProvisioningHelper.ProvisionStyleDocumentLibrary(rootWeb, false, false);
		if (features[FeatureIds.MediaWebPart] == null)
		{
			features.Add(FeatureIds.MediaWebPart);
			ULS.SendTraceTag(644385u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "VideoAndRichMedia FeatureActivating: successfully activated MediaWebPart feature.");
		}
		else
		{
			ULS.SendTraceTag(644386u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "VideoAndRichMedia FeatureActivating: no need to activate MediaWebPart feature since it is already on.");
		}
	}

	private static void AddVideoPlayerPage(SPContentType videosetCT, SPSite site)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected O, but got Unknown
		string welcomePageName = DocumentSetTemplate.GetWelcomePageName(DlcContentTypeIds.VideoSet);
		byte[] array = File.ReadAllBytes(SPUtility.GetVersionedGenericSetupPath("Template\\Features\\VideoAndRichMedia\\" + welcomePageName, site.CompatibilityLevel));
		SPFolder resourceFolder = videosetCT.ResourceFolder;
		SPFile val = resourceFolder.Files.Add(welcomePageName, array, true);
		ULS.SendTraceTag(1835742323u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "VideoAndRichMedia FeatureActivating: {0} copied to {1}", welcomePageName, resourceFolder);
		SPLimitedWebPartManager limitedWebPartManager = site.RootWeb.GetLimitedWebPartManager(val.Url, PersonalizationScope.Shared);
		try
		{
			if (((ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts).Count > 0)
			{
				List<int> list = new List<int>(2);
				for (int i = 0; i < ((ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts).Count; i++)
				{
					if (list.Count >= list.Capacity)
					{
						break;
					}
					string iD = limitedWebPartManager.WebParts[i].ID;
					if (iD.Equals("idPageMediaPlayer", StringComparison.OrdinalIgnoreCase) || iD.Equals("idAdditionalContentsWebPart", StringComparison.OrdinalIgnoreCase))
					{
						list.Add(i);
					}
				}
				if (list.Count > 0)
				{
					ULS.SendTraceTag(379075u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "VideoAndRichMedia FeatureActivating: Removing {0} previos OOB web-parts from {1}", list.Count, welcomePageName);
					for (int num = list.Count - 1; num >= 0; num--)
					{
						limitedWebPartManager.DeleteWebPart(limitedWebPartManager.WebParts[list[num]]);
					}
				}
			}
			MediaWebPart val2 = new MediaWebPart();
			((Control)(object)val2).ID = "idPageMediaPlayer";
			val2.AutoPlay = true;
			val2.ConfigureFromContext = true;
			((WebControl)(object)val2).Width = new Unit(700);
			limitedWebPartManager.AddWebPart((WebPart)(object)val2, "WebPartZone_PlayerAndSocial", 1);
			ULS.SendTraceTag(379076u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "VideoAndRichMedia FeatureActivating: MediaWebPart added to {0}", welcomePageName);
			DocumentSetContentsWebPart documentSetContentsWebPart = new DocumentSetContentsWebPart();
			((Control)(object)documentSetContentsWebPart).ID = "idAdditionalContentsWebPart";
			limitedWebPartManager.AddWebPart((WebPart)(object)documentSetContentsWebPart, "WebPartZone_Related", 2);
			ULS.SendTraceTag(379077u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "VideoAndRichMedia FeatureActivating: DocumentSetContentsWebPart added to {0}", welcomePageName);
		}
		finally
		{
			((IDisposable)limitedWebPartManager)?.Dispose();
		}
	}

	private static void AddAsyncItemUpdatedEvent(SPSite site)
	{
		CommonUtility.AddEventHandler(site.EventReceivers, VideoSetEventReceiver.ReceiverName, typeof(VideoSetEventReceiver), (SPEventReceiverType)10002, VideoSetEventReceiver.SequenceNumber, (SPEventReceiverSynchronization)2);
		ULS.SendTraceTag(7611478u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "VideoAndRichMedia AddAsyncItemUpdatedEvent: successfully add ItemUpdated Event Receiver.");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull((object)properties, "properties");
		ULS.SendTraceTag(1832412020u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "VideoAndRichMedia FeatureDeactivating: start");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			ULS.SendTraceTag(1835742324u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "VideoAndRichMedia FeatureDeactivating: early return because the site is null.");
			return;
		}
		bool flag = false;
		try
		{
			SPContentTypeCollection contentTypes = val.RootWeb.ContentTypes;
			SPContentType val2 = contentTypes[DlcContentTypeIds.VideoSet];
			if (val2 != null)
			{
				IList<SPContentTypeUsage> usages = SPContentTypeUsage.GetUsages(val2);
				if (usages.Count > 0)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				CommonUtility.RemoveEventHandler(val.EventReceivers, VideoSetEventReceiver.ReceiverName, (SPEventReceiverType)10001);
				ULS.SendTraceTag(106530u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "VideoAndRichMedia FeatureDeactivating: successfully remove ItemAdded Event Receiver.");
				CommonUtility.RemoveEventHandler(val.EventReceivers, AssetLibraryVideoEventReceiver.ReceiverName, (SPEventReceiverType)10104);
				ULS.SendTraceTag(106531u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "VideoAndRichMedia FeatureDeactivating: successfully remove ListAdded Event Receiver.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1832412021u, ULSCat.msoulscat_DLC_DocumentSets, ex, "VideoAndRichMedia FeatureDeactivating: throws exception: {0}. Stacktrace: {1}.", ex.Message, ex.StackTrace);
			throw;
		}
		if (flag)
		{
			ULS.SendTraceTag(1832412022u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "VideoAndRichMedia FeatureDeactivating: Cannot deactivate because the Video Set content type is in use.");
			throw new SPException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.VideoAndRichMedia_VideoSetCTInUse, CultureInfo.CurrentUICulture));
		}
		ULS.SendTraceTag(1832412023u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "VideoAndRichMedia FeatureDeactivating: end");
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		CommonUtilities.ConfirmNotNull((object)properties, "properties");
		CommonUtilities.ConfirmNotNull((object)properties.Feature, "properties.Feature");
		CommonUtilities.ConfirmNotNullOrEmptyString(upgradeActionName, "upgradeActionName");
		SPLog instance = SPLog.GetInstance(typeof(VideoAndRichMediaFeatureReceiver));
		instance.Info("VideoAndRichMedia FeatureUpgrading: start");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			instance.Info("VideoAndRichMedia FeatureUpgrading: early return since the site is null.");
			return;
		}
		switch (upgradeActionName)
		{
		case "VideoPlayerPage":
			VideoPlayerPageUpgrade(val, instance);
			break;
		case "AddAsyncItemUpdatedEvent":
			AddAsyncItemUpdatedEvent(val);
			break;
		}
		instance.Info("VideoAndRichMedia FeatureUpgrading: end");
	}

	private static void VideoPlayerPageUpgrade(SPSite site, SPLog log)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		SPWeb rootWeb = site.RootWeb;
		log.Info("VideoAndRichMediaFeatureUpgrade::CustomUpgradeAction::VideoPlayerPage: start");
		SPContentType val = rootWeb.ContentTypes[DlcContentTypeIds.VideoSet];
		if (val != null)
		{
			log.Info("Find web video set content type.");
			EnsureVideoRenditionContentTypeName(site, log);
			log.Info("Try to overwrite the existing Video Player Page.");
			AddVideoPlayerPage(val, site);
			log.Info("Successfully overwrite the existing Video Player Page.");
			log.Info("Try to push down the change to the child content type.");
			try
			{
				val.Update(true, false);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				log.Info("Expect to get the SPException about duplicate content type name. The actucal message is:" + ((Exception)(object)ex2).Message);
			}
			log.Info("Successfully push down the change to the child content type.");
		}
		else
		{
			log.Error("Expect to find web video set content type but cannot find it!");
		}
		log.Info("VideoAndRichMediaFeatureUpgrade::CustomUpgradeAction::VideoAndRichMedia: end");
	}

	private static void EnsureVideoRenditionContentTypeName(SPSite site, SPLog log)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		SPWeb rootWeb = site.RootWeb;
		log.Info("VideoAndRichMediaFeatureUpgrade::CustomUpgradeAction::VideoPlayerPage:EnsureVideoRenditionContentTypeName start");
		SPContentType val = rootWeb.ContentTypes[ContentTypeId.Video];
		if (val != null)
		{
			try
			{
				val.Name = "$Resources:cmscore,contenttype_video_name_15;";
				val.Update(true, false);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				log.Info("Expect to get the SPException about duplicate content type name. The actucal message is:" + ((Exception)(object)ex2).Message);
			}
			SPWebCollection allWebs = site.AllWebs;
			for (int i = 0; i < ((SPBaseCollection)allWebs).Count; i++)
			{
				SPWeb val2 = allWebs[i];
				try
				{
					EnsureVideoRenditionContentTypeNameOnWeb(val2, log);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
		}
		log.Info("VideoAndRichMediaFeatureUpgrade::CustomUpgradeAction::VideoAndRichMedia:EnsureVideoRenditionContentTypeName end");
	}

	private static void EnsureVideoRenditionContentTypeNameOnWeb(SPWeb web, SPLog log)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (web == null)
		{
			return;
		}
		SPContentType webVideoCT = web.AvailableContentTypes[ContentTypeId.Video];
		if (webVideoCT == null)
		{
			return;
		}
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessLists(web.GetListsOfType((SPBaseType)1), delegate(SPList list)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between Unknown and I4
			if ((int)list.BaseTemplate == 851)
			{
				EnsureVideoRenditionContentTypeNameOnList(list, log, webVideoCT);
			}
		}, delegate(SPList list, Exception e)
		{
			log.Warning(e.Message);
			return false;
		});
	}

	private static void EnsureVideoRenditionContentTypeNameOnList(SPList list, SPLog log, SPContentType webVideoCT)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (list == null || webVideoCT == null)
		{
			return;
		}
		SPContentType val = null;
		foreach (SPContentType item in (SPBaseCollection)list.ContentTypes)
		{
			SPContentType val2 = item;
			if (((object)val2.Parent.Id/*cast due to .constrained prefix*/).Equals((object)webVideoCT.Id))
			{
				val = val2;
				break;
			}
		}
		if (val != null)
		{
			val.Name = webVideoCT.Name;
			val.Update();
			log.Info("Successfully update the video rendition content type on the list: " + list.Title);
		}
	}
}
