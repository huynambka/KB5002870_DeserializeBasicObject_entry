using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Portal.UserProfiles;

internal static class MySiteDocumentParserHelpers
{
	[Flags]
	private enum ParserTurnOffSkipReasons
	{
		None = 0,
		NotMySiteLibrary = 1,
		HasWorkFlow = 2,
		HasCustomFields = 4
	}

	private static readonly HashSet<Guid> DefaultParserFields = new HashSet<Guid>(new Guid[5]
	{
		MySiteConstants.Name_FieldID,
		MySiteConstants.Title_FieldID,
		MySiteConstants.IsMyDocuments_FieldID,
		MySiteConstants.SharedWithInternal_FieldID,
		MySiteConstants.ContentType_FieldID
	});

	internal static void TurnOnDocumentParserForSPWeb(SPWeb web)
	{
		if (web != null && !web.ParserEnabled)
		{
			web.ParserEnabled = true;
			web.Update();
		}
	}

	internal static SPList GetDocumentLibaryFromWeb(SPWeb web)
	{
		try
		{
			return web.DefaultDocumentLibrary();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17127382u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "No default Document Library found, {0}", ex.ToString());
		}
		return null;
	}

	internal static void SetNewValueForDocumentsLibraryParserDisabledFlag(SPWeb web, bool value)
	{
		SPList val = MySiteDocumentLibraryUtil.GetMySiteDocumentLibrary(web);
		if (!SPKillSwitch.IsActivated(new Guid("AAD4D42A-E1CD-4E3E-BC8D-028E3B9C8E8B"), "10/23/2015", "ODB Find Document Library with alternative method") && val == null)
		{
			val = GetDocumentLibaryFromWeb(web);
		}
		if (val != null && val.ParserDisabled != value)
		{
			val.ParserDisabled = value;
			val.Update();
		}
	}

	internal static void MySite_DocumentTurnOffParserEnabledUpgrade(SPLog Log, SPSite site)
	{
		//IL_00eb: Expected O, but got Unknown
		Log.InfoTag(7460643u, "Begin MySite_DocumentTurnOffParserEnabledUpgrade() [SPSite Url=" + site.Url + "]");
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.DocumentTurnOffParserEnabledUpgrade))
		{
			Log.InfoTag(7460672u, "MySite_DocumentTurnOffParserEnabledUpgrade(): flight DocumentTurnOffParserEnabledUpgrade is off, skip turnning off doclib parser");
			return;
		}
		using SPReliabilityMonitor monitorE2E = new SPReliabilityMonitor("MySiteDocumentParserHelpers.MySite_DocumentTurnOffParserEnabledUpgradeE2E", TaggingUtilities.ReserveTag(17159002u), TaggingUtilities.ReserveTag(17159003u), TaggingUtilities.ReserveTag(17159004u), (SPLogType)0);
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb != null)
		{
			if (rootWeb.WebTemplateId == MySiteConstants.MySitePersonalWebTemplateId)
			{
				Log.InfoTag(6064009u, "MySite_DocumentTurnOffParserEnabledUpgrade(): turning off doclib parser for [SPWeb Url=" + rootWeb.Url + "]");
				try
				{
					using SPReliabilityMonitor monitor = new SPReliabilityMonitor("MySiteDocumentParserHelpers.MySite_DocumentTurnOffParserEnabledUpgrade", TaggingUtilities.ReserveTag(17053087u), TaggingUtilities.ReserveTag(17053088u), TaggingUtilities.ReserveTag(17053089u), (SPLogType)0);
					DocumentTurnOffParserEnabledUpgrade(Log, rootWeb, monitor, monitorE2E);
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					Log.WarningTag(6064010u, "Failed to upgrade. Exception: {0}. Trying to upgrade with newly opened web", new object[1] { ((object)ex2).ToString() });
					SPWeb val = rootWeb.Site.OpenWeb();
					try
					{
						using SPReliabilityMonitor monitor2 = new SPReliabilityMonitor("MySiteDocumentParserHelpers.MySite_DocumentTurnOffParserEnabledUpgradeRetry", TaggingUtilities.ReserveTag(17159005u), TaggingUtilities.ReserveTag(17159006u), TaggingUtilities.ReserveTag(17159007u), (SPLogType)0);
						DocumentTurnOffParserEnabledUpgrade(Log, val, monitor2, monitorE2E);
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				Log.InfoTag(6064011u, "MySite_DocumentTurnOffParserEnabledUpgrade(): finished turnning off doclib parser for [SPWeb Url=" + rootWeb.Url + "]");
			}
		}
		else
		{
			Log.InfoTag(7460673u, "MySite_DocumentTurnOffParserEnabledUpgrade(): RootWeb is null!");
		}
		Log.InfoTag(7460674u, "End MySite_DocumentTurnOffParserEnabledUpgrade() [SPSite Url=" + site.Url + "]");
	}

	internal static void DocumentTurnOffParserEnabledUpgrade(SPLog log, SPWeb web, SPReliabilityMonitor monitor = null, SPReliabilityMonitor monitorE2E = null)
	{
		TurnOnDocumentParserForSPWeb(web);
		TurnOffMySiteDocumentListParser(log, web, monitor, monitorE2E);
	}

	private static void TurnOffMySiteDocumentListParser(SPLog log, SPWeb web, SPReliabilityMonitor monitor = null, SPReliabilityMonitor monitorE2E = null)
	{
		try
		{
			SPList val = MySiteDocumentLibraryUtil.GetMySiteDocumentLibrary(web);
			if (!SPKillSwitch.IsActivated(new Guid("AAD4D42A-E1CD-4E3E-BC8D-028E3B9C8E8B"), "10/23/2015", "ODB Find Document Library with alternative method") && val == null)
			{
				val = GetDocumentLibaryFromWeb(web);
			}
			if (val == null)
			{
				monitor?.UnexpectedFailure(TaggingUtilities.ReserveTag(17053090u), "TurnOffMySiteDocumentListParser: docList is null");
				return;
			}
			if (val.ParserDisabled)
			{
				monitor?.Success();
				monitorE2E?.Success();
				return;
			}
			if (SPKillSwitch.IsActivated(new Guid("466538B6-FACC-4254-9747-F0E983882002"), "11/8/2015", "ODB Turn off parser everywhere") && !ShouldMySiteDocumentListParserBeTurnedOff(log, val))
			{
				monitor?.ExpectedFailure(TaggingUtilities.ReserveTag(17053091u), "TurnOffMySiteDocumentListParser: ShouldMySiteDocumentListParserBeTurnedOff() returned false, so don't turn off parser because doclib has features that depend on parser");
				return;
			}
			val.ParserDisabled = true;
			val.Update();
			monitor?.Success();
			monitorE2E?.Success();
		}
		catch (Exception ex)
		{
			monitor?.UnexpectedFailure(TaggingUtilities.ReserveTag(17053120u), ex);
			throw;
		}
	}

	private static bool ShouldMySiteDocumentListParserBeTurnedOff(SPLog log, SPList list)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		ParserTurnOffSkipReasons parserTurnOffSkipReasons = ParserTurnOffSkipReasons.None;
		if ((int)list.BaseTemplate != 700)
		{
			parserTurnOffSkipReasons = ParserTurnOffSkipReasons.NotMySiteLibrary;
		}
		else
		{
			if (((SPBaseCollection)list.WorkflowAssociations).Count > 0)
			{
				parserTurnOffSkipReasons |= ParserTurnOffSkipReasons.HasWorkFlow;
			}
			bool flag = false;
			foreach (SPField item in (SPBaseCollection)list.Fields)
			{
				SPField val = item;
				if (!val.Hidden && !val.ReadOnlyField && !DefaultParserFields.Contains(val.Id))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				parserTurnOffSkipReasons |= ParserTurnOffSkipReasons.HasCustomFields;
			}
		}
		string text = string.Concat("SPList [ID = ", list.ID, ", Title = ", list.Title, " ]");
		bool flag2 = parserTurnOffSkipReasons.Equals(ParserTurnOffSkipReasons.None);
		if (flag2)
		{
			log.InfoTag(6625417u, "Document parser SHOULD be turned off for " + text);
		}
		else
		{
			log.InfoTag(6625418u, "Document parser SHOULD NOT be turned off for " + text + ". Reason: " + parserTurnOffSkipReasons);
		}
		return flag2;
	}
}
