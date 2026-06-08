using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Threading;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.Office.Server.Discovery.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Discovery;

internal class EDiscoveryConsoleFeatureReceiver : SPFeatureReceiver
{
	private const string AllowSubsOnTopNavigation = "AllowSubwebsOnTopNavigation";

	private SPLog log;

	private SPLog Log
	{
		get
		{
			if (log == null)
			{
				log = SPLog.GetInstance(((object)this).GetType());
			}
			return log;
		}
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected O, but got Unknown
		if (properties == null || properties.Feature == null)
		{
			return;
		}
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			return;
		}
		if (!val.RootWeb.AllProperties.ContainsKey("AllowSubwebsOnTopNavigation"))
		{
			val.RootWeb.AllProperties.Add("AllowSubwebsOnTopNavigation", false.ToString());
		}
		else
		{
			val.RootWeb.AllProperties["AllowSubwebsOnTopNavigation"] = false.ToString();
		}
		SPNavigationNodeCollection quickLaunch = val.RootWeb.Navigation.QuickLaunch;
		if (quickLaunch != null)
		{
			for (int num = ((SPBaseCollection)quickLaunch).Count - 1; num >= 0; num--)
			{
				quickLaunch[num].Delete();
			}
			quickLaunch.AddAsLast(new SPNavigationNode("$Resources:dlccore,EDiscoveryCasesQuickLaunchTitle;", val.RootWeb.Url + "/" + SPUtility.GetLayoutsFolder(val) + "/viewcases.aspx"));
		}
		ProjectPolicy projectPolicy = ProjectPolicy.CreateProjectPolicy(val, SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryCasePolicyTitle;", (string)null, val.RootWeb.Language));
		projectPolicy.Description = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryCasePolicyDescription;", (string)null, val.RootWeb.Language);
		projectPolicy.Save();
		projectPolicy.Update();
		if (!val.RootWeb.AllProperties.ContainsKey("CaseCloseContentTypeId"))
		{
			val.RootWeb.AllProperties.Add("CaseCloseContentTypeId", ((object)projectPolicy.ContentTypeId/*cast due to .constrained prefix*/).ToString());
		}
		else
		{
			val.RootWeb.AllProperties["CaseCloseContentTypeId"] = ((object)projectPolicy.ContentTypeId/*cast due to .constrained prefix*/).ToString();
		}
		val.RootWeb.Update();
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string fullName = executingAssembly.FullName;
		SPList projectPolicyItemList = ProjectPolicyItemListUtility.GetProjectPolicyItemList(val);
		SPEventReceiverDefinition val2 = projectPolicyItemList.EventReceivers.Add();
		val2.Name = "CaseCloseEventReceiver";
		val2.Type = (SPEventReceiverType)10002;
		val2.Assembly = fullName;
		val2.Class = "Microsoft.Office.Server.Discovery.CaseCloseEventReceiver";
		val2.Synchronization = (SPEventReceiverSynchronization)2;
		val2.Update();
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

	private void CheckoutFile(SPFile file)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)file.CheckOutType != 2)
		{
			file.UndoCheckOut();
		}
		file.CheckOut();
		Log.InfoTag(9315491u, "Check out File");
	}

	private void CheckInFile(SPFile file)
	{
		file.CheckIn(string.Empty);
	}

	private int GetMaxZoneIndexForZoneId(SPLimitedWebPartManager manager, string zoneId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		int num = -1;
		SPLimitedWebPartCollection webParts = manager.WebParts;
		foreach (WebPart item in (ReadOnlyCollectionBase)(object)webParts)
		{
			WebPart val = item;
			if (string.Equals(zoneId, manager.GetZoneID((WebPart)(object)val), StringComparison.OrdinalIgnoreCase) && num < ((WebPart)(object)val).ZoneIndex)
			{
				num = ((WebPart)(object)val).ZoneIndex;
			}
		}
		return num;
	}

	private DLPContentEditorWebPart CreateWebPart(string pagewelcomecontentShowBegin, string pageWCotentHidden, string pageWContentShowEnd)
	{
		DLPContentEditorWebPart dLPContentEditorWebPart = new DLPContentEditorWebPart();
		((Part)(object)dLPContentEditorWebPart).ChromeType = PartChromeType.None;
		((Part)(object)dLPContentEditorWebPart).ChromeState = PartChromeState.Normal;
		dLPContentEditorWebPart.ContentShowBegin = pagewelcomecontentShowBegin;
		dLPContentEditorWebPart.ContentSPOHidden = pageWCotentHidden;
		dLPContentEditorWebPart.ContentShowEnd = pageWContentShowEnd;
		return dLPContentEditorWebPart;
	}

	private void DeleteWelcomeWebPart(SPLimitedWebPartManager manager, string zoneId, int zoneIndex)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		SPLimitedWebPartCollection webParts = manager.WebParts;
		List<WebPart> list = new List<WebPart>();
		foreach (WebPart item in (ReadOnlyCollectionBase)(object)webParts)
		{
			WebPart val = item;
			DLPContentEditorWebPart dLPContentEditorWebPart = val as DLPContentEditorWebPart;
			if (string.Equals(zoneId, manager.GetZoneID((WebPart)(object)val), StringComparison.OrdinalIgnoreCase) && (((WebPart)(object)val).ZoneIndex == zoneIndex || (dLPContentEditorWebPart != null && dLPContentEditorWebPart.ContentShowBegin.Contains(SPUtility.GetLocalizedString("$Resources: dlccore, EDiscoveryConsoleWelcome;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID)))))
			{
				list.Add(val);
			}
		}
		foreach (WebPart item2 in list)
		{
			manager.DeleteWebPart((WebPart)(object)item2);
		}
	}

	private void DeleteDuplicateDLPQueryWebPart(SPLimitedWebPartManager manager, string zoneId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		SPLimitedWebPartCollection webParts = manager.WebParts;
		List<WebPart> list = new List<WebPart>();
		foreach (WebPart item in (ReadOnlyCollectionBase)(object)webParts)
		{
			WebPart val = item;
			if (val is DLPContentEditorWebPart dLPContentEditorWebPart && string.Equals(zoneId, manager.GetZoneID((WebPart)(object)dLPContentEditorWebPart), StringComparison.OrdinalIgnoreCase) && dLPContentEditorWebPart.ContentSPOHidden.Contains(EcmCommonUrls.GetUrlRaw(EcmCommonUrls.Id.DlpQueryMainPage)))
			{
				list.Add(val);
			}
		}
		foreach (WebPart item2 in list)
		{
			manager.DeleteWebPart((WebPart)(object)item2);
		}
	}

	private bool IsCriticalException(Exception exception)
	{
		Type type = exception.GetType();
		if (!type.Equals(typeof(StackOverflowException)) && !type.Equals(typeof(OutOfMemoryException)) && !type.Equals(typeof(InvalidProgramException)))
		{
			return type.Equals(typeof(ThreadAbortException));
		}
		return true;
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Expected O, but got Unknown
		if (properties == null || properties.Feature == null || properties.Feature.Parent == null || upgradeActionName == null)
		{
			return;
		}
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		switch (upgradeActionName)
		{
		case "ActivateDLPFeature":
			if (val.RootWeb.Features[DlcFeatureIds.EDiscoveryDataLossPrevention] == null)
			{
				Log.InfoTag(9315520u, "Start activating EDiscoveryDataLossPrevention feature.");
				val.RootWeb.Features.Add(DlcFeatureIds.EDiscoveryDataLossPrevention);
				Log.InfoTag(9315521u, "Finished activating EDiscoveryDataLossPrevention feature.");
			}
			break;
		case "AddQueryWebPart":
		{
			if (val == null || val.Url == null)
			{
				string text = ((val != null) ? "Site url is null." : "Site is null.");
				Log.ErrorTag(9315522u, text);
				break;
			}
			SPFile file2 = val.RootWeb.GetFile("default.aspx");
			if (file2 == null || !file2.Exists)
			{
				break;
			}
			try
			{
				Log.InfoTag(9315523u, "Start upgrading EDiscoveryConsoleFeature.");
				CheckoutFile(file2);
				SPLimitedWebPartManager limitedWebPartManager2 = file2.GetLimitedWebPartManager(PersonalizationScope.Shared);
				Log.InfoTag(9315524u, "Deleting old ediscovery center welcome webpart");
				DeleteWelcomeWebPart(limitedWebPartManager2, "Top_Left", 1);
				Log.InfoTag(9315525u, "Adding new ediscovery center welcome webpart");
				string pagewelcomecontentShowBegin = "&lt;h1&gt;$Resources:dlccore,EDiscoveryConsoleWelcome;&lt;/h1&gt;\r\n                                    &lt;ul&gt;&lt;li&gt;$Resources:dlccore,EDiscoveryConsoleWelcomeDescription1;&lt;/li&gt;&lt;BR/&gt;";
				string pageWCotentHidden = "&lt;li&gt;$Resources:dlccore,EDiscoveryConsoleWelcomeDescription2;&lt;/li&gt;";
				string pageWContentShowEnd = "&lt;/ul&gt;";
				DLPContentEditorWebPart dLPContentEditorWebPart3 = CreateWebPart(pagewelcomecontentShowBegin, pageWCotentHidden, pageWContentShowEnd);
				limitedWebPartManager2.AddWebPart((WebPart)(object)dLPContentEditorWebPart3, "Top_Left", 1);
				Log.InfoTag(17107078u, "Deleting duplicated DLPQuery webparts");
				DeleteDuplicateDLPQueryWebPart(limitedWebPartManager2, "TOP_Right");
				Log.InfoTag(9315526u, "Adding link webpart to dlp mainpage");
				string pageWCotentHidden2 = "<div><button onclick=" + SPHttpUtility.AddQuote("javascript:STSNavigate('" + EcmCommonUrls.GetUrlRaw(EcmCommonUrls.Id.DlpQueryMainPage) + "');return false;") + "type='submit'><nobr><img style='vertical-align:middle' alt='$Resources:dlccore,EDiscoveryDlpSearchExportLink;' \r\n                                                    src='" + SPUtility.GetImageUrlWithRevision(SPUtility.ContextImagesRoot + "DlpQuery.png") + "?rev=40'/></img>$Resources:dlccore,EDiscoveryDlpSearchExportLink;</nobr></button></div>";
				DLPContentEditorWebPart dLPContentEditorWebPart4 = CreateWebPart("", pageWCotentHidden2, "");
				int maxZoneIndexForZoneId = GetMaxZoneIndexForZoneId(limitedWebPartManager2, "Top_Right");
				limitedWebPartManager2.AddWebPart((WebPart)(object)dLPContentEditorWebPart4, "Top_Right", maxZoneIndexForZoneId + 1);
				Log.InfoTag(9315527u, "Finished upgrading EDiscoveryConsoleFeature.");
				break;
			}
			catch (Exception ex2)
			{
				if (IsCriticalException(ex2))
				{
					throw;
				}
				Log.ErrorTag(9315528u, ex2.ToString());
				break;
			}
			finally
			{
				CheckInFile(file2);
			}
		}
		case "ReplacePngIconWithFabric":
		{
			if (val == null)
			{
				Log.ErrorTag(17056646u, "Site is null");
				break;
			}
			SPFile file = val.RootWeb.GetFile("default.aspx");
			if (file == null || !file.Exists)
			{
				break;
			}
			try
			{
				Log.InfoTag(17056647u, "Start replacing icon.");
				CheckoutFile(file);
				SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
				Log.InfoTag(17056648u, "Searching for target web part...");
				DLPContentEditorWebPart dLPContentEditorWebPart = null;
				foreach (WebPart item in (ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts)
				{
					WebPart val2 = item;
					if (val2 is DLPContentEditorWebPart && val2.ZoneID == "Top_Right")
					{
						DLPContentEditorWebPart dLPContentEditorWebPart2 = (DLPContentEditorWebPart)(object)val2;
						if (dLPContentEditorWebPart2.ContentSPOHidden.Contains("DlpQuery.png"))
						{
							dLPContentEditorWebPart = dLPContentEditorWebPart2;
							break;
						}
					}
				}
				if (dLPContentEditorWebPart == null)
				{
					Log.InfoTag(17056649u, "Cannot find target web part.");
					break;
				}
				Log.InfoTag(17056650u, "Replacing web part content.");
				dLPContentEditorWebPart.ContentSPOHidden = "<div><button onclick=" + SPHttpUtility.AddQuote("javascript:STSNavigate('" + EcmCommonUrls.GetUrlRaw(EcmCommonUrls.Id.DlpQueryMainPage) + "');return false;") + "type='submit'><nobr><i class='ms-Icon--documentLock2-small' title='$Resources:dlccore,EDiscoveryDlpSearchExportLink;' ></i>$Resources:dlccore,EDiscoveryDlpSearchExportLink;</nobr></button></div>";
				Log.InfoTag(17056651u, "Saving changes.");
				limitedWebPartManager.SaveChanges((WebPart)(object)dLPContentEditorWebPart);
				Log.InfoTag(17056652u, "Upgrade action completed.");
				break;
			}
			catch (Exception ex)
			{
				if (IsCriticalException(ex))
				{
					throw;
				}
				Log.ErrorTag(17056653u, ex.ToString());
				break;
			}
			finally
			{
				CheckInFile(file);
			}
		}
		}
	}
}
