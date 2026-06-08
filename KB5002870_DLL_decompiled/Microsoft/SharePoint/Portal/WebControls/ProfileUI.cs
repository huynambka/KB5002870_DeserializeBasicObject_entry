using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.ActivityFeed;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Infrastructure;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Portal.UserProfiles.AdminUI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public abstract class ProfileUI : WebControl
{
	[Obsolete("This struct is no longer supported.")]
	private struct OrgMemberPair
	{
		public string accountName;

		public OrganizationMembershipType type;

		public OrgMemberPair(string accountName, OrganizationMembershipType type)
		{
			this.accountName = accountName;
			this.type = type;
		}
	}

	internal enum ErrorType
	{
		Severe,
		InvalidSpecific,
		InvalidGeneral
	}

	private const string strEmptyUrl = "http://";

	private const string strMappedPropertyIcon = "mapped.gif";

	private const string strPrivacyEditPrefix = "Privacy";

	private const string strPropertyEditPrefix = "Edit";

	private const string strPropertyValuePrefix = "Value";

	private const string strValidatorPrefix = "Valid";

	private const string strSubtypesDropDownCtrlId = "SubtypesDropDownCtrl";

	private const string divMainID = "DivMainID";

	private const string divMenuID = "DivMenuID";

	private const string divSecID = "DivSec_";

	private const string divPlaceHolderID = "PlaceHolderID";

	private const string tblMenuID = "Tbl_Menu";

	private const string tblMainID = "Tbl_Main";

	private const string tblSectionPrefix = "Tbl_Sec_";

	private const string tblSectionWarnID = "Tbl_Sec_Warn";

	private const string scriptBlockID = "ScriptBlockID";

	private const string scriptID = "ScriptID";

	private const string dropDownMenuID = "MenuID";

	private string strWarningIcon = "warn16.gif";

	private string strProfileDescriptionStyle = "ms-profiledescription";

	private string selectedSectionName = "";

	private string errorSectionName = "";

	private int errorSectionIndex = -1;

	private List<string> sectionNames = new List<string>();

	private List<string> sectionIDs = new List<string>();

	private Dictionary<ProfileSubtypeProperty, string> sectionMap;

	private Dictionary<Control, ProfileSubtypeProperty> editControlMap;

	internal string m_strPropertyValuePrefix_Id;

	internal string m_strPrivacyEditPrefix_Id;

	internal string m_strPropertyValidatorPrefix_Id;

	internal string m_strPropertyEditPrefix_Id;

	internal string m_strPropertyValidatorPrefix_ClientId;

	internal string m_strPropertyEditPrefix_ClientId;

	internal string m_strPrivacyEditPrefix_ClientId;

	internal string m_strProfileName_Id;

	internal string m_strProfileName_ClientId;

	internal string m_strOrganizationLeaders_Id;

	internal string m_strOrganizationLeaders_ClientId;

	internal string m_strProfileDelegates_Id;

	internal string m_strProfileDelegates_ClientId;

	internal string m_strOrganizationMembers_Id;

	internal string m_strOrganizationMembers_ClientId;

	internal string m_strOrganizationMembersIncludeDirectReports_Id;

	internal string m_strOrganizationMembersIncludeExtendedReports_Id;

	internal string m_strLocale_Id;

	private Table tblMain;

	internal ProfilePropertyLoader objLoader;

	private PropertyDataTypeCollection m_objProperties;

	private string m_strReturnUrl;

	private string m_strDefaultReturnUrl;

	private int m_nCountRequired;

	private int m_nCountWarning;

	private int m_nCountMapped;

	private int m_nCountPrivacyWarning;

	private bool m_bSpacerAdded;

	private PlaceHolder m_objIndicatorText = new PlaceHolder();

	private bool m_bShowMappedIcon;

	private bool m_bShowWarningIcon;

	private bool m_bShowSections;

	private bool m_bShowTitle;

	private bool m_bShowPrivateOnViewer;

	private bool m_bIgnoreIsEditableFlags;

	private bool m_bShowOnlyVisibleOnViewer;

	private bool m_bIsEditMode;

	private bool m_bIsNewMode;

	private bool m_bRedirectToProfileOnSave;

	private bool m_bShowEditToolbar = true;

	private bool m_bIgnoreLoadedProfile;

	private bool m_bRestrictUserEditable;

	private bool m_bShowOnlyVisibleOnEditor;

	private bool m_bShowOnlyEditable;

	private string m_strFirstPageId = string.Empty;

	private string m_strFirstEditId = string.Empty;

	private string m_strScrollElementId = string.Empty;

	private bool m_bScrollElementIsTaxonomic;

	private bool m_bFirstEditIsHtml;

	private bool m_bUseProfileStyles;

	private bool m_bShowProfileName = true;

	private string m_strOriginalPictureUrl = string.Empty;

	private string m_strUpdatedPictureUrl = string.Empty;

	private ProfileType m_propProfileType;

	private ProfileSubtype m_subtypeSelection;

	private ICollection m_SubtypeCollection;

	private static Tuple<ActivitiesPrivacyOptions, string, LocStringId>[] ms_activityPrivacyOptions = InitActivityPrivacyOptions();

	private Dictionary<SPCalendarType, string> CALENDAR_TYPES = InitCalendarMap();

	private Dictionary<string, SPUserSettingsProperty> PROPERTY_MAP = InitPropertyMap();

	private int m_CompatibilityLevel = 14;

	private bool m_bMoveEditablePropertiesToTop;

	public bool UseProfileStyles
	{
		get
		{
			return m_bUseProfileStyles;
		}
		set
		{
			m_bUseProfileStyles = value;
		}
	}

	public string FirstPageElementId
	{
		get
		{
			return m_strFirstPageId;
		}
		set
		{
			m_strFirstPageId = value;
		}
	}

	public bool ShowPrivateOnViewer
	{
		get
		{
			return m_bShowPrivateOnViewer;
		}
		set
		{
			m_bShowPrivateOnViewer = value;
		}
	}

	public bool RestrictUserEditable
	{
		get
		{
			return m_bRestrictUserEditable;
		}
		set
		{
			m_bRestrictUserEditable = value;
		}
	}

	public bool ShowOnlyVisibleOnEditor
	{
		get
		{
			return m_bShowOnlyVisibleOnEditor;
		}
		set
		{
			m_bShowOnlyVisibleOnEditor = value;
		}
	}

	public bool ShowOnlyEditable
	{
		get
		{
			return m_bShowOnlyEditable;
		}
		set
		{
			m_bShowOnlyEditable = value;
		}
	}

	public string ReturnUrl => m_strReturnUrl;

	public string DefaultReturnUrl
	{
		get
		{
			return m_strDefaultReturnUrl;
		}
		set
		{
			m_strDefaultReturnUrl = value;
		}
	}

	[Obsolete("The public icon is no longer displayed. Use the privacy controls instead.")]
	public bool ShowPublicIcon
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool ShowWarningIcon
	{
		get
		{
			return m_bShowWarningIcon;
		}
		set
		{
			m_bShowWarningIcon = value;
		}
	}

	public bool ShowMappedIcon
	{
		get
		{
			return m_bShowMappedIcon;
		}
		set
		{
			m_bShowMappedIcon = value;
		}
	}

	public bool ShowPrivacyWarningIcon { get; set; }

	public bool IsEditMode
	{
		get
		{
			return m_bIsEditMode;
		}
		set
		{
			m_bIsEditMode = value;
		}
	}

	public bool ShowProfileName
	{
		get
		{
			return m_bShowProfileName;
		}
		set
		{
			m_bShowProfileName = value;
		}
	}

	public bool IsNewMode
	{
		get
		{
			return m_bIsNewMode;
		}
		set
		{
			m_bIsNewMode = value;
			if (IsNewMode)
			{
				IsEditMode = IsNewMode;
			}
		}
	}

	public bool RedirectToProfileOnSave
	{
		get
		{
			return m_bRedirectToProfileOnSave;
		}
		set
		{
			m_bRedirectToProfileOnSave = value;
		}
	}

	public bool ShowEditToolbar
	{
		get
		{
			return m_bShowEditToolbar;
		}
		set
		{
			m_bShowEditToolbar = value;
		}
	}

	public bool ShowSections
	{
		get
		{
			return m_bShowSections;
		}
		set
		{
			m_bShowSections = value;
		}
	}

	public bool ShowTitle
	{
		get
		{
			return m_bShowTitle;
		}
		set
		{
			m_bShowTitle = value;
		}
	}

	public bool ShowOnlyVisibleOnViewer
	{
		get
		{
			return m_bShowOnlyVisibleOnViewer;
		}
		set
		{
			m_bShowOnlyVisibleOnViewer = value;
		}
	}

	public bool IgnoreIsEditableFlags
	{
		get
		{
			return m_bIgnoreIsEditableFlags;
		}
		set
		{
			m_bIgnoreIsEditableFlags = value;
		}
	}

	public bool IgnoreLoadedProfile
	{
		get
		{
			return m_bIgnoreLoadedProfile;
		}
		set
		{
			m_bIgnoreLoadedProfile = value;
		}
	}

	internal int CompatibilityLevel
	{
		get
		{
			return m_CompatibilityLevel;
		}
		set
		{
			m_CompatibilityLevel = value;
		}
	}

	public SPUserSettingsProvider USProvider { get; set; }

	public object USProviderContext { get; set; }

	public SPLanguageSettings LangSettings { get; set; }

	public SPRegionalSettings RegionalSettings { get; set; }

	private bool IsAdminProfilePage { get; set; }

	private SPUser CurrentUser { get; set; }

	private bool PictureImportEnabled
	{
		get
		{
			if (SPUtility.IsCompatibilityLevel15Up && objLoader.Type == ProfileType.User && objLoader.ProfileLoaded != null)
			{
				return objLoader.ProfileLoaded.PictureImportEnabled;
			}
			return false;
		}
	}

	internal static UserProfileApplicationProxy CurrentApplicationProxy
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			SPMonitoredScope val = new SPMonitoredScope("ProfileUI.CurrentApplicationProxy");
			try
			{
				if (SPContext.Current.Site.WebApplication.IsAdministrationWebApplication)
				{
					return ProfileAdminPage.CurrentApplicationProxy;
				}
				return UserProfileApplicationProxy.GetProxy(SPServiceContext.Current);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	internal static Guid CurrentPartitionId
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			SPMonitoredScope val = new SPMonitoredScope("ProfileUI.CurrentPartitionId");
			try
			{
				if (SPContext.Current.Site.WebApplication.IsAdministrationWebApplication)
				{
					return ProfileAdminPage.CurrentPartitionId;
				}
				return UserProfileApplicationProxy.GetRawPartitionID(SPServiceContext.Current);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	public bool MoveEditablePropertiesToTop
	{
		get
		{
			return m_bMoveEditablePropertiesToTop;
		}
		set
		{
			m_bMoveEditablePropertiesToTop = value;
		}
	}

	private string FixInstructionString => StringResourceManager.GetString((LocStringId)2017);

	private int Colspan
	{
		get
		{
			int num = 2;
			checked
			{
				if (ShowMappedIcon)
				{
					num++;
				}
				if (ShowWarningIcon)
				{
					num++;
				}
				if (ShowPrivacyWarningIcon)
				{
					num++;
				}
				return num;
			}
		}
	}

	public ProfileUI()
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("ProfileUI.ProfileUI");
			try
			{
				base.Init += InitControl;
				base.Load += LoadSecurityCheck;
				m_propProfileType = ProfileType.User;
				string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ProfileType");
				if (value == "Organization")
				{
					m_propProfileType = ProfileType.Organization;
				}
				_FillSubtypeCollection();
				string value2 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ProfileSubtypeType");
				if (value2 == null || value2.Length <= 0 || m_SubtypeCollection == null)
				{
					return;
				}
				foreach (ProfileSubtype item in m_SubtypeCollection)
				{
					if (item.Name.Equals(value2))
					{
						m_subtypeSelection = item;
						break;
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890378u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside constructor: " + ex.ToString());
			throw;
		}
	}

	private static Tuple<ActivitiesPrivacyOptions, string, LocStringId>[] InitActivityPrivacyOptions()
	{
		checked
		{
			try
			{
				ActivitiesPrivacyOptions[] array = (ActivitiesPrivacyOptions[])Enum.GetValues(typeof(ActivitiesPrivacyOptions));
				string[] names = Enum.GetNames(typeof(ActivitiesPrivacyOptions));
				LocStringId[] array2 = (LocStringId[])(object)new LocStringId[14]
				{
					default(LocStringId),
					(LocStringId)7709,
					(LocStringId)7710,
					(LocStringId)7711,
					(LocStringId)7712,
					(LocStringId)7713,
					(LocStringId)7714,
					(LocStringId)7715,
					(LocStringId)7716,
					(LocStringId)7717,
					(LocStringId)7718,
					(LocStringId)7719,
					(LocStringId)7720,
					default(LocStringId)
				};
				Tuple<ActivitiesPrivacyOptions, string, LocStringId>[] array3 = new Tuple<ActivitiesPrivacyOptions, string, LocStringId>[array.Length - 2];
				for (int i = 1; i < array.Length - 1; i++)
				{
					array3[i - 1] = Tuple.Create<ActivitiesPrivacyOptions, string, LocStringId>(array[i], names[i], array2[i]);
				}
				return array3;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1890379u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside InitActivityPrivacyOptions: " + ex.ToString());
				throw;
			}
		}
	}

	protected override void OnInit(EventArgs e)
	{
		try
		{
			base.OnInit(e);
			CompatibilityLevel = SPUtility.ContextCompatibilityLevel;
			IsAdminProfilePage = this is ProfileAdminNew || this is ProfileAdminEditor;
			if (CompatibilityLevel >= 15)
			{
				SPPageContentManager.RegisterHiddenField(Page, "current-section", "");
				strProfileDescriptionStyle = "ms-textSmall ms-soften";
			}
			SPWeb web = SPContext.GetContext(HttpContext.Current).Web;
			if (!IsAdminProfilePage)
			{
				string text = (string)objLoader.ProfileLoaded["AccountName"].Value;
				try
				{
					if (!string.IsNullOrEmpty(text) && web.Site.WebApplication.UseClaimsAuthentication && !SPClaimProviderManager.IsEncodedClaim(text))
					{
						SPClaim val = SPActiveDirectoryClaimProvider.CreateUserClaim(text);
						if (val != null)
						{
							text = val.ToEncodedString();
						}
					}
					CurrentUser = web.AllUsers[text];
				}
				catch (SPException)
				{
					ULS.SendTraceTag(2233952u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "User was not successfully retrieved: {0} in ProfileUI.OnInit. Seeing if this is a system account...", text);
				}
				if (CurrentUser == null)
				{
					if (!UserProfileGlobal.IsUserSystemAccount(text, web, out var userObj))
					{
						ULS.SendTraceTag(2233953u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "User {0} not found and not a system account.", text);
						throw new UserNotFoundException((string)objLoader.ProfileLoaded["AccountName"].Value);
					}
					CurrentUser = userObj;
				}
			}
			try
			{
				Guid? value = SPRequestParameterUtility.GetValue<Guid?>(HttpContext.Current.Request, "UserSettingsProvider");
				if (value.HasValue)
				{
					USProvider = SPUserSettingsProviderManager.Local.GetUserSettingsProvider(value.Value);
					USProviderContext = USProvider.GetProviderContext(CurrentUser);
					LangSettings = USProvider.GetUserLanguageSettings(USProviderContext, CurrentUser);
					RegionalSettings = USProvider.GetUserRegionalSettings(USProviderContext, CurrentUser);
				}
			}
			catch (FormatException)
			{
				USProvider = null;
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1890380u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside OnInit: " + ex3.ToString());
			throw;
		}
	}

	protected static string GetFullReturnUrl(string strReturnUrl)
	{
		try
		{
			string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ProfileType");
			strReturnUrl = UrlUtility.SafeAppendQueryStringParameter(strReturnUrl, "ProfileType", value);
			string value2 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ApplicationID");
			if (!string.IsNullOrEmpty(value2))
			{
				strReturnUrl = UrlUtility.SafeAppendQueryStringParameter(strReturnUrl, "ApplicationID", value2);
			}
			string value3 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ProfileSubtypeType");
			if (!string.IsNullOrEmpty(value3))
			{
				strReturnUrl = UrlUtility.SafeAppendQueryStringParameter(strReturnUrl, "ProfileSubtypeType", value3);
			}
			return strReturnUrl;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890381u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside GetFullReturnUrl: " + ex.ToString());
			throw;
		}
	}

	protected virtual void LoadSecurityCheck(object sender, EventArgs e)
	{
	}

	private void SetReferer()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("ProfileUI.SetReferer");
			try
			{
				HttpRequest request = HttpContext.Current.Request;
				m_strReturnUrl = (string)ViewState["referer"];
				if (m_strReturnUrl != null)
				{
					return;
				}
				m_strReturnUrl = SPRequestParameterUtility.GetValue<string>(request, "ReturnUrl");
				if (string.IsNullOrEmpty(m_strReturnUrl))
				{
					m_strReturnUrl = SPRequestParameterUtility.GetValue<string>(request, "Source");
				}
				if (m_strReturnUrl != null && m_strReturnUrl.Trim().Length > 0)
				{
					string strValue = string.Empty;
					if (!IgnoreLoadedProfile && objLoader.ProfileLoaded != null)
					{
						strValue = ((Guid)objLoader.ProfileLoaded["UserProfile_GUID"].Value/*cast due to .constrained prefix*/).ToString();
					}
					m_strReturnUrl = UrlUtility.SafeAppendQueryStringParameter(m_strReturnUrl, "guid", strValue);
				}
				else
				{
					string text = SPAlternateUrl.ContextUri.ToString();
					Uri urlReferrer = request.UrlReferrer;
					if (urlReferrer != null && !urlReferrer.Query.Contains(text))
					{
						Page page = Page;
						DeltaPage val2 = (DeltaPage)(object)((page is DeltaPage) ? page : null);
						if (val2 != null && DeltaPage.IsRenderingDelta(Page))
						{
							m_strReturnUrl = DefaultReturnUrl;
						}
						else
						{
							m_strReturnUrl = urlReferrer.ToString();
						}
					}
					else
					{
						m_strReturnUrl = DefaultReturnUrl;
					}
					if (m_strReturnUrl.IndexOf("ProfMngr.aspx") > 0)
					{
						string strValue2 = string.Empty;
						if (!IgnoreLoadedProfile && objLoader.ProfileLoaded != null)
						{
							strValue2 = ((Guid)objLoader.ProfileLoaded["UserProfile_GUID"].Value/*cast due to .constrained prefix*/).ToString();
						}
						m_strReturnUrl = UrlUtility.SafeAppendQueryStringParameter(m_strReturnUrl, "guid", strValue2);
					}
					if (text.Equals(m_strReturnUrl))
					{
						m_strReturnUrl = DefaultReturnUrl;
					}
				}
				string text2 = default(string);
				if (!SPUtility.DetermineRedirectUrl(m_strReturnUrl, (SPRedirectFlags)64, HttpContext.Current, (string)null, ref text2))
				{
					m_strReturnUrl = DefaultReturnUrl;
				}
				ViewState.Add("referer", m_strReturnUrl);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890382u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside SetReferer: " + ex.ToString());
			throw;
		}
	}

	private static Dictionary<SPCalendarType, string> InitCalendarMap()
	{
		try
		{
			Dictionary<SPCalendarType, string> dictionary = new Dictionary<SPCalendarType, string>();
			dictionary.Add((SPCalendarType)1, (string)HttpContext.GetGlobalResourceObject("wss", "regionalsetng_CAL_GREGORIAN_STR", CultureInfo.CurrentUICulture));
			dictionary.Add((SPCalendarType)10, (string)HttpContext.GetGlobalResourceObject("wss", "regionalsetng_CAL_GREGORIAN_ARABIC_STR", CultureInfo.CurrentUICulture));
			dictionary.Add((SPCalendarType)9, (string)HttpContext.GetGlobalResourceObject("wss", "regionalsetng_CAL_GREGORIAN_ME_FRENCH_STR", CultureInfo.CurrentUICulture));
			dictionary.Add((SPCalendarType)11, (string)HttpContext.GetGlobalResourceObject("wss", "regionalsetng_CAL_GREGORIAN_XLIT_ENGLISH_STR", CultureInfo.CurrentUICulture));
			dictionary.Add((SPCalendarType)12, (string)HttpContext.GetGlobalResourceObject("wss", "regionalsetng_CAL_GREGORIAN_XLIT_FRENCH_STR", CultureInfo.CurrentUICulture));
			dictionary.Add((SPCalendarType)8, (string)HttpContext.GetGlobalResourceObject("wss", "regionalsetng_CAL_HEBREW_STR", CultureInfo.CurrentUICulture));
			dictionary.Add((SPCalendarType)6, (string)HttpContext.GetGlobalResourceObject("wss", "regionalsetng_CAL_HIJRI_STR", CultureInfo.CurrentUICulture));
			dictionary.Add((SPCalendarType)3, (string)HttpContext.GetGlobalResourceObject("wss", "regionalsetng_CAL_JAPAN_STR", CultureInfo.CurrentUICulture));
			dictionary.Add((SPCalendarType)5, (string)HttpContext.GetGlobalResourceObject("wss", "regionalsetng_CAL_KOREA_STR", CultureInfo.CurrentUICulture));
			dictionary.Add((SPCalendarType)16, (string)HttpContext.GetGlobalResourceObject("wss", "regionalsetng_CAL_SAKA_STR", CultureInfo.CurrentUICulture));
			dictionary.Add((SPCalendarType)4, (string)HttpContext.GetGlobalResourceObject("wss", "regionalsetng_CAL_TAIWAN_STR", CultureInfo.CurrentUICulture));
			dictionary.Add((SPCalendarType)7, (string)HttpContext.GetGlobalResourceObject("wss", "regionalsetng_CAL_THAI_STR", CultureInfo.CurrentUICulture));
			dictionary.Add((SPCalendarType)23, (string)HttpContext.GetGlobalResourceObject("wss", "regionalsetng_CAL_UMMALQURA_STR", CultureInfo.CurrentUICulture));
			return dictionary;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890383u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside InitCalendarMap: " + ex.ToString());
			throw;
		}
	}

	private static Dictionary<string, SPUserSettingsProperty> InitPropertyMap()
	{
		Dictionary<string, SPUserSettingsProperty> dictionary = new Dictionary<string, SPUserSettingsProperty>();
		dictionary.Add("SPS-RegionalSettings-FollowWeb", (SPUserSettingsProperty)100);
		dictionary.Add("SPS-TimeZone", (SPUserSettingsProperty)101);
		dictionary.Add("SPS-Time24", (SPUserSettingsProperty)102);
		dictionary.Add("SPS-Locale", (SPUserSettingsProperty)103);
		dictionary.Add("SPS-AdjustHijriDays", (SPUserSettingsProperty)104);
		dictionary.Add("SPS-CalendarType", (SPUserSettingsProperty)105);
		dictionary.Add("SPS-AltCalendarType", (SPUserSettingsProperty)106);
		dictionary.Add("SPS-ShowWeeks", (SPUserSettingsProperty)107);
		dictionary.Add("SPS-WorkDays", (SPUserSettingsProperty)108);
		dictionary.Add("SPS-WorkDayStartHour", (SPUserSettingsProperty)109);
		dictionary.Add("SPS-WorkDayEndHour", (SPUserSettingsProperty)110);
		dictionary.Add("SPS-FirstDayOfWeek", (SPUserSettingsProperty)111);
		dictionary.Add("SPS-FirstWeekOfYear", (SPUserSettingsProperty)112);
		dictionary.Add("SPS-MUILanguages", (SPUserSettingsProperty)200);
		dictionary.Add("SPS-ContentLanguages", (SPUserSettingsProperty)201);
		return dictionary;
	}

	private void InitControl(object sender, EventArgs e)
	{
		try
		{
			m_strPrivacyEditPrefix_ClientId = ClientID + "Privacy";
			m_strPropertyValidatorPrefix_ClientId = ClientID + "Valid";
			m_strPropertyEditPrefix_ClientId = ClientID + "Edit";
			m_strPropertyValuePrefix_Id = ClientID + "Value";
			m_strPropertyValidatorPrefix_Id = ID + "Valid";
			m_strPropertyEditPrefix_Id = ID + "Edit";
			m_strPrivacyEditPrefix_Id = ID + "Privacy";
			m_strProfileName_Id = ID + "ProfileName";
			m_strProfileName_ClientId = ClientID + "ProfileName";
			m_strOrganizationLeaders_Id = ID + "OrganizationLeaders";
			m_strOrganizationLeaders_ClientId = ClientID + "OrganizationLeaders";
			m_strOrganizationMembers_Id = ID + "OrganizationMembers";
			m_strOrganizationMembers_ClientId = ClientID + "OrganizationMembers";
			m_strProfileDelegates_Id = ID + "EditDelegates";
			m_strProfileDelegates_ClientId = ClientID + "EditDelegates";
			m_strOrganizationMembersIncludeDirectReports_Id = ID + "MemberDirectReports";
			m_strOrganizationMembersIncludeExtendedReports_Id = ID + "MemberExtendedReports";
			m_strLocale_Id = ID + "SPS_Locale";
			objLoader = ProfilePropertyLoader.FindLoader(Page);
			m_objProperties = objLoader.LoadedProfileManager.PropertyDataTypes;
			if (objLoader.LoadedProfile != null)
			{
				m_subtypeSelection = objLoader.LoadedProfile.ProfileSubtype;
			}
			if (IsEditMode)
			{
				base.Load += LoadControl;
			}
			else
			{
				base.PreRender += LoadControl;
			}
			base.PreRender += RegisterScriptsAndStyles;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890384u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside InitControl: " + ex.ToString());
			throw;
		}
	}

	private void LoadControl(object sender, EventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("ProfileUI.LoadControl");
			try
			{
				if (objLoader == null || objLoader.IsError)
				{
					Controls.Add(new LiteralControl(HideHtmlElementJavascript("ptable1")));
					return;
				}
				SetReferer();
				if (IsEditMode && ShowEditToolbar)
				{
					if (!IsO15AndProfileEditor())
					{
						LoadSubmitButtons("Top");
					}
					LoadCaptureEnterKey();
				}
				if (CompatibilityLevel < 15)
				{
					Controls.Add(m_objIndicatorText);
					string text = "FixRibbonAndWorkspaceDimensions();";
					SPPageContentManager.RegisterStartupScript(Page, GetType(), "FixRibbonAndWorkspaceDimensions" + ClientID, text);
				}
				if (objLoader.ProfileManager.IsProfileAdmin)
				{
					AddProfileSubtypeDropDown();
				}
				LoadProfileTable();
				LoadIndicatorText();
				if (IsEditMode && CompatibilityLevel < 15)
				{
					LoadSetFocus();
				}
				if (IsEditMode && ShowEditToolbar)
				{
					LoadSubmitButtons("Bottom");
				}
				if (CompatibilityLevel >= 15 && (USProvider != null || IsAdminProfilePage))
				{
					LoadLanguagePickerControl();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890385u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside LoadControl: " + ex.ToString());
			throw;
		}
	}

	private void LoadLanguagePickerControl()
	{
		SPPageContentManager.RegisterStartupScript(Page, GetType(), "_SetLanguagePickerControl_" + ClientID, "_spBodyOnLoadFunctionNames.push('OnLanguageSettingsInit');");
	}

	private void RegisterScriptsAndStyles(object sender, EventArgs e)
	{
		CssRegistration.Register("Themable/portal.css");
		if (CompatibilityLevel >= 15)
		{
			ScriptLink.RegisterOnDemand(Page, "sp.ui.mysitecommon.js", false);
		}
		ScriptLink.RegisterOnDemand(Page, "portal.js", false);
	}

	private void LoadCaptureEnterKey()
	{
		SPPageContentManager.RegisterStartupScript(Page, GetType(), "__CaptureEnterKeyForSubmit__", "\r\ndocument.body.onkeypress = enterKey;\r\nfunction enterKey(netscapeevent) { \r\n  var objEvent = (netscapeevent) ? netscapeevent : event;\r\n  var objChar = (objEvent.which) ? objEvent.which : objEvent.keyCode;\r\n  if (objChar == 13) { \r\n    objSubmit = document.getElementById('ProfileSave_Top');\r\n    if (objSubmit != null)\r\n        window.location.href = objSubmit.href;\r\n  } \r\n}\r\n");
	}

	private void LoadSetFocus()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			stringBuilder.Append("function SetEditorFocus() {");
			if (m_strFirstPageId.Length > 0)
			{
				stringBuilder.Append("try {");
				stringBuilder.Append("  obj = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(m_strFirstPageId) + "');");
				stringBuilder.Append("  if (obj != null) {");
				stringBuilder.Append("      try { obj.focus(); } catch (e) {}");
				stringBuilder.Append("  }");
				stringBuilder.Append("}");
				stringBuilder.Append("catch (e) {}");
			}
			if (m_strScrollElementId.Length > 0)
			{
				stringBuilder.Append("try {");
				stringBuilder.Append("  obj = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(m_strScrollElementId) + "');");
				stringBuilder.Append("  if (obj != null) {");
				stringBuilder.Append("      try { obj.scrollIntoView(true);");
				if (m_bScrollElementIsTaxonomic)
				{
					stringBuilder.Append(" var taggingControl = new Microsoft.SharePoint.Taxonomy.ControlObject(obj.lastChild); taggingControl._editableRegion$2.focus();");
				}
				else
				{
					stringBuilder.Append(" obj.focus();");
				}
				stringBuilder.Append("    } catch (e) {}");
				stringBuilder.Append("  }");
				stringBuilder.Append("}");
				stringBuilder.Append("catch (e) {}");
			}
			else if (m_strFirstEditId.Length > 0)
			{
				if (m_bFirstEditIsHtml)
				{
					m_strFirstEditId = HTMLEditorControl.GetEditableRegionId(m_strFirstEditId);
				}
				stringBuilder.Append("try {");
				stringBuilder.Append("  obj = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(m_strFirstEditId) + "');");
				stringBuilder.Append("  if (obj != null) {");
				stringBuilder.Append("      try { obj.focus(); } catch (e) {}");
				stringBuilder.Append("  }");
				stringBuilder.Append("}");
				stringBuilder.Append("catch (e) {}");
			}
			stringBuilder.Append("}");
			stringBuilder.Append("ExecuteOrDelayUntilScriptLoaded(SetEditorFocus, 'ScriptForWebTaggingUI.js');\n");
			SPPageContentManager.RegisterStartupScript(Page, GetType(), "_SetFocusToTop_" + ClientID, stringBuilder.ToString());
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890386u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside LoadSetFocus: " + ex.ToString());
			throw;
		}
	}

	private void LoadSubmitButtons(string buttonIdentifier)
	{
		try
		{
			if (IsO15AndProfileEditor())
			{
				HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
				htmlGenericControl.Attributes.Add("class", "ms-editProfile-commandButtonsDiv");
				Button button = new Button();
				button.ID = "ProfileSave_" + buttonIdentifier;
				button.Text = StringResourceManager.GetString((LocStringId)8306);
				button.Click += Save_Click;
				button.Attributes.Add("onclick", "var buttonName = this.name; SP.SOD.executeFunc('portal.js', 'displayExitDialog', function () { displayExitDialog(buttonName); }); return false;");
				htmlGenericControl.Controls.Add(button);
				if (objLoader.Type == ProfileType.Organization && !IgnoreLoadedProfile && objLoader.LoadedProfile.CheckEditPermission(UserProfileGlobal.GetCurrentUser(objLoader.LoadedProfile.UserProfileManager)))
				{
					Button button2 = new Button();
					button2.ID = "ProfileDelete_" + buttonIdentifier;
					button2.Text = StringResourceManager.GetString((LocStringId)1991);
					button2.Click += Delete_Click;
					htmlGenericControl.Controls.Add(button2);
				}
				Button button3 = new Button();
				button3.ID = "ProfileCancel_" + buttonIdentifier;
				button3.Text = StringResourceManager.GetString((LocStringId)8307);
				button3.Click += Cancel_Click;
				htmlGenericControl.Controls.Add(button3);
				Controls.Add(htmlGenericControl);
				return;
			}
			ToolBar toolBar = new ToolBar();
			toolBar.CssClass = "ms_profile_toolbar_container";
			ToolBarButton toolBarButton = new ToolBarButton();
			toolBarButton.ID = "ProfileSave_" + buttonIdentifier;
			toolBarButton.TextLocId = (LocStringId)1989;
			toolBarButton.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "save.gif");
			toolBarButton.ToolBarButtonClick += Save_Click;
			toolBar.Controls.Add(toolBarButton);
			toolBar.Controls.Add(new ToolBarSeparator());
			if (objLoader.Type == ProfileType.Organization && !IgnoreLoadedProfile && objLoader.LoadedProfile.CheckEditPermission(UserProfileGlobal.GetCurrentUser(objLoader.LoadedProfile.UserProfileManager)))
			{
				ToolBarButton toolBarButton2 = new ToolBarButton();
				toolBarButton2.ID = "ProfileDelete_" + buttonIdentifier;
				toolBarButton2.TextLocId = (LocStringId)1991;
				toolBarButton2.ToolBarButtonClick += Delete_Click;
				toolBar.Controls.Add(toolBarButton2);
				toolBar.Controls.Add(new ToolBarSeparator());
			}
			ToolBarButton toolBarButton3 = new ToolBarButton();
			toolBarButton3.ID = "ProfileCancel_" + buttonIdentifier;
			toolBarButton3.TextLocId = (LocStringId)1990;
			toolBarButton3.ToolBarButtonClick += Cancel_Click;
			toolBar.Controls.Add(toolBarButton3);
			Controls.Add(toolBar);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890387u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside LoadSubmitButtons: " + ex.ToString());
			throw;
		}
	}

	private void CheckError(object o, EventArgs args)
	{
		if (objLoader == null || objLoader.IsError)
		{
			Controls.Add(new LiteralControl(HideHtmlElementJavascript("ptable1")));
		}
	}

	internal static string HideHtmlElementJavascript(string strId)
	{
		return "\r\n                <script lang='Javascript'>\r\n                try {\r\n                    obj = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(strId) + "');\r\n                    if (obj != null) {\r\n                        obj.style.display = \"none\";\r\n                    }\r\n                }\r\n                catch (e) {\r\n                }\r\n                </script>\r\n            ";
	}

	protected virtual void Save_Click(object sender, EventArgs e)
	{
		Save_Click();
	}

	protected virtual void Save_Click(object sender, ToolBarButtonClickEventArgs e)
	{
		Save_Click();
	}

	protected virtual void Save_Click()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		try
		{
			SPUserEngagement.WriteLog("EditUserProfile", new Dictionary<string, object> { 
			{
				"YammerSwitch",
				YammerSwitch.IsEnabledNullable.HasValue ? YammerSwitch.IsEnabled.ToString() : "null"
			} });
			SPUserProfilePage val = new SPUserProfilePage("EditUserProfile", "Myself", YammerSwitch.IsEnabledNullable.HasValue ? YammerSwitch.IsEnabled.ToString() : "null");
			((SPSimpleUsageEvent)val).WriteLog();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4064027u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Engagement logging failure: {0}", ex.ToString());
		}
		try
		{
			if (SaveProfile(objLoader.LoadedProfile, bIgnoreEmpty: false))
			{
				string empty = string.Empty;
				empty = ((!RedirectToProfileOnSave) ? ReturnUrl : objLoader.LoadedProfile.PublicUrl.ToString());
				TryUpdateLastKeywordAddedProperty();
				empty = GetFullReturnUrl(empty);
				SPUtility.Redirect(empty, (SPRedirectFlags)64, HttpContext.Current);
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1890388u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside Save_Click: " + ex2.ToString());
			throw;
		}
	}

	protected internal bool SaveProfile(ProfileBase objProfile, bool bIgnoreEmpty)
	{
		checked
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ProfileEditor_SaveProfile", TaggingUtilities.ReserveTag(18990343u), TaggingUtilities.ReserveTag(18990344u), TaggingUtilities.ReserveTag(18990345u), (SPLogType)0);
			try
			{
				Page.Validate();
				string text = null;
				if (!ShowProfileName)
				{
					text = objProfile.ProfileSubtype.Name;
				}
				else
				{
					text = _GetSelectedSubtypeName();
					if (string.IsNullOrEmpty(text))
					{
						text = ProfileSubtypeManager.GetDefaultProfileName(objProfile.ProfileType);
					}
					if (!objProfile.ProfileSubtype.Name.Equals(text))
					{
						objProfile.ProfileSubtype = ProfileSubtypeManager.Get().GetProfileSubtype(text);
					}
				}
				ProfileSubtype profileSubtype = objLoader.LoadedProfileManager.ProfileSubtypeManager.GetProfileSubtype(text);
				foreach (ProfileSubtypeProperty property in profileSubtype.Properties)
				{
					if (property.IsSection || !IsViewableByMe(property) || (!IsEditableByMe(property) && !property.UserOverridePrivacy))
					{
						continue;
					}
					SavePropertyValue(objProfile, property, bIgnoreEmpty, sPReliabilityMonitor);
					if (!IsO15AndProfileEditor() || string.IsNullOrEmpty(errorSectionName))
					{
						continue;
					}
					string value = "Tbl_Sec_" + errorSectionName;
					int num = -1;
					for (int i = 0; i < sectionIDs.Count; i++)
					{
						if (sectionIDs[i].Equals(value))
						{
							num = i;
							i = sectionIDs.Count;
						}
					}
					if (errorSectionIndex < 0 || num < errorSectionIndex)
					{
						string text2 = "SP.SOD.executeFunc('portal.js', 'renderSectionView', function () { renderSectionView(" + num + "); });";
						SPPageContentManager.RegisterStartupScript(Page, GetType(), "_errorsection_", text2);
						errorSectionIndex = num;
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18990346u), "Storing property failed, end user error message.");
					}
					break;
				}
				if (CompatibilityLevel >= 15 && USProvider != null && !IsAdminProfilePage)
				{
					SetUserLanguageAndRegionalSettings();
				}
				if (objLoader.Type == ProfileType.User)
				{
					SaveNewsFeedPreferences();
				}
				if (!Page.IsValid)
				{
					if (IsO15AndProfileEditor())
					{
						foreach (IValidator validator in Page.Validators)
						{
							if (validator.IsValid)
							{
								continue;
							}
							ProfileSubtypeProperty key = editControlMap[validator as Control];
							errorSectionName = sectionMap[key];
							string value2 = "Tbl_Sec_" + errorSectionName;
							int num2 = -1;
							for (int j = 0; j < sectionIDs.Count; j++)
							{
								if (sectionIDs[j].Equals(value2))
								{
									num2 = j;
									j = sectionIDs.Count;
								}
							}
							if (errorSectionIndex < 0 || num2 < errorSectionIndex)
							{
								string text3 = "SP.SOD.executeFunc('portal.js', 'renderSectionView', function () { renderSectionView(" + num2 + "); });";
								SPPageContentManager.RegisterStartupScript(Page, GetType(), "_errorsection_2", text3);
								errorSectionIndex = num2;
								sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18990347u), "Form validation error.");
							}
							break;
						}
					}
					else if (!IsFormError())
					{
						SetFormError();
					}
				}
				if (objLoader.Type == ProfileType.Organization && Page.IsValid && !IsFormError())
				{
					SaveOrganizationUsers((OrganizationProfile)objProfile);
				}
				if (Page.IsValid && !IsFormError())
				{
					SaveProfileCommit(objProfile);
				}
				if (Page.IsValid && !IsFormError() && (!PictureImportEnabled || (ProfileAdminPage.IsTenantAdmin && string.IsNullOrWhiteSpace(m_strUpdatedPictureUrl))))
				{
					SaveProfilePicture(objProfile);
				}
				if (Page.IsValid && !IsFormError())
				{
					sPReliabilityMonitor.Success();
					return true;
				}
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18990348u), "Page validation error.");
				return false;
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18990349u), ex);
				ULS.SendTraceTag(1890389u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside SaveProfile: " + ex.ToString());
				throw;
			}
		}
	}

	private void SaveProfilePicture(ProfileBase objProfile)
	{
		try
		{
			if (string.IsNullOrEmpty(m_strUpdatedPictureUrl) && !string.IsNullOrEmpty(m_strOriginalPictureUrl))
			{
				ProfileImagePicker.RemoveFile(m_strOriginalPictureUrl, objProfile);
			}
			else if (ProfileImagePicker.IsPhotoUrlTemporary(m_strUpdatedPictureUrl))
			{
				string fileUrl = m_strUpdatedPictureUrl;
				ProfileImagePicker.MakeTempUserPhotoPermanent(ref fileUrl, objProfile);
				ProfileImagePicker.SetPersonalSiteLogo(fileUrl, objProfile);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890390u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Error while saving Profile Picture: " + ex.ToString());
			throw;
		}
	}

	private void SaveNewsFeedPreferences()
	{
		try
		{
			ActivityManager activityManager = new ActivityManager(objLoader.ProfileLoaded, CurrentApplicationProxy, CurrentPartitionId);
			List<ActivityPreferencePerType> list = new List<ActivityPreferencePerType>();
			foreach (ActivityType activityType in activityManager.ActivityTypes)
			{
				string id = m_strPropertyEditPrefix_Id + "_" + activityType.ActivityTypeId;
				CheckBox checkBox = (CheckBox)FindControl(id);
				if (checkBox != null)
				{
					ActivityPreferencePerType activityPreferencePerType = new ActivityPreferencePerType();
					activityPreferencePerType.ActivityType = activityType;
					activityPreferencePerType.IsSet = checkBox.Checked;
					list.Add(activityPreferencePerType);
				}
			}
			ActivityPreferencesCollection activityPreferencesCollection = new ActivityPreferencesCollection(activityManager);
			activityPreferencesCollection.SetActivityPreferencesPerType(list);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1701591137u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "ProfileUI: Error while saving News Feed Preferences: " + ex.ToString());
		}
	}

	private void SaveProfileCommit(ProfileBase objProfile)
	{
		uint startTag = TaggingUtilities.ReserveTag(5592977u);
		uint successTag = TaggingUtilities.ReserveTag(5592978u);
		uint unexpectedFailureTag = TaggingUtilities.ReserveTag(5592979u);
		string scenarioName = "EditUserProfile_SaveProfileCommit";
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(scenarioName, startTag, successTag, unexpectedFailureTag, (SPLogType)0);
		try
		{
			objProfile.Commit();
			sPReliabilityMonitor.Success();
		}
		catch (CommitPartialException ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5592980u), ex);
			ULS.SendTraceTag(929640549u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Profile Edit: Error commiting profile changes for '{0}', CommitPartialException: {1}.", objProfile.DisplayName, ex);
			SetFormError((LocStringId)2024);
		}
		catch (CommitFailedException ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5592981u), ex2);
			ULS.SendTraceTag(929640550u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Profile Edit: Error commiting profile changes for '{0}', CommitFailedException: {1}.", objProfile.DisplayName, ex2);
			SetFormError((LocStringId)2025);
		}
		catch (UnauthorizedAccessException)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5592982u), "EditUserProfile_SaveProfileCommit unauthorized access");
			SetFormError((LocStringId)2023);
		}
		catch (InvalidValueException ex4)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5592983u), "EditUserProfile_SaveProfileCommit invalid value");
			ULS.SendTraceTag(929640551u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Profile Edit: Error commiting profile changes for '{0}', InvalidValueException: {1}.", objProfile.DisplayName, ex4);
			SetFormError((LocStringId)2022);
		}
		catch (UpdateReadOnlyDatabaseException ex5)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5592984u), ex5);
			ULS.SendTraceTag(1667676u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Profile Edit: Error commiting profile changes for '{0}', UpdateReadOnlyDatabaseException: {1}.", objProfile.DisplayName, ex5);
			SetFormError((LocStringId)2100);
		}
		catch (Exception ex6)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5592985u), ex6);
			ULS.SendTraceTag(929640552u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Profile Edit: Error commiting profile changes for '{0}': {1}.", objProfile.DisplayName, ex6);
			SetFormError((LocStringId)1814);
		}
	}

	private void TryUpdateLastKeywordAddedProperty()
	{
		uint startTag = TaggingUtilities.ReserveTag(5592986u);
		uint successTag = TaggingUtilities.ReserveTag(5592987u);
		uint unexpectedFailureTag = TaggingUtilities.ReserveTag(5592988u);
		string scenarioName = "EditUserProfile_TryUpdateLastKeywordAddedProperty";
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(scenarioName, startTag, successTag, unexpectedFailureTag, (SPLogType)0);
		if (objLoader.ProfileLoaded != null && objLoader.ProfileLoaded.IsSelf)
		{
			try
			{
				UserProfile profileLoaded = objLoader.ProfileLoaded;
				profileLoaded["SPS-LastKeywordAdded"].Value = DateTime.UtcNow;
				profileLoaded.Commit();
				sPReliabilityMonitor.Success();
				return;
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5592989u), ex);
				ULS.SendTraceTag(1681420655u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "ProfileUI: Error while updating LastKeywordAdded data for user {0}: {1}.", objLoader.ProfileLoaded.ID, ex);
				return;
			}
		}
	}

	[Obsolete("This method is no longer supported.")]
	private void SaveOrganizationUsers(OrganizationProfile organization)
	{
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Expected O, but got Unknown
		try
		{
			Hashtable hashtable = new Hashtable(StringComparer.OrdinalIgnoreCase);
			Hashtable hashtable2 = new Hashtable(StringComparer.OrdinalIgnoreCase);
			foreach (OrganizationMembershipType value3 in Enum.GetValues(typeof(OrganizationMembershipType)))
			{
				UserProfile[] users = organization.GetUsers(value3);
				foreach (UserProfile userProfile in users)
				{
					string text = userProfile["AccountName"].ToString();
					if (hashtable[text] == null)
					{
						object value = (hashtable[text] = new OrgMemberPair(text, value3));
						hashtable2[text] = value;
					}
					else if (((OrgMemberPair)hashtable[text]).type < value3)
					{
						object value2 = (hashtable[text] = new OrgMemberPair(text, value3));
						hashtable2[text] = value2;
					}
				}
			}
			foreach (OrganizationMembershipType value4 in Enum.GetValues(typeof(OrganizationMembershipType)))
			{
				PeopleEditor val = (PeopleEditor)FindControl(value4 switch
				{
					OrganizationMembershipType.Member => m_strOrganizationMembers_Id, 
					OrganizationMembershipType.Leader => m_strOrganizationLeaders_Id, 
					_ => m_strOrganizationMembers_Id, 
				});
				foreach (string account in val.Accounts)
				{
					string text2 = UserProfileGlobal.EnsureWindowsLegacyAndClaimsEquivalence(account);
					bool flag = false;
					if (hashtable[text2] != null)
					{
						hashtable.Remove(text2);
					}
					if (hashtable2[text2] == null)
					{
						flag = true;
					}
					else if (((OrgMemberPair)hashtable2[text2]).type != value4)
					{
						flag = true;
						hashtable2[text2] = new OrgMemberPair(text2, value4);
					}
					if (flag)
					{
						organization.AddMember(text2, value4);
					}
				}
			}
			foreach (OrgMemberPair value5 in hashtable.Values)
			{
				organization.RemoveMember(value5.accountName);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890392u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside SaveOrganizationUsers: " + ex.ToString());
			throw;
		}
	}

	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	private void SavePropertyValue(ProfileBase objProfile, ProfileSubtypeProperty prop, bool bIgnoreEmpty, SPReliabilityMonitor monitor)
	{
		//IL_09b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Expected O, but got Unknown
		//IL_06a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b0: Expected O, but got Unknown
		//IL_070b: Unknown result type (might be due to invalid IL or missing references)
		if (prop.PrivacyPolicy == PrivacyPolicy.Disabled)
		{
			return;
		}
		try
		{
			object[] array = null;
			string text = null;
			string text2 = prop.CoreProperty.Type.ToLower(CultureInfo.InvariantCulture);
			PropertyDataType propertyDataType = m_objProperties[prop.CoreProperty.Type];
			string text3 = null;
			string text4 = null;
			string text5 = null;
			EntityEditor val = null;
			HttpRequest request = HttpContext.Current.Request;
			ProfileValueCollectionBase profileValueCollection = objProfile.GetProfileValueCollection(prop.Name);
			array = objLoader.ValueEx(prop.Name);
			if (prop.CoreProperty.IsMultivalued || prop.CoreProperty.TermSetId.HasValue || propertyDataType.IsPerson || propertyDataType.IsHTML)
			{
				text4 = m_strPropertyEditPrefix_Id + FixPropertyNameID(prop.Name);
				text3 = m_strPropertyEditPrefix_ClientId + FixPropertyNameID(prop.Name);
				text5 = m_strPrivacyEditPrefix_ClientId.Replace('_', '$') + prop.Name;
			}
			else
			{
				text4 = m_strPropertyEditPrefix_Id.Replace('_', '$') + prop.Name;
				text3 = m_strPropertyEditPrefix_ClientId.Replace('_', '$') + prop.Name;
				text5 = m_strPrivacyEditPrefix_ClientId.Replace('_', '$') + prop.Name;
			}
			text = SPRequestParameterUtility.GetValue<string>(request, text3, (SPRequestParameterSource)1);
			if (prop.UserOverridePrivacy && SPRequestParameterUtility.GetValue<string>(request, text5, (SPRequestParameterSource)1) != null)
			{
				Privacy privacy = profileValueCollection.Privacy;
				Privacy value = (Privacy)SPRequestParameterUtility.GetValue<int?>(request, text5, (SPRequestParameterSource)1).Value;
				if (privacy != value)
				{
					profileValueCollection.Privacy = value;
					SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
					{
						{ "EventType", "usage" },
						{
							"Message",
							prop.PropertyID + " privacy has changed in profile editing"
						}
					});
				}
			}
			if (!IsEditableByMe(prop))
			{
				return;
			}
			if (propertyDataType.IsHTML)
			{
				HTMLEditorControl hTMLEditorControl = (HTMLEditorControl)FindControl(text4);
				text = SPRequestParameterUtility.GetValue<string>(request, hTMLEditorControl.GetHiddenFieldId(), (SPRequestParameterSource)1);
				if (propertyDataType.IsHTML && text != null && string.IsNullOrEmpty(SPHttpUtility.ConvertSimpleHtmlToText(text, -1)))
				{
					text = string.Empty;
				}
			}
			if (CompatibilityLevel >= 15 && IsRegionalOrLanguageSettingsProperty(prop))
			{
				if (!IsAdminProfilePage)
				{
					return;
				}
				object regionalOrLanguageSettingsValueObject = GetRegionalOrLanguageSettingsValueObject(objProfile as UserProfile, prop);
				if (profileValueCollection.Value != null || regionalOrLanguageSettingsValueObject != null)
				{
					if (profileValueCollection.Value != regionalOrLanguageSettingsValueObject)
					{
						WriteLog(prop.PropertyID);
					}
					profileValueCollection.Value = regionalOrLanguageSettingsValueObject;
				}
				return;
			}
			if (text2 == "boolean")
			{
				bool flag = !string.IsNullOrEmpty(text);
				if (flag != (bool)profileValueCollection.Value)
				{
					WriteLog(prop.PropertyID);
					profileValueCollection.Value = flag;
				}
				return;
			}
			if (text2.Equals("date", StringComparison.OrdinalIgnoreCase) || text2.Equals("date time", StringComparison.OrdinalIgnoreCase))
			{
				DateTimeControl val2 = (DateTimeControl)FindControl(text4);
				if (val2 != null)
				{
					if (val2.IsDateEmpty && !val2.IsRequiredField)
					{
						val2.IsValid = true;
					}
					profileValueCollection.Value = (val2.IsDateEmpty ? null : ((object)val2.SelectedDate));
				}
				return;
			}
			if (text2 == "timezone")
			{
				if (CompatibilityLevel < 15 || IsAdminProfilePage)
				{
					DropDownList dropDownList = (DropDownList)FindControl(text4);
					profileValueCollection.Value = GetValueObject(dropDownList.SelectedValue, text2, prop);
				}
				return;
			}
			if (prop.Name == "SPS-EmailOptin")
			{
				CheckBox checkBox = (CheckBox)FindControl(text4 + "_noteboard");
				CheckBox checkBox2 = (CheckBox)FindControl(text4 + "_addColleague");
				CheckBox checkBox3 = (CheckBox)FindControl(text4 + "_suggestion");
				CheckBox checkBox4 = (CheckBox)FindControl(text4 + "_mention");
				CheckBox checkBox5 = (CheckBox)FindControl(text4 + "_replyToMe");
				CheckBox checkBox6 = (CheckBox)FindControl(text4 + "_replyToReplies");
				CheckBox checkBox7 = (CheckBox)FindControl(text4 + "_replyToDiscussions");
				int num = 0;
				if (checkBox != null && !checkBox.Checked)
				{
					num |= 1;
				}
				if (checkBox2 != null && !checkBox2.Checked)
				{
					num |= 2;
				}
				if (checkBox3 != null && !checkBox3.Checked)
				{
					num |= 4;
				}
				if (checkBox4 != null && !checkBox4.Checked)
				{
					num |= 8;
				}
				if (checkBox5 != null && !checkBox5.Checked)
				{
					num |= 0x10;
				}
				if (checkBox6 != null && !checkBox6.Checked)
				{
					num |= 0x20;
				}
				if (checkBox7 != null && !checkBox7.Checked)
				{
					num |= 0x40;
				}
				if (profileValueCollection != null && profileValueCollection.Value != null && profileValueCollection.Value is int && (int)profileValueCollection.Value != num)
				{
					WriteLog(prop.PropertyID);
				}
				profileValueCollection.Value = num;
				return;
			}
			if (prop.Name == "SPS-PrivacyActivity")
			{
				ActivitiesPrivacyOptions activitiesPrivacyOptions = ActivitiesPrivacyOptions.None;
				for (int i = 0; i < ms_activityPrivacyOptions.Length; i = checked(i + 1))
				{
					ActivitiesPrivacyOptions item = ms_activityPrivacyOptions[i].Item1;
					CheckBox checkBox8 = (CheckBox)FindControl(text4 + "_" + ms_activityPrivacyOptions[i].Item2);
					if (checkBox8 != null && checkBox8.Checked)
					{
						activitiesPrivacyOptions |= item;
					}
				}
				if (profileValueCollection != null && profileValueCollection.Value != null && profileValueCollection.Value is int && (int)profileValueCollection.Value != (int)activitiesPrivacyOptions)
				{
					WriteLog(prop.PropertyID);
				}
				profileValueCollection.Value = (int)activitiesPrivacyOptions;
				return;
			}
			if (prop.Name == "SPS-Parent" || prop.Name == "SPS-ParentType")
			{
				if (prop.Name.Equals("SPS-ParentType", StringComparison.OrdinalIgnoreCase) || !(objProfile is OrganizationProfile organizationProfile))
				{
					return;
				}
				ProfilesEditor profilesEditor = (ProfilesEditor)(object)FindControl(m_strPropertyEditPrefix_Id + FixPropertyNameID("SPS-Parent"));
				if (profilesEditor != null)
				{
					List<ProfileBase> profiles = profilesEditor.Profiles;
					if (profiles.Count != 0)
					{
						organizationProfile.Parent = profiles[0];
					}
				}
				return;
			}
			if (propertyDataType.IsPerson)
			{
				val = (EntityEditor)FindControl(text4);
				if (val == null)
				{
					return;
				}
				val.Validate();
				if (!val.IsValid)
				{
					if (IsO15AndProfileEditor())
					{
						SetFormError((LocStringId)8308);
					}
					else
					{
						SetFormError((LocStringId)2002);
					}
					if (sectionMap.ContainsKey(prop))
					{
						errorSectionName = sectionMap[prop];
					}
				}
				text = ((PeopleEditor)val).CommaSeparatedAccounts;
				if (string.IsNullOrEmpty(text) && bIgnoreEmpty)
				{
					return;
				}
			}
			else if (!prop.CoreProperty.IsTaxonomic)
			{
				if (text == null)
				{
					text = string.Empty;
				}
				if (propertyDataType.IsURL && "http://".Equals(text, StringComparison.OrdinalIgnoreCase))
				{
					text = string.Empty;
				}
				text = text.Trim();
				if (text.Length == 0 && bIgnoreEmpty)
				{
					return;
				}
				string text6 = ((array == null || array.Length == 0) ? string.Empty : ((string)array[0]));
				if (prop.Name == "PictureURL")
				{
					if (PictureImportEnabled && (!ProfileAdminPage.IsTenantAdmin || !string.IsNullOrWhiteSpace(text)))
					{
						return;
					}
					if (!string.IsNullOrEmpty(text) && !text6.Equals(text, StringComparison.Ordinal) && !UserProfileGlobal.ValidateIsPictureUrlSafe(text))
					{
						throw new PropertyInvalidValueException("Picture Url value is invalid.");
					}
					m_strOriginalPictureUrl = text6;
					m_strUpdatedPictureUrl = text;
					if (!string.IsNullOrEmpty(text) && ProfileImagePicker.IsPhotoUrlTemporary(text))
					{
						text = ProfileImagePicker.RemoveTempFromUserPhotoName(text);
					}
				}
				else if (text6.Equals(text, StringComparison.Ordinal) && (!prop.IsRequired || prop.IsImported || !prop.IsUserEditable || !string.IsNullOrEmpty(text)))
				{
					return;
				}
				if (text6 != text)
				{
					WriteLog(prop.PropertyID);
				}
			}
			try
			{
				if (propertyDataType.IsPerson)
				{
					if (prop.CoreProperty.IsMultivalued)
					{
						profileValueCollection.Value = new List<object>(text.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries));
						return;
					}
					if (text != null && profileValueCollection.Value != null && !text.Contains((string)profileValueCollection.Value))
					{
						WriteLog(prop.PropertyID);
					}
					profileValueCollection.Value = text;
				}
				else if (prop.CoreProperty.IsTaxonomic)
				{
					TaxonomyWebTaggingControl taxonomyWebTaggingControl = (TaxonomyWebTaggingControl)FindControl(text4 + "_TaxonomyControl");
					if (taxonomyWebTaggingControl != null && taxonomyWebTaggingControl.Enabled)
					{
						List<Guid> valuesFromTaxonomyControl = GetValuesFromTaxonomyControl(prop.CoreProperty, taxonomyWebTaggingControl);
						if (valuesFromTaxonomyControl.Count != 0 || !bIgnoreEmpty)
						{
							WriteLog(prop.PropertyID);
							profileValueCollection.SetTaxonomyTermIds(valuesFromTaxonomyControl);
						}
					}
				}
				else
				{
					profileValueCollection.Value = GetValueObject(text, text2, prop);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(929640553u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Profile Edit: Error saving property '{0}' with value '{1}': {2}.", prop.Name, text, ex);
				LocStringId lcidError;
				switch (ProcessException(this, ex, prop, propertyDataType, text2, text, out lcidError))
				{
				case ErrorType.Severe:
					SetFormError(lcidError);
					break;
				case ErrorType.InvalidSpecific:
					SetValidationError(prop, lcidError);
					if (IsO15AndProfileEditor())
					{
						SetFormError((LocStringId)8308);
					}
					else
					{
						SetFormError((LocStringId)2002);
					}
					if (sectionMap.ContainsKey(prop))
					{
						errorSectionName = sectionMap[prop];
					}
					break;
				case ErrorType.InvalidGeneral:
					SetValidationError(prop);
					if (IsO15AndProfileEditor())
					{
						SetFormError((LocStringId)8308);
					}
					else
					{
						SetFormError((LocStringId)2002);
					}
					if (sectionMap.ContainsKey(prop))
					{
						errorSectionName = sectionMap[prop];
					}
					break;
				default:
					throw new ApplicationException(StringResourceManager.GetString((LocStringId)7275));
				}
			}
		}
		catch (PropertyNotDefinedException ex2)
		{
			ULS.SendTraceTag(929640554u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Profile Edit: PropertyNotDefinedException for property '{0}': {1}.", prop.Name, ex2);
			SetValidationError(prop, (LocStringId)2026);
			if (CompatibilityLevel < 15)
			{
				SetFormError((LocStringId)2002);
			}
			else
			{
				SetFormError((LocStringId)8308);
			}
		}
		catch (UnauthorizedAccessException)
		{
			SetFormError((LocStringId)2023);
		}
		catch (Exception ex4)
		{
			monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19276992u), ex4);
			ULS.SendTraceTag(929640555u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "ProfileUI.SavePropertyValue(): {0}.", ex4);
			SetFormError((LocStringId)1814);
		}
	}

	internal static ErrorType ProcessException(ProfileUI profileUI, Exception excep, ProfileSubtypeProperty prop, PropertyDataType propDataType, string strProp, string strValue, out LocStringId lcidError)
	{
		if (excep == null)
		{
			throw new ArgumentNullException("excep");
		}
		try
		{
			lcidError = (LocStringId)1814;
			if (excep is PropertyInvalidValueException)
			{
				if (strValue != null && prop.CoreProperty.Length > 0 && strValue.Length > prop.CoreProperty.Length)
				{
					lcidError = (LocStringId)2010;
					return ErrorType.InvalidSpecific;
				}
				if (strValue != null && IsRequired(profileUI, prop) && strValue.Length == 0)
				{
					lcidError = (LocStringId)2012;
					return ErrorType.InvalidSpecific;
				}
				if (propDataType.IsPerson)
				{
					lcidError = (LocStringId)1987;
					return ErrorType.InvalidSpecific;
				}
				if (strProp.IndexOf("date", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					lcidError = (LocStringId)2009;
					return ErrorType.InvalidSpecific;
				}
				return ErrorType.InvalidGeneral;
			}
			if (excep is PropertyInvalidFormatException)
			{
				if (strProp == "float" || strProp.IndexOf("integer") >= 0)
				{
					lcidError = (LocStringId)2007;
					return ErrorType.InvalidSpecific;
				}
				return ErrorType.InvalidGeneral;
			}
			if (excep is PropertyNotDefinedException)
			{
				lcidError = (LocStringId)2026;
				return ErrorType.InvalidSpecific;
			}
			if (excep is UnauthorizedAccessException)
			{
				lcidError = (LocStringId)2023;
				return ErrorType.Severe;
			}
			return ErrorType.Severe;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890393u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside ProcessException: " + ex.ToString());
			throw;
		}
	}

	protected void Cancel_Click(object sender, EventArgs e)
	{
		Cancel_Click();
	}

	protected void Cancel_Click(object sender, ToolBarButtonClickEventArgs e)
	{
		Cancel_Click();
	}

	protected void Cancel_Click()
	{
		try
		{
			TryUpdateLastKeywordAddedProperty();
			string fullReturnUrl = GetFullReturnUrl(ReturnUrl);
			SPUtility.Redirect(fullReturnUrl, (SPRedirectFlags)64, HttpContext.Current);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890394u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside Cancel_Click: " + ex.ToString());
			throw;
		}
	}

	protected void Delete_Click(object sender, EventArgs e)
	{
		Delete_Click();
	}

	protected void Delete_Click(object sender, ToolBarButtonClickEventArgs e)
	{
		Delete_Click();
	}

	protected void Delete_Click()
	{
		try
		{
			objLoader.LoadedProfileManager.RemoveProfile(objLoader.LoadedProfile);
			string text = null;
			if (objLoader.LoadedProfileManager is OrganizationProfileManager)
			{
				text = (objLoader.LoadedProfileManager as OrganizationProfileManager).RootOrganization.PublicUrl.ToString();
			}
			if (string.IsNullOrEmpty(text))
			{
				text = GetFullReturnUrl(ReturnUrl);
			}
			SPUtility.Redirect(text, (SPRedirectFlags)64, HttpContext.Current);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890395u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside Delete_Click: " + ex.ToString());
			throw;
		}
	}

	protected void SetValidationError(ProfileSubtypeProperty prop, LocStringId nEnum)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			_ = (BaseValidator)FindControl(ClientID + "Valid" + prop.Name);
			BaseValidator baseValidator = (BaseValidator)FindControl(m_strPropertyValidatorPrefix_Id + prop.Name);
			if (baseValidator.IsValid)
			{
				baseValidator.IsValid = false;
				baseValidator.ErrorMessage = StringResourceManager.GetString(nEnum);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890396u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside SetValidationError: " + ex.ToString());
			throw;
		}
	}

	protected void SetValidationError(ProfileSubtypeProperty prop)
	{
		try
		{
			BaseValidator baseValidator = (BaseValidator)FindControl(m_strPropertyValidatorPrefix_Id + prop.Name);
			baseValidator.IsValid = false;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890397u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside SetValidationError: " + ex.ToString());
			throw;
		}
	}

	protected void SetFormError(LocStringId nEnum)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!IsFormError())
			{
				objLoader.ErrorText = StringResourceManager.GetString(nEnum);
				objLoader.Visible = true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890398u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside SetFormError: " + ex.ToString());
			throw;
		}
	}

	protected void SetFormError()
	{
		if (IsO15AndProfileEditor())
		{
			SetFormError((LocStringId)8308);
		}
		else
		{
			SetFormError((LocStringId)2002);
		}
	}

	protected bool IsFormError()
	{
		if (objLoader.ErrorText != null)
		{
			return objLoader.ErrorText.Length > 0;
		}
		return false;
	}

	protected IEnumerable GetPropertyEnumerator(ProfileSubtypePropertyManager subtypePropertyManager)
	{
		try
		{
			if (!MoveEditablePropertiesToTop)
			{
				return subtypePropertyManager;
			}
			ArrayList arrayList = new ArrayList(subtypePropertyManager.Count);
			ArrayList arrayList2 = new ArrayList(subtypePropertyManager.Count);
			foreach (ProfileSubtypeProperty item in subtypePropertyManager)
			{
				if (item.TypeProperty.IsVisibleOnEditor || !IsEditMode)
				{
					if (item.IsSection || IsEditableByMe(item) || item.Name == "PreferredName" || item.Name == "Title")
					{
						arrayList.Add(item);
					}
					else
					{
						arrayList2.Add(item);
					}
				}
			}
			foreach (ProfileSubtypeProperty item2 in arrayList2)
			{
				arrayList.Add(item2);
			}
			return arrayList;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890399u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside GetPropertyEnumerator: " + ex.ToString());
			throw;
		}
	}

	private bool IsO15AndProfileEditor()
	{
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			return this is ProfileEditor;
		}
		return false;
	}

	private void LoadProfileTable()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		checked
		{
			try
			{
				SPMonitoredScope val = new SPMonitoredScope("ProfileUI.LoadProfileTable");
				try
				{
					HttpRequest request = HttpContext.Current.Request;
					bool flag = false;
					string value = SPRequestParameterUtility.GetValue<string>(request, "Section");
					SPSCommon.StopProcessingRequestIfNotNeeded(Page);
					bool flag2 = true;
					bool flag3 = false;
					if (tblMain != null)
					{
						int index = Controls.IndexOf(tblMain);
						Controls.RemoveAt(index);
						tblMain = new Table();
						Controls.AddAt(index, tblMain);
					}
					else
					{
						tblMain = new Table();
						Controls.Add(tblMain);
					}
					if (!IsEditMode)
					{
						tblMain.Width = new Unit(100.0, UnitType.Percentage);
						tblMain.CellPadding = 0;
						tblMain.EnableViewState = false;
					}
					else
					{
						tblMain.CellPadding = 1;
					}
					tblMain.CellSpacing = 0;
					tblMain.CssClass = "ms-profileeditor";
					if (IsEditMode)
					{
						TableRow tableRow = new TableRow();
						if (Colspan > 2)
						{
							TableCell tableCell = new TableCell();
							tableCell.ColumnSpan = Colspan;
							tableCell.CssClass = "ms-vh ms-bold";
							tableRow.Controls.Add(tableCell);
						}
						if (!ShowSections)
						{
							TableCell tableCell2 = new TableCell();
							tableRow.Controls.Add(tableCell2);
							tblMain.Rows.Add(tableRow);
							tableCell2.CssClass = "ms-vh ms-bold";
							tableCell2.Style.Add("padding-left", "10px");
							tableCell2.Style.Add("padding-right", "10px");
							tableCell2.Style.Add("padding-bottom", "2px");
							tableCell2.Style.Add("padding-top", "2px");
							tableCell2.Controls.Add(new LiteralControl(HttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2031))));
						}
					}
					else if (ShowTitle)
					{
						TableRow tableRow2 = new TableRow();
						TableCell tableCell3 = new TableCell();
						tblMain.Rows.Add(tableRow2);
						tableRow2.CssClass = "ms-WPHeader";
						Panel panel = new Panel();
						System.Web.UI.WebControls.Label label = new System.Web.UI.WebControls.Label();
						if (UseProfileStyles)
						{
							panel.CssClass = "ms-WPTitle";
							panel.Style.Add(HtmlTextWriterStyle.PaddingLeft, "0");
							panel.Style.Add(HtmlTextWriterStyle.PaddingRight, "0");
						}
						label.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)1984));
						panel.Controls.Add(label);
						tableCell3.Controls.Add(panel);
						tableCell3.ColumnSpan = Colspan + 1;
						tableRow2.Controls.Add(tableCell3);
					}
					string text = _GetSelectedSubtypeName();
					if (IsEditMode)
					{
						if (!IsNewMode)
						{
							if (!string.IsNullOrEmpty(text) && !objLoader.LoadedProfile.ProfileSubtype.Name.Equals(text))
							{
								objLoader.LoadedProfile.ProfileSubtype = ProfileSubtypeManager.Get().GetProfileSubtype(text);
							}
							else
							{
								text = objLoader.LoadedProfile.ProfileSubtype.Name;
							}
						}
						if (string.IsNullOrEmpty(text))
						{
							text = ProfileSubtypeManager.GetDefaultProfileName(objLoader.Type);
						}
					}
					else
					{
						text = objLoader.LoadedProfile.ProfileSubtype.Name;
					}
					Hashtable hashtable = new Hashtable();
					TableRow[] array = null;
					long num = -1L;
					string text2 = "";
					OrderedDictionary orderedDictionary = new OrderedDictionary();
					sectionMap = new Dictionary<ProfileSubtypeProperty, string>();
					editControlMap = new Dictionary<Control, ProfileSubtypeProperty>();
					ProfileSubtype profileSubtype = objLoader.LoadedProfileManager.ProfileSubtypeManager.GetProfileSubtype(text);
					bool flag4 = false;
					bool flag5 = false;
					foreach (ProfileSubtypeProperty item2 in profileSubtype.PropertiesWithSection)
					{
						if (flag5)
						{
							if (!item2.IsSection)
							{
								continue;
							}
							flag5 = false;
						}
						if (IsO15AndProfileEditor() && item2.Name == "SPS-Section-Preferences" && !SocialUtility.CanUseSocialFeatures(SPContext.Current))
						{
							flag5 = true;
						}
						else
						{
							if (IsO15AndProfileEditor() && item2.Name == "AccountName")
							{
								continue;
							}
							if (item2.IsSection)
							{
								if (IsO15AndProfileEditor())
								{
									if (value != null && item2.Name.ToUpperInvariant().Contains(value.ToUpperInvariant()))
									{
										selectedSectionName = item2.Name;
									}
									else if (SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "NewsFeedPreferences") != null && item2.Name.Equals("SPS-Section-Preferences"))
									{
										selectedSectionName = item2.Name;
									}
								}
								if (!ShowSections || (ShowOnlyVisibleOnViewer && !item2.TypeProperty.IsVisibleOnViewer))
								{
									continue;
								}
								if (item2.Name.Equals("SPS-Section-Preferences", StringComparison.OrdinalIgnoreCase))
								{
									flag4 = true;
								}
								else if (flag4)
								{
									if (IsEditMode && objLoader.Type == ProfileType.User)
									{
										AddNewsFeedPreferencesRow(text2);
									}
									flag4 = false;
								}
								if (IsO15AndProfileEditor())
								{
									if (flag3 && hashtable.ContainsKey(num))
									{
										flag2 = true;
									}
									num = item2.PropertyID;
									text2 = item2.Name;
									string value2 = item2.DisplayName;
									if (!SPSocialSwitch.IsEnabled && item2.Name.Equals("SPS-Section-Preferences", StringComparison.OrdinalIgnoreCase))
									{
										value2 = StringResourceManager.GetString((LocStringId)5608);
									}
									hashtable.Add(num, value2);
									if (flag2)
									{
										flag2 = false;
										flag3 = true;
									}
									else
									{
										flag3 = false;
									}
								}
								else
								{
									if (flag3 && hashtable.ContainsKey(array))
									{
										flag2 = true;
									}
									string strHeading = item2.DisplayName;
									if (item2.Name.Equals("SPS-Section-LanguageAndRegion"))
									{
										strHeading = HttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7903));
									}
									array = AddSectionRow(strHeading, flag2);
									hashtable.Add(array, null);
									if (flag2)
									{
										flag2 = false;
										flag3 = true;
									}
								}
							}
							else
							{
								if (!IsViewableByMe(item2) || (ShowOnlyVisibleOnViewer && !item2.TypeProperty.IsVisibleOnViewer) || StringSupport.StringCompareInvariantCulture(item2.CoreProperty.Type, "binary", ignoreCase: true) == 0 || (!item2.IsAdminEditable && !(item2.Name == "AccountName")) || IsPhoneticPropertyAndNonPhoneticCulture(item2))
								{
									continue;
								}
								Control control = null;
								Control ctrlValid = null;
								if ((IsRegionalOrLanguageSettingsProperty(item2) && (CompatibilityLevel < 15 || (!IsAdminProfilePage && USProvider == null))) || (item2.Name == "SPS-TimeZone" && CompatibilityLevel >= 15 && USProvider == null && !IsAdminProfilePage))
								{
									continue;
								}
								object[] array2 = null;
								if (!IgnoreLoadedProfile)
								{
									array2 = ((!item2.CoreProperty.IsTaxonomic) ? objLoader.ValueEx(item2.Name) : objLoader.GetProfileValueCollection(item2.Name).GetTaxonomyTerms());
								}
								bool flag6 = false;
								if (!IsEditMode || (!IsEditableByMe(item2) && !IgnoreIsEditableFlags))
								{
									if (array2 != null && array2.Length > 0)
									{
										flag6 = true;
										if (item2.Name != "AccountName")
										{
											if (objLoader.Type == ProfileType.Organization && item2.Name == "SPS-ParentType")
											{
												continue;
											}
											string text3 = ProfilePropertyLoader.ApplyFormattingEx(objLoader.LoadedProfileManager, objLoader.HighlightedProfileProperties, new Property(item2), array2, ignoreFormat: false, allowLinkToSearch: true);
											if (text3 != null)
											{
												control = new LiteralControl(text3);
											}
										}
										else if (1 == array2.Length)
										{
											control = new LiteralControl((string)array2[0]);
										}
									}
									else if (IsEditMode && item2.UserOverridePrivacy)
									{
										control = new LiteralControl();
									}
								}
								else
								{
									bool isEnabled = SPSocialSwitch.IsEnabled;
									control = LoadEditValueControl(item2, array2, text2, isEnabled);
									if (control != null && !(control is DelegateControl) && !(control is CheckBoxList) && !(control is ProfilesEditor) && !(control is LanguagePickerControl))
									{
										ctrlValid = LoadEditValidationControl(item2, control.ClientID);
									}
								}
								if (control != null && (!IsEditMode || !ShowOnlyEditable || IsEditableByMe(item2) || !(item2.Name != "AccountName")))
								{
									if (IsO15AndProfileEditor())
									{
										if (num != -1 && hashtable.ContainsKey(num))
										{
											flag = true;
											List<TableRow> list = AddPropertyRow(item2, control, ctrlValid, flag6, flag);
											foreach (TableRow item3 in list)
											{
												item3.Attributes.Add("id", "Tbl_Sec_" + text2);
											}
											orderedDictionary.Add(text2, list);
											if (!sectionMap.ContainsKey(item2))
											{
												sectionMap.Add(item2, text2);
											}
											sectionNames.Add(hashtable[num] as string);
											hashtable.Remove(num);
											flag = false;
										}
										else if (num != -1)
										{
											List<TableRow> list2 = AddPropertyRow(item2, control, ctrlValid, flag6, flag);
											foreach (TableRow item4 in list2)
											{
												item4.Attributes.Add("id", "Tbl_Sec_" + text2);
												if (!string.IsNullOrEmpty(text2))
												{
													(orderedDictionary[text2] as List<TableRow>).Add(item4);
												}
											}
											if (!sectionMap.ContainsKey(item2))
											{
												sectionMap.Add(item2, text2);
											}
										}
									}
									else
									{
										if (array != null && hashtable.ContainsKey(array))
										{
											hashtable.Remove(array);
										}
										AddPropertyRow(item2, control, ctrlValid, flag6, flag);
									}
								}
								if (flag6 && IsEditMode)
								{
									if (IsO15AndProfileEditor())
									{
										if (!flag)
										{
											TableRow item = AddSpacer();
											if (!string.IsNullOrEmpty(text2))
											{
												(orderedDictionary[text2] as List<TableRow>).Add(item);
											}
											if (!sectionMap.ContainsKey(item2))
											{
												sectionMap.Add(item2, text2);
											}
										}
									}
									else
									{
										AddSpacer();
									}
								}
								if (!(item2.Name == "SPS-Parent"))
								{
									continue;
								}
								Control control2 = null;
								if (IsEditMode && objLoader.Type == ProfileType.Organization && (IgnoreLoadedProfile || objLoader.IsProfileEditableByMe || (!RestrictUserEditable && objLoader.IsProfileAdmin)))
								{
									if ((control2 = LoadOrganizationMembershipControl(OrganizationMembershipType.Leader)) != null)
									{
										AddOrganizationUsersRow(control2, OrganizationMembershipType.Leader);
									}
									if ((control2 = LoadOrganizationMembershipControl(OrganizationMembershipType.Member)) != null)
									{
										AddOrganizationUsersRow(control2, OrganizationMembershipType.Member);
									}
								}
							}
						}
					}
					if (!IsO15AndProfileEditor())
					{
						foreach (TableRow[] key in hashtable.Keys)
						{
							for (int i = 0; i < key.Length; i++)
							{
								if (key[i] != null)
								{
									key[i].Visible = false;
								}
							}
						}
					}
					if (IsO15AndProfileEditor())
					{
						renderSingleSection(orderedDictionary, sectionNames);
					}
					if (flag4)
					{
						if (IsEditMode && objLoader.Type == ProfileType.User)
						{
							AddNewsFeedPreferencesRow(text2);
						}
						flag4 = false;
					}
					if (!Page.IsPostBack && CompatibilityLevel >= 15 && (USProvider != null || IsAdminProfilePage))
					{
						RadioButton radioButton = (RadioButton)FindControl(m_strPropertyEditPrefix_Id + "SPS-RegionalSettings-FollowWeb");
						if (radioButton != null)
						{
							EnableDisableRegionalSettingsControl(!radioButton.Checked);
							UpdateTimeFormatPanel();
						}
						if (!IsAdminProfilePage && (radioButton == null || !radioButton.Checked))
						{
							DisableReadOnlyRegionalControls();
						}
					}
					if (!IsO15AndProfileEditor() && !m_bSpacerAdded)
					{
						AddSpacerRow(1, 59);
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1890400u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside LoadProfileTable: " + ex.ToString());
				throw;
			}
		}
	}

	private void renderSingleSection(OrderedDictionary sectionDisplayMap, List<string> secNames)
	{
		try
		{
			AddMenuBar(tblMain);
			tblMain.Attributes.Add("id", "Tbl_Main");
			tblMain.Style.Add("width", "720px");
			TableRow tableRow = new TableRow();
			tableRow.Attributes.Add("id", "Tbl_Sec_Warn");
			TableCell tableCell = new TableCell();
			tableCell.ColumnSpan = Colspan;
			tableCell.Controls.Add(m_objIndicatorText);
			tableRow.Cells.Add(tableCell);
			tblMain.Rows.Add(tableRow);
			tblMain.Rows.Add(AddFormatRow());
			if (!string.IsNullOrEmpty(selectedSectionName))
			{
				selectedSectionName = "Tbl_Sec_" + selectedSectionName;
			}
			foreach (DictionaryEntry item2 in sectionDisplayMap)
			{
				string item = "Tbl_Sec_" + (item2.Key as string);
				sectionIDs.Add(item);
				foreach (TableRow item3 in item2.Value as List<TableRow>)
				{
					if (item3 != null)
					{
						tblMain.Rows.Add(item3);
					}
				}
			}
			string text = string.Join(",", secNames);
			string text2 = string.Join(",", sectionIDs);
			if (Page.IsPostBack)
			{
				string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "current-section", (SPRequestParameterSource)1);
				if (!string.IsNullOrEmpty(value))
				{
					selectedSectionName = value;
				}
				if (!string.IsNullOrEmpty(errorSectionName))
				{
					selectedSectionName = "Tbl_Sec_" + errorSectionName;
				}
			}
			if (!string.IsNullOrEmpty(errorSectionName))
			{
				selectedSectionName = "Tbl_Sec_" + errorSectionName;
			}
			string text3 = "SP.SOD.executeFunc('portal.js', 'AddEditProfilePivot', function () { AddEditProfilePivot('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(selectedSectionName) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode("PlaceHolderID") + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode("Tbl_Main") + "'); });";
			SPPageContentManager.RegisterStartupScript(Page, GetType(), "ScriptID", text3);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890401u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside renderSingleSection: " + ex.ToString());
			throw;
		}
	}

	private TableRow AddFormatRow()
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.ColumnSpan = Colspan;
		tableRow.Cells.Add(tableCell);
		tableRow.Style.Add("height", "4px");
		return tableRow;
	}

	private static void AddMenuBar(Table table)
	{
		try
		{
			TableRow tableRow = new TableRow();
			tableRow.Attributes.Add("id", "Tbl_Menu");
			tableRow.Attributes.Add("class", "ms-editProfile-sectionMenu");
			TableCell tableCell = new TableCell();
			tableCell.ColumnSpan = 5;
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
			htmlGenericControl.Attributes.Add("id", "PlaceHolderID");
			htmlGenericControl.Attributes.Add("class", "ms-textXLarge");
			tableCell.Controls.Add(htmlGenericControl);
			tableRow.Controls.Add(tableCell);
			table.Rows.Add(tableRow);
			tableRow = new TableRow();
			tableCell = new TableCell();
			tableCell.ColumnSpan = 4;
			tableRow.Controls.Add(tableCell);
			TableCell tableCell2 = new TableCell();
			tableCell2.Style.Add("padding-left", "10px");
			tableCell2.Style.Add("padding-right", "10px");
			tableCell2.Style.Add("padding-bottom", "10px");
			LiteralControl child = new LiteralControl(HttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2030)));
			tableCell2.Controls.Add(child);
			tableRow.Controls.Add(tableCell2);
			table.Rows.Add(tableRow);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890402u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside AddMenuBar: " + ex.ToString());
			throw;
		}
	}

	private void AddNewsFeedPreferencesRow(string sectionName)
	{
		if (CompatibilityLevel >= 15)
		{
			return;
		}
		try
		{
			TableRow tableRow = new TableRow();
			TableCell tableCell = new TableCell();
			TableCell tableCell2 = new TableCell();
			TableCell tableCell3 = new TableCell();
			TableRow tableRow2 = new TableRow();
			tblMain.Rows.Add(tableRow2);
			tableCell.ColumnSpan = checked(Colspan + 1);
			tableCell.CssClass = "ms-sectionline";
			tableCell.Height = 1;
			tableRow2.Controls.Add(tableCell);
			AddSpacer();
			tblMain.Rows.Add(tableRow);
			tableRow.CssClass = string.Empty;
			tableRow.Cells.Add(new TableCell());
			string s = StringResourceManager.GetString((LocStringId)8058);
			tableCell2.Style.Add("white-space", "nowrap");
			tableCell2.VerticalAlign = VerticalAlign.Top;
			tableCell2.Controls.Add(new LiteralControl("<span>" + HttpUtility.HtmlEncode(s) + HttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)1745)) + "</span>"));
			tableRow.Cells.Add(tableCell2);
			Panel panel = new Panel();
			panel.CssClass = strProfileDescriptionStyle;
			panel.ID = "newsfeedpreferences";
			string text = string.Empty;
			ActivityManager objManager = new ActivityManager(objLoader.ProfileLoaded, CurrentApplicationProxy, CurrentPartitionId);
			ActivityPreferencesCollection activityPreferencesCollection = new ActivityPreferencesCollection(objManager);
			foreach (ActivityPreferencePerType item in activityPreferencesCollection.GetActivityPreferencesPerType())
			{
				CheckBox checkBox = new CheckBox();
				checkBox.Text = item.ActivityType.ActivityTypeDisplayName;
				checkBox.Checked = item.IsSet;
				checkBox.ID = m_strPropertyEditPrefix_Id + "_" + item.ActivityType.ActivityTypeId;
				checkBox.InputAttributes.Add("title", checkBox.Text);
				if (string.IsNullOrEmpty(text))
				{
					text = ClientID.Replace(ID, checkBox.ID);
				}
				panel.Controls.Add(checkBox);
				panel.Controls.Add(new LiteralControl("<br/>"));
			}
			string empty = string.Empty;
			empty = ((CompatibilityLevel >= 15) ? StringResourceManager.GetString((LocStringId)8063) : StringResourceManager.GetString((LocStringId)8062));
			panel.Controls.Add(new LiteralControl("<br/><span>" + HttpUtility.HtmlEncode(empty) + "</span>"));
			tableCell3.CssClass = "ms-authoringcontrols";
			tableCell3.Style.Add("padding-left", "10px");
			tableCell3.Style.Add("padding-right", "10px");
			tableCell3.VerticalAlign = VerticalAlign.Top;
			tableCell3.ColumnSpan = 2;
			tableCell3.Controls.Add(panel);
			tableRow.Cells.Add(tableCell3);
			AddSpacer();
			if (SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "NewsFeedPreferences") != null)
			{
				m_strScrollElementId = text;
				selectedSectionName = sectionName;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890403u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside AddNewsFeedPreferencesRow: " + ex.ToString());
			throw;
		}
	}

	private static bool IsPhoneticPropertyAndNonPhoneticCulture(ProfileSubtypeProperty prop)
	{
		if (IsPhoneticField(prop))
		{
			return CultureInfo.CurrentUICulture.LCID != 1041;
		}
		return false;
	}

	private static bool IsPhoneticField(ProfileSubtypeProperty prop)
	{
		if (!(prop.Name == "SPS-PhoneticDisplayName") && !(prop.Name == "SPS-PhoneticFirstName"))
		{
			return prop.Name == "SPS-PhoneticLastName";
		}
		return true;
	}

	private TableRow AddSpacerRow(int height, int width)
	{
		TableRow tableRow = new TableRow();
		if (Colspan > 2)
		{
			TableCell tableCell = new TableCell();
			tableCell.ColumnSpan = checked(Colspan - 2);
			tableRow.Controls.Add(tableCell);
		}
		TableCell tableCell2 = new TableCell();
		tableCell2.Controls.Add(new LiteralControl("<img src=\"/_layouts/images/empty.gif\" alt=\"\" height=\"" + height.ToString(CultureInfo.InvariantCulture) + "\" width=\"" + width.ToString(CultureInfo.InvariantCulture) + "\" />"));
		tableRow.Controls.Add(tableCell2);
		tblMain.Rows.Add(tableRow);
		m_bSpacerAdded = true;
		return tableRow;
	}

	private void LoadIndicatorText()
	{
		try
		{
			if (IsEditMode || ShowMappedIcon || ShowWarningIcon || ShowPrivacyWarningIcon)
			{
				m_objIndicatorText.Controls.Add(new LiteralControl("<table width=\"100%\">\n"));
				if (IsEditMode && m_nCountRequired > 0)
				{
					m_objIndicatorText.Controls.Add(new LiteralControl("<tr><td align=\"right\"><span class=\"ms-error\">*</span></td><td width=\"100%\" class=\"ms-vb\">" + HttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)5167)) + "</td></tr>\n"));
				}
				if (ShowMappedIcon && m_nCountMapped > 0)
				{
					m_objIndicatorText.Controls.Add(new LiteralControl("<tr><td align=\"right\"><img alt=\"" + HttpUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)1995)) + "\" src=\"" + SPHttpUtility.HtmlUrlAttributeEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "mapped.gif")) + "\" /></td><td width=\"100%\" class=\"ms-vb\">" + HttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)1994)) + "</td></tr>\n"));
				}
				if (ShowWarningIcon && m_nCountWarning > 0 && CompatibilityLevel < 15)
				{
					m_objIndicatorText.Controls.Add(new LiteralControl("<tr><td align=\"right\"><img alt=\"" + HttpUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)1997)) + "\" src=\"" + SPHttpUtility.HtmlUrlAttributeEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, strWarningIcon)) + "\" /></td><td width=\"100%\" class=\"ms-vb\">" + HttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)1996)) + "</td></tr>\n"));
				}
				if (ShowPrivacyWarningIcon && m_nCountPrivacyWarning > 0 && CompatibilityLevel < 15)
				{
					m_objIndicatorText.Controls.Add(new LiteralControl("<tr><td align=\"right\"><img alt=\"" + HttpUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)1999)) + "\" src=\"" + SPHttpUtility.HtmlUrlAttributeEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, strWarningIcon)) + "\" /></td><td width=\"100%\" class=\"ms-vb\">" + HttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)1998)) + "</td></tr>\n"));
				}
				m_objIndicatorText.Controls.Add(new LiteralControl("</table>\n"));
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890432u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside LoadIndicatorText: " + ex.ToString());
			throw;
		}
	}

	internal static object GetValueObject(string strValue, string strPropType, ProfileSubtypeProperty prop)
	{
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Expected O, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected O, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			object obj = null;
			strValue = strValue.Trim();
			if (strPropType.IndexOf("date", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				if (string.IsNullOrEmpty(strValue))
				{
					obj = null;
				}
				else
				{
					SiteInfo.GetSiteInfo();
					_ = DateTime.MinValue;
					try
					{
						if (strPropType.Equals("date", StringComparison.OrdinalIgnoreCase))
						{
							obj = SPUtility.ParseDate(SPContext.Current.Web, strValue, (SPDateFormat)1, false);
						}
						else if (strPropType.Equals("date time", StringComparison.OrdinalIgnoreCase))
						{
							obj = SPUtility.ParseDate(SPContext.Current.Web, strValue, (SPDateFormat)0, true);
						}
						else if (strPropType.Equals("datenoyear", StringComparison.OrdinalIgnoreCase))
						{
							DateTime dateTime;
							if (SPContext.Current.RegionalSettings.CalendarType == 1)
							{
								SPRegionalSettings regionalSettings = SPContext.Current.RegionalSettings;
								DateOptions val = new DateOptions(regionalSettings.LocaleId.ToString(CultureInfo.InvariantCulture), (SPCalendarType)regionalSettings.CalendarType, (string)null, (string)null, regionalSettings.AdjustHijriDays.ToString(CultureInfo.InvariantCulture), (string)null, (string)null);
								dateTime = DateTime.MaxValue;
								SimpleDate val2 = default(SimpleDate);
								if (val.ParseMonthDayDate(strValue, ref val2))
								{
									((SimpleDate)(ref val2)).Year = 2000;
									if (SPIntlCal.IsLocalDateValid(val.CalendarType, ref val2))
									{
										dateTime = new DateTime(((SimpleDate)(ref val2)).Year, ((SimpleDate)(ref val2)).Month, ((SimpleDate)(ref val2)).Day);
									}
								}
								if (dateTime == DateTime.MaxValue)
								{
									throw new ArgumentException("Argument passed to ParseMonthDayDate is invalid");
								}
							}
							else
							{
								dateTime = SPUtility.ParseDate(SPContext.Current.Web, strValue, (SPDateFormat)4, false);
							}
							obj = dateTime;
						}
					}
					catch (Exception ex)
					{
						throw new PropertyInvalidFormatException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)7309), new object[1] { ex.Message }), ex);
					}
					if (obj.Equals(DateTime.MinValue))
					{
						throw new PropertyInvalidFormatException(StringResourceManager.GetString((LocStringId)7277));
					}
				}
			}
			else if (strPropType == "timezone")
			{
				if (!string.IsNullOrEmpty(strValue))
				{
					int num = int.Parse(strValue, CultureInfo.InvariantCulture);
					foreach (SPTimeZone item in (SPBaseCollection)SPRegionalSettings.GlobalTimeZones)
					{
						SPTimeZone val3 = item;
						if (val3.ID == num)
						{
							obj = val3;
							break;
						}
					}
				}
			}
			else
			{
				obj = strValue;
			}
			return obj;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1890433u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside GetValueObject: " + ex2.ToString());
			throw;
		}
	}

	protected virtual Control LoadEditValueControl(ProfileSubtypeProperty prop, object[] PropValue, string sectionName, bool isSPSocialEnabled)
	{
		//IL_0bf9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2f: Expected O, but got Unknown
		//IL_107e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1085: Expected O, but got Unknown
		//IL_123d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1244: Expected O, but got Unknown
		checked
		{
			try
			{
				string type = prop.CoreProperty.Type;
				string text = m_strPropertyEditPrefix_Id + prop.Name;
				string strFirstEditId = m_strPropertyEditPrefix_ClientId + prop.Name;
				PropertyDataType propertyDataType = m_objProperties[prop.CoreProperty.Type];
				Guid currentPartitionId = CurrentPartitionId;
				UserProfileApplicationProxy currentApplicationProxy = CurrentApplicationProxy;
				Control ctrlEdit = null;
				if (prop.CoreProperty.IsAuxiliary)
				{
					return null;
				}
				ULS.SendTraceTag(1698259561u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "ProfileUI.LoadeEditValueControl: Loading {0}control property '{1}' of type '{2}'", prop.CoreProperty.IsTaxonomic ? "taxonomic " : "", prop.Name, type);
				if (prop.CoreProperty.IsTaxonomic)
				{
					if (propertyDataType.IsHTML)
					{
						return null;
					}
					if (!isSPSocialEnabled && prop.Name.Equals("SPS-HashTags", StringComparison.InvariantCultureIgnoreCase))
					{
						return null;
					}
					TaxonomyWebTaggingControl taxonomyWebTaggingControl = new TaxonomyWebTaggingControl();
					taxonomyWebTaggingControl.FieldName = prop.CoreProperty.DisplayName;
					taxonomyWebTaggingControl.IsMulti = prop.CoreProperty.IsMultivalued;
					taxonomyWebTaggingControl.IsAddTerms = true;
					taxonomyWebTaggingControl.IsSpanTermSets = true;
					taxonomyWebTaggingControl.IsSpanTermStores = false;
					taxonomyWebTaggingControl.IsUseCommaAsDelimiter = true;
					taxonomyWebTaggingControl.ID = FixPropertyNameID(text) + "_TaxonomyControl";
					StringBuilder stringBuilder = new StringBuilder();
					bool flag = false;
					TermStore defaultKeywordsTermStore = currentApplicationProxy.GetTaxonomySession(currentPartitionId).DefaultKeywordsTermStore;
					if (defaultKeywordsTermStore != null)
					{
						try
						{
							TermSet termSet = prop.CoreProperty.TermSet;
							taxonomyWebTaggingControl.SSPList = defaultKeywordsTermStore.Id.ToString();
							if (termSet != null && termSet.Id != defaultKeywordsTermStore.KeywordsTermSet.Id)
							{
								taxonomyWebTaggingControl.IsAddTerms = termSet.IsOpenForTermCreation;
								taxonomyWebTaggingControl.IsSpanTermSets = false;
								taxonomyWebTaggingControl.TermSetList = termSet.Id.ToString();
							}
							if (PropValue != null)
							{
								bool flag2 = true;
								foreach (object obj in PropValue)
								{
									if (flag2)
									{
										flag2 = false;
									}
									else
									{
										stringBuilder.Append(';');
									}
									Term term = (Term)obj;
									if (term != null)
									{
										_ = term.Id;
										stringBuilder.Append(term.Name);
										stringBuilder.Append('|');
										stringBuilder.Append(term.Id.ToString());
									}
								}
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(1702443361u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "ProfileUI: Error retrieving taxonomy terms: " + ex.ToString());
							flag = true;
						}
					}
					else
					{
						flag = true;
					}
					taxonomyWebTaggingControl.Text = stringBuilder.ToString();
					Panel panel = new Panel();
					panel.Controls.Add(taxonomyWebTaggingControl);
					if (flag)
					{
						taxonomyWebTaggingControl.Enabled = false;
						StringBuilder stringBuilder2 = new StringBuilder();
						stringBuilder2.Append("<div>");
						if (CompatibilityLevel >= 15)
						{
							stringBuilder2.Append("<span class='ms-profile-errorIcon'></span>");
						}
						else
						{
							stringBuilder2.Append("<img src='" + SPHttpUtility.HtmlUrlAttributeEncode(ResourceFilePath.SharedImageUrl("crit_16.gif")) + "'/>");
						}
						stringBuilder2.Append("<span style='padding-left: 5px;' class='ms-error'>");
						stringBuilder2.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)8072)));
						stringBuilder2.Append("</span></div>");
						panel.Controls.Add(new LiteralControl(stringBuilder2.ToString()));
					}
					if (!IsNewMode && (prop.Name.Equals("SPS-Interests") || prop.Name == "SPS-Responsibility"))
					{
						if (CompatibilityLevel >= 15)
						{
							panel.Controls.Add(new LiteralControl("<span class=\"ms-textSmall ms-soften\" style=\"white-space:normal; margin-top: 4px\">" + SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(prop.CoreProperty.Description) + "</span>"));
						}
						else
						{
							panel.Controls.Add(new LiteralControl("<span class=\"ms-profiledescription\" style=\"white-space:normal;\">" + SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(prop.CoreProperty.Description) + "</span>"));
						}
						if (!flag)
						{
							panel.Controls.Add(CreateSuggestionsPanel(taxonomyWebTaggingControl, prop));
						}
					}
					if ((prop.Name.Equals("SPS-Responsibility") && SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "keywords") != null) || (prop.Name.Equals("SPS-HashTags") && SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "hashtags") != null))
					{
						m_strScrollElementId = ClientID.Replace(ID, "") + taxonomyWebTaggingControl.ClientID;
						m_bScrollElementIsTaxonomic = true;
						selectedSectionName = sectionName;
					}
					ctrlEdit = panel;
				}
				else if (prop.Name == "SPS-EmailOptin")
				{
					int num = ((PropValue != null && 1 == PropValue.Length) ? int.Parse((string)PropValue[0], CultureInfo.InvariantCulture) : 0);
					bool flag3 = (num & 1) == 0;
					bool flag4 = (num & 2) == 0;
					bool flag5 = (num & 4) == 0;
					bool flag6 = (num & 8) == 0;
					bool flag7 = (num & 0x10) == 0;
					bool flag8 = (num & 0x20) == 0;
					bool flag9 = (num & 0x40) == 0;
					Panel panel2 = new Panel();
					panel2.CssClass = strProfileDescriptionStyle;
					if (CompatibilityLevel < 15)
					{
						CheckBox checkBox = new CheckBox();
						checkBox.Text = StringResourceManager.GetString((LocStringId)7697);
						checkBox.Checked = flag3;
						checkBox.ID = text + "_noteboard";
						checkBox.InputAttributes.Add("title", checkBox.Text);
						panel2.Controls.Add(checkBox);
						panel2.Controls.Add(new LiteralControl("<br/>"));
					}
					if (isSPSocialEnabled)
					{
						CheckBox checkBox2 = new CheckBox();
						if (CompatibilityLevel >= 15)
						{
							checkBox2.Text = StringResourceManager.GetString((LocStringId)7699);
						}
						else
						{
							checkBox2.Text = StringResourceManager.GetString((LocStringId)7698);
						}
						checkBox2.Checked = flag4;
						checkBox2.ID = text + "_addColleague";
						checkBox2.InputAttributes.Add("title", checkBox2.Text);
						panel2.Controls.Add(checkBox2);
						panel2.Controls.Add(new LiteralControl("<br/>"));
					}
					CheckBox checkBox3 = new CheckBox();
					if (CompatibilityLevel >= 15)
					{
						checkBox3.Text = StringResourceManager.GetString((LocStringId)7701);
					}
					else
					{
						checkBox3.Text = StringResourceManager.GetString((LocStringId)7700);
					}
					checkBox3.Checked = flag5;
					checkBox3.ID = text + "_suggestion";
					checkBox3.InputAttributes.Add("title", checkBox3.Text);
					System.Web.UI.WebControls.Label label = new System.Web.UI.WebControls.Label();
					if (CompatibilityLevel >= 15)
					{
						label.Text = StringResourceManager.GetString((LocStringId)7721);
					}
					else
					{
						label.Text = StringResourceManager.GetString((LocStringId)7706);
					}
					panel2.Controls.Add(checkBox3);
					panel2.Controls.Add(new LiteralControl("<br/>"));
					if (CompatibilityLevel >= 15 && currentApplicationProxy.GetMySiteMicroblogEMailsEnabled(currentPartitionId))
					{
						if (isSPSocialEnabled)
						{
							CheckBox checkBox4 = new CheckBox();
							checkBox4.Text = StringResourceManager.GetString((LocStringId)7704);
							checkBox4.Checked = flag6;
							checkBox4.ID = text + "_mention";
							checkBox4.InputAttributes.Add("title", checkBox4.Text);
							panel2.Controls.Add(checkBox4);
							panel2.Controls.Add(new LiteralControl("<br/>"));
							CheckBox checkBox5 = new CheckBox();
							checkBox5.Text = StringResourceManager.GetString((LocStringId)7702);
							checkBox5.Checked = flag7;
							checkBox5.ID = text + "_replyToMe";
							checkBox5.InputAttributes.Add("title", checkBox5.Text);
							panel2.Controls.Add(checkBox5);
							panel2.Controls.Add(new LiteralControl("<br/>"));
							CheckBox checkBox6 = new CheckBox();
							checkBox6.Text = StringResourceManager.GetString((LocStringId)7703);
							checkBox6.Checked = flag8;
							checkBox6.ID = text + "_replyToReplies";
							checkBox6.InputAttributes.Add("title", checkBox6.Text);
							panel2.Controls.Add(checkBox6);
							panel2.Controls.Add(new LiteralControl("<br/>"));
						}
						CheckBox checkBox7 = new CheckBox();
						checkBox7.Text = StringResourceManager.GetString((LocStringId)7705);
						checkBox7.Checked = flag9;
						checkBox7.ID = text + "_replyToDiscussions";
						checkBox7.InputAttributes.Add("title", checkBox7.Text);
						panel2.Controls.Add(checkBox7);
						panel2.Controls.Add(new LiteralControl("<br/>"));
					}
					panel2.Controls.Add(new LiteralControl("<br/>"));
					panel2.Controls.Add(label);
					if (SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "emailpref") != null)
					{
						m_strScrollElementId = ClientID.Replace(ID, "") + checkBox3.ClientID;
						selectedSectionName = sectionName;
					}
					ctrlEdit = panel2;
				}
				else if (IsRegionalOrLanguageSettingsProperty(prop))
				{
					ctrlEdit = LoadRegionalOrLanguageSettingControl(prop, PropValue);
				}
				else if (prop.Name == "SPS-PrivacyPeople")
				{
					if (CompatibilityLevel < 15)
					{
						return null;
					}
					if (!isSPSocialEnabled)
					{
						return null;
					}
					CheckBox checkBox8 = new CheckBox();
					checkBox8.CssClass = strProfileDescriptionStyle;
					checkBox8.ID = text;
					checkBox8.ToolTip = prop.DisplayName;
					checkBox8.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(prop.CoreProperty.Description);
					checkBox8.Attributes.Add("Title", prop.DisplayName);
					checkBox8.InputAttributes.Add("title", prop.DisplayName);
					if (IsNewMode)
					{
						checkBox8.Checked = UserProfileGlobal.GetDefaultValueForPeoplePrivacyProperty(PrivacyPolicyManager.GetInstance());
					}
					else
					{
						string text2 = ((PropValue != null && 1 == PropValue.Length) ? ((string)PropValue[0]) : string.Empty);
						checkBox8.Checked = text2.Equals("True");
					}
					ctrlEdit = checkBox8;
				}
				else if (prop.Name == "SPS-PrivacyActivity")
				{
					if (CompatibilityLevel < 15 || !isSPSocialEnabled)
					{
						return null;
					}
					ActivitiesPrivacyOptions activitiesPrivacyOptions = ((PropValue != null && 1 == PropValue.Length) ? unchecked((ActivitiesPrivacyOptions)int.Parse((string)PropValue[0], CultureInfo.InvariantCulture)) : ActivitiesPrivacyOptions.None);
					Panel panel3 = new Panel();
					panel3.CssClass = strProfileDescriptionStyle;
					CheckBox checkBox9 = new CheckBox();
					string toolTip = (checkBox9.Text = StringResourceManager.GetString((LocStringId)7707));
					checkBox9.ToolTip = toolTip;
					checkBox9.ClientIDMode = ClientIDMode.Static;
					checkBox9.ID = "EditProfileActivityPrivacyCheckAll";
					panel3.Controls.Add(checkBox9);
					string s = StringResourceManager.GetString((LocStringId)7708);
					string text4 = "<span class=\"ms-profile-infoIcon\" style=\"margin-left: 7px;\" title=\"" + HttpUtility.HtmlAttributeEncode(s) + "\"></span>";
					LiteralControl child = new LiteralControl(text4);
					panel3.Controls.Add(child);
					panel3.Controls.Add(new LiteralControl("<br />"));
					Panel panel4 = new Panel();
					panel4.ClientIDMode = ClientIDMode.Static;
					panel4.ID = "EditProfileActivityPrivacyOptions";
					panel4.CssClass = "ms-profile-activityPrivacy";
					string value = string.Format(CultureInfo.InvariantCulture, "javascript: SP.SOD.executeFunc('portal.js', 'editProfileSetCheckAllBox', function() {{editProfileSetCheckAllBox('{0}', '{1}')}});", new object[2] { "EditProfileActivityPrivacyCheckAll", "EditProfileActivityPrivacyOptions" });
					bool flag10 = true;
					for (int j = 0; j < ms_activityPrivacyOptions.Length; j++)
					{
						ActivitiesPrivacyOptions item = ms_activityPrivacyOptions[j].Item1;
						CheckBox checkBox10 = new CheckBox();
						string toolTip2 = (checkBox10.Text = StringResourceManager.GetString(ms_activityPrivacyOptions[j].Item3));
						checkBox10.ToolTip = toolTip2;
						checkBox10.ID = text + "_" + ms_activityPrivacyOptions[j].Item2;
						if (IsNewMode)
						{
							checkBox10.Checked = UserProfileGlobal.IsActivityPublicByDefault(item, PrivacyPolicyManager.GetInstance());
						}
						else
						{
							checkBox10.Checked = activitiesPrivacyOptions.HasFlag(item);
						}
						checkBox10.Attributes.Add("onclick", value);
						if (!checkBox10.Checked)
						{
							flag10 = false;
						}
						panel4.Controls.Add(checkBox10);
						panel4.Controls.Add(new LiteralControl("<br/ >"));
					}
					string value2 = string.Format(CultureInfo.InvariantCulture, "javascript: var that = this; SP.SOD.executeFunc('portal.js', 'editProfilePrivacyCheckUncheckAll', function () {{editProfilePrivacyCheckUncheckAll(that.checked, '{0}');}});", new object[1] { panel4.ClientID });
					checkBox9.Attributes.Add("onclick", value2);
					checkBox9.Checked = flag10;
					panel3.Controls.Add(panel4);
					panel3.Controls.Add(new LiteralControl("<br />"));
					ctrlEdit = panel3;
				}
				else
				{
					string text6 = ((PropValue != null && 1 == PropValue.Length) ? ((string)PropValue[0]) : string.Empty);
					if (propertyDataType.IsHTML)
					{
						string strInitialValue = text6;
						string text7 = FixPropertyNameID(text);
						if (Page.IsPostBack)
						{
							strInitialValue = SafeHtmlWrapper.MakeSafe(SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, text7 + "_hiddenRTEField", (SPRequestParameterSource)1));
						}
						HTMLEditorControl hTMLEditorControl = new HTMLEditorControl(strInitialValue);
						hTMLEditorControl.ID = text7;
						ctrlEdit = hTMLEditorControl;
					}
					else if (type.Equals("date", StringComparison.OrdinalIgnoreCase) || type.Equals("date time", StringComparison.OrdinalIgnoreCase))
					{
						ctrlEdit = LoadDateControl(prop, type, text, ctrlEdit, text6);
					}
					else if (type.Equals("boolean", StringComparison.OrdinalIgnoreCase))
					{
						CheckBox checkBox11 = new CheckBox();
						checkBox11.ID = text;
						checkBox11.ToolTip = prop.DisplayName;
						checkBox11.Attributes.Add("Title", prop.DisplayName);
						checkBox11.InputAttributes.Add("title", prop.DisplayName);
						if (text6 != null)
						{
							checkBox11.Checked = text6.Equals("True");
						}
						ctrlEdit = checkBox11;
					}
					else if (prop.Name == "SPS-Parent")
					{
						if (!(objLoader.LoadedProfile is OrganizationProfile organizationProfile))
						{
							return null;
						}
						ProfilesEditor profilesEditor = new ProfilesEditor();
						profilesEditor.DefaultProfileType = ProfileType.Organization;
						((WebControl)(object)profilesEditor).Width = Unit.Pixel(386);
						((EntityEditor)profilesEditor).MultiSelect = false;
						((EntityEditor)profilesEditor).Title = prop.DisplayName;
						((WebControl)(object)profilesEditor).ToolTip = prop.DisplayName;
						profilesEditor.ProfileSearchFlags = ProfileSearchFlags.User | ProfileSearchFlags.Organization;
						ProfileBase parent = organizationProfile.Parent;
						if (parent != null)
						{
							profilesEditor.AddRange(new ProfileBase[1] { parent });
						}
						((Control)(object)profilesEditor).ID = m_strPropertyEditPrefix_Id + FixPropertyNameID(prop.Name);
						ctrlEdit = (Control)(object)profilesEditor;
					}
					else if (propertyDataType.IsPerson)
					{
						PeopleEditor val = new PeopleEditor();
						((WebControl)(object)val).Width = Unit.Pixel(386);
						((EntityEditor)val).MultiSelect = prop.CoreProperty.IsMultivalued;
						val.SelectionSet = "User";
						((EntityEditor)val).EntitySeparators = Property.GetInputSeparators(prop.CoreProperty.Separator);
						((EntityEditor)val).Title = prop.DisplayName;
						((WebControl)(object)val).ToolTip = prop.DisplayName;
						if (SPContext.Current.Site.WebApplication.IsAdministrationWebApplication)
						{
							val.ForceClaims = true;
						}
						text6 = string.Empty;
						if (PropValue != null)
						{
							string[] array = new string[PropValue.Length];
							PropValue.CopyTo(array, 0);
							if (PropValue.Length > 0)
							{
								text6 = string.Join(",", array);
							}
						}
						if (text6.Length > 0)
						{
							val.CommaSeparatedAccounts = text6;
						}
						((Control)(object)val).ID = m_strPropertyEditPrefix_Id + FixPropertyNameID(prop.Name);
						ctrlEdit = (Control)(object)val;
					}
					else if (type == "timezone")
					{
						DropDownList dropDownList = new DropDownList();
						dropDownList.Width = Unit.Pixel(386);
						dropDownList.ToolTip = prop.DisplayName;
						dropDownList.ID = text;
						dropDownList.Items.Add("");
						foreach (SPTimeZone item2 in (SPBaseCollection)SPRegionalSettings.GlobalTimeZones)
						{
							SPTimeZone val2 = item2;
							string text8 = val2.ID.ToString(CultureInfo.InvariantCulture);
							dropDownList.Items.Add(new ListItem(val2.Description, text8));
							if (CompatibilityLevel >= 15 && !IsAdminProfilePage)
							{
								if (!Page.IsPostBack && RegionalSettings != null && val2.ID == RegionalSettings.TimeZone.ID)
								{
									dropDownList.SelectedIndex = dropDownList.Items.Count - 1;
								}
							}
							else if (string.Equals(text8, text6, StringComparison.Ordinal))
							{
								dropDownList.SelectedIndex = dropDownList.Items.Count - 1;
							}
						}
						ctrlEdit = dropDownList;
					}
					else
					{
						bool flag11 = false;
						if (objLoader.Type == ProfileType.User)
						{
							flag11 = prop.Name.Equals("PictureURL", StringComparison.OrdinalIgnoreCase);
						}
						else if (objLoader.Type == ProfileType.Organization)
						{
							flag11 = prop.Name.Equals("SPS-LogoURL");
						}
						if (flag11 && objLoader.ProfileLoaded == null)
						{
							return null;
						}
						if (flag11)
						{
							if (HttpContext.Current != null && HttpContext.Current.Request.UserAgent.ToLower(CultureInfo.InvariantCulture).Contains("ipad"))
							{
								return null;
							}
							string text9 = m_strPropertyEditPrefix_ClientId.Replace('_', '$') + prop.Name;
							if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, text9, (SPRequestParameterSource)1)))
							{
								text6 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, text9, (SPRequestParameterSource)1);
							}
							DelegateControl val3 = new DelegateControl();
							val3.Scope = "Farm";
							val3.ControlId = "MySitePictureEditor";
							val3.AllowMultipleControls = false;
							Controls.Add((Control)(object)val3);
							if (((Control)(object)val3).HasControls())
							{
								Controls.Remove((Control)(object)val3);
								ctrlEdit = (Control)(object)val3;
							}
							else
							{
								Image image = new Image();
								image.Attributes["align"] = "top";
								image.ID = prop.Name + "Image";
								image.AlternateText = prop.Name;
								string text10 = text6;
								string resourceFileUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, UserProfileGlobal.PROFILEIMAGE_DEFAULT_MEDIUM);
								if (string.IsNullOrEmpty(text10))
								{
									image.ImageUrl = resourceFileUrl;
								}
								else if (CompatibilityLevel >= 15 && SPContext.Current.Site.WebApplication.CrossDomainPhotosEnabled && !UserProfileGlobal.IsUrlOnSameHostAndPort(text10))
								{
									string accountName = (string)objLoader.ProfileLoaded["AccountName"].Value;
									image.ImageUrl = UserProfileGlobal.GetCrossDomainUserPhotoUrl(accountName, UserPhotoSize.Medium, text10);
								}
								else if (CompatibilityLevel >= 15 && UserProfileGlobal.UseEnhancedBrowserCachingForUserPhotos && objLoader.Type == ProfileType.User)
								{
									UserProfile profileLoaded = objLoader.ProfileLoaded;
									text10 = profileLoaded.ValidatedPictureUrlWithParameters;
									image.ImageUrl = (string.IsNullOrEmpty(text10) ? resourceFileUrl : text10);
								}
								else
								{
									image.ImageUrl = SPHttpUtility.HtmlUrlAttributeEncode(text10);
								}
								if (CompatibilityLevel >= 15)
								{
									image.CssClass = "ms-profile-imagePreview";
								}
								else
								{
									image.CssClass = "ms-profileimage";
								}
								ctrlEdit = new Panel();
								if (!UserProfileGlobal.UseEnhancedBrowserCachingForUserPhotos || !PictureImportEnabled || ProfileAdminPage.IsTenantAdmin)
								{
									ctrlEdit.Controls.Add(image);
								}
								if (CompatibilityLevel < 15)
								{
									ctrlEdit.Controls.Add(new LiteralControl("&nbsp;"));
								}
								if (PictureImportEnabled)
								{
									if (SPContext.Current.Site.WebApplication.IsAdministrationWebApplication)
									{
										System.Web.UI.WebControls.Label label2 = new System.Web.UI.WebControls.Label();
										label2.ID = prop.Name + "ChangePhotoInfo";
										label2.Text = SPUtility.GetLocalizedString("$Resources:spscore,EditProfile_AdminCannotChangePictureExternal_Text;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
										ctrlEdit.Controls.Add(label2);
										ctrlEdit.Controls.Add(AddAssociatedLabel(label2.ID, label2.Text));
									}
									else if (objLoader.ProfileLoaded.IsSelf)
									{
										System.Web.UI.WebControls.Label label3 = new System.Web.UI.WebControls.Label();
										label3.ID = prop.Name + "ChangePhotoLink";
										string text11 = SPContext.Current.Site.Url + "/" + SPUtility.ContextLayoutsFolder + "/changephoto.aspx";
										string localizedString = SPUtility.GetLocalizedString("$Resources:spscore,Profile_ChangePicture_Text;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
										string text12 = "<a href=\"" + text11 + "\" onclick=\"" + UserProfileGlobal.GetPhotoUploadDialogScript() + " return false;\" class=\"ms-link\">" + SPHttpUtility.HtmlEncode(localizedString) + "</a>";
										label3.Controls.Add(new LiteralControl(text12));
										ctrlEdit.Controls.Add(label3);
										ctrlEdit.Controls.Add(AddAssociatedLabel(label3.ID, localizedString));
									}
									else
									{
										System.Web.UI.WebControls.Label label4 = new System.Web.UI.WebControls.Label();
										label4.ID = prop.Name + "ChangePhotoInfo";
										label4.Text = string.Format(CultureInfo.CurrentUICulture, SPUtility.GetLocalizedString("$Resources:spscore,EditProfile_UserCannotChangePictureExternal_Text;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), new object[1] { HttpUtility.HtmlEncode(objLoader.LoadedProfile.DisplayName) });
										ctrlEdit.Controls.Add(label4);
										ctrlEdit.Controls.Add(AddAssociatedLabel(label4.ID, label4.Text));
									}
								}
								else
								{
									Button button = new Button();
									button.UseSubmitBehavior = false;
									button.ID = prop.Name + "ChoosePicture";
									button.CssClass = "ms-buttonheightwidth2";
									if (CompatibilityLevel < 15)
									{
										button.Text = StringResourceManager.GetString((LocStringId)1905);
									}
									else
									{
										button.Text = StringResourceManager.GetString((LocStringId)8310);
									}
									button.OnClientClick = "javascript:SelectUserImage();return false;";
									ctrlEdit.Controls.Add(button);
									ctrlEdit.Controls.Add(AddAssociatedLabel(button.ID, button.Text));
								}
								string text13 = string.Empty;
								if (!PictureImportEnabled || ProfileAdminPage.IsTenantAdmin)
								{
									Button button2 = new Button();
									button2.UseSubmitBehavior = false;
									button2.ID = prop.Name + "ClearImage";
									button2.CssClass = "ms-buttonheightwidth2";
									if (string.IsNullOrEmpty(text10))
									{
										button2.Style.Add(HtmlTextWriterStyle.Display, "none");
									}
									button2.Text = StringResourceManager.GetString((LocStringId)1906);
									button2.OnClientClick = "javascript:SelectUserImageCallback(null, '__RESET__');return false;";
									ctrlEdit.Controls.Add(new LiteralControl("&nbsp;"));
									ctrlEdit.Controls.Add(button2);
									ctrlEdit.Controls.Add(AddAssociatedLabel(button2.ID, button2.Text));
									text13 = ClientID.Replace(ID, "") + button2.ID;
								}
								string text14 = ClientID.Replace(ID, "") + image.ID;
								string strUrl = ResourceFilePath.LayoutsPageUrlWithSubWeb("SelectPicture2.aspx");
								strUrl = UrlUtility.SafeAppendQueryStringParameter(strUrl, "Type", objLoader.Type.ToString());
								strUrl = UrlUtility.SafeAppendQueryStringParameter(strUrl, "accountname", (string)objLoader.ProfileLoaded["AccountName"].Value);
								if (SPContext.Current.Site.WebApplication.IsAdministrationWebApplication)
								{
									strUrl = UrlUtility.SafeAppendQueryStringParameter(strUrl, "ApplicationID", ((SPPersistedObject)ProfileAdminPage.CurrentApplication).Id.ToString());
								}
								ctrlEdit.Controls.Add(new LiteralControl("<input type=hidden id='" + HttpEncodingUtility.HtmlAttributeEncode(text9) + "' name='" + HttpEncodingUtility.HtmlAttributeEncode(text9) + "' value='" + SPHttpUtility.HtmlUrlAttributeEncode(text6) + "'>"));
								string text15 = "\r\nfunction SelectUserImageCallback(dialogResult, ret)\r\n{\r\n    if (!ret) return;\r\n\r\n    var img = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text14) + "');\r\n    var clear = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text13) + "');\r\n    var pictureVal = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text9) + "');\r\n    if(ret=='__RESET__')\r\n    {\r\n        img.src = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(resourceFileUrl) + "';\r\n        img.style.width = 'auto';\r\n        pictureVal.value = '';\r\n        clear.style.display = 'none';\r\n    }\r\n    else\r\n    {\r\n        img.style.width = img.style.height = ''; \r\n        img.src   = ret + '?rand=' + Math.random();\r\n        pictureVal.value = ret;\r\n        clear.style.display = '';\r\n    }\r\n}\r\nfunction SelectUserImage() {\r\n    var href = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(strUrl) + "';\r\n    var dialogOptions = {" + (SPUtility.IsCompatibilityLevel15Up ? "autoSizeStartWidth:410, autoSize:true" : "width:460, height:240") + "};\r\n    EnsureScriptFunc(\"SP.UI.Dialog.js\", \"SP.UI.ModalDialog.showModalDialog\", function() {\r\n        SP.UI.ModalDialog.commonModalDialogOpen(href, dialogOptions, SelectUserImageCallback, null);\r\n    });\r\n}";
								if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, GetType(), "__SELECTUSERIMAGE__"))
								{
									SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "__SELECTUSERIMAGE__", text15);
								}
								if (CompatibilityLevel >= 15)
								{
									ctrlEdit.Controls.Add(new LiteralControl("<div class=\"ms-clear\"></div>"));
								}
							}
						}
						else
						{
							TextBox textBox = new TextBox();
							textBox.TextMode = TextBoxMode.SingleLine;
							textBox.CssClass = "ms-long";
							textBox.ID = text;
							textBox.Attributes.Add("Title", prop.DisplayName);
							if (prop.CoreProperty.Length > 0)
							{
								textBox.MaxLength = prop.CoreProperty.Length;
							}
							else if (type.Equals("integer", StringComparison.OrdinalIgnoreCase))
							{
								textBox.MaxLength = 14;
							}
							else if (type.Equals("big integer", StringComparison.OrdinalIgnoreCase))
							{
								textBox.MaxLength = 26;
							}
							else
							{
								textBox.MaxLength = 50;
							}
							if (propertyDataType.IsURL || PropertyConstants.IsOOBPhone(prop))
							{
								textBox.Style.Add(HtmlTextWriterStyle.TextAlign, "left");
								textBox.Style.Add(HtmlTextWriterStyle.Direction, "ltr");
							}
							if (propertyDataType.IsURL && string.IsNullOrEmpty(text6))
							{
								textBox.Text = "http://";
							}
							else
							{
								textBox.Text = text6;
							}
							ctrlEdit = textBox;
						}
					}
				}
				if (m_strFirstEditId.Length == 0)
				{
					m_strFirstEditId = strFirstEditId;
					m_bFirstEditIsHtml = propertyDataType.IsHTML;
				}
				return ctrlEdit;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1890434u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside LoadEditValueControl: " + ex2.ToString());
				return null;
			}
		}
	}

	private Control LoadDateControl(ProfileSubtypeProperty prop, string strType, string strId, Control ctrlEdit, string strPropValue)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SPDateFormat val = (SPDateFormat)(strType.Equals("date", StringComparison.OrdinalIgnoreCase) ? 1 : 0);
			DateTimeControl dateTimeControl = new DateTimeControl();
			((Control)(object)dateTimeControl).ID = strId;
			dateTimeControl.DateOnly = (int)val == 1;
			dateTimeControl.CssClassDescription = strProfileDescriptionStyle;
			SPRegionalSettings regionalSettings = SPContext.Current.RegionalSettings;
			checked
			{
				dateTimeControl.LocaleId = (int)regionalSettings.LocaleId;
				dateTimeControl.TimeZoneID = regionalSettings.TimeZone.ID;
				dateTimeControl.HijriAdjustment = regionalSettings.AdjustHijriDays;
				dateTimeControl.HoursMode24 = regionalSettings.Time24;
				dateTimeControl.FirstDayOfWeek = (int)regionalSettings.FirstDayOfWeek;
				dateTimeControl.FirstWeekOfYear = regionalSettings.FirstWeekOfYear;
				dateTimeControl.ShowWeekNumber = regionalSettings.ShowWeeks;
				dateTimeControl.Calendar = (SPCalendarType)regionalSettings.CalendarType;
				dateTimeControl.IsRequiredField = prop.IsRequired;
				dateTimeControl.ToolTip = prop.DisplayName;
				if (SPContext.Current.Web.ServerRelativeUrl != "/")
				{
					dateTimeControl.DatePickerFrameUrl = SPContext.Current.Web.ServerRelativeUrl + dateTimeControl.DatePickerFrameUrl;
				}
				SetMinMaxDateTime(ref dateTimeControl, dateTimeControl.Calendar);
				if (strType.Equals("date", StringComparison.OrdinalIgnoreCase))
				{
					dateTimeControl.UseTimeZoneAdjustment = false;
				}
				else
				{
					dateTimeControl.UseTimeZoneAdjustment = true;
				}
				if (!string.IsNullOrEmpty(strPropValue))
				{
					if (strType.Equals("date", StringComparison.OrdinalIgnoreCase))
					{
						dateTimeControl.SelectedDate = SPUtility.ParseDate(SPContext.Current.Web, strPropValue, (SPDateFormat)1, false);
					}
					else
					{
						dateTimeControl.SelectedDate = SPUtility.ParseDate(SPContext.Current.Web, strPropValue, val, true);
					}
				}
				ctrlEdit = (Control)(object)dateTimeControl;
				return ctrlEdit;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890435u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside LoadDateControl: " + ex.ToString());
			throw;
		}
	}

	private static System.Web.UI.WebControls.Label AddAssociatedLabel(string associatedControlID, string lableText)
	{
		System.Web.UI.WebControls.Label label = new System.Web.UI.WebControls.Label();
		label.ID = "LabelFor" + associatedControlID;
		label.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(lableText);
		label.CssClass = "ms-hidden";
		label.AssociatedControlID = associatedControlID;
		return label;
	}

	private Panel CreateSuggestionsPanel(TaxonomyWebTaggingControl taxonomyControl, ProfileSubtypeProperty prop)
	{
		checked
		{
			try
			{
				Panel panel = new Panel();
				panel.CssClass = strProfileDescriptionStyle;
				string attributeToEncode = "javascript:HelpWindowKey(\"WSSEndUSer_SuggestedKeyWords\");";
				string[] array = null;
				try
				{
					array = FetchKeywordSuggestions(prop);
				}
				catch (UnauthorizedAccessException)
				{
					return panel;
				}
				if (array != null && array.Length > 0)
				{
					string format = StringResourceManager.GetString((LocStringId)8028);
					format = string.Format(CultureInfo.CurrentCulture, format, new object[2]
					{
						SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(prop.CoreProperty.DisplayName),
						HttpEncodingUtility.HtmlAttributeEncode(attributeToEncode)
					});
					panel.Controls.Add(new LiteralControl(SPHttpUtility.NoEncode(format)));
					int num = 0;
					Table table = new Table();
					table.CssClass = "ms-suggestion ms-taxonomy-width";
					string taxonomyClientID = ClientID.Replace(ID, taxonomyControl.ID);
					for (int i = 0; i < 4; i++)
					{
						if (num >= array.Length)
						{
							break;
						}
						TableRow tableRow = new TableRow();
						for (int j = 0; j < 3; j++)
						{
							if (num >= array.Length)
							{
								break;
							}
							string keyword = array[num++];
							TableCell tableCell = new TableCell();
							tableCell.Controls.Add(CreateSuggestionLink(taxonomyClientID, keyword, fShowNew: false));
							tableRow.Cells.Add(tableCell);
						}
						table.Rows.Add(tableRow);
					}
					panel.Controls.Add(table);
					if (num < array.Length)
					{
						Panel panel2 = new Panel();
						panel2.ID = taxonomyControl.ID + "_hiddenSuggestions";
						panel2.Style.Add(HtmlTextWriterStyle.Display, "none");
						while (num < array.Length)
						{
							string keyword2 = array[num++];
							panel2.Controls.Add(CreateSuggestionLink(taxonomyClientID, keyword2, fShowNew: true));
						}
						panel.Controls.Add(panel2);
					}
				}
				return panel;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1890436u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside CreateSuggestionsPanel: " + ex2.ToString());
				throw;
			}
		}
	}

	private static HyperLink CreateSuggestionLink(string taxonomyClientID, string keyword, bool fShowNew)
	{
		try
		{
			HyperLink hyperLink = new HyperLink();
			string text = StringUtils.CropLongString(keyword, 16);
			hyperLink.ToolTip = keyword;
			hyperLink.NavigateUrl = "#";
			hyperLink.Attributes.Add("onclick", "javascript:var that = this; SP.SOD.executeFunc('portal.js', 'SelectKeywordSuggestion', function () { SelectKeywordSuggestion('" + taxonomyClientID + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(keyword) + "', that); });");
			if (fShowNew)
			{
				hyperLink.Controls.Add(new LiteralControl(text));
				Image image = new Image();
				image.ImageUrl = "/_layouts/" + CultureInfo.CurrentUICulture.LCID + "/images/new.gif";
				hyperLink.Controls.Add(image);
			}
			else
			{
				hyperLink.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(text);
			}
			return hyperLink;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890437u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside CreateSuggestionLink: " + ex.ToString());
			throw;
		}
	}

	private string[] FetchKeywordSuggestions(ProfileSubtypeProperty prop)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("ProfileViewer.FetchKeywordSuggestions");
			try
			{
				UserProfile profileLoaded = objLoader.ProfileLoaded;
				KeywordManagementUtility keywordManagementUtility = new KeywordManagementUtility(profileLoaded);
				bool fRemoveExistingResponsibility = prop.Name.Equals("SPS-Responsibility");
				bool fRemoveExistingInterests = prop.Name.Equals("SPS-Interests");
				return keywordManagementUtility.GetKeywordSuggestions(fRemoveExistingResponsibility, fRemoveExistingInterests);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890438u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside FetchKeywordSuggestions: " + ex.ToString());
			throw;
		}
	}

	private static bool IsRegionalOrLanguageSettingsProperty(ProfileSubtypeProperty prop)
	{
		switch (prop.Name)
		{
		case "SPS-MUILanguages":
		case "SPS-ContentLanguages":
		case "SPS-RegionalSettings-FollowWeb":
		case "SPS-Locale":
		case "SPS-CalendarType":
		case "SPS-AltCalendarType":
		case "SPS-WorkDays":
		case "SPS-FirstDayOfWeek":
		case "SPS-FirstWeekOfYear":
		case "SPS-WorkDayStartHour":
		case "SPS-WorkDayEndHour":
		case "SPS-AdjustHijriDays":
		case "SPS-ShowWeeks":
		case "SPS-Time24":
			return true;
		default:
			return false;
		}
	}

	private static bool IsHiddenRegionalOrLanguageSettingsProperty(ProfileSubtypeProperty prop)
	{
		if (!IsRegionalOrLanguageSettingsProperty(prop))
		{
			throw new ArgumentOutOfRangeException("prop");
		}
		switch (prop.Name)
		{
		case "SPS-ContentLanguages":
		case "SPS-ShowWeeks":
		case "SPS-FirstDayOfWeek":
		case "SPS-FirstWeekOfYear":
		case "SPS-WorkDayStartHour":
		case "SPS-WorkDayEndHour":
			return true;
		default:
			return false;
		}
	}

	private void CalendarTypeDropDown_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			string text = m_strPropertyEditPrefix_Id.Replace('_', '$') + "SPS-CalendarType";
			DropDownList dropDownList = (DropDownList)FindControl(text);
			Panel panel = (Panel)FindControl(text + "_AdvancedHijriPanel");
			if (dropDownList.SelectedValue.Equals(6.ToString(CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase))
			{
				panel.Visible = true;
			}
			else
			{
				panel.Visible = false;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890439u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside CalendarTypeDropDown_SelectedIndexChanged: " + ex.ToString());
			throw;
		}
	}

	private void UpdateLocaleDependentFields(int nSelectedLCID)
	{
		checked
		{
			try
			{
				SPWeb web = SPContext.GetContext(HttpContext.Current).Web;
				string text = m_strPropertyEditPrefix_Id.Replace('_', '$');
				int defaultCalendarType = web.RegionalSettings.GetDefaultCalendarType(nSelectedLCID);
				UpdateCalendar(defaultCalendarType, text);
				bool defaultTime = web.RegionalSettings.GetDefaultTime24((uint)nSelectedLCID);
				DropDownList dropDownList = (DropDownList)FindControl(text + "SPS-Time24");
				if (dropDownList != null)
				{
					dropDownList.Enabled = true;
					EnableDisableTime24(dropDownList, defaultTime, nSelectedLCID);
				}
				DropDownList dropDownList2 = (DropDownList)FindControl(text + "SPS-WorkDayStartHour");
				DropDownList dropDownList3 = (DropDownList)FindControl(text + "SPS-WorkDayEndHour");
				CultureInfo cultureInfo = new CultureInfo(nSelectedLCID, useUserOverride: false);
				if (dropDownList2 != null && dropDownList3 != null)
				{
					UpdateWorkWeek("0111110", (uint)cultureInfo.DateTimeFormat.FirstDayOfWeek, (short)cultureInfo.DateTimeFormat.CalendarWeekRule, text);
				}
				UpdateWorkDayHours(nSelectedLCID, defaultCalendarType, defaultTime, dropDownList2, dropDownList3);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1890440u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside UpdateLocaleDependentFields: " + ex.ToString());
				throw;
			}
		}
	}

	private void LocaleDropDown_SelectedIndexChanged(object sender, EventArgs e)
	{
		int nSelectedLCID = int.Parse(((DropDownList)sender).SelectedItem.Value, CultureInfo.InvariantCulture);
		UpdateLocaleDependentFields(nSelectedLCID);
	}

	private static void UpdateWorkDayHours(int nWebLCID, int nCalendarType, bool bTime24, DropDownList startTime, DropDownList endTime)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		if (startTime == null || endTime == null)
		{
			return;
		}
		try
		{
			int selectedIndex = startTime.SelectedIndex;
			int selectedIndex2 = endTime.SelectedIndex;
			startTime.Items.Clear();
			endTime.Items.Clear();
			startTime.Items.Add(new ListItem("", null));
			endTime.Items.Add(new ListItem("", null));
			DateOptions val = new DateOptions(nWebLCID.ToString(CultureInfo.InvariantCulture), (SPCalendarType)nCalendarType, (string)null, (string)null, (string)null, (string)null, (string)null);
			string[] hoursString = val.GetHoursString(bTime24, true);
			for (int i = 0; i < hoursString.Length; i = checked(i + 1))
			{
				startTime.Items.Add(new ListItem(hoursString[i], i.ToString(CultureInfo.InvariantCulture)));
				endTime.Items.Add(new ListItem(hoursString[i], i.ToString(CultureInfo.InvariantCulture)));
			}
			startTime.SelectedIndex = selectedIndex;
			endTime.SelectedIndex = selectedIndex2;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890441u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside UpdateWorkDayHours: " + ex.ToString());
			throw;
		}
	}

	private void UpdateWorkWeek(string strWorkDays, uint nFirstDayOfWeek, short nFirstWeekOfYear, string strPropIDPrefix)
	{
		checked
		{
			try
			{
				CheckBoxList checkBoxList = (CheckBoxList)FindControl(strPropIDPrefix + "SPS-WorkDays");
				DropDownList dropDownList = (DropDownList)FindControl(strPropIDPrefix + "SPS-FirstDayOfWeek");
				DropDownList dropDownList2 = (DropDownList)FindControl(strPropIDPrefix + "SPS-FirstWeekOfYear");
				if (strWorkDays != null && strWorkDays.Length == 7)
				{
					for (int i = 0; i < checkBoxList.Items.Count; i++)
					{
						checkBoxList.Items[i].Selected = strWorkDays[i] == '1';
					}
				}
				for (int i = 0; i < dropDownList.Items.Count; i++)
				{
					if (nFirstDayOfWeek == uint.Parse(dropDownList.Items[i].Value, CultureInfo.InvariantCulture))
					{
						dropDownList.SelectedIndex = i;
					}
				}
				for (int i = 0; i < dropDownList2.Items.Count; i++)
				{
					if (nFirstWeekOfYear == short.Parse(dropDownList2.Items[i].Value, CultureInfo.InvariantCulture))
					{
						dropDownList2.SelectedIndex = i;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1890442u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside UpdateWorkWeek: " + ex.ToString());
				throw;
			}
		}
	}

	private void UpdateCalendar(int calendarType, string strPropIDPrefix)
	{
		checked
		{
			try
			{
				DropDownList dropDownList = (DropDownList)FindControl(strPropIDPrefix + "SPS-CalendarType");
				if (dropDownList != null)
				{
					int num = 0;
					foreach (ListItem item in dropDownList.Items)
					{
						try
						{
							if (int.Parse(item.Value, CultureInfo.InvariantCulture) == calendarType)
							{
								dropDownList.SelectedIndex = num;
							}
							num++;
						}
						catch (FormatException)
						{
							num++;
						}
					}
				}
				DropDownList dropDownList2 = (DropDownList)FindControl(strPropIDPrefix + "SPS-AltCalendarType");
				if (dropDownList2 != null)
				{
					dropDownList2.SelectedIndex = 0;
				}
				Panel panel = (Panel)FindControl(strPropIDPrefix + "SPS-CalendarType_AdvancedHijriPanel");
				if (dropDownList != null && panel != null)
				{
					if (!dropDownList.SelectedValue.Equals(6.ToString(CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase))
					{
						panel.Visible = false;
					}
					else
					{
						panel.Visible = true;
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1890443u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside UpdateCalendar: " + ex2.ToString());
				throw;
			}
		}
	}

	private void EnableDisableRegionalSettingsControl(bool fEnabled)
	{
		try
		{
			string[] array = new string[10] { "SPS-Locale", "SPS-TimeZone", "SPS-CalendarType", "SPS-AdjustHijriDays", "SPS-AltCalendarType", "SPS-Time24", "SPS-WorkDayStartHour", "SPS-WorkDayEndHour", "SPS-FirstDayOfWeek", "SPS-FirstWeekOfYear" };
			string text = m_strPropertyEditPrefix_Id.Replace('_', '$');
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				DropDownList dropDownList = (DropDownList)FindControl(text + text2);
				if (dropDownList != null)
				{
					dropDownList.Enabled = fEnabled;
				}
			}
			CheckBox checkBox = (CheckBox)FindControl(text + "SPS-ShowWeeks");
			if (checkBox != null)
			{
				checkBox.Enabled = fEnabled;
			}
			CheckBoxList checkBoxList = (CheckBoxList)FindControl(text + "SPS-WorkDays");
			if (checkBoxList != null)
			{
				checkBoxList.Enabled = fEnabled;
			}
			if (!fEnabled)
			{
				string[] array3 = array;
				foreach (string text3 in array3)
				{
					DropDownList dropDownList2 = (DropDownList)FindControl(text + text3);
					switch (text3)
					{
					case "SPS-WorkDayStartHour":
					case "SPS-WorkDayEndHour":
						continue;
					}
					if (dropDownList2 != null && !string.IsNullOrEmpty(dropDownList2.Items[0].Value))
					{
						dropDownList2.Items.Insert(0, new ListItem("", null));
					}
				}
				ResetRegionalSettingDropdowns();
				return;
			}
			string[] array4 = array;
			foreach (string text4 in array4)
			{
				DropDownList dropDownList3 = (DropDownList)FindControl(text + text4);
				switch (text4)
				{
				case "SPS-WorkDayStartHour":
				case "SPS-WorkDayEndHour":
					continue;
				}
				if (dropDownList3 != null && string.IsNullOrEmpty(dropDownList3.Items[0].Value))
				{
					dropDownList3.Items.RemoveAt(0);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890444u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside EnableDisableRegionalSettingsControl: " + ex.ToString());
			throw;
		}
	}

	private void DisableReadOnlyRegionalControls()
	{
		try
		{
			string text = m_strPropertyEditPrefix_Id.Replace('_', '$');
			DropDownList dropDownList = (DropDownList)FindControl(text + "SPS-Locale");
			if (dropDownList != null && !USProvider.IsUserEditable(USProviderContext, CurrentUser, (SPUserSettingsProperty)103))
			{
				dropDownList.Enabled = false;
			}
			DropDownList dropDownList2 = (DropDownList)FindControl(text + "SPS-TimeZone");
			if (dropDownList2 != null && !USProvider.IsUserEditable(USProviderContext, CurrentUser, (SPUserSettingsProperty)101))
			{
				dropDownList2.Enabled = false;
			}
			DropDownList dropDownList3 = (DropDownList)FindControl(text + "SPS-CalendarType");
			if (dropDownList3 != null && !USProvider.IsUserEditable(USProviderContext, CurrentUser, (SPUserSettingsProperty)105))
			{
				dropDownList3.Enabled = false;
			}
			DropDownList dropDownList4 = (DropDownList)FindControl(text + "SPS-AdjustHijriDays");
			if (dropDownList4 != null && !USProvider.IsUserEditable(USProviderContext, CurrentUser, (SPUserSettingsProperty)104))
			{
				dropDownList4.Enabled = false;
			}
			DropDownList dropDownList5 = (DropDownList)FindControl(text + "SPS-AltCalendarType");
			if (dropDownList5 != null && !USProvider.IsUserEditable(USProviderContext, CurrentUser, (SPUserSettingsProperty)106))
			{
				dropDownList5.Enabled = false;
			}
			DropDownList dropDownList6 = (DropDownList)FindControl(text + "SPS-FirstDayOfWeek");
			if (dropDownList6 != null && !USProvider.IsUserEditable(USProviderContext, CurrentUser, (SPUserSettingsProperty)111))
			{
				dropDownList6.Enabled = false;
			}
			DropDownList dropDownList7 = (DropDownList)FindControl(text + "SPS-FirstWeekOfYear");
			if (dropDownList7 != null && !USProvider.IsUserEditable(USProviderContext, CurrentUser, (SPUserSettingsProperty)112))
			{
				dropDownList7.Enabled = false;
			}
			DropDownList dropDownList8 = (DropDownList)FindControl(text + "SPS-WorkDayStartHour");
			if (dropDownList8 != null && !USProvider.IsUserEditable(USProviderContext, CurrentUser, (SPUserSettingsProperty)109))
			{
				dropDownList8.Enabled = false;
			}
			DropDownList dropDownList9 = (DropDownList)FindControl(text + "SPS-WorkDayEndHour");
			if (dropDownList9 != null && !USProvider.IsUserEditable(USProviderContext, CurrentUser, (SPUserSettingsProperty)110))
			{
				dropDownList9.Enabled = false;
			}
			DropDownList dropDownList10 = (DropDownList)FindControl(text + "SPS-Time24");
			if (dropDownList10 != null && !USProvider.IsUserEditable(USProviderContext, CurrentUser, (SPUserSettingsProperty)102))
			{
				dropDownList10.Enabled = false;
			}
			CheckBox checkBox = (CheckBox)FindControl(text + "SPS-ShowWeeks");
			if (checkBox != null && !USProvider.IsUserEditable(USProviderContext, CurrentUser, (SPUserSettingsProperty)107))
			{
				checkBox.Enabled = false;
			}
			CheckBoxList checkBoxList = (CheckBoxList)FindControl(text + "SPS-WorkDays");
			if (checkBoxList != null && !USProvider.IsUserEditable(USProviderContext, CurrentUser, (SPUserSettingsProperty)108))
			{
				checkBoxList.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890445u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside DisableReadOnlyRegionalControls: " + ex.ToString());
			throw;
		}
	}

	private void ResetRegionalSettingDropdowns()
	{
		string[] array = new string[10] { "SPS-Locale", "SPS-TimeZone", "SPS-CalendarType", "SPS-AdjustHijriDays", "SPS-AltCalendarType", "SPS-Time24", "SPS-WorkDayStartHour", "SPS-WorkDayEndHour", "SPS-FirstDayOfWeek", "SPS-FirstWeekOfYear" };
		string text = m_strPropertyEditPrefix_Id.Replace('_', '$');
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (text2.Equals("SPS-AdjustHijriDays"))
			{
				DropDownList dropDownList = (DropDownList)FindControl(text + text2);
				if (dropDownList != null)
				{
					dropDownList.SelectedIndex = 3;
				}
			}
			else
			{
				DropDownList dropDownList2 = (DropDownList)FindControl(text + text2);
				if (dropDownList2 != null)
				{
					dropDownList2.SelectedIndex = 0;
				}
			}
		}
		CheckBox checkBox = (CheckBox)FindControl(text + "SPS-ShowWeeks");
		if (checkBox != null)
		{
			checkBox.Checked = false;
		}
		((CheckBoxList)FindControl(text + "SPS-WorkDays"))?.ClearSelection();
		Panel panel = (Panel)FindControl(text + "SPS-CalendarType_AdvancedHijriPanel");
		if (panel != null)
		{
			panel.Visible = false;
		}
	}

	private void FollowWeb_CheckedChanged(object sender, EventArgs e)
	{
		EnableDisableRegionalSettingsControl(fEnabled: false);
	}

	private void PersonalSettings_CheckedChanged(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				EnableDisableRegionalSettingsControl(fEnabled: true);
				if (!IsAdminProfilePage)
				{
					DisableReadOnlyRegionalControls();
				}
				if (RegionalSettings != null)
				{
					UpdateRegionalSettingsValues();
				}
				else
				{
					SPWeb web = SPContext.GetContext(HttpContext.Current).Web;
					string text = m_strPropertyEditPrefix_Id.Replace('_', '$');
					int num = ((RegionalSettings != null) ? ((int)RegionalSettings.LocaleId) : ((int)web.RegionalSettings.LocaleId));
					DropDownList dropDownList = (DropDownList)FindControl(text + "SPS-Locale");
					if (dropDownList != null)
					{
						for (int i = 0; i < dropDownList.Items.Count; i++)
						{
							if (int.Parse(dropDownList.Items[i].Value, CultureInfo.InvariantCulture) == num)
							{
								dropDownList.SelectedIndex = i;
								break;
							}
						}
					}
					UpdateLocaleDependentFields(num);
					DropDownList dropDownList2 = (DropDownList)FindControl(text + "SPS-TimeZone");
					if (dropDownList2 != null)
					{
						for (int j = 0; j < dropDownList2.Items.Count; j++)
						{
							if (ushort.Parse(dropDownList2.Items[j].Value, CultureInfo.InvariantCulture) == web.RegionalSettings.TimeZone.ID)
							{
								dropDownList2.SelectedIndex = j;
							}
						}
					}
				}
				UpdateTimeFormatPanel();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1890446u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside PersonalSettings_CheckedChanged: " + ex.ToString());
				throw;
			}
		}
	}

	private DropDownList CreateWorkHourControl(string identifier)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			try
			{
				DropDownList dropDownList = new DropDownList();
				dropDownList.ID = identifier;
				dropDownList.Items.Add(new ListItem("", null));
				uint num = (uint)SPContext.GetContext(HttpContext.Current).Web.Locale.LCID;
				SPCalendarType val = (SPCalendarType)0;
				bool flag = false;
				if (RegionalSettings != null)
				{
					val = (SPCalendarType)RegionalSettings.CalendarType;
					flag = RegionalSettings.Time24;
					num = RegionalSettings.LocaleId;
				}
				DateOptions val2 = new DateOptions(num.ToString(CultureInfo.InvariantCulture), val, (string)null, (string)null, (string)null, (string)null, (string)null);
				string[] hoursString = val2.GetHoursString(flag, true);
				for (int i = 0; i < hoursString.Length; i++)
				{
					dropDownList.Items.Add(new ListItem(hoursString[i], i.ToString(CultureInfo.InvariantCulture)));
				}
				return dropDownList;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1890447u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside CreateWorkHourControl: " + ex.ToString());
				throw;
			}
		}
	}

	private void UpdateTimeFormatPanel()
	{
		SPWeb web = SPContext.GetContext(HttpContext.Current).Web;
		string text = m_strPropertyEditPrefix_Id.Replace('_', '$');
		bool bTime = false;
		int nWebLCID = web.Locale.LCID;
		DropDownList dropDownList = (DropDownList)FindControl(text + "SPS-Time24");
		DropDownList dropDownList2 = (DropDownList)FindControl(text + "SPS-Locale");
		if (dropDownList != null)
		{
			if (dropDownList2 != null && int.TryParse(dropDownList2.SelectedValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				nWebLCID = result;
			}
			if (dropDownList.SelectedIndex == 1)
			{
				bTime = true;
			}
			EnableDisableTime24(dropDownList, bTime, nWebLCID);
		}
	}

	private static void EnableDisableTime24(DropDownList ddlTimeFormat, bool bTime24, int nWebLCID)
	{
		if (ddlTimeFormat == null)
		{
			return;
		}
		if (bTime24)
		{
			ddlTimeFormat.SelectedIndex = 1;
			bool enabled = false;
			CultureInfo cultureInfo = new CultureInfo(nWebLCID, useUserOverride: false);
			string[] allDateTimePatterns = cultureInfo.DateTimeFormat.GetAllDateTimePatterns('t');
			string[] array = allDateTimePatterns;
			foreach (string text in array)
			{
				if (text.IndexOf('t') != -1)
				{
					enabled = true;
					break;
				}
			}
			ddlTimeFormat.Enabled = enabled;
		}
		else
		{
			ddlTimeFormat.SelectedIndex = 0;
		}
	}

	private static bool HideTaiwanCalendar(SPWeb spWeb, int localeId)
	{
		try
		{
			bool result = true;
			if (spWeb == null)
			{
				throw new ArgumentNullException("spWeb");
			}
			if (checked(((int)spWeb.Language == 1028 && localeId != 2052 && localeId != 3076 && localeId != 5124) || ((int)spWeb.Language != 2052 && localeId == 1028)))
			{
				CultureInfo cultureInfo = new CultureInfo(1028, useUserOverride: false);
				TaiwanCalendar calendar = new TaiwanCalendar();
				cultureInfo.DateTimeFormat.Calendar = calendar;
				if (cultureInfo.DateTimeFormat.GetEraName(1).Length > 0)
				{
					result = false;
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890448u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside HideTaiwanCalendar: " + ex.ToString());
			throw;
		}
	}

	private static string GetLanguageStringFromLanguageCollection(SPLanguageCollection langs)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		string text = string.Empty;
		foreach (SPLanguage item in (SPBaseCollection)langs)
		{
			SPLanguage val = item;
			text = text + val.LanguageTag + ",";
		}
		return text.TrimEnd(',');
	}

	private Control LoadRegionalOrLanguageSettingControl(ProfileSubtypeProperty property, object[] PropValue)
	{
		//IL_0d57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d86: Invalid comparison between Unknown and I4
		//IL_0d95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Invalid comparison between Unknown and I4
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Expected O, but got Unknown
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			try
			{
				Control result = null;
				string text = m_strPropertyEditPrefix_Id + property.Name;
				if (property.TypeProperty.ProfileType != ProfileType.User)
				{
					throw new ArgumentException(StringResourceManager.GetString((LocStringId)7278));
				}
				UserProfile userProfile = objLoader.LoadedProfile as UserProfile;
				bool flag = PropValue != null && PropValue.GetLength(0) > 0;
				SPWeb web = SPContext.GetContext(HttpContext.Current).Web;
				switch (property.Name)
				{
				case "SPS-MUILanguages":
				{
					LanguagePickerControl languagePickerControl = Page.LoadControl("/" + SPUtility.GetControlTemplatesFolder(SPContext.Current.Site) + "/LanguagePickerControl.ascx") as LanguagePickerControl;
					languagePickerControl.ID = text;
					string uiLangsInitialValue = string.Empty;
					string contentLangsInitialValue = string.Empty;
					if (USProvider != null && LangSettings != null)
					{
						uiLangsInitialValue = GetLanguageStringFromLanguageCollection(LangSettings.PreferredDisplayLanguages);
						contentLangsInitialValue = GetLanguageStringFromLanguageCollection(LangSettings.PreferredContentLanguages);
					}
					if (!Page.IsPostBack)
					{
						if (IsAdminProfilePage)
						{
							if (userProfile != null)
							{
								languagePickerControl.SetInitialValues(userProfile["SPS-MUILanguages"].Value as string, userProfile["SPS-ContentLanguages"].Value as string);
							}
						}
						else
						{
							languagePickerControl.SetInitialValues(uiLangsInitialValue, contentLangsInitialValue);
						}
					}
					languagePickerControl.Provider = USProvider;
					result = languagePickerControl;
					break;
				}
				case "SPS-Locale":
				case "SPS-AltCalendarType":
				case "SPS-Time24":
				{
					DropDownList dropDownList3 = new DropDownList();
					dropDownList3.ToolTip = property.DisplayName;
					dropDownList3.ID = text;
					if (property.Name.Equals("SPS-Locale", StringComparison.OrdinalIgnoreCase))
					{
						if (web != null)
						{
							SPLocaleCollection locales = web.RegionalSettings.Locales;
							foreach (SPLocale item in (SPBaseCollection)locales)
							{
								SPLocale val2 = item;
								uint num2 = (uint)val2.LCID;
								dropDownList3.Items.Add(new ListItem(val2.DisplayName, num2.ToString(CultureInfo.InvariantCulture)));
								if (IsAdminProfilePage)
								{
									string a2 = num2.ToString(CultureInfo.InvariantCulture);
									if (flag && string.Equals(a2, PropValue[0].ToString(), StringComparison.OrdinalIgnoreCase))
									{
										dropDownList3.SelectedIndex = dropDownList3.Items.Count - 1;
									}
								}
								else if (RegionalSettings != null && num2 == RegionalSettings.LocaleId && !Page.IsPostBack)
								{
									dropDownList3.SelectedIndex = dropDownList3.Items.Count - 1;
								}
							}
						}
						dropDownList3.AutoPostBack = true;
						dropDownList3.SelectedIndexChanged += LocaleDropDown_SelectedIndexChanged;
					}
					else if (property.Name.Equals("SPS-AltCalendarType", StringComparison.OrdinalIgnoreCase))
					{
						foreach (SPCalendarType value3 in Enum.GetValues(typeof(SPCalendarType)))
						{
							int lCID2 = web.Locale.LCID;
							bool flag3 = HideTaiwanCalendar(web, lCID2);
							short num3 = (short)value3;
							string value2 = "";
							if ((unchecked((int)value3) == 4 && flag3) || !CALENDAR_TYPES.TryGetValue(value3, out value2))
							{
								continue;
							}
							dropDownList3.Items.Add(new ListItem(value2, num3.ToString(CultureInfo.InvariantCulture)));
							if (IsAdminProfilePage)
							{
								string a3 = num3.ToString(CultureInfo.InvariantCulture);
								if (flag && string.Equals(a3, PropValue[0].ToString(), StringComparison.OrdinalIgnoreCase))
								{
									dropDownList3.SelectedIndex = dropDownList3.Items.Count - 1;
								}
							}
							else if (RegionalSettings != null && num3 == RegionalSettings.AlternateCalendarType && !Page.IsPostBack)
							{
								dropDownList3.SelectedIndex = dropDownList3.Items.Count - 1;
							}
						}
					}
					else if (property.Name.Equals("SPS-Time24", StringComparison.OrdinalIgnoreCase))
					{
						dropDownList3.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)2089)));
						dropDownList3.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)2090)));
						if (!Page.IsPostBack)
						{
							if (IsAdminProfilePage)
							{
								if (flag && string.Equals((string)PropValue[0], "true", StringComparison.OrdinalIgnoreCase))
								{
									dropDownList3.SelectedIndex = 1;
								}
								else
								{
									dropDownList3.SelectedIndex = 0;
								}
							}
							else if (RegionalSettings != null && RegionalSettings.Time24)
							{
								dropDownList3.SelectedIndex = 1;
							}
							else
							{
								dropDownList3.SelectedIndex = 0;
							}
						}
					}
					result = dropDownList3;
					break;
				}
				case "SPS-WorkDays":
				{
					Panel panel4 = new Panel();
					CheckBoxList checkBoxList = new CheckBoxList();
					checkBoxList.RepeatColumns = 7;
					checkBoxList.RepeatDirection = RepeatDirection.Horizontal;
					checkBoxList.ID = text;
					checkBoxList.Items.Add(new ListItem((string)HttpContext.GetGlobalResourceObject("wss", "regionalsetng_DOW_SUN_STR", CultureInfo.CurrentUICulture), "0"));
					checkBoxList.Items.Add(new ListItem((string)HttpContext.GetGlobalResourceObject("wss", "regionalsetng_DOW_MON_STR", CultureInfo.CurrentUICulture), "1"));
					checkBoxList.Items.Add(new ListItem((string)HttpContext.GetGlobalResourceObject("wss", "regionalsetng_DOW_TUE_STR", CultureInfo.CurrentUICulture), "2"));
					checkBoxList.Items.Add(new ListItem((string)HttpContext.GetGlobalResourceObject("wss", "regionalsetng_DOW_WED_STR", CultureInfo.CurrentUICulture), "3"));
					checkBoxList.Items.Add(new ListItem((string)HttpContext.GetGlobalResourceObject("wss", "regionalsetng_DOW_THU_STR", CultureInfo.CurrentUICulture), "4"));
					checkBoxList.Items.Add(new ListItem((string)HttpContext.GetGlobalResourceObject("wss", "regionalsetng_DOW_FRI_STR", CultureInfo.CurrentUICulture), "5"));
					checkBoxList.Items.Add(new ListItem((string)HttpContext.GetGlobalResourceObject("wss", "regionalsetng_DOW_SAT_STR", CultureInfo.CurrentUICulture), "6"));
					string text2 = string.Empty;
					if (IsAdminProfilePage)
					{
						if (flag)
						{
							text2 = DateUtility.BitsToString((short)int.Parse((string)PropValue[0], CultureInfo.InvariantCulture), 7);
						}
					}
					else if (RegionalSettings != null && !Page.IsPostBack)
					{
						text2 = DateUtility.BitsToString(RegionalSettings.WorkDays, 7);
					}
					if (!string.IsNullOrEmpty(text2))
					{
						for (int i = 0; i < checkBoxList.Items.Count; i++)
						{
							checkBoxList.Items[i].Selected = text2[i] == '1';
						}
					}
					Table table = new Table();
					TableRow tableRow = new TableRow();
					TableRow tableRow2 = new TableRow();
					TableCell tableCell = new TableCell();
					TableCell tableCell2 = new TableCell();
					TableCell tableCell3 = new TableCell();
					TableCell tableCell4 = new TableCell();
					TableCell tableCell5 = new TableCell();
					TableCell tableCell6 = new TableCell();
					TableCell tableCell7 = new TableCell();
					TableCell tableCell8 = new TableCell();
					tableCell2.Style.Add(HtmlTextWriterStyle.PaddingRight, "10px");
					tableCell6.Style.Add(HtmlTextWriterStyle.PaddingRight, "10px");
					table.Rows.Add(tableRow);
					table.Rows.Add(tableRow2);
					tableRow.Cells.Add(tableCell);
					tableRow.Cells.Add(tableCell2);
					tableRow.Cells.Add(tableCell3);
					tableRow.Cells.Add(tableCell4);
					tableRow2.Cells.Add(tableCell5);
					tableRow2.Cells.Add(tableCell6);
					tableRow2.Cells.Add(tableCell7);
					tableRow2.Cells.Add(tableCell8);
					tableCell.Controls.Add(new LiteralControl("<span>" + StringResourceManager.GetString((LocStringId)2084) + "</span>"));
					DropDownList dropDownList4 = new DropDownList();
					dropDownList4.ID = m_strPropertyEditPrefix_Id + "SPS-FirstDayOfWeek";
					dropDownList4.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)3171), "0"));
					dropDownList4.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)3165), "1"));
					dropDownList4.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)3166), "2"));
					dropDownList4.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)3167), "3"));
					dropDownList4.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)3168), "4"));
					dropDownList4.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)3169), "5"));
					dropDownList4.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)3170), "6"));
					if (IsAdminProfilePage)
					{
						if (userProfile != null && userProfile["SPS-FirstDayOfWeek"] != null && userProfile["SPS-FirstDayOfWeek"].Count > 0)
						{
							dropDownList4.SelectedIndex = int.Parse(userProfile["SPS-FirstDayOfWeek"].ToString(), CultureInfo.InvariantCulture);
						}
					}
					else if (RegionalSettings != null && !Page.IsPostBack)
					{
						dropDownList4.SelectedIndex = (int)RegionalSettings.FirstDayOfWeek;
					}
					tableCell2.Controls.Add(dropDownList4);
					panel4.Controls.Add(checkBoxList);
					panel4.Controls.Add(new LiteralControl("<br/>"));
					panel4.Controls.Add(table);
					tableCell3.Controls.Add(new LiteralControl("<span>" + StringResourceManager.GetString((LocStringId)2086) + "</span>"));
					DropDownList dropDownList5 = CreateWorkHourControl(m_strPropertyEditPrefix_Id + "SPS-WorkDayStartHour");
					if (IsAdminProfilePage)
					{
						if (userProfile != null && userProfile["SPS-WorkDayStartHour"] != null && userProfile["SPS-WorkDayStartHour"].Count > 0)
						{
							dropDownList5.SelectedIndex = int.Parse(userProfile["SPS-WorkDayStartHour"].ToString(), CultureInfo.InvariantCulture) + 1;
						}
					}
					else if (RegionalSettings != null && !Page.IsPostBack)
					{
						dropDownList5.SelectedIndex = RegionalSettings.WorkDayStartHour + 1;
					}
					tableCell4.Controls.Add(dropDownList5);
					tableCell5.Controls.Add(new LiteralControl("<span>" + StringResourceManager.GetString((LocStringId)2085) + "</span>"));
					DropDownList dropDownList6 = new DropDownList();
					dropDownList6.ID = m_strPropertyEditPrefix_Id + "SPS-FirstWeekOfYear";
					dropDownList6.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)2080), "0"));
					dropDownList6.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)2082), "1"));
					dropDownList6.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)2081), "2"));
					if (IsAdminProfilePage)
					{
						if (userProfile != null && userProfile["SPS-FirstWeekOfYear"] != null && userProfile["SPS-FirstWeekOfYear"].Count > 0)
						{
							dropDownList6.SelectedIndex = int.Parse(userProfile["SPS-FirstWeekOfYear"].ToString(), CultureInfo.InvariantCulture);
						}
					}
					else if (RegionalSettings != null && !Page.IsPostBack)
					{
						dropDownList6.SelectedIndex = RegionalSettings.FirstWeekOfYear;
					}
					tableCell6.Controls.Add(dropDownList6);
					tableCell7.Controls.Add(new LiteralControl("<span>" + StringResourceManager.GetString((LocStringId)2087) + "</span>"));
					DropDownList dropDownList7 = CreateWorkHourControl(m_strPropertyEditPrefix_Id + "SPS-WorkDayEndHour");
					if (IsAdminProfilePage)
					{
						if (userProfile != null && userProfile["SPS-WorkDayEndHour"] != null && userProfile["SPS-WorkDayEndHour"].Count > 0)
						{
							dropDownList7.SelectedIndex = int.Parse(userProfile["SPS-WorkDayEndHour"].ToString(), CultureInfo.InvariantCulture) + 1;
						}
					}
					else if (RegionalSettings != null && !Page.IsPostBack)
					{
						dropDownList7.SelectedIndex = RegionalSettings.WorkDayEndHour + 1;
					}
					tableCell8.Controls.Add(dropDownList7);
					result = panel4;
					break;
				}
				case "SPS-CalendarType":
				{
					Panel panel2 = new Panel();
					DropDownList dropDownList = new DropDownList();
					dropDownList.ID = text;
					dropDownList.AutoPostBack = true;
					dropDownList.SelectedIndexChanged += CalendarTypeDropDown_SelectedIndexChanged;
					foreach (SPCalendarType value4 in Enum.GetValues(typeof(SPCalendarType)))
					{
						int lCID = web.Locale.LCID;
						bool flag2 = HideTaiwanCalendar(web, lCID);
						short num = (short)value4;
						string value = "";
						if ((unchecked((int)value4) == 4 && flag2) || !CALENDAR_TYPES.TryGetValue(value4, out value))
						{
							continue;
						}
						dropDownList.Items.Add(new ListItem(value, num.ToString(CultureInfo.InvariantCulture)));
						if (IsAdminProfilePage)
						{
							string a = num.ToString(CultureInfo.InvariantCulture);
							if (flag && string.Equals(a, PropValue[0].ToString(), StringComparison.OrdinalIgnoreCase))
							{
								dropDownList.SelectedIndex = dropDownList.Items.Count - 1;
							}
						}
						else if (RegionalSettings != null && num == RegionalSettings.CalendarType && !Page.IsPostBack)
						{
							dropDownList.SelectedIndex = dropDownList.Items.Count - 1;
						}
					}
					CheckBox checkBox = new CheckBox();
					checkBox.ID = m_strPropertyEditPrefix_Id + "SPS-ShowWeeks";
					checkBox.Text = StringResourceManager.GetString((LocStringId)2088);
					checkBox.Style.Add(HtmlTextWriterStyle.PaddingTop, "5px");
					checkBox.Style.Add(HtmlTextWriterStyle.PaddingBottom, "5px");
					if (IsAdminProfilePage)
					{
						if (userProfile != null)
						{
							checkBox.Checked = (bool)userProfile["SPS-ShowWeeks"].Value;
						}
					}
					else if (RegionalSettings != null && !Page.IsPostBack)
					{
						checkBox.Checked = RegionalSettings.ShowWeeks;
					}
					panel2.Controls.Add(dropDownList);
					panel2.Controls.Add(new LiteralControl("<br/>"));
					panel2.Controls.Add(checkBox);
					Panel panel3 = new Panel();
					panel3.ID = text + "_AdvancedHijriPanel";
					panel3.Controls.Add(new LiteralControl("<br/>"));
					panel3.Controls.Add(new LiteralControl(HttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2083))));
					panel3.Controls.Add(new LiteralControl("&nbsp;"));
					DropDownList dropDownList2 = new DropDownList();
					dropDownList2.ID = m_strPropertyEditPrefix_Id + "SPS-AdjustHijriDays";
					dropDownList2.Items.Add(new ListItem("-2", "-2"));
					dropDownList2.Items.Add(new ListItem("-1", "-1"));
					dropDownList2.Items.Add(new ListItem("0", "0"));
					dropDownList2.Items.Add(new ListItem("+1", "1"));
					dropDownList2.Items.Add(new ListItem("+2", "2"));
					UserProfile userProfile2 = objLoader.LoadedProfile as UserProfile;
					if (!Page.IsPostBack)
					{
						if (IsAdminProfilePage)
						{
							if (userProfile2 != null && userProfile2["SPS-AdjustHijriDays"].Value != null)
							{
								dropDownList2.SelectedIndex = (int)userProfile2["SPS-AdjustHijriDays"].Value + 2;
							}
							else
							{
								dropDownList2.SelectedIndex = 2;
							}
						}
						else if (RegionalSettings != null)
						{
							dropDownList2.SelectedIndex = RegionalSettings.AdjustHijriDays + 2;
						}
						else
						{
							dropDownList2.SelectedIndex = 2;
						}
					}
					panel3.Controls.Add(dropDownList2);
					panel2.Controls.Add(panel3);
					if (!dropDownList.SelectedValue.Equals(6.ToString(CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase))
					{
						panel3.Visible = false;
					}
					result = panel2;
					break;
				}
				case "SPS-RegionalSettings-FollowWeb":
				{
					Panel panel = new Panel();
					panel.ID = text + "FollowWebPanel";
					RadioButton radioButton = new RadioButton();
					radioButton.GroupName = "FollowWebSettingsGroupName";
					radioButton.Text = StringResourceManager.GetString((LocStringId)2094);
					radioButton.AutoPostBack = true;
					radioButton.ID = text;
					radioButton.CheckedChanged += FollowWeb_CheckedChanged;
					RadioButton radioButton2 = new RadioButton();
					radioButton2.GroupName = "FollowWebSettingsGroupName";
					radioButton2.AutoPostBack = true;
					radioButton2.Text = StringResourceManager.GetString((LocStringId)2095);
					radioButton2.CheckedChanged += PersonalSettings_CheckedChanged;
					if (!Page.IsPostBack)
					{
						if (IsAdminProfilePage)
						{
							if (flag && string.Equals((string)PropValue[0], "false", StringComparison.OrdinalIgnoreCase))
							{
								radioButton2.Checked = true;
								ViewState[radioButton.ID] = false;
							}
							else
							{
								radioButton.Checked = true;
								ViewState[radioButton.ID] = true;
							}
						}
						else if (RegionalSettings == null)
						{
							radioButton.Checked = true;
							ViewState[radioButton.ID] = true;
						}
						else
						{
							radioButton2.Checked = true;
							ViewState[radioButton.ID] = false;
						}
					}
					else if ((bool)ViewState[radioButton.ID])
					{
						radioButton.Checked = true;
						ViewState[radioButton.ID] = true;
					}
					else
					{
						radioButton2.Checked = true;
						ViewState[radioButton.ID] = false;
					}
					panel.Controls.Add(radioButton);
					panel.Controls.Add(new LiteralControl("<br/>"));
					panel.Controls.Add(radioButton2);
					result = panel;
					break;
				}
				}
				return result;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1890449u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside LoadRegionalOrLanguageSettingControl: " + ex.ToString());
				throw;
			}
		}
	}

	private object GetRegionalOrLanguageSettingsValueObject(UserProfile userProfile, ProfileSubtypeProperty property)
	{
		if (userProfile == null)
		{
			throw new ArgumentNullException("userProfile");
		}
		object obj = null;
		string id = m_strPropertyEditPrefix_Id.Replace('_', '$') + property.Name;
		string strPropType = property.CoreProperty.Type.ToLowerInvariant();
		switch (property.Name)
		{
		case "SPS-MUILanguages":
		{
			LanguagePickerControl languagePickerControl = (LanguagePickerControl)FindControl(id);
			obj = languagePickerControl.UILanguages;
			ProfileValueCollectionBase profileValueCollection = userProfile.GetProfileValueCollection("SPS-ContentLanguages");
			profileValueCollection.Value = languagePickerControl.ContentLanguages;
			break;
		}
		case "SPS-Locale":
		case "SPS-CalendarType":
		case "SPS-AltCalendarType":
		{
			DropDownList dropDownList = (DropDownList)FindControl(id);
			obj = GetValueObject(dropDownList.SelectedValue, strPropType, property);
			if (string.IsNullOrEmpty((string)obj))
			{
				obj = null;
			}
			break;
		}
		case "SPS-Time24":
		{
			DropDownList dropDownList2 = (DropDownList)FindControl(id);
			obj = ((dropDownList2.SelectedIndex != 0) ? ((object)true) : ((object)false));
			break;
		}
		case "SPS-WorkDays":
		{
			CheckBoxList checkBoxList = (CheckBoxList)FindControl(id);
			int num = 0;
			foreach (ListItem item in checkBoxList.Items)
			{
				num = (num << 1) | (item.Selected ? 1 : 0);
			}
			if (num != 0)
			{
				obj = num;
			}
			SetUserProfilePropertyValueFromDropDownListControl(userProfile, "SPS-FirstDayOfWeek");
			SetUserProfilePropertyValueFromDropDownListControl(userProfile, "SPS-FirstWeekOfYear");
			SetUserProfilePropertyValueFromDropDownListControl(userProfile, "SPS-WorkDayStartHour");
			SetUserProfilePropertyValueFromDropDownListControl(userProfile, "SPS-WorkDayEndHour");
			break;
		}
		case "SPS-RegionalSettings-FollowWeb":
		{
			RadioButton radioButton = (RadioButton)FindControl(id);
			obj = ((!radioButton.Checked) ? ((object)false) : ((object)true));
			break;
		}
		default:
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)7279));
		case "SPS-AdjustHijriDays":
			break;
		}
		if (property.Name.Equals("SPS-CalendarType", StringComparison.OrdinalIgnoreCase))
		{
			DropDownList dropDownList3 = (DropDownList)FindControl(m_strPropertyEditPrefix_Id + "SPS-AdjustHijriDays");
			ProfileValueCollectionBase profileValueCollection2 = userProfile.GetProfileValueCollection("SPS-AdjustHijriDays");
			string text = obj as string;
			if (!string.IsNullOrEmpty(text) && text.Equals(6.ToString(CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase))
			{
				profileValueCollection2.Value = dropDownList3.SelectedValue;
			}
			else if (profileValueCollection2.Value != null)
			{
				profileValueCollection2.Value = null;
			}
			CheckBox checkBox = (CheckBox)FindControl(m_strPropertyEditPrefix_Id + "SPS-ShowWeeks");
			profileValueCollection2 = userProfile.GetProfileValueCollection("SPS-ShowWeeks");
			profileValueCollection2.Value = checkBox.Checked;
		}
		return obj;
	}

	private void SetUserProfilePropertyValueFromDropDownListControl(UserProfile userProfile, string propertyName)
	{
		DropDownList dropDownList = (DropDownList)FindControl(m_strPropertyEditPrefix_Id + propertyName);
		ProfileValueCollectionBase profileValueCollection = userProfile.GetProfileValueCollection(propertyName);
		if (dropDownList.SelectedIndex >= 0)
		{
			profileValueCollection.Value = dropDownList.SelectedItem.Value;
		}
		else if (profileValueCollection.Value != null)
		{
			profileValueCollection.Value = null;
		}
	}

	private void UpdateRegionalSettingsValues()
	{
		checked
		{
			try
			{
				SPWeb web = SPContext.GetContext(HttpContext.Current).Web;
				string text = m_strPropertyEditPrefix_Id.Replace('_', '$');
				DropDownList dropDownList = (DropDownList)FindControl(text + "SPS-TimeZone");
				if (dropDownList != null)
				{
					bool flag = false;
					for (int i = 0; i < dropDownList.Items.Count; i++)
					{
						if (ushort.Parse(dropDownList.Items[i].Value, CultureInfo.InvariantCulture) == RegionalSettings.TimeZone.ID)
						{
							dropDownList.SelectedIndex = i;
							flag = true;
						}
					}
					if (!flag)
					{
						for (int j = 0; j < dropDownList.Items.Count; j++)
						{
							if (ushort.Parse(dropDownList.Items[j].Value, CultureInfo.InvariantCulture) == web.RegionalSettings.TimeZone.ID)
							{
								dropDownList.SelectedIndex = j;
							}
						}
					}
				}
				DropDownList dropDownList2 = (DropDownList)FindControl(text + "SPS-Locale");
				if (dropDownList2 != null)
				{
					for (int k = 0; k < dropDownList2.Items.Count; k++)
					{
						if (uint.Parse(dropDownList2.Items[k].Value, CultureInfo.InvariantCulture) == RegionalSettings.LocaleId)
						{
							dropDownList2.SelectedIndex = k;
						}
					}
				}
				DropDownList dropDownList3 = (DropDownList)FindControl(text + "SPS-Time24");
				if (dropDownList != null)
				{
					if (RegionalSettings.Time24)
					{
						dropDownList3.SelectedIndex = 1;
					}
					else
					{
						dropDownList3.SelectedIndex = 0;
					}
				}
				DropDownList dropDownList4 = (DropDownList)FindControl(text + "SPS-CalendarType");
				if (dropDownList4 != null)
				{
					for (int l = 0; l < dropDownList4.Items.Count; l++)
					{
						if (short.Parse(dropDownList4.Items[l].Value, CultureInfo.InvariantCulture) == RegionalSettings.CalendarType)
						{
							dropDownList4.SelectedIndex = l;
						}
					}
				}
				Panel panel = (Panel)FindControl(text + "SPS-CalendarType_AdvancedHijriPanel");
				if (panel != null)
				{
					if (RegionalSettings.CalendarType == 6)
					{
						DropDownList dropDownList5 = (DropDownList)FindControl(text + "SPS-AdjustHijriDays");
						if (dropDownList5 != null)
						{
							dropDownList5.SelectedIndex = RegionalSettings.AdjustHijriDays + 2;
						}
						panel.Visible = true;
					}
					else
					{
						panel.Visible = false;
					}
				}
				DropDownList dropDownList6 = (DropDownList)FindControl(text + "SPS-AltCalendarType");
				if (dropDownList6 != null)
				{
					for (int m = 0; m < dropDownList6.Items.Count; m++)
					{
						if (short.Parse(dropDownList6.Items[m].Value, CultureInfo.InvariantCulture) == RegionalSettings.AlternateCalendarType)
						{
							dropDownList6.SelectedIndex = m;
						}
					}
				}
				CheckBox checkBox = (CheckBox)FindControl(text + "SPS-ShowWeeks");
				if (checkBox != null)
				{
					if (RegionalSettings.ShowWeeks)
					{
						checkBox.Checked = true;
					}
					else
					{
						checkBox.Checked = false;
					}
				}
				DropDownList dropDownList7 = (DropDownList)FindControl(text + "SPS-FirstWeekOfYear");
				if (dropDownList7 != null)
				{
					for (int n = 0; n < dropDownList7.Items.Count; n++)
					{
						if (short.Parse(dropDownList7.Items[n].Value, CultureInfo.InvariantCulture) == RegionalSettings.FirstWeekOfYear)
						{
							dropDownList7.SelectedIndex = n;
						}
					}
				}
				DropDownList dropDownList8 = (DropDownList)FindControl(text + "SPS-FirstDayOfWeek");
				if (dropDownList7 != null)
				{
					for (int num = 0; num < dropDownList8.Items.Count; num++)
					{
						if (uint.Parse(dropDownList8.Items[num].Value, CultureInfo.InvariantCulture) == RegionalSettings.FirstDayOfWeek)
						{
							dropDownList8.SelectedIndex = num;
						}
					}
				}
				CheckBoxList checkBoxList = (CheckBoxList)FindControl(text + "SPS-WorkDays");
				if (checkBoxList != null)
				{
					string text2 = DateUtility.BitsToString(RegionalSettings.WorkDays, 7);
					for (int num2 = 0; num2 < checkBoxList.Items.Count; num2++)
					{
						checkBoxList.Items[num2].Selected = text2[num2] == '1';
					}
				}
				DropDownList dropDownList9 = (DropDownList)FindControl(text + "SPS-WorkDayStartHour");
				if (dropDownList9 != null)
				{
					for (int num3 = 1; num3 < dropDownList9.Items.Count; num3++)
					{
						if (short.Parse(dropDownList9.Items[num3].Value, CultureInfo.InvariantCulture) == RegionalSettings.WorkDayStartHour)
						{
							dropDownList9.SelectedIndex = num3;
						}
					}
				}
				DropDownList dropDownList10 = (DropDownList)FindControl(text + "SPS-WorkDayEndHour");
				if (dropDownList10 == null)
				{
					return;
				}
				for (int num4 = 1; num4 < dropDownList10.Items.Count; num4++)
				{
					if (short.Parse(dropDownList10.Items[num4].Value, CultureInfo.InvariantCulture) == RegionalSettings.WorkDayEndHour)
					{
						dropDownList10.SelectedIndex = num4;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1890451u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside UpdateRegionalSettingsValues: " + ex.ToString());
				throw;
			}
		}
	}

	private void SetUserLanguageAndRegionalSettings()
	{
		try
		{
			SPWeb web = SPContext.GetContext(HttpContext.Current).Web;
			string text = m_strPropertyEditPrefix_Id.Replace('_', '$');
			SPRegionalSettings val = null;
			RadioButton radioButton = (RadioButton)FindControl(text + "SPS-RegionalSettings-FollowWeb");
			if (radioButton != null)
			{
				if (!radioButton.Checked)
				{
					val = GetSelectedRegionalSettings(web, text);
				}
				USProvider.UpdateUserRegionalSettings(USProviderContext, CurrentUser, val);
			}
			LanguagePickerControl languagePickerControl = (LanguagePickerControl)FindControl(text + "SPS-MUILanguages");
			if (languagePickerControl != null)
			{
				USProvider.UpdateUserLanguageSettings(USProviderContext, CurrentUser, languagePickerControl.UILanguages, languagePickerControl.ContentLanguages);
			}
		}
		catch (PropertyNotEditableException ex)
		{
			ULS.SendTraceTag(22620294u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "ProfileUI: SetUserLanguageAndRegionalSettings failed because property is not editable: {0}", ex.StackTrace);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1890452u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside SetUserLanguageAndRegionalSettings: " + ex2.ToString());
			throw;
		}
	}

	private SPRegionalSettings GetSelectedRegionalSettings(SPWeb web, string strPropIDNoClientIdPrefix)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		SPRegionalSettings val = new SPRegionalSettings(web, true);
		DropDownList timezoneDdl = (DropDownList)FindControl(strPropIDNoClientIdPrefix + "SPS-TimeZone");
		GetSelectedTimeZone(val, timezoneDdl);
		DropDownList dropDownList = (DropDownList)FindControl(strPropIDNoClientIdPrefix + "SPS-Locale");
		if (dropDownList != null && dropDownList.Enabled)
		{
			val.LocaleId = uint.Parse(dropDownList.SelectedValue, CultureInfo.InvariantCulture);
		}
		DropDownList time24Ddl = (DropDownList)FindControl(strPropIDNoClientIdPrefix + "SPS-Time24");
		GetSelectedTime24(val, time24Ddl);
		DropDownList calendarDdl = (DropDownList)FindControl(strPropIDNoClientIdPrefix + "SPS-CalendarType");
		GetSelectedCalendarTye(val, strPropIDNoClientIdPrefix, calendarDdl);
		DropDownList dropDownList2 = (DropDownList)FindControl(strPropIDNoClientIdPrefix + "SPS-AltCalendarType");
		if (dropDownList2 != null && dropDownList2.Enabled)
		{
			val.AlternateCalendarType = short.Parse(dropDownList2.SelectedValue, CultureInfo.InvariantCulture);
		}
		CheckBox checkBox = (CheckBox)FindControl(strPropIDNoClientIdPrefix + "SPS-ShowWeeks");
		if (checkBox != null && checkBox.Enabled)
		{
			val.ShowWeeks = checkBox.Checked;
		}
		DropDownList dropDownList3 = (DropDownList)FindControl(strPropIDNoClientIdPrefix + "SPS-FirstWeekOfYear");
		if (dropDownList3 != null && dropDownList3.Enabled)
		{
			val.FirstWeekOfYear = short.Parse(dropDownList3.SelectedValue, CultureInfo.InvariantCulture);
		}
		DropDownList dropDownList4 = (DropDownList)FindControl(strPropIDNoClientIdPrefix + "SPS-FirstDayOfWeek");
		if (dropDownList4 != null && dropDownList4.Enabled)
		{
			val.FirstDayOfWeek = uint.Parse(dropDownList4.SelectedValue, CultureInfo.InvariantCulture);
		}
		CheckBoxList workDaysCbl = (CheckBoxList)FindControl(strPropIDNoClientIdPrefix + "SPS-WorkDays");
		GetSelectedWorkDays(val, workDaysCbl);
		DropDownList dropDownList5 = (DropDownList)FindControl(strPropIDNoClientIdPrefix + "SPS-WorkDayStartHour");
		if (dropDownList5 != null && dropDownList5.Enabled && dropDownList5.SelectedIndex > 0)
		{
			val.WorkDayStartHour = short.Parse(dropDownList5.SelectedValue, CultureInfo.InvariantCulture);
		}
		DropDownList dropDownList6 = (DropDownList)FindControl(strPropIDNoClientIdPrefix + "SPS-WorkDayEndHour");
		if (dropDownList6 != null && dropDownList6.Enabled && dropDownList6.SelectedIndex > 0)
		{
			val.WorkDayEndHour = short.Parse(dropDownList6.SelectedValue, CultureInfo.InvariantCulture);
		}
		return val;
	}

	private static void GetSelectedTimeZone(SPRegionalSettings newRegionalSettings, DropDownList timezoneDdl)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		if (timezoneDdl == null || !timezoneDdl.Enabled)
		{
			return;
		}
		foreach (SPTimeZone item in (SPBaseCollection)SPRegionalSettings.GlobalTimeZones)
		{
			SPTimeZone val = item;
			if (val.ID == ushort.Parse(timezoneDdl.SelectedValue, CultureInfo.InvariantCulture))
			{
				newRegionalSettings.TimeZone.ID = val.ID;
			}
		}
	}

	private static void GetSelectedTime24(SPRegionalSettings newRegionalSettings, DropDownList time24Ddl)
	{
		if (time24Ddl != null && (time24Ddl.Enabled || !string.IsNullOrEmpty(time24Ddl.SelectedValue)))
		{
			if (time24Ddl.SelectedIndex == 0)
			{
				newRegionalSettings.Time24 = false;
			}
			else
			{
				newRegionalSettings.Time24 = true;
			}
		}
	}

	private static void GetSelectedWorkDays(SPRegionalSettings newRegionalSettings, CheckBoxList workDaysCbl)
	{
		if (workDaysCbl == null || !workDaysCbl.Enabled)
		{
			return;
		}
		int num = 0;
		foreach (ListItem item in workDaysCbl.Items)
		{
			num = (num << 1) | (item.Selected ? 1 : 0);
		}
		newRegionalSettings.WorkDays = checked((short)num);
	}

	private void GetSelectedCalendarTye(SPRegionalSettings newRegionalSettings, string strPropIDNoClientIdPrefix, DropDownList calendarDdl)
	{
		if (calendarDdl == null || !calendarDdl.Enabled)
		{
			return;
		}
		newRegionalSettings.CalendarType = short.Parse(calendarDdl.SelectedValue, CultureInfo.InvariantCulture);
		if (newRegionalSettings.CalendarType == 6)
		{
			DropDownList dropDownList = (DropDownList)FindControl(strPropIDNoClientIdPrefix + "SPS-AdjustHijriDays");
			if (dropDownList.Enabled)
			{
				newRegionalSettings.AdjustHijriDays = checked((short)(dropDownList.SelectedIndex - 2));
			}
		}
	}

	private static void SetMinMaxDateTime(ref DateTimeControl dateTimeControl, SPCalendarType calendar)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected I4, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		dateTimeControl.MinDate = new DateTime(1900, 1, 1);
		switch (calendar - 1)
		{
		case 0:
			dateTimeControl.MaxDate = new DateTime(8900, 12, 31);
			return;
		case 5:
			dateTimeControl.MaxDate = new DateTime(3999, 12, 20);
			return;
		case 7:
			dateTimeControl.MaxDate = new DateTime(2239, 9, 29);
			return;
		case 2:
			dateTimeControl.MaxDate = new DateTime(2087, 12, 31);
			return;
		case 4:
		case 6:
			dateTimeControl.MaxDate = new DateTime(3999, 12, 31);
			return;
		case 3:
			dateTimeControl.MinDate = new DateTime(1912, 1, 1);
			dateTimeControl.MaxDate = new DateTime(8900, 12, 31);
			return;
		case 1:
			return;
		}
		if ((int)calendar == 16)
		{
			dateTimeControl.MaxDate = new DateTime(3999, 12, 21);
		}
	}

	private string GenerateMultiValueHighlighErrorScript()
	{
		return "\r\nfunction RTE_FixError(HighlightedSpan)\r\n{\r\n    if (null == HighlightedSpan) return;\r\n\r\n    var strInstructionStringToRemove = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(FixInstructionString) + "\";\r\n    var strPrompt = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)2016)) + "\";\r\n    strPrompt = strPrompt.replace(/\\{0\\}/gi, HighlightedSpan.title);\r\n    strPrompt = strPrompt.replace(new RegExp(strInstructionStringToRemove,'gi'), \"\"); \r\n    var strFixed = prompt(strPrompt, unescape(HighlightedSpan.innerHTML));\r\n    if (strFixed != null && strFixed != HighlightedSpan.innerHTML)\r\n    {\r\n        var outterSpan = HighlightedSpan.parentNode;\r\n        outterSpan.innerHTML= escape(strFixed);\r\n    }\r\n} \r\n";
	}

	private Control LoadEditValidationControl(ProfileSubtypeProperty prop, string strValidControl)
	{
		try
		{
			if (prop.CoreProperty.Type.Equals("date", StringComparison.OrdinalIgnoreCase) || prop.CoreProperty.Type.Equals("date time", StringComparison.OrdinalIgnoreCase))
			{
				return null;
			}
			InputFormCustomValidator inputFormCustomValidator = new InputFormCustomValidator();
			inputFormCustomValidator.ID = m_strPropertyValidatorPrefix_Id + prop.Name;
			inputFormCustomValidator.ControlToValidate = strValidControl;
			if (m_objProperties[prop.CoreProperty.Type].IsHTML)
			{
				inputFormCustomValidator.ControlToValidate = null;
			}
			inputFormCustomValidator.ColumnSpan = checked(Colspan - 1).ToString(CultureInfo.CurrentCulture);
			string defaultErrorMessage = GetDefaultErrorMessage(objLoader.LoadedProfileManager, prop, m_objProperties[prop.CoreProperty.Type], fIgnoreMultivalue: false);
			if (defaultErrorMessage == null)
			{
				return null;
			}
			inputFormCustomValidator.ErrorMessage = defaultErrorMessage;
			return inputFormCustomValidator;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890453u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside LoadEditValidationControl: " + ex.ToString());
			throw;
		}
	}

	internal static string GetDefaultErrorMessage(ProfileManagerBase profileManager, ProfileSubtypeProperty prop, PropertyDataType propDataType, bool fIgnoreMultivalue)
	{
		try
		{
			string text = null;
			if (prop.CoreProperty.IsMultivalued && !fIgnoreMultivalue)
			{
				text = ((!propDataType.IsURL) ? StringResourceManager.GetString((LocStringId)2015) : StringResourceManager.GetString((LocStringId)2011));
			}
			else
			{
				switch (prop.CoreProperty.Type.ToLower(CultureInfo.InvariantCulture))
				{
				case "float":
					text = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)2006), new object[2]
					{
						double.MinValue,
						double.MaxValue
					});
					break;
				case "big integer":
					text = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)2005), new object[2]
					{
						long.MinValue,
						long.MaxValue
					});
					break;
				case "integer":
					text = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)2005), new object[2]
					{
						int.MinValue,
						int.MaxValue
					});
					break;
				case "date time":
					text = StringResourceManager.GetString((LocStringId)2741) + " " + string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)2742), new object[1] { SiteInfo.GetExampleDateTimeFormat() });
					break;
				case "date":
					text = StringResourceManager.GetString((LocStringId)2741) + " " + string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)2742), new object[1] { SiteInfo.GetExampleDateFormat() });
					break;
				case "datenoyear":
					text = StringResourceManager.GetString((LocStringId)2741) + " " + string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)2742), new object[1] { SiteInfo.GetExampleDateNoYearFormat() });
					break;
				case "boolean":
					text = null;
					break;
				default:
					text = StringResourceManager.GetString((LocStringId)2027);
					if (prop.Name == "PersonalSpace")
					{
						break;
					}
					if (propDataType.IsPerson)
					{
						if (profileManager.AccountNameFormat.Equals(UserFormat.NTAccountName))
						{
							text = StringResourceManager.GetString((LocStringId)2013);
						}
						else if (profileManager.AccountNameFormat.Equals(UserFormat.UserPrincipalName))
						{
							text = StringResourceManager.GetString((LocStringId)2014);
						}
					}
					else if (propDataType.IsURL)
					{
						text = StringResourceManager.GetString((LocStringId)2011);
					}
					else
					{
						_ = propDataType.IsHTML;
					}
					break;
				}
			}
			return text;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890454u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside GetDefaultErrorMessage: " + ex.ToString());
			throw;
		}
	}

	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	protected List<Guid> GetValuesFromTaxonomyControl(PropertyBase prop, TaxonomyWebTaggingControl control)
	{
		try
		{
			if (control == null)
			{
				return null;
			}
			List<Guid> list = new List<Guid>();
			if (!string.IsNullOrEmpty(control.Text))
			{
				if (control.Validate(out var reason))
				{
					List<Term> validatedTerms = control.GetValidatedTerms();
					foreach (Term item in validatedTerms)
					{
						_ = item.Id;
						if (item.Id != Guid.Empty)
						{
							list.Add(item.Id);
						}
					}
				}
				else
				{
					BaseValidator baseValidator = (BaseValidator)FindControl(m_strPropertyValidatorPrefix_Id + prop.Name);
					if (baseValidator.IsValid)
					{
						baseValidator.IsValid = false;
						baseValidator.ErrorMessage = reason;
					}
				}
			}
			return list;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890455u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside GetValuesFromTaxonomyControl: " + ex.ToString());
			throw;
		}
	}

	private TableRow[] AddSectionRow(string strHeading, bool bIsFirstRow)
	{
		try
		{
			TableRow[] array = new TableRow[2];
			TableRow tableRow = new TableRow();
			TableCell tableCell = new TableCell();
			if (!bIsFirstRow)
			{
				array[0] = AddSpacerRow(5, 60);
				array[1] = tableRow;
			}
			else
			{
				array[0] = tableRow;
				array[1] = null;
			}
			tblMain.Rows.Add(tableRow);
			tableRow.CssClass = "ms-WPHeader";
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
			System.Web.UI.WebControls.Label label = new System.Web.UI.WebControls.Label();
			if (UseProfileStyles)
			{
				htmlGenericControl.Attributes.Add("class", "ms-WPTitle");
				htmlGenericControl.Style.Add(HtmlTextWriterStyle.PaddingLeft, "0");
				htmlGenericControl.Style.Add(HtmlTextWriterStyle.PaddingRight, "0");
			}
			label.Text = HttpUtility.HtmlEncode(strHeading);
			htmlGenericControl.Controls.Add(label);
			tableCell.Controls.Add(htmlGenericControl);
			tableCell.ColumnSpan = Colspan;
			tableRow.Controls.Add(tableCell);
			TableCell tableCell2 = new TableCell();
			tableRow.Controls.Add(tableCell2);
			tblMain.Rows.Add(tableRow);
			tableCell2.CssClass = "ms-vh ms-bold";
			tableCell2.Style.Add("padding-left", "10px");
			tableCell2.Style.Add("padding-right", "10px");
			tableCell2.Style.Add("padding-bottom", "2px");
			tableCell2.Style.Add("padding-top", "8px");
			tableCell2.Controls.Add(new LiteralControl(HttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2031))));
			return array;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890456u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside AddSectionRow: " + ex.ToString());
			throw;
		}
	}

	private TableRow AddSpacer()
	{
		try
		{
			TableRow tableRow = new TableRow();
			TableCell tableCell = new TableCell();
			tableCell.CssClass = "ms-rightAlign";
			tableCell.ColumnSpan = 2;
			tableCell.Height = 6;
			tableRow.Controls.Add(tableCell);
			tableCell = new TableCell();
			tableCell.ColumnSpan = 2;
			tableCell.Height = 6;
			tableCell.CssClass = "ms-authoringcontrols";
			tableRow.Controls.Add(tableCell);
			if (!IsO15AndProfileEditor())
			{
				tblMain.Rows.Add(tableRow);
			}
			return tableRow;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890457u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside AddSpacer: " + ex.ToString());
			throw;
		}
	}

	private void AddProfileSubtypeDropDown()
	{
		try
		{
			if (m_SubtypeCollection == null)
			{
				_FillSubtypeCollection();
			}
			if (m_SubtypeCollection == null || !IsEditMode || m_SubtypeCollection.Count <= 1)
			{
				return;
			}
			DropDownList dropDownList = new DropDownList();
			dropDownList.ID = "SubtypesDropDownCtrl";
			dropDownList.Text = StringResourceManager.GetString((LocStringId)7907);
			dropDownList.SelectedIndexChanged += SubtypeDropDown_SelectedIndexChanged;
			dropDownList.AutoPostBack = true;
			foreach (ProfileSubtype item in m_SubtypeCollection)
			{
				dropDownList.Items.Add(new ListItem(item.DisplayName, item.Name));
			}
			if (m_subtypeSelection != null)
			{
				dropDownList.SelectedValue = m_subtypeSelection.Name;
			}
			else
			{
				dropDownList.SelectedIndex = 0;
			}
			string s = StringResourceManager.GetString((LocStringId)7907);
			Controls.Add(new LiteralControl("<span>" + HttpUtility.HtmlEncode(s) + "</span>"));
			Controls.Add(dropDownList);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890458u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside AddProfileSubtypeDropDown: " + ex.ToString());
			throw;
		}
	}

	private void SubtypeDropDown_SelectedIndexChanged(object sender, EventArgs e)
	{
		LoadProfileTable();
	}

	protected string _GetSelectedSubtypeName()
	{
		DropDownList dropDownList = (DropDownList)FindControl("SubtypesDropDownCtrl");
		if (dropDownList != null)
		{
			return dropDownList.SelectedValue;
		}
		return string.Empty;
	}

	private void _FillSubtypeCollection()
	{
		ProfileSubtypeManager profileSubtypeManager = ProfileSubtypeManager.Get(CurrentApplicationProxy, CurrentPartitionId);
		if (profileSubtypeManager != null)
		{
			m_SubtypeCollection = profileSubtypeManager.GetSubtypesForProfileType(m_propProfileType);
		}
	}

	private void MemberIncludeReports_CheckedChanged(object sender, EventArgs e)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		try
		{
			PeopleEditor val = (PeopleEditor)FindControl(m_strOrganizationLeaders_Id);
			if (val.Accounts.Count <= 0)
			{
				return;
			}
			UserProfileManager userProfileManager = new UserProfileManager(CurrentApplicationProxy, CurrentPartitionId);
			PeopleEditor val2 = (PeopleEditor)FindControl(m_strOrganizationMembers_Id);
			string text = val2.CommaSeparatedAccounts;
			bool flag = true;
			if (!string.IsNullOrEmpty(text))
			{
				flag = false;
			}
			foreach (string account in val.Accounts)
			{
				UserProfile userProfile = userProfileManager.GetUserProfile(account);
				UserProfile[] array = ((!((sender as CheckBox).ID == m_strOrganizationMembersIncludeDirectReports_Id)) ? userProfile.GetExtendedReports() : userProfile.GetDirectReports());
				UserProfile[] array2 = array;
				foreach (UserProfile userProfile2 in array2)
				{
					if (flag)
					{
						flag = false;
					}
					else
					{
						text += ",";
					}
					text += (string)userProfile2["AccountName"].Value;
				}
			}
			val2.CommaSeparatedAccounts = text;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890459u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside MemberIncludeReports_CheckedChanged: " + ex.ToString());
			throw;
		}
	}

	[Obsolete("This method is no longer supported.")]
	private void AddOrganizationUsersRow(Control ctrlValue, OrganizationMembershipType type)
	{
		try
		{
			if (IsEditMode)
			{
				TableRow tableRow = new TableRow();
				TableCell tableCell = new TableCell();
				TableCell tableCell2 = new TableCell();
				TableCell tableCell3 = new TableCell();
				TableCell tableCell4 = new TableCell();
				TableRow tableRow2 = new TableRow();
				TableCell tableCell5 = new TableCell();
				tblMain.Rows.Add(tableRow);
				tableCell.ColumnSpan = 4;
				tableCell.CssClass = "ms-sectionline";
				tableCell.Height = 1;
				tableCell2.Controls.Add(new LiteralControl("<img alt=\"\" src=\"/_layouts/images/empty.gif\" />"));
				tableRow.Controls.Add(tableCell);
				AddSpacer();
				tableRow = new TableRow();
				tblMain.Rows.Add(tableRow);
				tableRow2.Cells.Add(new TableCell());
				tableRow2.Cells.Add(new TableCell());
				tableCell5.ColumnSpan = 2;
				tableRow2.Cells.Add(tableCell5);
				if (IsEditMode)
				{
					tableCell2.CssClass = "ms-rightAlign";
					tableCell3.CssClass = "ms-authoringcontrols";
					tableCell5.CssClass = "ms-authoringcontrols";
				}
				else
				{
					tableCell2.CssClass = "ms-profilelabel ms-rightAlign";
					tableCell3.CssClass = "ms-profilebody";
					tableCell5.CssClass = "ms-profilebody";
				}
				tableCell3.Style.Add("padding-left", "10px");
				tableCell3.Style.Add("padding-right", "10px");
				tableCell4.CssClass = "ms-authoringcontrols";
				tableCell4.Style.Add("padding-left", "10px");
				tableCell4.Style.Add("padding-right", "10px");
				tableCell2.Style.Add("white-space", "nowrap");
				tableCell2.VerticalAlign = VerticalAlign.Top;
				tableCell3.VerticalAlign = VerticalAlign.Top;
				tableCell4.VerticalAlign = VerticalAlign.Top;
				if (ShowMappedIcon)
				{
					TableCell cell = new TableCell();
					tableRow.Cells.Add(cell);
				}
				if (ShowWarningIcon)
				{
					TableCell cell2 = new TableCell();
					tableRow.Cells.Add(cell2);
				}
				string text = null;
				switch (type)
				{
				case OrganizationMembershipType.Leader:
				{
					text = StringResourceManager.GetString((LocStringId)1870);
					CheckBox checkBox = new CheckBox();
					checkBox.Text = StringResourceManager.GetString((LocStringId)1992);
					checkBox.ID = m_strOrganizationMembersIncludeDirectReports_Id;
					checkBox.AutoPostBack = true;
					checkBox.CheckedChanged += MemberIncludeReports_CheckedChanged;
					tableCell5.Controls.Add(checkBox);
					tableCell5.Controls.Add(new LiteralControl("<br/>"));
					CheckBox checkBox2 = new CheckBox();
					checkBox2.Text = StringResourceManager.GetString((LocStringId)1993);
					checkBox2.ID = m_strOrganizationMembersIncludeExtendedReports_Id;
					checkBox2.AutoPostBack = true;
					checkBox2.CheckedChanged += MemberIncludeReports_CheckedChanged;
					tableCell5.Controls.Add(checkBox2);
					tblMain.Rows.Add(tableRow2);
					break;
				}
				case OrganizationMembershipType.Member:
					text = StringResourceManager.GetString((LocStringId)1869);
					break;
				default:
					text = StringResourceManager.GetString((LocStringId)1869);
					break;
				}
				tableCell2.Controls.Add(new LiteralControl("<span>" + HttpUtility.HtmlEncode(text) + HttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)1745)) + "</span>"));
				tableRow.Cells.Add(tableCell2);
				tableRow.CssClass = string.Empty;
				tableCell3.Controls.Add(ctrlValue);
				tableRow.Cells.Add(tableCell3);
				if (ShowPrivacyWarningIcon)
				{
					TableCell cell3 = new TableCell();
					tableRow.Cells.Add(cell3);
				}
				tableRow.Cells.Add(tableCell4);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890460u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside AddOrganizationUsersRow: " + ex.ToString());
			throw;
		}
	}

	private List<TableRow> AddPropertyRow(ProfileSubtypeProperty prop, Control ctrlValue, Control ctrlValid, bool bIsValueOnly, bool isFirstPropertyRow)
	{
		//IL_0c18: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			try
			{
				TableRow tableRow = new TableRow();
				TableCell tableCell = new TableCell();
				TableCell tableCell2 = new TableCell();
				TableCell tableCell3 = new TableCell();
				TableCell tableCell4 = new TableCell();
				List<TableRow> list = new List<TableRow>();
				if (IsO15AndProfileEditor())
				{
					list.Add(tableRow);
				}
				else
				{
					tblMain.Rows.Add(tableRow);
				}
				if (IsEditMode)
				{
					if (IsO15AndProfileEditor())
					{
						tableCell2.Controls.Add(new LiteralControl("<img alt=\"\" src=\"/_layouts/images/empty.gif\" />"));
						if (!isFirstPropertyRow)
						{
							tableCell.ColumnSpan = Colspan;
							tableCell.CssClass = "ms-sectionline";
							tableCell.Height = 12;
							tableRow.Controls.Add(tableCell);
						}
						if (prop.Name.Equals("SPS-MUILanguages"))
						{
							TableRow tableRow2 = new TableRow();
							TableCell tableCell5 = new TableCell();
							tableCell5.ColumnSpan = 4;
							tableCell5.Controls.Add(new LiteralControl("<h2>" + StringResourceManager.GetString((LocStringId)7902) + "</h2>"));
							tableRow2.Controls.Add(tableCell5);
							list.Add(tableRow2);
						}
						else if (prop.Name.Equals("SPS-RegionalSettings-FollowWeb"))
						{
							TableRow tableRow3 = new TableRow();
							TableCell tableCell6 = new TableCell();
							tableCell6.ColumnSpan = 4;
							tableCell6.Controls.Add(new LiteralControl("<h2>" + StringResourceManager.GetString((LocStringId)7901) + "</h2>"));
							tableRow3.Controls.Add(tableCell6);
							list.Add(tableRow3);
						}
						else if (prop.Name.Equals("SPS-TimeZone") && CompatibilityLevel >= 15)
						{
							TableRow tableRow4 = new TableRow();
							TableCell tableCell7 = new TableCell();
							tableCell7.ColumnSpan = 4;
							tableCell7.Controls.Add(new LiteralControl("<h2>" + StringResourceManager.GetString((LocStringId)7903) + "</h2>"));
							tableRow4.Controls.Add(tableCell7);
							list.Add(tableRow4);
						}
					}
					else
					{
						tableCell.ColumnSpan = 4;
						tableCell.CssClass = "ms-sectionline";
						tableCell.Height = 1;
						tableCell2.Controls.Add(new LiteralControl("<img alt=\"\" src=\"/_layouts/images/empty.gif\" />"));
						tableRow.Controls.Add(tableCell);
					}
					tableCell2.CssClass = "ms-rightAlign";
					tableCell3.CssClass = "ms-authoringcontrols";
				}
				else
				{
					tableCell2.CssClass = "ms-profilelabel ms-rightAlign";
					tableCell3.CssClass = "ms-profilebody";
				}
				tableRow = new TableRow();
				if (IsO15AndProfileEditor())
				{
					list.Add(tableRow);
				}
				else
				{
					tblMain.Rows.Add(tableRow);
				}
				if (IsEditMode)
				{
					tableCell2.CssClass = "ms-rightAlign";
					tableCell3.CssClass = "ms-authoringcontrols";
				}
				else
				{
					tableCell2.CssClass = "ms-profilelabel ms-rightAlign";
					tableCell3.CssClass = "ms-profilebody";
				}
				tableCell3.Style.Add("padding-left", "10px");
				tableCell3.Style.Add("padding-right", "10px");
				tableCell4.CssClass = "ms-authoringcontrols";
				tableCell4.Style.Add("padding-left", "10px");
				tableCell4.Style.Add("padding-right", "10px");
				tableCell2.Style.Add("width", "128px");
				tableCell3.Style.Add("width", "410px");
				tableCell4.Style.Add("width", "130px");
				PropertyDataType propertyDataType = m_objProperties[prop.CoreProperty.Type];
				if ((!IsEditMode || propertyDataType.IsHTML || prop.CoreProperty.IsMultivalued) && StringSupport.StringCompareInvariantCulture(prop.CoreProperty.Type, "boolean", ignoreCase: true) != 0)
				{
					tableCell2.VerticalAlign = VerticalAlign.Top;
					tableCell3.VerticalAlign = VerticalAlign.Top;
					tableCell4.VerticalAlign = VerticalAlign.Top;
				}
				else
				{
					tableCell2.VerticalAlign = VerticalAlign.Top;
					tableCell3.VerticalAlign = VerticalAlign.Top;
					tableCell4.VerticalAlign = VerticalAlign.Top;
				}
				if (ShowMappedIcon)
				{
					TableCell tableCell8 = new TableCell();
					tableRow.Cells.Add(tableCell8);
					if (prop.IsImported)
					{
						m_nCountMapped++;
						tableCell8.VerticalAlign = tableCell2.VerticalAlign;
						Image image = new Image();
						image.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "mapped.gif");
						image.AlternateText = StringResourceManager.GetString((LocStringId)1995);
						tableCell8.Style.Add("padding-right", "2px");
						tableCell8.Controls.Add(image);
					}
				}
				if (ShowWarningIcon)
				{
					TableCell tableCell9 = new TableCell();
					tableRow.Cells.Add(tableCell9);
					if (prop.IsUserEditable && prop.TypeProperty.IsVisibleOnEditor && prop.IsImported)
					{
						m_nCountWarning++;
						tableCell9.VerticalAlign = tableCell2.VerticalAlign;
						tableCell9.Style.Add("padding-right", "2px");
						if (CompatibilityLevel >= 15)
						{
							string s = StringResourceManager.GetString((LocStringId)1996);
							string text = "<span class=\"ms-profile-infoIcon\" title=\"" + HttpUtility.HtmlAttributeEncode(s) + "\"></span>";
							LiteralControl child = new LiteralControl(text);
							tableCell9.Controls.Add(child);
						}
						else
						{
							Image image2 = new Image();
							image2.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, strWarningIcon);
							image2.AlternateText = StringResourceManager.GetString((LocStringId)1997);
							tableCell9.Controls.Add(image2);
						}
					}
				}
				if (UseProfileStyles)
				{
					if (IsEditMode)
					{
						if (IsO15AndProfileEditor())
						{
							tableCell2.Controls.Add(new LiteralControl("<span class=\"ms-bold\">" + HttpUtility.HtmlEncode(prop.DisplayName) + "</span>"));
							if (prop.Name.Equals("SPS-MUILanguages"))
							{
								tableCell2.Controls.Add(new LiteralControl("<div class=\"ms-textSmall ms-soften\">" + HttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2104)) + "</div>"));
							}
						}
						else
						{
							tableCell2.Controls.Add(new LiteralControl("<span>" + HttpUtility.HtmlEncode(prop.DisplayName) + HttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)1745)) + "</span>"));
						}
					}
					else
					{
						tableCell2.Controls.Add(new LiteralControl(HttpUtility.HtmlEncode(prop.DisplayName) + HttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)1745))));
					}
				}
				else if (IsEditMode)
				{
					tableCell2.Controls.Add(new LiteralControl("<h3 class=\"ms-standardheader\" style=\"padding-" + SiteInfo.GetRightAlignValue() + "=5px;\">" + HttpUtility.HtmlEncode(prop.DisplayName) + HttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)1745)) + "</h3>"));
				}
				else
				{
					tableCell2.Controls.Add(new LiteralControl(HttpUtility.HtmlEncode(prop.DisplayName) + HttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)1745))));
				}
				tableRow.Cells.Add(tableCell2);
				tableRow.CssClass = string.Empty;
				if (IsEditMode && IsRequired(this, prop) && (IsEditableByMe(prop) || IgnoreIsEditableFlags))
				{
					m_nCountRequired++;
					System.Web.UI.WebControls.Label label = new System.Web.UI.WebControls.Label();
					label.Text = " *";
					label.CssClass = "ms-bold ms-accentText";
					tableCell2.Controls.Add(label);
				}
				if (ctrlValue != null)
				{
					if (propertyDataType.IsURL)
					{
						_ = IsEditMode;
					}
					bool flag = false;
					if (UseProfileStyles)
					{
						string text2 = (PropertyConstants.IsOOBPhone(prop) ? "<span class=\"ms-profilevalue\" dir=\"ltr\">" : "<span class=\"ms-profilevalue\">");
						tableCell3.Controls.Add(new LiteralControl(text2));
						flag = true;
					}
					else if (PropertyConstants.IsOOBPhone(prop))
					{
						tableCell3.Controls.Add(new LiteralControl("<span dir=\"ltr\">"));
						flag = true;
					}
					tableCell3.Controls.Add(ctrlValue);
					if (IsEditMode && !string.IsNullOrEmpty(prop.CoreProperty.Description) && !prop.Name.Equals("SPS-Interests") && !prop.Name.Equals("SPS-Responsibility") && !prop.Name.Equals("SPS-PrivacyPeople") && !prop.Name.Equals("SPS-RegionalSettings-FollowWeb") && (!prop.Name.Equals("PictureURL") || !PictureImportEnabled))
					{
						if (ctrlValue != null && ctrlValue.GetType().IsSubclassOf(typeof(EntityEditor)) && IsIE55Plus(HttpContext.Current.Request.Browser))
						{
							tableCell3.Controls.Add(new LiteralControl("<br/>"));
						}
						if (!IsIE55Plus(HttpContext.Current.Request.Browser) && propertyDataType.IsHTML)
						{
							tableCell3.Controls.Add(new LiteralControl("<br/>"));
						}
						tableCell3.Controls.Add(new LiteralControl("<div class=\"ms-textSmall ms-soften\" style=\"white-space:normal;\">" + SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(prop.CoreProperty.Description) + "</div>"));
					}
					if (prop.CoreProperty.Type.Equals("datenoyear", StringComparison.OrdinalIgnoreCase))
					{
						tableCell3.Controls.Add(new LiteralControl("<br/>"));
						string text3 = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)7900), new object[1] { SiteInfo.GetExampleDateNoYearFormat() });
						tableCell3.Controls.Add(new LiteralControl("<span class=\"ms-textSmall ms-soften\" style=\"white-space:normal;\">" + SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(text3) + "</span>"));
					}
					if (flag)
					{
						tableCell3.Controls.Add(new LiteralControl("</span>"));
					}
					tableCell3.ID = m_strPropertyValuePrefix_Id + prop.Name;
					if (IsEditMode && ctrlValid != null)
					{
						editControlMap.Add(ctrlValid, prop);
						Table table = new Table();
						tableCell3.Controls.Add(table);
						TableRow tableRow5 = new TableRow();
						table.Rows.Add(tableRow5);
						TableCell tableCell10 = new TableCell();
						tableRow5.Cells.Add(tableCell10);
						tableCell10.Controls.Add(ctrlValid);
					}
					if (!IsEditMode && bIsValueOnly)
					{
						tableRow.Cells.Add(WrapTd(tableCell3, 65));
					}
					else
					{
						tableRow.Cells.Add(tableCell3);
					}
					if (IsEditMode)
					{
						if (ShowPrivacyWarningIcon)
						{
							TableCell tableCell11 = new TableCell();
							tableRow.Cells.Add(tableCell11);
							Privacy privacy = Privacy.Private;
							if (objLoader.ProfileLoaded != null)
							{
								privacy = objLoader.ProfileLoaded[prop.Name].Privacy;
								if (privacy == Privacy.Manager || privacy == Privacy.Organization || privacy == Privacy.Contacts)
								{
									m_nCountPrivacyWarning++;
									tableCell11.VerticalAlign = tableCell2.VerticalAlign;
									tableCell11.Style.Add("padding-right", "2px");
									if (CompatibilityLevel >= 15)
									{
										string s2 = StringResourceManager.GetString((LocStringId)1998);
										string text4 = "<span class=\"ms-profile-warningIcon\" title=\"" + HttpUtility.HtmlAttributeEncode(s2) + "\"></span>";
										LiteralControl child2 = new LiteralControl(text4);
										tableCell11.Controls.Add(child2);
									}
									else
									{
										Image image3 = new Image();
										image3.ImageUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, strWarningIcon);
										image3.AlternateText = StringResourceManager.GetString((LocStringId)1999);
										tableCell11.Controls.Add(image3);
									}
								}
							}
						}
						Control control = LoadPrivacySettingControl(prop);
						tableCell4.Controls.Add(control);
						AddAssociatedLabel(control.ID, StringResourceManager.GetString((LocStringId)2031));
						tableRow.Cells.Add(tableCell4);
					}
				}
				if (CompatibilityLevel >= 15 && PROPERTY_MAP.TryGetValue(prop.Name, out var value) && USProvider != null && !USProvider.IsUserEditable(USProviderContext, CurrentUser, value) && !prop.Name.Equals("SPS-MUILanguages"))
				{
					TableRow tableRow6 = new TableRow();
					TableCell tableCell12 = new TableCell();
					tableCell12.Controls.Add(new LiteralControl("<a href=" + USProvider.GetUserSettingsEditorUri(USProviderContext, CurrentUser, SPAlternateUrl.ContextUri) + ">" + StringResourceManager.GetString((LocStringId)2102) + "</a>"));
					tableCell12.ColumnSpan = 2;
					tableCell12.Style.Add("padding-left", "10px");
					tableRow6.Controls.Add(new TableCell());
					tableRow6.Controls.Add(new TableCell());
					tableRow6.Controls.Add(tableCell12);
					list.Add(tableRow6);
				}
				return list;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1890461u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside AddPropertyRow: " + ex.ToString());
				throw;
			}
		}
	}

	private static bool IsIE55Plus(HttpBrowserCapabilities brc)
	{
		if (brc.Type.IndexOf("IE", StringComparison.OrdinalIgnoreCase) >= 0 && brc.Win32 && (brc.MajorVersion >= 6 || (brc.MajorVersion >= 5 && brc.MinorVersion >= 0.5)))
		{
			return true;
		}
		return false;
	}

	private Control LoadProfileNameControl(string selectedProfileName)
	{
		try
		{
			int count = objLoader.LoadedProfileManager.ProfileSubtypeManager.GetSubtypesForProfileType(objLoader.Type).Count;
			if (count >= 1)
			{
				DropDownList dropDownList = new DropDownList();
				dropDownList.AutoPostBack = true;
				dropDownList.Style.Add("top", "1px");
				dropDownList.ID = m_strProfileName_Id;
				dropDownList.CssClass = "ms-vb";
				foreach (ProfileSubtype item in objLoader.LoadedProfileManager.ProfileSubtypeManager.GetSubtypesForProfileType(objLoader.Type))
				{
					dropDownList.Items.Add(new ListItem(item.DisplayName, item.Name));
				}
				dropDownList.SelectedValue = selectedProfileName;
				if (count == 1)
				{
					dropDownList.Style.Add("display", "none");
				}
				return dropDownList;
			}
			return null;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890462u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside LoadProfileNameControl: " + ex.ToString());
			throw;
		}
	}

	private void WriteLog(long propertyID)
	{
		SPSimpleUsageEventLog.WriteLog("PulseWeb", new Dictionary<string, object>
		{
			{ "EventType", "usage" },
			{
				"Message",
				propertyID + " has changed in profile editing"
			}
		});
	}

	[Obsolete("This method is no longer supported.")]
	private Control LoadOrganizationMembershipControl(OrganizationMembershipType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		try
		{
			PeopleEditor val = new PeopleEditor();
			((EntityEditor)val).AllowTypeIn = true;
			((EntityEditor)val).AllowEmpty = true;
			val.SelectionSet = "User";
			((EntityEditor)val).ValidatorEnabled = true;
			((Control)(object)val).Visible = true;
			((WebControl)(object)val).Width = Unit.Pixel(386);
			if (SPContext.Current.Site.WebApplication.IsAdministrationWebApplication)
			{
				val.ForceClaims = true;
			}
			switch (type)
			{
			case OrganizationMembershipType.Leader:
				((Control)(object)val).ID = m_strOrganizationLeaders_Id;
				break;
			case OrganizationMembershipType.Member:
				((Control)(object)val).ID = m_strOrganizationMembers_Id;
				break;
			default:
				((Control)(object)val).ID = m_strOrganizationMembers_Id;
				break;
			}
			if (!Page.IsPostBack && !IsNewMode)
			{
				UserProfile[] array = null;
				if (objLoader.LoadedProfile.ProfileType == ProfileType.Organization)
				{
					array = (objLoader.LoadedProfile as OrganizationProfile).GetUsers(type);
				}
				if (array != null && array.Length > 0)
				{
					string text = string.Empty;
					bool flag = true;
					UserProfile[] array2 = array;
					foreach (UserProfile userProfile in array2)
					{
						if (flag)
						{
							text += userProfile["AccountName"];
							flag = false;
						}
						else
						{
							text = text + "," + userProfile["AccountName"];
						}
					}
					val.CommaSeparatedAccounts = text;
				}
			}
			return (Control)(object)val;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890463u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside LoadOrganizationMembershipControl: " + ex.ToString());
			throw;
		}
	}

	private Control LoadPrivacySettingControl(ProfileSubtypeProperty prop)
	{
		try
		{
			if (objLoader.Type == ProfileType.User && prop.UserOverridePrivacy)
			{
				DropDownList dropDownList = new DropDownList();
				dropDownList.Style.Add("position", "relative");
				dropDownList.Style.Add("top", "1px");
				dropDownList.ID = m_strPrivacyEditPrefix_Id + prop.Name;
				dropDownList.Attributes.Add("title", StringResourceManager.GetString((LocStringId)2031));
				if (CompatibilityLevel < 15)
				{
					dropDownList.Items.Add(new ListItem(UserProfileGlobal.GetPrivacyLocalizedString(Privacy.Private, prop.DefaultPrivacy), 16.ToString(CultureInfo.InvariantCulture.NumberFormat)));
					dropDownList.Items.Add(new ListItem(UserProfileGlobal.GetPrivacyLocalizedString(Privacy.Manager, prop.DefaultPrivacy), 8.ToString(CultureInfo.InvariantCulture.NumberFormat)));
					dropDownList.Items.Add(new ListItem(UserProfileGlobal.GetPrivacyLocalizedString(Privacy.Organization, prop.DefaultPrivacy), 4.ToString(CultureInfo.InvariantCulture.NumberFormat)));
					dropDownList.Items.Add(new ListItem(UserProfileGlobal.GetPrivacyLocalizedString(Privacy.Contacts, prop.DefaultPrivacy), 2.ToString(CultureInfo.InvariantCulture.NumberFormat)));
					dropDownList.Items.Add(new ListItem(UserProfileGlobal.GetPrivacyLocalizedString(Privacy.Public, prop.DefaultPrivacy), 1.ToString(CultureInfo.InvariantCulture.NumberFormat)));
					if (objLoader.ProfileLoaded != null)
					{
						dropDownList.SelectedValue = ((int)objLoader.ProfileLoaded[prop.Name].Privacy).ToString(CultureInfo.InvariantCulture.NumberFormat);
					}
					return dropDownList;
				}
				Privacy privacy = Privacy.Private;
				if (objLoader.ProfileLoaded != null)
				{
					privacy = objLoader.ProfileLoaded[prop.Name].Privacy;
				}
				AddPrivacyDropDownItem(dropDownList, Privacy.Private, privacy);
				switch (privacy)
				{
				case Privacy.Manager:
					AddPrivacyDropDownItem(dropDownList, Privacy.Manager, privacy);
					break;
				case Privacy.Organization:
					AddPrivacyDropDownItem(dropDownList, Privacy.Organization, privacy);
					break;
				case Privacy.Contacts:
					AddPrivacyDropDownItem(dropDownList, Privacy.Contacts, privacy);
					break;
				}
				AddPrivacyDropDownItem(dropDownList, Privacy.Public, privacy);
				return dropDownList;
			}
			LabelLoc labelLoc = new LabelLoc();
			labelLoc.Text = ((prop.Name == "SPS-EmailOptin") ? string.Empty : UserProfileGlobal.GetPrivacyLocalizedString(prop.DefaultPrivacy));
			return labelLoc;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890464u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside LoadPrivacySettingControl: " + ex.ToString());
			throw;
		}
	}

	private static void AddPrivacyDropDownItem(DropDownList listPrivacy, Privacy itemPrivacy, Privacy propPrivacy)
	{
		try
		{
			string privacyLocalizedString = UserProfileGlobal.GetPrivacyLocalizedString(itemPrivacy);
			int num = (int)itemPrivacy;
			ListItem listItem = new ListItem(privacyLocalizedString, num.ToString(CultureInfo.InvariantCulture.NumberFormat));
			if (itemPrivacy == propPrivacy)
			{
				listItem.Selected = true;
			}
			listPrivacy.Items.Add(listItem);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890465u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside AddPrivacyDropDownItem: " + ex.ToString());
			throw;
		}
	}

	private TableCell WrapTd(TableCell td, int iPercentageWidth)
	{
		try
		{
			TableCell tableCell = new TableCell();
			tableCell.VerticalAlign = td.VerticalAlign;
			tableCell.Attributes.Add("width", iPercentageWidth.ToString(NumberFormatInfo.CurrentInfo) + "%");
			Table table = new Table();
			table.Style.Add("word-wrap", "break-word");
			table.CellSpacing = 0;
			table.CellPadding = 0;
			table.Attributes.Add("width", "100%");
			TableRow tableRow = new TableRow();
			tableRow.Cells.Add(td);
			td.VerticalAlign = td.VerticalAlign;
			table.Rows.Add(tableRow);
			tableCell.Controls.Add(table);
			return tableCell;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890466u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside WrapTd: " + ex.ToString());
			throw;
		}
	}

	private bool IsViewableByMe(ProfileSubtypeProperty prop)
	{
		try
		{
			Privacy effectivePrivacy = MySitePublicWebPartPage.GetEffectivePrivacy(Page);
			if (objLoader.Type == ProfileType.Organization && prop.Name == "AccountName")
			{
				return false;
			}
			if (prop.Name == "SPS-StatusNotes" || prop.Name == "SPS-ParentType")
			{
				return false;
			}
			if (objLoader.Type != ProfileType.User)
			{
				return true;
			}
			if (!prop.TypeProperty.IsVisibleOnEditor && ShowOnlyVisibleOnEditor)
			{
				return false;
			}
			if (IsRegionalOrLanguageSettingsProperty(prop) && IsHiddenRegionalOrLanguageSettingsProperty(prop))
			{
				return false;
			}
			if (!IsEditMode && !ShowPrivateOnViewer && objLoader.ProfileLoaded != null && !objLoader.ProfileLoaded[prop.Name].PrivacyCheck(effectivePrivacy))
			{
				return false;
			}
			if (IsNewMode)
			{
				return prop.PrivacyPolicy != PrivacyPolicy.Disabled && prop.DefaultPrivacy != Privacy.NotSet && prop.DefaultPrivacy <= Privacy.Private && (int)((uint)prop.DefaultPrivacy & (uint)objLoader.ProfileCurrentUser.ViewerRights) > 0;
			}
			return objLoader.ProfileLoaded[prop.Name].PrivacyCheck();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890467u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside IsViewableByMe: " + ex.ToString());
			throw;
		}
	}

	internal bool IsEditableByMe(ProfileSubtypeProperty prop)
	{
		try
		{
			return (prop.IsUserEditable && prop.TypeProperty.IsVisibleOnEditor && (IgnoreLoadedProfile || objLoader.IsProfileEditableByMe)) || (!RestrictUserEditable && prop.IsAdminEditable && objLoader.IsProfileAdmin);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890496u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside IsEditableByMe: " + ex.ToString());
			throw;
		}
	}

	private static bool IsRequired(ProfileUI profileUI, ProfileSubtypeProperty prop)
	{
		try
		{
			if (profileUI != null && profileUI is ProfileAdminNew)
			{
				return prop.IsRequired && prop.Name != "PreferredName";
			}
			return prop.IsRequired;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890497u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileUI: Unhandled exception inside IsRequired: " + ex.ToString());
			throw;
		}
	}

	protected string FixPropertyNameID(string propName)
	{
		return propName.Replace("-", "_Minus_").Replace("+", "_Plus_");
	}
}
