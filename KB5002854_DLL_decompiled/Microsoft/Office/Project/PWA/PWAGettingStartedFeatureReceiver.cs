using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.PWA.WebParts;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.PWA;

internal sealed class PWAGettingStartedFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		//IL_0072: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1980428u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "PWAGettingStartedFeatureReceiver.FeatureUpgrading: begin");
		SPFeature feature = properties.Feature;
		object parent = feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			throw new SPException(SPResource.GetString(Utils.GetUserLanguageCulture(), "FeatureIsNotWebScope", new object[0]));
		}
		if (upgradeActionName.Equals("AddNewWebPartAndRemoveListInstance"))
		{
			try
			{
				SPList pWAGettingStartedList = GetPWAGettingStartedList(val);
				if (pWAGettingStartedList != null)
				{
					FixupHomePage(val, pWAGettingStartedList);
					RemovePWAGettingStartedList(val, pWAGettingStartedList);
				}
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(1980429u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "PWAGettingStartedFeatureReceiver.FeatureUpgrading: Failed to upgrade the PWAGettingStartedList feature. {0}.", ex2);
			}
		}
		ULS.SendTraceTag(1980430u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "PWAGettingStartedFeatureReceiver.FeatureUpgrading: end");
	}

	private void FixupHomePage(SPWeb web, SPList pwaGSList)
	{
		SPFile file = web.GetFile("default.aspx");
		if (file == null)
		{
			ULS.SendTraceTag(1980431u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "PWAGettingStartedFeatureReceiver.FeatureUpgrading: Cannot find file default.aspx");
			return;
		}
		SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
		try
		{
			string text = "main";
			int num = 0;
			if (limitedWebPartManager == null)
			{
				return;
			}
			foreach (WebPart item in (ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts)
			{
				XsltListViewWebPart val = (XsltListViewWebPart)(object)((item is XsltListViewWebPart) ? item : null);
				if (val != null && ((DataFormWebPart)val).ListId == pwaGSList.ID)
				{
					num = ((WebPart)(object)val).ZoneIndex;
					text = ((WebPart)val).ZoneID;
					limitedWebPartManager.DeleteWebPart(item);
					break;
				}
			}
			PWAGettingStartedPart pWAGettingStartedPart = new PWAGettingStartedPart();
			((Part)(object)pWAGettingStartedPart).ChromeType = PartChromeType.None;
			pWAGettingStartedPart.BaseViewID = 2.ToString(CultureInfo.InvariantCulture);
			limitedWebPartManager.AddWebPart((WebPart)(object)pWAGettingStartedPart, text, num);
		}
		finally
		{
			((IDisposable)limitedWebPartManager)?.Dispose();
		}
	}

	private SPList GetPWAGettingStartedList(SPWeb web)
	{
		string text = SPUtility.GetLocalizedString("$Resources:core,lists_Folder;", "core", web.Language) + "/PWAGettingStarted";
		string text2 = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, text);
		SPFolder folder = web.GetFolder(text2);
		if (folder != null && folder.Exists)
		{
			SPList list = web.GetList(text2);
			if (list != null)
			{
				ULS.SendTraceTag(1980432u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "PWAGettingStartedFeatureReceiver.FeatureUpgrading: Found list at this path: {0} ", text2);
				return list;
			}
			ULS.SendTraceTag(1980433u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "PWAGettingStartedFeatureReceiver.FeatureUpgrading: Cannot find list at this path: {0} ", text2);
			return null;
		}
		ULS.SendTraceTag(1980434u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "PWAGettingStartedFeatureReceiver.FeatureUpgrading: Cannot find list folder at this path: {0} ", text2);
		return null;
	}

	private void RemovePWAGettingStartedList(SPWeb web, SPList pwaGettingStartedList)
	{
		//IL_0009: Expected O, but got Unknown
		try
		{
			pwaGettingStartedList.Delete();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(1980435u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "PWAGettingStartedFeatureReceiver.FeatureUpgrading: Failed to delete the PWAGettingStartedList list instance. {0}.", ex2);
		}
	}
}
