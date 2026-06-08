using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class GuestAccess : UnsecuredLayoutsPageBase
{
	private static readonly Guid ClickThroughQueryParamKillSwitchId = new Guid("ddae4776-3a30-40f7-85af-dbfe48ce42ce");

	private static readonly Guid SendCodeOnlyToVerifiedEmailKillswitchId = new Guid("0FA69E99-3CF4-4FAC-B4ED-1A45486B5BEA");

	private static readonly Guid StoreEmailAddressInRequestCodePageViewStateKillswitchId = new Guid("AD556417-E9A8-48D0-8D34-7A9A502DB799");

	private static readonly Guid ShowLoginScreenForADSigninEventKillSwitchId = new Guid("60EAC036-272A-41D2-9C39-2E1DA50C359B");

	private long startTimeTicks;

	protected override bool AllowAnonymousAccess => true;

	protected internal override bool DisableDeltaRedirect => true;

	internal override bool IsCurrentListTemplateSharePointAppBannerEnabled => false;

	protected override void TryToRedirectMobileAccess()
	{
	}

	protected override void OnPreInit(EventArgs e)
	{
		startTimeTicks = DateTime.UtcNow.Ticks;
		((DeltaPage)this).SuppressDelta = true;
		((Page)this).EnableViewStateMac = true;
		((Page)this).ViewStateEncryptionMode = ViewStateEncryptionMode.Always;
		((UnsecuredLayoutsPageBase)this).OnPreInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected O, but got Unknown
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Invalid comparison between Unknown and I4
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected O, but got Unknown
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Invalid comparison between Unknown and I4
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Invalid comparison between Unknown and I4
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
		string text = string.Empty;
		if (!SPKillSwitch.IsActivated(ClickThroughQueryParamKillSwitchId, "8-16-2017", "Collect e= on guestaccess.aspx"))
		{
			try
			{
				NameValueCollection queryString = HttpContext.Current.Request.QueryString;
				text = queryString["e"];
				if (!string.IsNullOrEmpty(text))
				{
					SPUserEngagement.WriteLog("DirectUrlEmailQS_Received", new Dictionary<string, object> { { "DirectUrlEmailQS_Value", text } });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24405273u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)10, "GuestAccess.aspx:OnLoad - Exception when processing e= value:{0} exception:{1}", new object[2] { text, ex });
			}
		}
		string text2 = null;
		string text3 = null;
		SPSharingLinkRedirectInfo val = null;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("IsPostBack", ((Page)this).IsPostBack);
		Dictionary<string, object> dictionary2 = dictionary;
		SPReliabilityMonitor val2 = new SPReliabilityMonitor("GuestAccess.OnLoad", TaggingUtilities.ReserveTag(19711424u), TaggingUtilities.ReserveTag(19711425u), TaggingUtilities.ReserveTag(19711426u), (SPLogType)0, dictionary2);
		try
		{
			SPSharingLinkHandler val3 = SPSharingLinkHandler.Create(HttpContext.Current);
			try
			{
				if (val3.IsShareByLinkRequest && !val3.HasParameterParsingError)
				{
					SPShareByLinkHandlerExtendedParameters val4 = new SPShareByLinkHandlerExtendedParameters();
					if (val3.ValidateForRedirect(val4))
					{
						val = val3.PrepareRedirect();
					}
				}
				if (val3.IsShareByLinkRequest && !val3.HasParameterParsingError)
				{
					dictionary2["LinkKind"] = val3.LinkKind;
					dictionary2["IsFormsEnabledLink"] = val3.IsFormsEnabledLink;
					dictionary2["AllowsAnonymous"] = val3.IsAnonymousLink;
					dictionary2["RestrictShareMembership"] = val3.RestrictShareMembership;
					dictionary2["RequiresAdditionalInteraction"] = val3.RequiresAdditionalInteraction;
				}
				if (val == null || (int)val.Target == 0)
				{
					if (!HandleGuestAccessMonitor(val3, val2, dictionary2))
					{
						return;
					}
					text3 = val3.ErrorTitle;
					text2 = val3.ErrorMessage;
				}
				else
				{
					((SPReliabilityMonitorBase)val2).Success(dictionary2);
				}
			}
			catch
			{
				if (val3.IsShareByLinkRequest && !val3.HasParameterParsingError)
				{
					dictionary2["LinkKind"] = val3.LinkKind;
					dictionary2["IsFormsEnabledLink"] = val3.IsFormsEnabledLink;
					dictionary2["AllowsAnonymous"] = val3.IsAnonymousLink;
					dictionary2["RestrictShareMembership"] = val3.RestrictShareMembership;
					dictionary2["RequiresAdditionalInteraction"] = val3.RequiresAdditionalInteraction;
				}
				throw;
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		catch (ThreadAbortException ex2)
		{
			if (ex2.Data.Contains(typeof(ErrorReason)) && (int?)(ex2.Data[typeof(ErrorReason)] as ErrorReason?) == 30)
			{
				((SPReliabilityMonitorBase)val2).ExpectedFailure(TaggingUtilities.ReserveTag(23406789u), (Exception)ex2, dictionary2);
			}
			else
			{
				((SPReliabilityMonitorBase)val2).UnexpectedFailure(TaggingUtilities.ReserveTag(23406790u), (Exception)ex2, dictionary2);
			}
			throw;
		}
		catch (SqlException ex3)
		{
			((SPReliabilityMonitorBase)val2).UnexpectedFailure(TaggingUtilities.ReserveTag(23406791u), (Exception)ex3, dictionary2);
			throw;
		}
		catch (Exception ex4)
		{
			((SPReliabilityMonitorBase)val2).UnexpectedFailure(TaggingUtilities.ReserveTag(20013512u), ex4, dictionary2);
			throw;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		ULS.SendTraceTag(23445575u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "GuestAccess.aspx:OnLoad - Redirecting Target: {0}", new object[1] { (val == null) ? "null" : ((object)val.Target).ToString() });
		if (val != null && (int)val.Target == 2)
		{
			SPUtility.SendAccessDeniedHeader((Exception)new UnauthorizedAccessException());
		}
		else if (val != null && (int)val.Target == 1)
		{
			ULS.SendTraceTag(24646236u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "GuestAccess - start: SWTicks '{0}', SWFrequency '{1}'", new object[2]
			{
				startTimeTicks,
				Stopwatch.Frequency
			});
			SPUserEngagement.WriteLog("ShareLinkClickE2E", new Dictionary<string, object> { { "ShareLinkClickE2EStartTicks_Value", startTimeTicks } });
			SPUtility.Redirect(val.UrlWithoutQueryString, val.RedirectFlags, HttpContext.Current, val.QueryString);
		}
		else
		{
			SPUtility.TransferToErrorPage(text3, text2);
		}
	}

	private bool HandleGuestAccessMonitor(SPSharingLinkHandler sharingLinkHandler, SPReliabilityMonitor monitor, Dictionary<string, object> properties)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected I4, but got Unknown
		bool result = true;
		ErrorReason error = sharingLinkHandler.Error;
		switch ((int)error)
		{
		case 2:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(19711428u), "Parse Error, no Guest Access Token in url.", properties);
			break;
		case 3:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(19711429u), "Parse Error, No Unique ID (DocID) in url.", properties);
			break;
		case 4:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(19711430u), "Parse Error, could not parse Expiration time.", properties);
			break;
		case 5:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(19711431u), "Parse Error, could not parse Preauth parameter.", properties);
			break;
		case 6:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(19711432u), "Parse Error, Unique ID (DocID) does not contain a valid type.", properties);
			break;
		case 7:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(19711433u), "Parse Error, Unique ID (DocID) is not the right length.", properties);
			break;
		case 8:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(19711434u), "Parse Error, Unique ID (DocID) does not contain a valid read/write bit.", properties);
			break;
		case 9:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(19711435u), "Parse Error, DocID does not contain a valid GUID.", properties);
			break;
		case 11:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(19711436u), "CSLs are disabled by admin.", properties);
			break;
		case 13:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(19711437u), "Guest user not found, document was probably unshared or the admin deleted the user manually.", properties);
			break;
		case 12:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(19711438u), "Sharing disabled at SPSite level.", properties);
			break;
		case 14:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(19711439u), "Guest user doesn't have permissions, document was probably unshared or someone is trying invalid URLs.", properties);
			break;
		case 16:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(19711440u), "Could not validate the hash, someone might be playing with the url", properties);
			break;
		case 17:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(19711441u), "AuthKey is different from active link info. It is probably an disabled old link.", properties);
			break;
		case 18:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(19711442u), "No valid anonymous/organization link found.", properties);
			break;
		case 20:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(19711443u), "Anonymous link sharing link info does not have the expected link kind.", properties);
			break;
		case 15:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(19711444u), "The Guest Access link has expired.", properties);
			break;
		case 19:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(19711445u), "Failed admin required expiration validation.", properties);
			break;
		case 10:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(19711446u), "ContextWeb was null.", properties);
			break;
		case 21:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(19711447u), "ISPShareableByLinkObject.Item was null.", properties);
			break;
		case 22:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(19711448u), "Unsupported folder, folder's progid changed, WOPI registration removed, etc.", properties);
			break;
		case 23:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(19711449u), "External user is attempting to access a CSL.", properties);
			break;
		case 24:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(19727390u), "Item was not found", properties);
			break;
		case 26:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(23406795u), "Could not ensure user access to item", properties);
			break;
		case 27:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(23406796u), "Cannot ensure user access to item", properties);
			break;
		case 28:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(23406797u), "Could not parse the schema revision parameter", properties);
			break;
		case 29:
			((SPReliabilityMonitorBase)monitor).UnexpectedFailure(TaggingUtilities.ReserveTag(23406798u), "Could not grant permissions to the user", properties);
			break;
		case 31:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(23634320u), "Failed sharing link pass code validation. Pass code was either not supplied or was invalid", properties);
			result = false;
			break;
		case 35:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(23634321u), "Requires invited email address for validation. Email was not entered", properties);
			result = false;
			break;
		case 36:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(23634322u), "Failed invited email address invitation validation. Entered email is not included in the invitations collection", properties);
			result = false;
			break;
		case 37:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(23634323u), "Failed user validation. Current signed in user is not included in the invitations collection", properties);
			result = true;
			break;
		case 32:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(23634324u), "Failed code validation. Time of access validation code is required and is either missing or invalid", properties);
			result = false;
			break;
		case 34:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(23634325u), "Failed code validation. Time of access validation code is required and the code has has expired", properties);
			result = false;
			break;
		case 38:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(24146702u), "Requires invited user of email address to sign-in to continue validation.", properties);
			result = false;
			break;
		case 42:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(36446337u), "Requires user to sign-in to continue validation against invited groups.", properties);
			result = false;
			break;
		case 39:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(23967750u), "Failed to complete user validation. Email Auth Guest users are not enabled", properties);
			break;
		case 40:
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(25481501u), "SiteSessions over quota -  too many anonymous link requests in last 24 hours in the site.", properties);
			break;
		case 0:
			((SPReliabilityMonitorBase)monitor).UnexpectedFailure(TaggingUtilities.ReserveTag(25481502u), "Unknown Failure", properties);
			break;
		default:
			((SPReliabilityMonitorBase)monitor).UnexpectedFailure(TaggingUtilities.ReserveTag(19711450u), "Unexpected Failure", properties);
			break;
		}
		return result;
	}
}
