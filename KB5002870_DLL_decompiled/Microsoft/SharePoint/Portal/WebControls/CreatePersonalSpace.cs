using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Portal.UserProfiles;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class CreatePersonalSpace : PersonalAdminPage
{
	public enum RedirectionLogType
	{
		RTLOG_START,
		RTLOG_SUCCEED,
		RTLOG_EXPECTEDFAILURE,
		RTLOG_UNEXPECTEDFAILURE
	}

	public enum RedirectionType
	{
		RT_2010_ONEDRIVE,
		RT_2010_SITE,
		RT_2013_ADMINSITECREATION,
		RT_2013_EXTRANETSITECREATION,
		RT_2013_ONEDRIVE,
		RT_2013_ONEDRIVEDEFAULTTOCLOUD,
		RT_2013_SITE,
		RT_2013_SITECREATION,
		RT_2016_ADMINSITECREATION,
		RT_2016_EXTRANETSITECREATION,
		RT_2016_ONEDRIVE,
		RT_2016_SITE,
		RT_2019_ADMINSITECREATION,
		RT_2019_EXTRANETSITECREATION,
		RT_UNKNOWN
	}

	private class RedirectionTypeNode
	{
		public RedirectionType type;

		public string DescriptionStr;

		public string SourceString;

		public uint StartTag;

		public uint SucceedTag;

		public uint ExpectedFailureTag;

		public uint UnExpectedFailureTag;

		public bool Completed;
	}

	public enum SiteType
	{
		SITE_TENANTADMIN,
		SITE_ROOTSITE,
		SITE_MYSITE
	}

	private const string c_QueryStringError = "Error";

	private const string c_QueryStringLanguage = "Lang";

	private const string c_QueryStringMountSiteId = "MountSiteId";

	private const string c_QueryStringMountWebId = "MountWebId";

	private const string c_QueryStringMountItemUniqueId = "MountItemUniqueId";

	private const string c_QueryStringMountItemTitle = "MountItemTitle";

	private const string c_QueryStringLicenseAssignmentResponse = "username";

	protected InputForm InputForm1;

	protected InputFormDropDownList ddlLanguages;

	protected InputFormButtonAtBottom btnOK;

	protected InputFormButtonAtBottom btnCancel;

	protected PageLevelError PageLevelError1;

	protected HiddenField HiddenErrorField;

	protected ImageLoc ImageProgress;

	protected LabelLoc TextProgress;

	protected Literal BodyText;

	private static readonly Guid OneDriveDefaultToCloudKillSwitch = new Guid("6C8F27E1-ED06-4324-9356-7C93645F288E");

	private static readonly Guid BlockMySiteProvisionForTenantInstanceKillSwitchId = new Guid("ae2a26fe-039c-4f7a-a1bd-acad700127d4");

	private bool IsLicenseAssignmentResponse { get; set; }

	protected void Page_Load(object sender, EventArgs args)
	{
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Expected O, but got Unknown
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "Error");
		if (!string.IsNullOrEmpty(value))
		{
			if (!int.TryParse(value, out var result))
			{
				result = 4707;
			}
			ImageProgress.Visible = false;
			TextProgress.Visible = false;
			PageLevelError1.ErrorTextLocIdNum = result;
			return;
		}
		if (SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "username"))
		{
			IsLicenseAssignmentResponse = true;
			string text = SPRequestParameterUtility.TryGetValue<string>(HttpContext.Current.Request, "username");
			string text2 = ((base.Profile != null) ? base.Profile.AccountName : string.Empty);
			if (!string.IsNullOrWhiteSpace(text))
			{
				ULS.SendTraceTag(6329630u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "OneDrive license assigned. Response = [{0}]. User = [{1}]", text, text2);
			}
			else
			{
				ULS.SendTraceTag(6329631u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "OneDrive license assigned, empty string returned in the query parameter. User = [{0}] ", text2);
			}
		}
		MySiteRedirect(((Control)(object)this).Page, base.PersonalSite, base.PersonalWeb);
		SPReliabilityMonitorBase.WriteStartTag(5575616u, "My Site Redirection page has been hit.", null, default(Guid), (SPLogType)0);
		ULS.PerfmonIncrement(PCID.PersonalSite_RedirectHitCount, 1L);
		UserProfile userProfile = FetchUserProfile();
		if (userProfile == null)
		{
			return;
		}
		string value2 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "Lang");
		SPLanguageCollection installedLanguages = SPControl.GetContextWeb(HttpContext.Current).RegionalSettings.InstalledLanguages;
		if (string.IsNullOrEmpty(value2) && userProfile.ProfileManager.IsPersonalSiteMultipleLanguage && ((SPBaseCollection)installedLanguages).Count > 1)
		{
			ConfigurePageForMLSDialog(installedLanguages);
			return;
		}
		if (((Control)(object)this).Page.IsPostBack)
		{
			SPLongOperation val = new SPLongOperation(((Control)(object)this).Page);
			try
			{
				string text3 = StringResourceManager.GetString((LocStringId)4705);
				val.LeadingHTML = SPHttpUtility.HtmlEncode(text3);
				val.Begin();
				SPUtility.ValidateFormDigest();
				string text4 = CreateMySite(value2);
				val.End(text4);
				return;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "CreateMySiteRepost", "document.forms[0].submit();");
	}

	protected void MySiteRedirect(Page page, SPSite personalSite, SPWeb personalWeb)
	{
		MySiteRedirect(page, personalSite, personalWeb, string.Empty, IsLicenseAssignmentResponse);
	}

	private static void WriteRedirectionReliabilityTag(ref RedirectionTypeNode rtNode, RedirectionLogType logType)
	{
		uint tag = 0u;
		switch (logType)
		{
		case RedirectionLogType.RTLOG_START:
			tag = rtNode.StartTag;
			break;
		case RedirectionLogType.RTLOG_SUCCEED:
			tag = rtNode.SucceedTag;
			rtNode.Completed = true;
			break;
		case RedirectionLogType.RTLOG_EXPECTEDFAILURE:
			tag = rtNode.ExpectedFailureTag;
			rtNode.Completed = true;
			break;
		case RedirectionLogType.RTLOG_UNEXPECTEDFAILURE:
			tag = rtNode.UnExpectedFailureTag;
			rtNode.Completed = true;
			break;
		}
		SPReliabilityMonitorBase.WriteHybridUsageTag(tag, rtNode.DescriptionStr, rtNode.SourceString);
	}

	private static RedirectionTypeNode SetRedirectionTypeNode(RedirectionType redirectType, string sourceString)
	{
		RedirectionTypeNode redirectionTypeNode = new RedirectionTypeNode();
		redirectionTypeNode.type = redirectType;
		redirectionTypeNode.SourceString = sourceString;
		redirectionTypeNode.Completed = false;
		switch (redirectType)
		{
		case RedirectionType.RT_2010_ONEDRIVE:
			redirectionTypeNode.DescriptionStr = "On-Premise 2010 OneDrive";
			redirectionTypeNode.StartTag = 6930632u;
			redirectionTypeNode.SucceedTag = TaggingUtilities.ReserveTag(19445255u);
			redirectionTypeNode.ExpectedFailureTag = TaggingUtilities.ReserveTag(19445256u);
			redirectionTypeNode.UnExpectedFailureTag = TaggingUtilities.ReserveTag(19445257u);
			break;
		case RedirectionType.RT_2010_SITE:
			redirectionTypeNode.DescriptionStr = "On-Premise 2010 Site";
			redirectionTypeNode.StartTag = TaggingUtilities.ReserveTag(19445258u);
			redirectionTypeNode.SucceedTag = TaggingUtilities.ReserveTag(19445259u);
			redirectionTypeNode.ExpectedFailureTag = TaggingUtilities.ReserveTag(19445260u);
			redirectionTypeNode.UnExpectedFailureTag = TaggingUtilities.ReserveTag(19445261u);
			break;
		case RedirectionType.RT_2013_ADMINSITECREATION:
			redirectionTypeNode.DescriptionStr = "On-Premise 2013 AdminSiteCreation";
			redirectionTypeNode.StartTag = TaggingUtilities.ReserveTag(21836120u);
			redirectionTypeNode.SucceedTag = TaggingUtilities.ReserveTag(21836121u);
			redirectionTypeNode.ExpectedFailureTag = TaggingUtilities.ReserveTag(21836122u);
			redirectionTypeNode.UnExpectedFailureTag = TaggingUtilities.ReserveTag(21836123u);
			break;
		case RedirectionType.RT_2013_EXTRANETSITECREATION:
			redirectionTypeNode.DescriptionStr = "On-Premise 2013 ExtranetSiteCreation";
			redirectionTypeNode.StartTag = TaggingUtilities.ReserveTag(22315677u);
			redirectionTypeNode.SucceedTag = TaggingUtilities.ReserveTag(22315678u);
			redirectionTypeNode.ExpectedFailureTag = TaggingUtilities.ReserveTag(22315679u);
			redirectionTypeNode.UnExpectedFailureTag = TaggingUtilities.ReserveTag(22315680u);
			break;
		case RedirectionType.RT_2013_ONEDRIVE:
			redirectionTypeNode.DescriptionStr = "On-Premise 2013 OneDrive";
			redirectionTypeNode.StartTag = 4585039u;
			redirectionTypeNode.SucceedTag = TaggingUtilities.ReserveTag(19445262u);
			redirectionTypeNode.ExpectedFailureTag = TaggingUtilities.ReserveTag(19445263u);
			redirectionTypeNode.UnExpectedFailureTag = TaggingUtilities.ReserveTag(19445264u);
			break;
		case RedirectionType.RT_2013_ONEDRIVEDEFAULTTOCLOUD:
			redirectionTypeNode.DescriptionStr = "On-Premise 2013 OneDrive Default To Cloud";
			redirectionTypeNode.StartTag = TaggingUtilities.ReserveTag(24414402u);
			redirectionTypeNode.SucceedTag = TaggingUtilities.ReserveTag(24414403u);
			redirectionTypeNode.ExpectedFailureTag = TaggingUtilities.ReserveTag(24414404u);
			redirectionTypeNode.UnExpectedFailureTag = TaggingUtilities.ReserveTag(24414405u);
			break;
		case RedirectionType.RT_2013_SITE:
			redirectionTypeNode.DescriptionStr = "On-Premise 2013 Site";
			redirectionTypeNode.StartTag = 4585041u;
			redirectionTypeNode.SucceedTag = TaggingUtilities.ReserveTag(19445265u);
			redirectionTypeNode.ExpectedFailureTag = TaggingUtilities.ReserveTag(19445266u);
			redirectionTypeNode.UnExpectedFailureTag = TaggingUtilities.ReserveTag(19445267u);
			break;
		case RedirectionType.RT_2013_SITECREATION:
			redirectionTypeNode.DescriptionStr = "On-Premise 2013 SiteCreation";
			redirectionTypeNode.StartTag = TaggingUtilities.ReserveTag(21550369u);
			redirectionTypeNode.SucceedTag = TaggingUtilities.ReserveTag(21550370u);
			redirectionTypeNode.ExpectedFailureTag = TaggingUtilities.ReserveTag(21550371u);
			redirectionTypeNode.UnExpectedFailureTag = TaggingUtilities.ReserveTag(21550400u);
			break;
		case RedirectionType.RT_2016_ADMINSITECREATION:
			redirectionTypeNode.DescriptionStr = "On-Premise 2016 AdminSiteCreation";
			redirectionTypeNode.StartTag = TaggingUtilities.ReserveTag(25985484u);
			redirectionTypeNode.SucceedTag = TaggingUtilities.ReserveTag(25985485u);
			redirectionTypeNode.ExpectedFailureTag = TaggingUtilities.ReserveTag(25985486u);
			redirectionTypeNode.UnExpectedFailureTag = TaggingUtilities.ReserveTag(25985487u);
			break;
		case RedirectionType.RT_2016_EXTRANETSITECREATION:
			redirectionTypeNode.DescriptionStr = "On-Premise 2016 ExtranetSiteCreation";
			redirectionTypeNode.StartTag = TaggingUtilities.ReserveTag(25985488u);
			redirectionTypeNode.SucceedTag = TaggingUtilities.ReserveTag(25985489u);
			redirectionTypeNode.ExpectedFailureTag = TaggingUtilities.ReserveTag(25985490u);
			redirectionTypeNode.UnExpectedFailureTag = TaggingUtilities.ReserveTag(25985491u);
			break;
		case RedirectionType.RT_2016_ONEDRIVE:
			redirectionTypeNode.DescriptionStr = "On-Premise 2016 OneDrive";
			redirectionTypeNode.StartTag = 17077398u;
			redirectionTypeNode.SucceedTag = TaggingUtilities.ReserveTag(19445268u);
			redirectionTypeNode.ExpectedFailureTag = TaggingUtilities.ReserveTag(19445269u);
			redirectionTypeNode.UnExpectedFailureTag = TaggingUtilities.ReserveTag(19445270u);
			break;
		case RedirectionType.RT_2016_SITE:
			redirectionTypeNode.DescriptionStr = "On-Premise 2016 Site";
			redirectionTypeNode.StartTag = 17077399u;
			redirectionTypeNode.SucceedTag = TaggingUtilities.ReserveTag(19445271u);
			redirectionTypeNode.ExpectedFailureTag = TaggingUtilities.ReserveTag(19445272u);
			redirectionTypeNode.UnExpectedFailureTag = TaggingUtilities.ReserveTag(19445273u);
			break;
		case RedirectionType.RT_2019_ADMINSITECREATION:
			redirectionTypeNode.DescriptionStr = "On-Premise 2019 AdminSiteCreation";
			redirectionTypeNode.StartTag = TaggingUtilities.ReserveTag(25985492u);
			redirectionTypeNode.SucceedTag = TaggingUtilities.ReserveTag(25985493u);
			redirectionTypeNode.ExpectedFailureTag = TaggingUtilities.ReserveTag(25985494u);
			redirectionTypeNode.UnExpectedFailureTag = TaggingUtilities.ReserveTag(25985495u);
			break;
		case RedirectionType.RT_2019_EXTRANETSITECREATION:
			redirectionTypeNode.DescriptionStr = "On-Premise 2019 ExtranetSiteCreation";
			redirectionTypeNode.StartTag = TaggingUtilities.ReserveTag(25985496u);
			redirectionTypeNode.SucceedTag = TaggingUtilities.ReserveTag(25985497u);
			redirectionTypeNode.ExpectedFailureTag = TaggingUtilities.ReserveTag(25985498u);
			redirectionTypeNode.UnExpectedFailureTag = TaggingUtilities.ReserveTag(25985499u);
			break;
		default:
			redirectionTypeNode.DescriptionStr = "REDIRECT Unknow Type";
			redirectionTypeNode.StartTag = TaggingUtilities.ReserveTag(19445274u);
			redirectionTypeNode.SucceedTag = TaggingUtilities.ReserveTag(19445275u);
			redirectionTypeNode.ExpectedFailureTag = TaggingUtilities.ReserveTag(19445276u);
			redirectionTypeNode.UnExpectedFailureTag = TaggingUtilities.ReserveTag(19445277u);
			break;
		}
		return redirectionTypeNode;
	}

	internal static void MySiteRedirect(Page page, SPSite personalSite, SPWeb personalWeb, string defaultRedirect, bool isLicenseAssignmenResponse = false)
	{
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a4: Expected O, but got Unknown
		RedirectionTypeNode rtNode = null;
		if (SPRequestParameterUtility.QueryStringEquals(HttpContext.Current.Request, "Source", "SP", StringComparison.InvariantCultureIgnoreCase))
		{
			if (SPRequestParameterUtility.QueryStringEquals(HttpContext.Current.Request, "MySiteRedirect", "AllDocuments", StringComparison.InvariantCultureIgnoreCase))
			{
				rtNode = SetRedirectionTypeNode(RedirectionType.RT_2013_ONEDRIVE, "SP");
			}
			else if (SPRequestParameterUtility.QueryStringEquals(HttpContext.Current.Request, "MySiteRedirect", "OneDriveDefaultToCloud", StringComparison.InvariantCultureIgnoreCase))
			{
				rtNode = SetRedirectionTypeNode(RedirectionType.RT_2013_ONEDRIVEDEFAULTTOCLOUD, "SP");
			}
			else if (SPRequestParameterUtility.QueryStringEquals(HttpContext.Current.Request, "MySiteRedirect", "AllSites", StringComparison.InvariantCultureIgnoreCase))
			{
				rtNode = SetRedirectionTypeNode(RedirectionType.RT_2013_SITE, "SP");
			}
			else if (SPRequestParameterUtility.QueryStringEquals(HttpContext.Current.Request, "MySiteRedirect", "SiteCreation", StringComparison.InvariantCultureIgnoreCase))
			{
				rtNode = SetRedirectionTypeNode(RedirectionType.RT_2013_SITECREATION, "SP");
			}
			else if (SPRequestParameterUtility.QueryStringEquals(HttpContext.Current.Request, "MySiteRedirect", "AdminSiteCollectionCreation", StringComparison.InvariantCultureIgnoreCase))
			{
				rtNode = SetRedirectionTypeNode(RedirectionType.RT_2013_ADMINSITECREATION, "SP");
			}
			else if (SPRequestParameterUtility.QueryStringEquals(HttpContext.Current.Request, "MySiteRedirect", "ExtranetSiteCreation", StringComparison.InvariantCultureIgnoreCase))
			{
				rtNode = SetRedirectionTypeNode(RedirectionType.RT_2013_EXTRANETSITECREATION, "SP");
			}
		}
		else if (SPRequestParameterUtility.QueryStringEquals(HttpContext.Current.Request, "Source", "SP2010", StringComparison.InvariantCultureIgnoreCase))
		{
			rtNode = SetRedirectionTypeNode(RedirectionType.RT_2010_ONEDRIVE, "SP2010");
		}
		else if (SPRequestParameterUtility.QueryStringEquals(HttpContext.Current.Request, "Source", "SP2016", StringComparison.OrdinalIgnoreCase))
		{
			if (SPRequestParameterUtility.QueryStringEquals(HttpContext.Current.Request, "MySiteRedirect", "AllDocuments", StringComparison.OrdinalIgnoreCase))
			{
				rtNode = SetRedirectionTypeNode(RedirectionType.RT_2016_ONEDRIVE, "SP2016");
			}
			else if (SPRequestParameterUtility.QueryStringEquals(HttpContext.Current.Request, "MySiteRedirect", "AllSites", StringComparison.OrdinalIgnoreCase))
			{
				rtNode = SetRedirectionTypeNode(RedirectionType.RT_2016_SITE, "SP2016");
			}
			else if (SPRequestParameterUtility.QueryStringEquals(HttpContext.Current.Request, "MySiteRedirect", "AdminSiteCollectionCreationDev16", StringComparison.InvariantCultureIgnoreCase))
			{
				rtNode = SetRedirectionTypeNode(RedirectionType.RT_2016_ADMINSITECREATION, "SP2016");
			}
			else if (SPRequestParameterUtility.QueryStringEquals(HttpContext.Current.Request, "MySiteRedirect", "ExtranetSiteCreationDev16", StringComparison.InvariantCultureIgnoreCase))
			{
				rtNode = SetRedirectionTypeNode(RedirectionType.RT_2016_EXTRANETSITECREATION, "SP2016");
			}
		}
		else if (SPRequestParameterUtility.QueryStringEquals(HttpContext.Current.Request, "Source", "SP2019", StringComparison.OrdinalIgnoreCase))
		{
			if (SPRequestParameterUtility.QueryStringEquals(HttpContext.Current.Request, "MySiteRedirect", "AdminSiteCollectionCreationDev19", StringComparison.InvariantCultureIgnoreCase))
			{
				rtNode = SetRedirectionTypeNode(RedirectionType.RT_2019_ADMINSITECREATION, "SP2019");
			}
			else if (SPRequestParameterUtility.QueryStringEquals(HttpContext.Current.Request, "MySiteRedirect", "ExtranetSiteCreationDev19", StringComparison.InvariantCultureIgnoreCase))
			{
				rtNode = SetRedirectionTypeNode(RedirectionType.RT_2019_EXTRANETSITECREATION, "SP2019");
			}
		}
		if (rtNode == null)
		{
			rtNode = SetRedirectionTypeNode(RedirectionType.RT_UNKNOWN, "UNKNOWN Source");
		}
		WriteRedirectionReliabilityTag(ref rtNode, RedirectionLogType.RTLOG_START);
		ULS.SendTraceTag(19445278u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Enter MySiteRedirect() .");
		UserProfile userProfile = null;
		try
		{
			if (PeopleSetup.OnlyBasicFeaturesInstalled())
			{
				userProfile = FetchUserProfile();
				if (userProfile == null)
				{
					WriteRedirectionReliabilityTag(ref rtNode, RedirectionLogType.RTLOG_EXPECTEDFAILURE);
					ULS.SendTraceTag(19445279u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Failed to fetch user Profile in Redirection for basic feature installed scenario.");
					return;
				}
				SPReliabilityMonitorBase.WriteSuccessTag(5575617u, "MySiteRedirection - Only basic features are installed.", null, default(Guid), (SPLogType)0);
				WriteRedirectionReliabilityTag(ref rtNode, RedirectionLogType.RTLOG_SUCCEED);
				ULS.PerfmonIncrement(PCID.PersonalSite_RedirectSuccessCount, 1L);
				page.Response.Redirect(userProfile.PublicUrl.ToString());
				return;
			}
			string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "Blog");
			if (!string.IsNullOrEmpty(value))
			{
				bool fOpenNewPostDialog = !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "NewPostOnLoad"));
				SPReliabilityMonitorBase.WriteSuccessTag(5575618u, "MySiteRedirection - Will create or redirect to blog.", null, default(Guid), (SPLogType)0);
				WriteRedirectionReliabilityTag(ref rtNode, RedirectionLogType.RTLOG_SUCCEED);
				ULS.PerfmonIncrement(PCID.PersonalSite_RedirectSuccessCount, 1L);
				CreateOrRedirectToBlog(fOpenNewPostDialog);
				return;
			}
			PersonalSpaceRedirect.RedirectToGlobalPrivatePage();
			userProfile = FetchUserProfile();
			if (userProfile == null)
			{
				WriteRedirectionReliabilityTag(ref rtNode, RedirectionLogType.RTLOG_EXPECTEDFAILURE);
				ULS.SendTraceTag(19445280u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Failed to fetch user Profile in Redirection.");
				return;
			}
		}
		catch (ThreadAbortException)
		{
			if (!rtNode.Completed)
			{
				WriteRedirectionReliabilityTag(ref rtNode, RedirectionLogType.RTLOG_SUCCEED);
			}
			ULS.SendTraceTag(20465677u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Redirect Success when RedirectToGlobalPrivatePage.");
		}
		catch (Exception ex2)
		{
			if (!rtNode.Completed)
			{
				WriteRedirectionReliabilityTag(ref rtNode, RedirectionLogType.RTLOG_UNEXPECTEDFAILURE);
			}
			ULS.SendTraceTag(20465678u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Unexpected redirection failure captured {0}.", ex2);
			throw;
		}
		SPSite val = null;
		SPSite val2 = null;
		try
		{
			val = personalSite;
			if (!string.IsNullOrWhiteSpace(SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MountSiteId")))
			{
				if (val != null)
				{
					SPReliabilityMonitorBase.WriteUsageTag(5857487u, "CreateMountPoint from MySite.aspx, personal site exists");
				}
				else
				{
					SPReliabilityMonitorBase.WriteUsageTag(5857488u, "CreateMountPoint from MySite.aspx, personal site doesn not exist");
				}
			}
			if (val == null && !SPKillSwitch.IsActivated(BlockMySiteProvisionForTenantInstanceKillSwitchId, "12/18/2016", "Block ODB provisioning for entire tenant instance"))
			{
				userProfile = FetchUserProfile();
				if (userProfile == null)
				{
					WriteRedirectionReliabilityTag(ref rtNode, RedirectionLogType.RTLOG_EXPECTEDFAILURE);
					ULS.SendTraceTag(21598748u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Failed to fetch user Profile in blocking redirection (tenant ODB blocked) scenario.");
					return;
				}
				userProfile.ThrowIfNotAbleToCreatePersonalSite();
			}
			if (val != null)
			{
				string redirectFromProfile = GetRedirectFromProfile(userProfile, personalWeb, defaultRedirect);
				MeasureGuessedMySiteUrlAccuracy(userProfile, personalWeb);
				if (!string.IsNullOrEmpty(redirectFromProfile))
				{
					SPReliabilityMonitorBase.WriteSuccessTag(5575619u, "MySiteRedirection - Redirecting to existing site.", null, default(Guid), (SPLogType)0);
					ULS.PerfmonIncrement(PCID.PersonalSite_RedirectSuccessCount, 1L);
					if (SPUtility.IsCompatibilityLevel15Up)
					{
						WriteRedirectionReliabilityTag(ref rtNode, RedirectionLogType.RTLOG_SUCCEED);
						SPUtility.Redirect(redirectFromProfile, (SPRedirectFlags)514, HttpContext.Current);
					}
					else
					{
						WriteRedirectionReliabilityTag(ref rtNode, RedirectionLogType.RTLOG_SUCCEED);
						redirectFromProfile = DeltaPage.ConvertRegularURLtoMDSURL(personalWeb, redirectFromProfile);
						SPUtility.Redirect(redirectFromProfile, (SPRedirectFlags)1538, HttpContext.Current);
					}
					return;
				}
			}
			string url = SPControl.GetContextWeb(HttpContext.Current).Url;
			string mySiteHostUrl = userProfile.UserProfileManager.MySiteHostUrl;
			if (!SiteContext.IsMySiteUrl(url, mySiteHostUrl) && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(page.Request, "Redirect")))
			{
				string url2 = PersonalSpaceGlobal.EnsureTrailingSlash(mySiteHostUrl) + "_layouts/MySite.aspx";
				WriteRedirectionReliabilityTag(ref rtNode, RedirectionLogType.RTLOG_SUCCEED);
				SPReliabilityMonitorBase.WriteSuccessTag(5575620u, "MySiteRedirection - Redirecting to my site host.", null, default(Guid), (SPLogType)0);
				ULS.PerfmonIncrement(PCID.PersonalSite_RedirectSuccessCount, 1L);
				page.Response.Redirect(url2);
				return;
			}
			if (!isLicenseAssignmenResponse && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ODBLicenseAutoAssignment) && (SPRequestParameterUtility.TryGetValue<string>(HttpContext.Current.Request, "MySiteRedirect") == "AllDocuments" || defaultRedirect == "AllDocuments") && MySiteUserControlHelpers.ShouldRedirectToOneDriveLicenseAssignmentPage(HttpContext.Current, SPContext.Current))
			{
				MySiteUserControlHelpers.RedirectToOneDriveLicenseAssignmentPage();
			}
			val2 = new SPSite(mySiteHostUrl);
			int defaultCompatibilityLevel = SPUtility.GetDefaultCompatibilityLevel(val2.WebApplication, val2.SiteSubscription);
			if (defaultCompatibilityLevel >= 15 && val2.CompatibilityLevel >= 15)
			{
				SPReliabilityMonitorBase.WriteSuccessTag(5575621u, "MySiteRedirection - Host compatibility and default compatibility levels are > 15.", null, default(Guid), (SPLogType)0);
				ULS.PerfmonIncrement(PCID.PersonalSite_RedirectSuccessCount, 1L);
				WriteRedirectionReliabilityTag(ref rtNode, RedirectionLogType.RTLOG_SUCCEED);
				SPReliabilityMonitorBase.WriteStartTag(5256843u, "User redirected to MyBraryFirstRun.aspx from Suite Nav", null, default(Guid), (SPLogType)0);
				SPReliabilityMonitorBase.WriteSuccessTag(5256844u, "User redirected to MyBraryFirstRun.aspx from Suite Nav", null, default(Guid), (SPLogType)0);
				string text = SPUrlUtility.CombineUrl(mySiteHostUrl, SPUrlUtility.CombineUrl(SPUtility.RELATIVE_LAYOUTS_LATESTVERSION, "MyBraryFirstRun.aspx"));
				if (isLicenseAssignmenResponse)
				{
					text = UrlUtility.SafeAppendQueryStringParameter(text, "CheckLicenseInAD", "1");
				}
				SPUtility.Redirect(text, (SPRedirectFlags)2, HttpContext.Current);
				return;
			}
			SPCompatibilityRange effectiveCompatibilityRange = SPTenantAdmin.GetEffectiveCompatibilityRange(val2.WebApplication, val2.SiteSubscription);
			if (val2.CompatibilityLevel < effectiveCompatibilityRange.MinCompatibilityLevel)
			{
				string text2 = 4708.ToString(CultureInfo.InvariantCulture);
				WriteRedirectionReliabilityTag(ref rtNode, RedirectionLogType.RTLOG_EXPECTEDFAILURE);
				ULS.SendTraceTag(4761298u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Error: Cannot create personal site. Required compatibility level {0} is higher than host {1} compatibility level.", effectiveCompatibilityRange.MinCompatibilityLevel, val2.Url);
				string url3 = "MySite.aspx?" + SPHttpUtility.UrlKeyValueEncode("Error", text2);
				SPReliabilityMonitorBase.WriteFailureTag(5575622u, string.Format(CultureInfo.InvariantCulture, "MySiteRedirection - Failed. Required compatibility level {0} is higher than host {1} compatibility level.", new object[2] { effectiveCompatibilityRange.MinCompatibilityLevel, val2.Url }), null, default(Guid), (SPLogType)0);
				ULS.PerfmonIncrement(PCID.PersonalSite_RedirectFailureCount, 1L);
				page.Response.Redirect(url3);
			}
		}
		catch (PersonalSiteProvisionBlockedException ex3)
		{
			ULS.SendTraceTag(21598749u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Error while provisioning user's My Site: {0}.", ex3);
			ErrorUtility.RedirectToStandardErrorPage(ex3.Message);
		}
		finally
		{
			if (!rtNode.Completed)
			{
				WriteRedirectionReliabilityTag(ref rtNode, RedirectionLogType.RTLOG_UNEXPECTEDFAILURE);
				ULS.SendTraceTag(19445283u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Unexpected redirection failure captured.");
			}
			if (val != null)
			{
				val.Close();
			}
			if (val2 != null)
			{
				val2.Dispose();
			}
		}
	}

	private static void MeasureGuessedMySiteUrlAccuracy(UserProfile up, SPWeb personalWeb)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("MySite.aspx guessing mysite URL for OneDrive redirect", TaggingUtilities.ReserveTag(16859351u), TaggingUtilities.ReserveTag(16859352u), TaggingUtilities.ReserveTag(16859353u), (SPLogType)0);
		string text = string.Empty;
		string text2 = string.Empty;
		try
		{
			string guessedMySiteUrl = GetGuessedMySiteUrl(up);
			Uri uri = new Uri(guessedMySiteUrl);
			text = uri.ToString();
			string text3 = ((personalWeb != null && personalWeb.Site != null) ? personalWeb.Site.Url : null);
			Uri uri2 = new Uri(text3);
			text2 = uri2.ToString();
			if (!string.IsNullOrEmpty(text) && text.Equals(text3, StringComparison.OrdinalIgnoreCase))
			{
				sPReliabilityMonitor.Success();
				return;
			}
		}
		catch (Exception)
		{
		}
		sPReliabilityMonitor.UnexpectedFailure(string.Format(CultureInfo.InvariantCulture, "Guess MySite URL: FAILED, actual={0}, guessed={1}", new object[2] { text2, text }));
	}

	private static string GetGuessedMySiteUrl(UserProfile up)
	{
		if (up == null || up.UserProfileManager == null || up["UserName"] == null)
		{
			return string.Empty;
		}
		string text = up["UserName"].Value as string;
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(up.UserProfileManager.MySiteHostUrl);
		if (!stringBuilder.ToString().EndsWith("/"))
		{
			stringBuilder.Append('/');
		}
		stringBuilder.Append("personal/");
		stringBuilder.Append(text.Replace('@', '_').Replace('.', '_'));
		return stringBuilder.ToString();
	}

	private static UserProfile FetchUserProfile()
	{
		try
		{
			ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
			return profileLoader.GetUserProfile();
		}
		catch (Exception ex)
		{
			SPReliabilityMonitorBase.WriteFailureTag(5575623u, string.Format(CultureInfo.InvariantCulture, "MySiteRedirection - Failed. User Profile loading error: {0}.", new object[1] { ex }), null, default(Guid), (SPLogType)0);
			ULS.PerfmonIncrement(PCID.PersonalSite_RedirectFailureCount, 1L);
			ULS.SendTraceTag(4235987u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "User Profile loading error: {0}.", ex);
			return null;
		}
	}

	internal static void CreateOrRedirectToBlog(bool fOpenNewPostDialog)
	{
		UserProfile userProfile = FetchUserProfile();
		if (userProfile == null)
		{
			return;
		}
		SPSite site = null;
		bool allowUnsafeUpdates = false;
		bool allowUnsafeUpdates2 = false;
		try
		{
			site = userProfile.PersonalSite;
			if (site == null)
			{
				return;
			}
			allowUnsafeUpdates = site.AllowUnsafeUpdates;
			allowUnsafeUpdates2 = site.RootWeb.AllowUnsafeUpdates;
			string text = ((StringDictionary)(object)site.RootWeb.Properties)["urn:schemas-microsoft-com:sharepoint:portal:profile:BlogWebId"];
			Guid empty = Guid.Empty;
			if (!string.IsNullOrEmpty(text))
			{
				empty = new Guid(text);
				try
				{
					SPWeb val = site.OpenWeb(empty);
					try
					{
						string text2 = ServerApplication.GetMappedUrl(val.Url);
						if (fOpenNewPostDialog)
						{
							text2 = UrlUtility.SafeAppendQueryStringParameter(text2, "NewPostOnLoad", "1");
						}
						SPUtility.Redirect(text2, (SPRedirectFlags)64, HttpContext.Current);
						return;
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				catch (FileNotFoundException)
				{
					Helpers.RunWithAllowUnsafeUpdates(site.RootWeb, delegate(SPWeb web)
					{
						((StringDictionary)(object)web.Properties)["urn:schemas-microsoft-com:sharepoint:portal:profile:BlogWebId"] = null;
						web.Update();
					});
				}
			}
			site.AllowUnsafeUpdates = true;
			site.RootWeb.AllowUnsafeUpdates = true;
			site.Features.Add(new Guid("863DA2AC-3873-4930-8498-752886210911"), true);
			text = ((StringDictionary)(object)site.RootWeb.Properties)["urn:schemas-microsoft-com:sharepoint:portal:profile:BlogWebId"];
			if (!string.IsNullOrEmpty(text))
			{
				empty = new Guid(text);
				SPWeb val2 = site.OpenWeb(empty);
				try
				{
					Helpers.RunWithAllowUnsafeUpdates(val2, delegate(SPWeb blogWeb)
					{
						blogWeb.ASPXPageIndexMode = (WebASPXPageIndexMode)1;
						if (site.CompatibilityLevel < 15)
						{
							Guid guid = new Guid("6ADFF05C-D581-4c05-A6B9-920F15EC6FD9");
							blogWeb.Features.Add(guid, true);
						}
						blogWeb.Update();
					});
					string text3 = ServerApplication.GetMappedUrl(val2.Url);
					if (fOpenNewPostDialog)
					{
						text3 = UrlUtility.SafeAppendQueryStringParameter(text3, "NewPostOnLoad", "1");
					}
					SPUtility.Redirect(text3, (SPRedirectFlags)64, HttpContext.Current);
					return;
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			int num = 7224;
			SPWeb val3 = site.AllWebs["Blog"];
			try
			{
				if (val3 != null && val3.Exists)
				{
					num = 7225;
				}
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
			string text4 = "MySite.aspx?" + SPHttpUtility.UrlKeyValueEncode("Error", num.ToString(CultureInfo.InvariantCulture));
			SPUtility.Redirect(text4, (SPRedirectFlags)64, HttpContext.Current);
		}
		finally
		{
			if (site != null)
			{
				site.RootWeb.AllowUnsafeUpdates = allowUnsafeUpdates2;
				site.AllowUnsafeUpdates = allowUnsafeUpdates;
				site.Close();
			}
		}
	}

	private static string GetRedirectFromProfile(UserProfile profile, SPWeb personalWeb, string defaultRedirect)
	{
		if (profile == null || personalWeb == null)
		{
			return null;
		}
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MySiteRedirect");
		value = GetRedirectFromQSP(profile, personalWeb, string.IsNullOrEmpty(value) ? defaultRedirect : value);
		if (value == null)
		{
			value = ServerApplication.GetMappedUrl(personalWeb.Site.Url);
		}
		return value;
	}

	private static bool IsTwoStrUrlEqual(string leftStrUrl, string rightStrUrl)
	{
		try
		{
			Uri uri = new Uri(leftStrUrl);
			Uri uri2 = new Uri(rightStrUrl);
			return uri == uri2;
		}
		catch (UriFormatException ex)
		{
			ULS.SendTraceTag(21550401u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "At least one of the two input Urls(leftStrUri: {0} and rightStrUri: {1}) is not format:{2}.", leftStrUrl, rightStrUrl, ex);
		}
		catch (ArgumentNullException ex2)
		{
			ULS.SendTraceTag(21550402u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "One of the two input Urls(leftStrUri: {0} and rightStrUri: {1}) is null:{2}.", leftStrUrl, rightStrUrl, ex2);
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(21550403u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Other exception happens in the two input Urls(leftStrUri: {0} and rightStrUri: {1}):{2}.", leftStrUrl, rightStrUrl, ex3);
		}
		return false;
	}

	internal static string GetSpoTenantRedirectionUrl(UserProfile profile, SiteType siteType, string strRedirectQSP)
	{
		return string.Empty;
	}

	internal static string GetOneDriveRedirectUrl(string mySiteHostUrl, SPWeb personalWeb, MySiteFirstRunStatus status)
	{
		string text = null;
		if (!SPKillSwitch.IsActivated(new Guid("7de0c6b4-a66d-4831-86c8-5e78a0fed8c2"), "11/13/2015", "OneDrivePicker Redirect") && SPRequestParameterUtility.TryGetValue<int>(HttpContext.Current.Request, "OneDrivePicker") == 1)
		{
			text = SPUrlUtility.CombineUrl(SPUrlUtility.CombineUrl(personalWeb.ServerRelativeUrl, SPUtility.GetLayoutsFolder(personalWeb)), "OneDrive.aspx");
		}
		else if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SendPreProvUsersToFirstRun) && !status.HasFlag(MySiteFirstRunStatus.TaskVideo) && !status.HasFlag(MySiteFirstRunStatus.ExperiencedUser))
		{
			SPReliabilityMonitorBase.WriteUsageTag(5855444u, "Pre-Prov user sent to FRE page");
			text = SPUrlUtility.CombineUrl(mySiteHostUrl, SPUrlUtility.CombineUrl(SPUtility.RELATIVE_LAYOUTS_LATESTVERSION, "MyBraryFirstRun.aspx"));
		}
		else
		{
			if (!status.HasFlag(MySiteFirstRunStatus.TaskVideo) && !status.HasFlag(MySiteFirstRunStatus.ExperiencedUser))
			{
				SPReliabilityMonitorBase.WriteUsageTag(5855445u, "Pre-Prov user not sent to FRE page");
			}
			text = MySiteDocumentLibraryUtil.GetMySiteDocumentLibraryFullUrl(personalWeb);
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AddToOneDrive))
			{
				text = AppendMountQueryParameters(text);
			}
		}
		return text;
	}

	public static string GetRedirectFromQSP(UserProfile profile, SPWeb personalWeb, string strRedirectQSP)
	{
		Uri uri = null;
		string result = null;
		MySiteFirstRunStatus mySiteFirstRunExperience = (MySiteFirstRunStatus)profile.MySiteFirstRunExperience;
		switch (strRedirectQSP)
		{
		case "AllDocuments":
			result = GetOneDriveRedirectUrl(profile.UserProfileManager.MySiteHostUrl, personalWeb, mySiteFirstRunExperience);
			break;
		case "OneDriveDefaultToCloud":
			if (!SPKillSwitch.IsActivated(OneDriveDefaultToCloudKillSwitch, "8/17/2017", "OneDriveDefaultToCloud"))
			{
				result = GetOneDriveRedirectUrl(profile.UserProfileManager.MySiteHostUrl, personalWeb, mySiteFirstRunExperience);
			}
			break;
		case "LocalDocuments":
			result = MySiteDocumentLibraryUtil.GetMySiteDocumentLibraryFullUrl(personalWeb);
			break;
		case "SharedDocuments":
		{
			if (personalWeb == null)
			{
				break;
			}
			SPList mySiteDocumentLibrary = MySiteDocumentLibraryUtil.GetMySiteDocumentLibrary(personalWeb);
			if (mySiteDocumentLibrary != null)
			{
				SPView sharedWithMeView = MySiteDocumentLibraryUtil.GetSharedWithMeView(mySiteDocumentLibrary);
				if (sharedWithMeView != null)
				{
					result = personalWeb.Site.MakeFullUrl(sharedWithMeView.ServerRelativeUrl);
				}
			}
			break;
		}
		case "RecentDocuments":
			if (personalWeb != null)
			{
				string text2 = SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "RecentDocuments.aspx");
				result = SPUrlUtility.CombineUrl(personalWeb.Url, text2);
			}
			break;
		case "GroupDocuments":
			if (personalWeb != null)
			{
				string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "GroupId");
				string value2 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "GroupSiteUrl");
				string text3 = SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "GroupDocuments.aspx");
				result = SPUrlUtility.CombineUrl(personalWeb.Url, text3);
				result = UrlUtility.SafeAppendQueryStringParameter(result, "GroupId", value);
				result = UrlUtility.SafeAppendQueryStringParameter(result, "GroupSiteUrl", value2);
			}
			break;
		case "AllTasks":
			if (personalWeb != null)
			{
				result = SPUrlUtility.CombineUrl(personalWeb.Url, "AllTasks.aspx");
			}
			break;
		case "FollowedDocuments":
		case "FollowedContent":
			if (profile != null && (uri = profile.FollowedContent.GetFollowedDocumentsUrl(personalWeb)) != null)
			{
				result = uri.AbsoluteUri;
			}
			break;
		case "AllSites":
			result = GetSpoTenantRedirectionUrl(profile, SiteType.SITE_ROOTSITE, "sharepoint.aspx");
			break;
		case "LocalSites":
			result = MySiteUtil.GetMySiteFollowedSitesUrl(profile, personalWeb);
			break;
		case "SiteFolders":
			if (personalWeb != null)
			{
				result = SPUrlUtility.CombineUrl(personalWeb.Url, "/Social/SitesDocuments.aspx");
			}
			break;
		case "SiteCreation":
			result = GetSpoTenantRedirectionUrl(profile, SiteType.SITE_ROOTSITE, "CreateGroup.aspx");
			break;
		case "AdminSiteCollectionCreation":
		case "AdminSiteCollectionCreationDev16":
		case "AdminSiteCollectionCreationDev19":
		case "ExtranetSiteCreation":
		case "ExtranetSiteCreationDev16":
		case "ExtranetSiteCreationDev19":
		{
			string text = "SiteCollections.aspx" + "?cscid=private";
			string strRedirectQSP2 = SPUrlUtility.CombineUrl("online", text);
			result = GetSpoTenantRedirectionUrl(profile, SiteType.SITE_TENANTADMIN, strRedirectQSP2);
			break;
		}
		case "AdminRecycleBin":
			if (personalWeb != null)
			{
				string strUrl = SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "AdminRecycleBin.aspx");
				strUrl = UrlUtility.SafeAppendQueryStringParameter(strUrl, "mysite", "1");
				result = SPUrlUtility.CombineUrl(personalWeb.Url, strUrl);
			}
			break;
		}
		return result;
	}

	private void ConfigurePageForMLSDialog(SPLanguageCollection languages)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		InputForm1.Visible = true;
		ImageProgress.Visible = false;
		TextProgress.Visible = false;
		btnOK.Click += btnOK_Click;
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		foreach (SPLanguage item in (SPBaseCollection)languages)
		{
			SPLanguage val = item;
			ddlLanguages.Items.Add(new ListItem(val.DisplayName, val.LCID.ToString(CultureInfo.InvariantCulture)));
		}
		ddlLanguages.SelectedValue = SPContext.Current.Web.Language.ToString(CultureInfo.InvariantCulture);
	}

	private static string AppendMountQueryParameters(string strUrl)
	{
		string text = strUrl;
		if (!string.IsNullOrWhiteSpace(strUrl))
		{
			string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MountSiteId");
			string value2 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MountWebId");
			string value3 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MountItemUniqueId");
			string value4 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MountItemTitle");
			if (!string.IsNullOrWhiteSpace(value) && !string.IsNullOrWhiteSpace(value2) && !string.IsNullOrWhiteSpace(value3) && !string.IsNullOrWhiteSpace(value4))
			{
				text = UrlUtility.SafeAppendQueryStringParameter(text, "MountSiteId", value);
				text = UrlUtility.SafeAppendQueryStringParameter(text, "MountWebId", value2);
				text = UrlUtility.SafeAppendQueryStringParameter(text, "MountItemUniqueId", value3);
				text = UrlUtility.SafeAppendQueryStringParameter(text, "MountItemTitle", value4);
			}
		}
		return text;
	}

	public string CreateMySite(string desiredLanguage)
	{
		int num = -1;
		string text = string.Empty;
		UserProfile userProfile = null;
		try
		{
			ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
			userProfile = profileLoader.GetUserProfile();
			text = (string)userProfile["AccountName"].Value;
			int lcid = 0;
			if (!string.IsNullOrEmpty(desiredLanguage))
			{
				lcid = int.Parse(desiredLanguage, CultureInfo.InvariantCulture);
			}
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				userProfile.CreatePersonalSite(lcid);
			}
			else
			{
				MySiteProvisioningContext mySiteProvisioningContext = new MySiteProvisioningContext(userProfile);
				mySiteProvisioningContext.Lcid = lcid;
				MySiteInstantiationManager mySiteInstantiationManager = new MySiteInstantiationManager(mySiteProvisioningContext);
				SPSite site = null;
				mySiteInstantiationManager.SynchronouslyCreateSite(out site);
				if (site != null)
				{
					site.Dispose();
				}
			}
		}
		catch (PersonalSiteNamingConflictException)
		{
			num = 4712;
		}
		catch (PersonalSiteCreateConfigurationException ex2)
		{
			num = ex2.Error switch
			{
				PersonalSiteCreateConfigurationException.ErrorType.SelfServiceSiteCreationNotEnabled => 8319, 
				PersonalSiteCreateConfigurationException.ErrorType.ManagedPathNotExist => 4713, 
				PersonalSiteCreateConfigurationException.ErrorType.LanguageNotInstalled => 4716, 
				_ => 4709, 
			};
		}
		catch (PersonalSiteCreateException)
		{
			num = 4707;
		}
		catch (PersonalSitePartialCreateException)
		{
			num = 4709;
		}
		catch (UnauthorizedAccessException)
		{
			num = 4715;
		}
		catch (PersonalSiteExistsException)
		{
		}
		catch (UpdateReadOnlyDatabaseException)
		{
			num = 2101;
		}
		catch (Exception ex8)
		{
			num = 4707;
			ULS.SendTraceTag(929593456u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Personal Site: Unknown exception fell through ({0}): {1}.", text, ex8.Message);
			HiddenErrorField.Value = ex8.ToString();
		}
		string text2 = null;
		if (num == -1 && userProfile != null)
		{
			return GetRedirectFromProfile(userProfile, base.PersonalWeb, string.Empty);
		}
		string text3 = "";
		if (num > -1)
		{
			text3 = num.ToString(CultureInfo.InvariantCulture);
		}
		return "MySite.aspx?" + SPHttpUtility.UrlKeyValueEncode("Error", text3);
	}

	protected void btnOK_Click(object sender, EventArgs e)
	{
		string text = ((!string.IsNullOrEmpty(ddlLanguages.SelectedItem.Value)) ? ddlLanguages.SelectedItem.Value : string.Empty);
		string text2 = ResourceFilePath.LayoutsPageUrlWithSubWeb("MySite.aspx") + "?" + SPHttpUtility.UrlKeyValueEncode("Lang", text);
		SPUtility.Redirect(text2, (SPRedirectFlags)0, HttpContext.Current);
	}
}
