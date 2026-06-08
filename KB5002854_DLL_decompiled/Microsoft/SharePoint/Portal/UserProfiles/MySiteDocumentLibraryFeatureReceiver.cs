using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class MySiteDocumentLibraryFeatureReceiver : SPFeatureReceiver
{
	private const int MySiteWebTemplateID = 21;

	private const string Guid_MySiteDocumentLibraryFeatureID = "E9C0FF81-D821-4771-8B4C-246AA7E5E9EB";

	private static Guid Guid_MySiteDocumentLibraryAsyncSettingsID = new Guid("6B244535-AF5D-42BC-9016-9D00ADAB6F20");

	private SPLog m_log;

	private SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(((object)this).GetType());
			}
			return m_log;
		}
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Invalid comparison between Unknown and I4
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Invalid comparison between Unknown and I4
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ULS.SendTraceTag(1111389u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Verbose, "MySiteDocLib:MySiteDocumentLibraryFeatureReceiver.FeatureActivated: Activating My Site Document Library Feature");
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			object parent = properties.Feature.Parent;
			SPSite val = (SPSite)((parent is SPSite) ? parent : null);
			SPWeb rootWeb = val.RootWeb;
			if (rootWeb == null)
			{
				throw new InvalidOperationException("Feature has no parent.");
			}
			if (rootWeb.WebTemplateId != 21)
			{
				throw new InvalidOperationException("Not a personal site.");
			}
			SPFeatureActivationPhase effectiveFeatureActivationPhase = SPFeatureActivationContext.Current.GetEffectiveFeatureActivationPhase(new Guid("E9C0FF81-D821-4771-8B4C-246AA7E5E9EB"));
			SPList val2 = MySiteDocumentLibraryUtil.GetMySiteDocumentLibrary(rootWeb);
			bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.MinODBMySiteDocumentLibrary);
			if (val2 == null || (int)effectiveFeatureActivationPhase != 2)
			{
				val2 = InitializeMySiteDocumentLibrary(rootWeb, val2);
				if (flag)
				{
					try
					{
						MySiteDocumentLibraryUtil.ResetListPermissions(val2, allowGuestAccess: true);
						ULS.SendTraceTag(20817820u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "MySiteDocLib:MySiteDocumentLibraryFeatureReceiver.FeatureActivated: SUCCESSFUL to ResetListPermission.");
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(20817821u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "MySiteDocLib:MySiteDocumentLibraryFeatureReceiver.FeatureActivated: FAILED to ResetListPermission.  Exception: [{0}]", ex.ToString());
						throw;
					}
					MySiteDocumentLibraryUpgrader.DoMySiteDocumentLibrary_EnsureHomePage(rootWeb.Site, Log);
				}
			}
			if ((int)effectiveFeatureActivationPhase != 1)
			{
				InitializeMySiteDocumentLibraryPhase2(rootWeb, val2);
			}
			if (!SPKillSwitch.IsActivated(new Guid("AAD4D42A-E1CD-4E3E-BC8D-028E3B9C8E8B"), "10/23/2015", "ODB Find Document Library with alternative method"))
			{
				Log.InfoTag(17127381u, "MySiteDocumentLibraryFeatureReceiver.FeatureActivated: turnning off parser for OneDrive doclib");
				MySiteDocumentParserHelpers.MySite_DocumentTurnOffParserEnabledUpgrade(Log, val);
			}
			if (flag && (int)effectiveFeatureActivationPhase != 0 && val.Features[Guid_MySiteDocumentLibraryAsyncSettingsID] == null)
			{
				val.Features.Add(Guid_MySiteDocumentLibraryAsyncSettingsID, false);
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1680917u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "{0}:{1}", "MySiteDocLib:MySiteDocumentLibraryFeatureReceiver.FeatureActivated:Exception", ex2.ToString());
			throw;
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1111390u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Verbose, "MySiteDocLib:MySiteDocumentLibraryFeatureReceiver.FeatureDeactivating: Deactivating My Site Document Library Feature");
	}

	private SPList InitializeMySiteDocumentLibrary(SPWeb web, SPList myDocLib)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		if (web == null)
		{
			throw new ArgumentNullException("web", "SPWeb argument cannot be null.");
		}
		Log.InfoTag(2467980u, "Begin InitializeMySiteDocumentLibrary [SPWeb Url=" + web.Url + "]");
		if (myDocLib == null)
		{
			Log.InfoTag(2467981u, "Creating new My Documents library [SPWeb Url=" + web.Url + "]");
			string uniqueLibraryUrl = MySiteDocumentLibraryUtil.GetUniqueLibraryUrl(web, "Documents");
			int num = 700;
			string text = "121";
			QuickLaunchOptions val = (QuickLaunchOptions)0;
			string text2 = "$Resources:core,My_Files";
			Guid guid = web.Lists.Add(text2, "", uniqueLibraryUrl, "E9C0FF81-D821-4771-8B4C-246AA7E5E9EB", num, text, val);
			web.AllProperties["c_MySiteMyDocumentsListId"] = guid.ToString();
			web.Update();
			myDocLib = web.Lists.GetList(guid, true);
			if (myDocLib == null)
			{
				throw new InvalidOperationException("My Documents library creation failed.");
			}
			try
			{
				Log.InfoTag(2467982u, "Begin AddMyDocumentsHomePageWebPart [SPWeb Url=" + web.Url + "]");
				MySiteDocumentLibraryUtil.AddMyDocumentsHomePageWebPart(web);
				Log.InfoTag(2467983u, "End AddMyDocumentsHomePageWebPart [SPWeb Url=" + web.Url + "]");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1680918u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "{0}:{1}", "MySiteDocLib:MySiteDocumentLibraryFeatureReceiver.InitializeMySiteDocumentLibrary:AddMyDocumentsHomePageWebPart:Exception", ex.ToString());
			}
		}
		MySiteDocumentLibraryUtil.SetDocLibVersioning(myDocLib, throwOnError: false);
		try
		{
			Log.InfoTag(2467984u, "Begin SetDocumentSharingEnabled [SPWeb Url=" + web.Url + "]");
			SPDocumentSharingManager.SetDocumentSharingEnabled(myDocLib, true);
			Log.InfoTag(2467985u, "End SetDocumentSharingEnabled [SPWeb Url=" + web.Url + "]");
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1680919u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "{0}:{1}", "MySiteDocLib:MySiteDocumentLibraryFeatureReceiver.InitializeMySiteDocumentLibrary:SetDocumentSharingEnabled:Exception", ex2.ToString());
			throw;
		}
		try
		{
			MySiteDocumentLibraryUtil.AddSharedWithMeViewWebPart(myDocLib);
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1881286u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "{0}:{1}", "MySiteDocLib:MySiteDocumentLibraryFeatureReceiver.InitializeMySiteDocumentLibrary:AddSharedWithMeViewWebPart:Exception", ex3.ToString());
			throw;
		}
		MySiteDocumentLibraryUtil.EnsureListIncludedInMyFilesScope(myDocLib);
		try
		{
			Log.InfoTag(7145360u, "Begin set FileSavePostProcessingEnabled=true for document library of SPWeb: " + web.Url);
			if (MySiteDocumentLibraryUtil.TryEnsureFileSavePostProcessingEnabled(myDocLib, reenable: false))
			{
				myDocLib.Update();
			}
			Log.InfoTag(7145361u, "Completed set FileSavePostProcessingEnabled=true for document library of SPWeb: " + web.Url);
		}
		catch (Exception ex4)
		{
			string text3 = string.Format(CultureInfo.InvariantCulture, "Error changing document library name for SPWeb: {0} to update FileSaveProcessingEnabled. Exception: {1}.", new object[2]
			{
				web.Url,
				ex4.ToString()
			});
			ULS.SendTraceTag(7145362u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, text3);
			Log.ErrorTag(7145363u, text3);
			throw;
		}
		Log.InfoTag(2467986u, "End InitializeMySiteDocumentLibrary [SPWeb Url=" + web.Url + "]");
		return myDocLib;
	}

	private void InitializeMySiteDocumentLibraryPhase2(SPWeb web, SPList myDocLib)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (myDocLib == null)
		{
			throw new ArgumentNullException("myDocLib");
		}
		Log.InfoTag(5574924u, "Begin InitializeMySiteDocumentLibraryPhase2 [SPWeb Url=" + web.Url + "]");
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.MinODBMySiteDocumentLibrary))
		{
			try
			{
				MySiteDocumentLibraryUtil.ResetListPermissions(myDocLib, allowGuestAccess: true);
				ULS.SendTraceTag(20817822u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Medium, "MySiteDocLib:MySiteDocumentLibraryFeatureReceiver.InitializeMySiteDocumentLibraryPhase2: SUCCESSFUL to ResetListPermission.");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20817823u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "MySiteDocLib:MySiteDocumentLibraryFeatureReceiver.InitializeMySiteDocumentLibraryPhase2: FAILED to ResetListPermission.  Exception: [{0}]", ex.ToString());
				throw;
			}
			MySiteDocumentLibraryUpgrader.DoMySiteDocumentLibrary_EnsureHomePage(web.Site, Log);
		}
		try
		{
			MySiteDocumentLibraryUtil.EnsureSharedWithEveryoneFolder(myDocLib);
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.StopProvisioningSharedWithEveryoneFolder))
			{
				using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SharedWithEveryoneFolderProvisioningDecision", TaggingUtilities.ReserveTag(8001677u), TaggingUtilities.ReserveTag(8001678u), TaggingUtilities.ReserveTag(8001679u), (SPLogType)0);
				try
				{
					SPSite site = web.Site;
					if (site != null && !SPCollaborationTypesHelper.GetProvisionSharedWithEveryoneFolderSetting(site.SiteSubscription))
					{
						using SPReliabilityMonitor sPReliabilityMonitor2 = new SPReliabilityMonitor("DoNotProvisionSharedWithEveryoneFolder", TaggingUtilities.ReserveTag(8001680u), TaggingUtilities.ReserveTag(8001681u), TaggingUtilities.ReserveTag(8001682u), (SPLogType)0);
						try
						{
							MySiteDocumentLibraryUtil.DeleteSharedWithEveryoneFolder(myDocLib);
							sPReliabilityMonitor2.Success();
						}
						catch (Exception ex2)
						{
							sPReliabilityMonitor2.UnexpectedFailure(ex2);
							throw;
						}
					}
					sPReliabilityMonitor.Success();
				}
				catch (Exception ex3)
				{
					sPReliabilityMonitor.UnexpectedFailure(ex3);
					throw;
				}
			}
			MySiteDocumentLibrarySharingFeedEventReceiver.RegisterEventReceiver(web);
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(2359834u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "{0}:{1}", "MySiteDocLib:MySiteDocumentLibraryFeatureReceiver.InitializeMySiteDocumentLibraryPhase2:EnsureSharedWithEveryoneFolder:Exception", ex4.ToString());
			throw;
		}
		Log.InfoTag(5574925u, "End InitializeMySiteDocumentLibraryPhase2 [SPWeb Url=" + web.Url + "]");
	}
}
