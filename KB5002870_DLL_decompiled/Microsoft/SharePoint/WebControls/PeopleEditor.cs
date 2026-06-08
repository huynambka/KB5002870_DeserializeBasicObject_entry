using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.DirectoryServices;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ValidationProperty("CommaSeparatedAccounts")]
public class PeopleEditor : EntityEditorWithPicker
{
	public enum AccountType
	{
		User,
		DL,
		SecGroup,
		SPGroup
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	internal struct PeopleInfo
	{
		public static readonly string AccountName = "AccountName";

		public static readonly string DisplayName = "DisplayName";

		public static readonly string JobTitle = "Title";

		public static readonly string Department = "Department";

		public static readonly string Email = "Email";

		public static readonly string SPUserId = "SPUserID";

		public static readonly string SPGroupId = "SPGroupID";

		public static readonly string SIPAddress = "SIPAddress";

		public static readonly string PrincipalType = "PrincipalType";

		public static readonly string MobilePhone = "MobilePhone";

		public static readonly string WorkPhone = "WorkPhone";

		public static readonly string Location = "Location";

		public static readonly string OtherMails = "OtherMails";

		public static readonly string UserState = "UserState";
	}

	internal class SearchParameter
	{
		public string NameSearchFilter;

		public string NameSearchFilterWithUpn;

		public string ExactMatchFilter;

		public string ExactMatchFilterWithUpn;

		public string EmailOnlyExactMatchFilter;

		public SearchParameter(string nameSearchFilter, string nameSearchFilterWithUpn, string exactMatchFilter, string exactMatchFilterWithUpn, string emailOnlyExactMatchFilter)
		{
			NameSearchFilter = nameSearchFilter;
			NameSearchFilterWithUpn = nameSearchFilterWithUpn;
			ExactMatchFilter = exactMatchFilter;
			ExactMatchFilterWithUpn = exactMatchFilterWithUpn;
			EmailOnlyExactMatchFilter = emailOnlyExactMatchFilter;
		}
	}

	internal class SearchedADResult
	{
		public string AccountName;

		public SPAdvApi32.SID_NAME_USE SidNameUse;

		public string SPUserID;

		public ResultPropertyCollection ADResult;

		internal SearchedADResult(string accountName, SPAdvApi32.SID_NAME_USE sidNameUse, string spUserID, ResultPropertyCollection adResult)
		{
			AccountName = accountName;
			SidNameUse = sidNameUse;
			SPUserID = spUserID;
			ADResult = adResult;
		}
	}

	internal static class NativeMethods
	{
		public const uint ERROR_DS_GC_NOT_AVAILABLE = 8217u;

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern bool LookupAccountSid(string SystemName, byte[] bSid, StringBuilder Name, ref int cbName, StringBuilder DomainName, ref int cbDomainName, ref SPAdvApi32.SID_NAME_USE peUse);
	}

	internal const string DefaultMembershipProviderWildcard = "";

	internal const string MembershipProviderWildcardsConfigNode = "SharePoint/PeoplePickerWildcards";

	internal const string PrimaryDisplayName = "displayName";

	internal const int MAXLen_SearchString = 50;

	internal const int Timeout_UserSearch = 20;

	internal const int MaxReturns_UserSearch = 1000;

	private const string AllUsersOnTenantClaimProviderName = "TenantAllUsers";

	private const string strIsForceClaim = "ISFORCECLAIM";

	private const string strIsClaimsDisabled = "ISCLAIMSDISABLED";

	private const string strEnabledClaimProviders = "ENABLEDCLAIMPROVIDERS";

	private bool m_onInitCalled;

	private string m_commaSeparatedAccountsDelayedUntilOnInit;

	private string m_strAccountTypes = "User";

	private string m_strTitle = string.Empty;

	private string m_strDescription = string.Empty;

	private string m_strSPGroup = string.Empty;

	private int m_strSPGroupID = -1;

	private SPPrincipalSource m_defaultPrincipalSource;

	private Hashtable m_htMoreMatches = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: true));

	private SPGroup SPGroupValue;

	private SPUserCollection SPUsers;

	private bool m_fAcceptAnyEmailAddresses;

	private bool m_fAugmentEntitiesFromUserInfo;

	internal static readonly SearchParameter[] SearchParametersSequentialForestSearch = new SearchParameter[3]
	{
		new SearchParameter("(&(objectCategory=person)(objectClass=user)(!(userAccountControl:1.2.840.113556.1.4.803:=2))(|(name={0}*)(displayName={0}*)(cn={0}*)(mail={0}*)(sn={0}*)(SamAccountName={1}*)(proxyAddresses=SMTP:{0})(proxyAddresses=sip:{0}){2}))", "(&(objectCategory=person)(objectClass=user)(!(userAccountControl:1.2.840.113556.1.4.803:=2))(|(name={0}*)(displayName={0}*)(cn={0}*)(mail={0}*)(sn={0}*)(SamAccountName={1}*)(proxyAddresses=SMTP:{0})(proxyAddresses=sip:{0})(userPrincipalName={0}*){2}))", "(&(objectCategory=person)(objectClass=user)(!(userAccountControl:1.2.840.113556.1.4.803:=2))(|(name={0})(displayName={0})(cn={0})(mail={0})(samAccountName={0})(proxyAddresses=SMTP:{0})(proxyAddresses=sip:{0})))", "(&(objectCategory=person)(objectClass=user)(!(userAccountControl:1.2.840.113556.1.4.803:=2))(|(name={0})(displayName={0})(cn={0})(mail={0})(samAccountName={0})(proxyAddresses=SMTP:{0})(proxyAddresses=sip:{0})(userPrincipalName={0})))", "(&(objectCategory=person)(objectClass=user)(!(userAccountControl:1.2.840.113556.1.4.803:=2))(|(mail={0})(proxyAddresses=SMTP:{0})))"),
		new SearchParameter("(&(objectCategory=group)(|(name={0}*)(displayname={0}*)(cn={0}*)(SamAccountName={1}*)(mail={0}*)(proxyAddresses=SMTP:{0}){2}))", "(&(objectCategory=group)(|(name={0}*)(displayname={0}*)(cn={0}*)(SamAccountName={1}*)(mail={0}*)(proxyAddresses=SMTP:{0}){2}))", "(&(objectCategory=group)(|(name={0})(displayname={0})(SamAccountName={0})(mail={0})(proxyAddresses=SMTP:{0})(objectSID={0})))", "(&(objectCategory=group)(|(name={0})(displayname={0})(SamAccountName={0})(mail={0})(proxyAddresses=SMTP:{0})(objectSID={0})))", "(&(objectCategory=group)(|(mail={0})(cn={0})(proxyAddresses=SMTP:{0})))"),
		new SearchParameter("(&(objectCategory=group)(groupType:1.2.840.113556.1.4.803:=2147483648)(|(name={0}*)(displayname={0}*)(cn={0}*)(SamAccountName={1}*){2}))", "(&(objectCategory=group)(groupType:1.2.840.113556.1.4.803:=2147483648)(|(name={0}*)(displayname={0}*)(cn={0}*)(SamAccountName={1}*){2}))", "(&(objectCategory=group)(groupType:1.2.840.113556.1.4.803:=2147483648)(|(name={0})(displayName={0})(cn={0})(samAccountName={0})(objectSID={0})))", "(&(objectCategory=group)(groupType:1.2.840.113556.1.4.803:=2147483648)(|(name={0})(displayName={0})(cn={0})(samAccountName={0})(objectSID={0})))", null)
	};

	internal static readonly SearchParameter[] SearchParametersUsingReplicatedADSearch = new SearchParameter[3]
	{
		new SearchParameter("(&(objectCategory=person)(|(anr={0}*)(SamAccountName={1}*){2}))", "(&(objectCategory=person)(|(anr={0}*)(SamAccountName={1}*)(userPrincipalName={0}*){2}))", "(&(objectCategory=person)(anr={0}))", "(&(objectCategory=person)(|(anr={0})(userPrincipalName={0})))", "(&(objectCategory=person)(|(mail={0})(proxyAddresses=SMTP:{0})))"),
		new SearchParameter("(&(objectCategory=group)(|(anr={0}*)(SamAccountName={1}*){2}))", "(&(objectCategory=group)(|(anr={0}*)(SamAccountName={1}*){2}))", "(&(objectCategory=group)(|(anr={0})(objectSID={0})))", "(&(objectCategory=group)(|(anr={0})(objectSID={0})))", "(&(objectCategory=group)(|(mail={0})(cn={0})(proxyAddresses=SMTP:{0})))"),
		new SearchParameter("(&(objectCategory=group)(groupType:1.2.840.113556.1.4.803:=2147483648)(|(anr={0}*)(SamAccountName={1}*){2}))", "(&(objectCategory=group)(groupType:1.2.840.113556.1.4.803:=2147483648)(|(anr={0}*)(SamAccountName={1}*){2}))", "(&(objectCategory=group)(groupType:1.2.840.113556.1.4.803:=2147483648)(|(anr={0})(objectSID={0})))", "(&(objectCategory=group)(groupType:1.2.840.113556.1.4.803:=2147483648)(|(anr={0})(objectSID={0})))", null)
	};

	private bool[] AccountSelection = new bool[4];

	internal static char CustomPropertySeparator = ';';

	private bool ExactMatch = true;

	private static char[] ms_arrChCommaSeparator = new char[1] { ',' };

	private static string ms_strAcceptAnyEmailAddressObjTag = "AcceptAnyEmailAddress";

	private static string ms_sUnvalidatedEmailAddress = "UNVALIDATED_EMAIL_ADDRESS";

	private bool m_validateResolvedEntity = true;

	private static string IE55PlusDialogFeature = "resizable: yes; status: no; scroll: no; help: no; center: yes; dialogWidth : 400pt; dialogHeight : 300pt;";

	private static string NoneIE55PlusDialogFeature = "resizable=yes,status=no,scrollbars=no,menubar=no,directories=no,location=no,width=400,height=300";

	internal static string MasterSID
	{
		get
		{
			if (SPWebService.ContentService != null)
			{
				return SPWebService.ContentService.PeoplePickerSearchReplicatedMasterSIDPropertyName;
			}
			return "msexchmasteraccountsid";
		}
	}

	internal static SearchParameter[] SearchParametersToUse
	{
		get
		{
			if (SPWebService.ContentService.PeoplePickerSearchInMultipleForests)
			{
				return SearchParametersSequentialForestSearch;
			}
			return SearchParametersUsingReplicatedADSearch;
		}
	}

	public static char ChEntitySeparatorComma => ms_arrChCommaSeparator[0];

	public static string StrAcceptAnyEmailAddressObjTag => ms_strAcceptAnyEmailAddressObjTag;

	public bool ForceClaims
	{
		get
		{
			if (ViewState["ISFORCECLAIM"] == null)
			{
				return false;
			}
			return (bool)ViewState["ISFORCECLAIM"];
		}
		set
		{
			ViewState["ISFORCECLAIM"] = value;
			UpdateCustomProperty();
		}
	}

	public bool AcceptAnyEmailAddresses
	{
		get
		{
			return m_fAcceptAnyEmailAddresses;
		}
		set
		{
			m_fAcceptAnyEmailAddresses = value;
		}
	}

	public bool IsClaimsDisabled
	{
		get
		{
			if (ViewState["ISCLAIMSDISABLED"] == null)
			{
				return false;
			}
			return (bool)ViewState["ISCLAIMSDISABLED"];
		}
		set
		{
			ViewState["ISCLAIMSDISABLED"] = value;
		}
	}

	public string EnabledClaimProviders
	{
		get
		{
			if (ViewState["ENABLEDCLAIMPROVIDERS"] == null)
			{
				return string.Empty;
			}
			return (string)ViewState["ENABLEDCLAIMPROVIDERS"];
		}
		set
		{
			ViewState["ENABLEDCLAIMPROVIDERS"] = value;
		}
	}

	public string SelectionSet
	{
		get
		{
			return m_strAccountTypes;
		}
		set
		{
			m_strAccountTypes = value;
			SetAccountSelection(value, ref AccountSelection);
			UpdateCustomProperty();
		}
	}

	internal SPClaimProviderOperationOptions ClaimProviderOperationOption => DetermineClaimProviderOperationOption(ForceClaims, EnabledClaimProviders, WebApplicationId, AllUrlZones, UrlZone);

	private SPPrincipalSource DefaultPrincipalSource
	{
		get
		{
			if (m_defaultPrincipalSource == SPPrincipalSource.None)
			{
				m_defaultPrincipalSource = ComputeDefaultPrincipalSource(SPControl.GetContextWeb(Context));
			}
			return m_defaultPrincipalSource;
		}
	}

	public SPPrincipalSource PrincipalSource
	{
		get
		{
			object obj = ViewState["PrincipalSource"];
			SPPrincipalSource result = ((obj != null) ? ((SPPrincipalSource)obj) : DefaultPrincipalSource);
			if (LimitResolvePrincipalSourceToSiteCollection(SPContext.Current, WebApplicationId))
			{
				result = SPPrincipalSource.UserInfoList;
			}
			return result;
		}
		set
		{
			ViewState["PrincipalSource"] = value;
			UpdateCustomProperty();
		}
	}

	public bool ShowCreateButtonInActiveDirectoryAccountCreationMode
	{
		get
		{
			object obj = ViewState["ShowCreateButtonInActiveDirectoryAccountCreationMode"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["ShowCreateButtonInActiveDirectoryAccountCreationMode"] = value;
		}
	}

	public string SharePointGroup
	{
		get
		{
			return m_strSPGroup;
		}
		set
		{
			ResolveSPObjects(value);
			m_strSPGroup = ((SPGroupValue != null) ? SPGroupValue.Name : string.Empty);
			UpdateCustomProperty();
		}
	}

	public bool AugmentEntitiesFromUserInfo
	{
		get
		{
			return m_fAugmentEntitiesFromUserInfo;
		}
		set
		{
			m_fAugmentEntitiesFromUserInfo = value;
		}
	}

	public int SharePointGroupID
	{
		get
		{
			return m_strSPGroupID;
		}
		set
		{
			try
			{
				m_strSPGroupID = value;
				SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
				SPGroup byID = contextWeb.SiteGroups.GetByID(m_strSPGroupID);
				SharePointGroup = byID.Name;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1668102266u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "{0}. Error Message: {1}\n Callstack: {2}.", "Failed to get SPGroupName from GroupID", ex.Message, ex.StackTrace);
			}
		}
	}

	public Guid WebApplicationId
	{
		get
		{
			object obj = ViewState["WebApplicationId"];
			if (obj == null)
			{
				return Guid.Empty;
			}
			return (Guid)obj;
		}
		set
		{
			ViewState["WebApplicationId"] = value;
			UpdateCustomProperty();
		}
	}

	public SPUrlZone? UrlZone
	{
		get
		{
			object obj = ViewState["UrlZone"];
			if (obj == null)
			{
				return null;
			}
			return (SPUrlZone?)obj;
		}
		set
		{
			ViewState["UrlZone"] = value;
			UpdateCustomProperty();
		}
	}

	public bool AllUrlZones
	{
		get
		{
			object obj = ViewState["AllUrlZones"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["AllUrlZones"] = value;
			UpdateCustomProperty();
		}
	}

	public ArrayList Accounts
	{
		get
		{
			ArrayList resolvedEntities = base.ResolvedEntities;
			ArrayList arrayList = new ArrayList();
			foreach (PickerEntity item in resolvedEntities)
			{
				arrayList.Add(item.Key);
			}
			return arrayList;
		}
	}

	public string CommaSeparatedAccounts
	{
		get
		{
			return GetResolvedEntityAccounts();
		}
		set
		{
			if (m_onInitCalled)
			{
				UpdateEntities(GetAccountsEntities(value));
			}
			else
			{
				m_commaSeparatedAccountsDelayedUntilOnInit = value;
			}
		}
	}

	public static bool HideInactiveProfiles
	{
		get
		{
			try
			{
				SPPropertyBag propertyBag = new SPClusterPropertyBagger(SPAdministrationWebApplication.Local).PropertyBag;
				string text = propertyBag["HideInactiveProfiles"];
				if (!string.IsNullOrEmpty(text) && text == "true")
				{
					return true;
				}
				return false;
			}
			catch
			{
				return false;
			}
		}
	}

	public static string StrPrincipalTypeUnvalidatedEmailAddress => ms_sUnvalidatedEmailAddress;

	public bool ValidateResolvedEntity
	{
		get
		{
			return m_validateResolvedEntity;
		}
		set
		{
			m_validateResolvedEntity = value;
		}
	}

	protected override int DefaultMaximumEntities => 200;

	protected override string DefaultCheckButtonImageName => "/" + SPUtility.ContextLayoutsFolder + "/images/checknames.png";

	protected override bool DefaultPlaceButtonsUnderEntityEditor => base.MultiSelect;

	protected override int DefaultRows
	{
		get
		{
			if (base.MultiSelect)
			{
				return 3;
			}
			return base.DefaultRows;
		}
	}

	public override string CssClass
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			string cssClass = base.CssClass;
			if (string.IsNullOrEmpty(cssClass) && !BaseFieldControl.IsInlineEditMode(this))
			{
				return "ms-usereditor";
			}
			return cssClass;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.CssClass = value;
		}
	}

	public override string CreateButtonOnClientClick
	{
		get
		{
			string createButtonOnClientClick = base.CreateButtonOnClientClick;
			if (string.IsNullOrEmpty(createButtonOnClientClick))
			{
				SPWeb contextWeb = SPControl.GetContextWeb(Context);
				if (contextWeb.IsADAccountCreationMode && contextWeb.DoesUserHavePermissions(SPBasePermissions.ManagePermissions) && ShowCreateButtonInActiveDirectoryAccountCreationMode)
				{
					return "CreateAccount" + ClientID + "();";
				}
			}
			return createButtonOnClientClick;
		}
		set
		{
			base.CreateButtonOnClientClick = value;
		}
	}

	public override string DialogImage
	{
		get
		{
			string dialogImage = base.DialogImage;
			if (string.IsNullOrEmpty(dialogImage))
			{
				return "/" + SPUtility.ContextLayoutsFolder + "/images/ppeople.gif";
			}
			return dialogImage;
		}
		set
		{
			base.DialogImage = value;
		}
	}

	private bool DoesUserHavePermissions
	{
		get
		{
			if (SPContext.Current.Web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
			{
				if (SPGroupValue != null)
				{
					return SPGroupValue.CanCurrentUserViewMembership;
				}
				return true;
			}
			return false;
		}
	}

	internal static NameValueCollection MembershipProviderWildcards
	{
		get
		{
			NameValueCollection nameValueCollection = null;
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					nameValueCollection = (NameValueCollection)ConfigurationManager.GetSection("SharePoint/PeoplePickerWildcards");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(943224681u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Fail to retreive Web.Config ({0}. Exception: {1}.", new object[2]
				{
					"SharePoint/PeoplePickerWildcards",
					ex.Message + ex.StackTrace
				}));
			}
			if (nameValueCollection != null)
			{
				return nameValueCollection;
			}
			return new NameValueCollection();
		}
	}

	public PeopleEditor()
	{
		base.Title = PickerDialogToolTip;
		CustomPropertySeparator = Convert.ToChar(SPResource.GetString("EntitySeparator"), CultureInfo.InvariantCulture);
	}

	public void HandleObjectTags(Dictionary<string, string> dictObjTags)
	{
		bool result = false;
		int result2 = 0;
		bool flag = false;
		if (dictObjTags.TryGetValue("SearchPeopleOnly", out var value) && bool.TryParse(value, out result))
		{
			flag = result;
		}
		if (!flag)
		{
			SelectionSet = "User,SecGroup,SPGroup,DL";
		}
		bool multiSelect = true;
		if (dictObjTags.TryGetValue("AllowMultiple", out value) && bool.TryParse(value, out result))
		{
			multiSelect = result;
		}
		base.MultiSelect = multiSelect;
		int num = -1;
		if (dictObjTags.TryGetValue("SharePointGroup", out value) && int.TryParse(value, out result2))
		{
			num = result2;
		}
		if (num != -1)
		{
			SharePointGroupID = num;
		}
		bool acceptAnyEmailAddresses = false;
		if (dictObjTags.TryGetValue(StrAcceptAnyEmailAddressObjTag, out value) && bool.TryParse(value, out result))
		{
			acceptAnyEmailAddresses = result;
		}
		AcceptAnyEmailAddresses = acceptAnyEmailAddresses;
	}

	public static char[] GetCommaSeparatorCharArray()
	{
		return ms_arrChCommaSeparator;
	}

	internal static SPClaimProviderOperationOptions DetermineClaimProviderOperationOption(bool bForceClaims, string strEnabledClaimProviders, Guid gWebApplicationId, bool bAllUrlZones, SPUrlZone? urlZone)
	{
		SPClaimProviderOperationOptions sPClaimProviderOperationOptions = SPClaimProviderOperationOptions.None;
		if (bForceClaims || !string.IsNullOrEmpty(strEnabledClaimProviders))
		{
			sPClaimProviderOperationOptions = SPClaimProviderOperationOptions.OverrideContextRules | SPClaimProviderOperationOptions.OverrideDefaultFlag;
		}
		if (gWebApplicationId != Guid.Empty && !bAllUrlZones && !urlZone.HasValue)
		{
			sPClaimProviderOperationOptions |= SPClaimProviderOperationOptions.AllZones;
		}
		return sPClaimProviderOperationOptions;
	}

	internal List<string> EnabledClaimProviderList()
	{
		List<string> list = new List<string>();
		if (!string.IsNullOrEmpty(EnabledClaimProviders))
		{
			string[] array = EnabledClaimProviders.Split(GetCommaSeparatorCharArray(), StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				string item = array[i].Trim();
				list.Add(item);
			}
		}
		return list;
	}

	internal static string[] ProviderNames(Uri context, bool isPickingMode, SPClaimProviderOperationOptions claimProviderOperationOption, PeoplePickerQuerySettings querySettings)
	{
		List<string> list = new List<string>();
		string[] result = null;
		try
		{
			IEnumerable<string> claimProviderNamesForContext = SPClaimProviderManager.Local.GetClaimProviderNamesForContext(context, claimProviderOperationOption);
			bool isResolveOnly = false;
			foreach (string item in claimProviderNamesForContext)
			{
				try
				{
					if (IsUsableClaimProvider(context, item, querySettings, out isResolveOnly) && (!isPickingMode || !isResolveOnly) && string.Compare("System", item, StringComparison.OrdinalIgnoreCase) != 0)
					{
						list.Add(item);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1635798u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Invalid Claim Provider name passed to PeoplePicker. Error Message: {0}\n Callstack: {1}.", ex.Message, ex.StackTrace);
				}
			}
			if (list.Count > 0)
			{
				result = list.ToArray();
			}
		}
		catch
		{
		}
		return result;
	}

	internal string[] ClaimProviderNames(Uri context, bool isPickingMode)
	{
		SPClaimProviderOperationOptions operationOptions = GetOperationOptions(AllUrlZones, ClaimProviderOperationOption);
		return ComputeClaimProviderNames(context, isPickingMode, EnabledClaimProviders, operationOptions, null);
	}

	internal static string[] ComputeClaimProviderNames(Uri context, bool isPickingMode, string enabledClaimProviders, SPClaimProviderOperationOptions claimProviderOptions, PeoplePickerQuerySettings querySettings)
	{
		if (!string.IsNullOrEmpty(enabledClaimProviders))
		{
			return ProviderNames(context, isPickingMode, enabledClaimProviders, claimProviderOptions, querySettings);
		}
		return ProviderNames(context, isPickingMode, claimProviderOptions, querySettings);
	}

	private static bool ShouldFilterActiveDirectoryClaimProvider()
	{
		bool result = false;
		try
		{
			result = SPGlobal.IsSPO && SPWebApplication.Context != null && !SPWebApplication.Context.IsAdministrationWebApplication;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17953303u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "ShouldFilterActiveDirectoryClaimProvider: Unexpected exception when trying to detect if it is central admin web application. Exception: [{0}]", ex);
		}
		return result;
	}

	internal static bool IsUsableClaimProvider(Uri context, string strClaimProvider, PeoplePickerQuerySettings querySettings, out bool isResolveOnly)
	{
		bool flag = false;
		IEnumerable<SPClaimProvider> claimProvidersForContext = SPClaimProviderManager.Local.GetClaimProvidersForContext(context, SPClaimProviderOperationOptions.OverrideContextRules | SPClaimProviderOperationOptions.OverrideDefaultFlag | SPClaimProviderOperationOptions.AllZones, new string[1] { strClaimProvider });
		SPClaimProvider sPClaimProvider = null;
		isResolveOnly = false;
		if (claimProvidersForContext.Count() != 1)
		{
			throw new ArgumentException(null, "strClaimProvider");
		}
		sPClaimProvider = claimProvidersForContext.First();
		isResolveOnly = sPClaimProvider.SupportsResolve && !sPClaimProvider.SupportsSearch && !sPClaimProvider.SupportsHierarchy;
		return (sPClaimProvider.SupportsResolve || sPClaimProvider.SupportsSearch || sPClaimProvider.SupportsHierarchy) && (!(sPClaimProvider is SPActiveDirectoryClaimProvider) || !ShouldFilterActiveDirectoryClaimProvider()) && (querySettings == null || !querySettings.ExcludeAllUsersOnTenantClaim || !(sPClaimProvider.Name == "TenantAllUsers"));
	}

	internal static string[] ProviderNames(Uri context, bool isPickingMode, string claimProviders, SPClaimProviderOperationOptions claimProviderOperationOption, PeoplePickerQuerySettings querySettings)
	{
		if (string.IsNullOrEmpty(claimProviders))
		{
			return null;
		}
		List<string> list = null;
		List<string> list2 = new List<string>();
		string[] array = claimProviders.Split(GetCommaSeparatorCharArray(), StringSplitOptions.RemoveEmptyEntries);
		bool isResolveOnly = false;
		string[] array2 = array;
		foreach (string text in array2)
		{
			try
			{
				if (IsUsableClaimProvider(context, text, querySettings, out isResolveOnly) && (!isPickingMode || !isResolveOnly))
				{
					list2.Add(text);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1635799u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Invalid Claim Provider name passed to PeoplePicker. Error Message: {0}\n Callstack: {1}.", ex.Message, ex.StackTrace);
			}
		}
		list = new List<string>(SPClaimProviderManager.Local.GetClaimProviderNamesForContext(context, claimProviderOperationOption, list2));
		return list.ToArray();
	}

	internal static SPPrincipalSource ComputeDefaultPrincipalSource(SPWeb web)
	{
		if (web != null && web.IsADAccountCreationMode)
		{
			return SPPrincipalSource.UserInfoList;
		}
		return SPPrincipalSource.All;
	}

	internal static bool LimitSearchPrincipalSourceToSiteCollection(SPContext context, Guid webAppId)
	{
		if (context != null && context.Web != null && context.Web.CurrentUser != null && context.Web.CurrentUser.IsShareByEmailGuestUser)
		{
			return true;
		}
		if (webAppId == Guid.Empty && context != null && context.Web != null && context.Web.Site != null && context.Web.Site.WebApplication != null)
		{
			return context.Web.Site.WebApplication.PeoplePickerSettings.OnlySearchWithinSiteCollection;
		}
		return false;
	}

	internal static bool LimitResolvePrincipalSourceToSiteCollection(SPContext context, Guid webAppId)
	{
		if (context != null && context.Web != null && context.Web.CurrentUser != null && context.Web.CurrentUser.IsShareByEmailGuestUser)
		{
			return true;
		}
		if (webAppId == Guid.Empty && context != null && context.Web != null && context.Web.Site != null && context.Web.Site.WebApplication != null)
		{
			return context.Web.Site.WebApplication.PeoplePickerSettings.PeopleEditorOnlyResolveWithinSiteCollection;
		}
		return false;
	}

	public ArrayList ResolveAccountsByArrKeys(string[] arrStrKeys)
	{
		SetAccountSelection(SelectionSet, ref AccountSelection);
		UpdateEntities(GetAccountsEntities(arrStrKeys));
		return base.Entities;
	}

	internal static PickerEntity ConvertEmailAddressToEntity(string strEmail)
	{
		PickerEntity pickerEntity = new PickerEntity();
		pickerEntity.Key = strEmail;
		pickerEntity.DisplayText = strEmail;
		pickerEntity.Description = strEmail;
		pickerEntity.EntityData[PeopleInfo.AccountName] = strEmail;
		pickerEntity.EntityData[PeopleInfo.Email] = strEmail;
		pickerEntity.EntityData[PeopleInfo.SPUserId] = strEmail;
		pickerEntity.EntityData[PeopleInfo.SIPAddress] = strEmail;
		pickerEntity.EntityData[PeopleInfo.PrincipalType] = StrPrincipalTypeUnvalidatedEmailAddress;
		return pickerEntity;
	}

	internal static PickerEntity ConvertPrincipalInfoToPickerEntity(SPPrincipalInfo principal)
	{
		PickerEntity pickerEntity = new PickerEntity();
		pickerEntity.Key = principal.LoginName;
		pickerEntity.DisplayText = principal.DisplayName;
		if (string.IsNullOrEmpty(pickerEntity.DisplayText))
		{
			pickerEntity.DisplayText = principal.LoginName;
		}
		pickerEntity.Description = principal.LoginName;
		if (!string.IsNullOrEmpty(principal.LoginName))
		{
			pickerEntity.EntityData[PeopleInfo.AccountName] = principal.LoginName;
		}
		if (!string.IsNullOrEmpty(principal.JobTitle))
		{
			pickerEntity.EntityData[PeopleInfo.JobTitle] = principal.JobTitle;
		}
		if (!string.IsNullOrEmpty(principal.Department))
		{
			pickerEntity.EntityData[PeopleInfo.Department] = principal.Department;
		}
		if (!string.IsNullOrEmpty(principal.Email))
		{
			pickerEntity.EntityData[PeopleInfo.Email] = principal.Email;
		}
		if (!string.IsNullOrEmpty(principal.OtherMails))
		{
			pickerEntity.EntityData[PeopleInfo.OtherMails] = principal.OtherMails;
		}
		if (!string.IsNullOrEmpty(principal.SIPAddress))
		{
			pickerEntity.EntityData[PeopleInfo.SIPAddress] = principal.SIPAddress;
		}
		if (principal.PrincipalId != -1)
		{
			if (principal.IsSharePointGroup)
			{
				pickerEntity.EntityData[PeopleInfo.SPGroupId] = principal.PrincipalId.ToString(CultureInfo.InvariantCulture);
			}
			else
			{
				pickerEntity.EntityData[PeopleInfo.SPUserId] = principal.PrincipalId.ToString(CultureInfo.InvariantCulture);
			}
		}
		if (!string.IsNullOrEmpty(principal.SIPAddress))
		{
			pickerEntity.EntityData[PeopleInfo.SIPAddress] = principal.SIPAddress;
		}
		if (principal.IsShareByEmailGuestUser)
		{
			pickerEntity.EntityData[PeopleInfo.PrincipalType] = "GUEST_USER";
		}
		else
		{
			pickerEntity.EntityData[PeopleInfo.PrincipalType] = principal.PrincipalType.ToString();
		}
		if (!string.IsNullOrEmpty(principal.Mobile))
		{
			pickerEntity.EntityData[PeopleInfo.MobilePhone] = principal.Mobile;
		}
		return pickerEntity;
	}

	internal static SPPrincipalType ConvertAccountSelectionToPrincipalTypes(bool[] accountSelection)
	{
		SPPrincipalType sPPrincipalType = SPPrincipalType.None;
		if (accountSelection[0])
		{
			sPPrincipalType |= SPPrincipalType.User;
		}
		if (accountSelection[1])
		{
			sPPrincipalType |= SPPrincipalType.DistributionList;
		}
		if (accountSelection[2])
		{
			sPPrincipalType |= SPPrincipalType.SecurityGroup;
		}
		if (accountSelection[3])
		{
			sPPrincipalType |= SPPrincipalType.SharePointGroup;
		}
		return sPPrincipalType;
	}

	internal static string ConvertPrincipalTypeToSelectionSet(SPPrincipalType type)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (PrincipalTypeSet(type, SPPrincipalType.User))
		{
			stringBuilder.Append("User");
		}
		if (PrincipalTypeSet(type, SPPrincipalType.SecurityGroup))
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append("SecGroup");
		}
		if (PrincipalTypeSet(type, SPPrincipalType.DistributionList))
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append("DL");
		}
		if (PrincipalTypeSet(type, SPPrincipalType.SharePointGroup))
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append("SharePointGroup");
		}
		return stringBuilder.ToString();
	}

	internal static bool PrincipalTypeSet(SPPrincipalType principalTypeValue, SPPrincipalType principalTypeTest)
	{
		return (principalTypeValue & principalTypeTest) == principalTypeTest;
	}

	internal static bool PrincipalSourceSet(SPPrincipalSource principalSourceValue, SPPrincipalSource principalSourceTest)
	{
		return (principalSourceValue & principalSourceTest) == principalSourceTest;
	}

	internal static string[] ConvertAccountSelectionToEntityTypes(Uri context, string selectionSet)
	{
		if (!string.IsNullOrEmpty(selectionSet))
		{
			List<string> list = new List<string>(selectionSet.Split(GetCommaSeparatorCharArray(), StringSplitOptions.RemoveEmptyEntries));
			if (selectionSet.IndexOf("SecGroup", StringComparison.OrdinalIgnoreCase) > -1)
			{
				list.AddRange(SPClaimEntityTypes.GetEntityTypesForSecurityGroupPrincipalType(context));
			}
			return list.ToArray();
		}
		return null;
	}

	internal static ArrayList ConvertSPPrincipalToPickerEntity(SPPrincipal principal)
	{
		ArrayList arrayList = new ArrayList();
		SPPrincipalInfo sPPrincipalInfo = null;
		if (principal is SPUser sPUser)
		{
			sPPrincipalInfo = SPPrincipalInfo.CreateFromAccountName(MatchType.AccountName, SPPrincipalType.User, sPUser.LoginName, sPUser);
		}
		else
		{
			SPGroup sPGroup = principal as SPGroup;
			sPPrincipalInfo = SPPrincipalInfo.CreateFromAccountName(MatchType.AccountName, SPPrincipalType.SharePointGroup, sPGroup.Name, sPGroup);
		}
		PickerEntity pickerEntity = ConvertPrincipalInfoToPickerEntity(sPPrincipalInfo);
		pickerEntity.IsResolved = true;
		arrayList.Add(pickerEntity);
		return arrayList;
	}

	internal void SetPrincipalAsResolveEntity(SPPrincipal principal)
	{
		ArrayList list = ConvertSPPrincipalToPickerEntity(principal);
		bool validateResolvedEntity = ValidateResolvedEntity;
		ValidateResolvedEntity = false;
		try
		{
			UpdateEntities(list);
		}
		finally
		{
			ValidateResolvedEntity = validateResolvedEntity;
		}
	}

	private static PickerEntity[] MergeEntities(PickerEntity[] suggestions1, PickerEntity[] suggestions2)
	{
		if (suggestions1 == null || suggestions1.Length == 0)
		{
			return suggestions2;
		}
		if (suggestions2 == null || suggestions2.Length == 0)
		{
			return suggestions1;
		}
		PickerEntity[] array = new PickerEntity[suggestions1.Length + suggestions2.Length];
		suggestions1.CopyTo(array, 0);
		suggestions2.CopyTo(array, suggestions1.Length);
		return array;
	}

	public void SetCannotBeBlankErrorMessage(string errorMessage)
	{
		base.CannotBeBlankErrorMessage = errorMessage;
	}

	public override PickerEntity ValidateEntity(PickerEntity entity)
	{
		PickerEntity[] array = null;
		bool[] array2 = new bool[AccountSelection.Length];
		if (!DoesUserHavePermissions)
		{
			entity.IsResolved = false;
			return entity;
		}
		if (entity.IsResolved && !ValidateResolvedEntity)
		{
			if (AugmentEntitiesFromUserInfo && IsClaimsMode())
			{
				AugmentEntityFromPrincipalInfo(entity);
			}
			return entity;
		}
		if (entity.Key.Contains("id=span"))
		{
			entity.Key = string.Empty;
			entity.Description = SPResource.GetString("MissingRequiredField");
			return entity;
		}
		if (entity.Key.Length > 100)
		{
			entity.Description = SPResource.GetString("PickerTooLong");
			return entity;
		}
		if (IsClaimsMode() && PrincipalSource != SPPrincipalSource.UserInfoList)
		{
			PickerEntity[] array3 = null;
			PickerEntity[] array4 = null;
			if (AccountSelection[0] && AcceptAnyEmailAddresses)
			{
				if (FIsEntityFromAcceptAnyEmailAddress(entity))
				{
					array = new PickerEntity[1] { entity };
				}
				else
				{
					AccountSelection.CopyTo(array2, 0);
					bool[] accountSelection = AccountSelection;
					bool flag;
					AccountSelection[2] = (flag = (AccountSelection[3] = false));
					accountSelection[1] = flag;
					array = ResolveSPEntities(entity, shouldSetExactMatch: false);
					array2.CopyTo(AccountSelection, 0);
					if (array == null || array.Length != 1 || !FIsEntityFromAcceptAnyEmailAddress(array[0]))
					{
						array = null;
					}
				}
			}
			if (array == null)
			{
				if (AccountSelection[3])
				{
					AccountSelection.CopyTo(array2, 0);
					AccountSelection[0] = false;
					AccountSelection[1] = false;
					AccountSelection[2] = false;
					array3 = ResolveSPEntities(entity, shouldSetExactMatch: false);
					array2.CopyTo(AccountSelection, 0);
					if (array3 != null && array3.Length == 1 && string.Compare(entity.Key, array3[0].Key, StringComparison.OrdinalIgnoreCase) == 0)
					{
						array = array3;
					}
				}
				if (array == null)
				{
					if ((!entity.IsResolved || SPClaimEncodingManager.IsEncodedClaim(entity.Key)) && (array3 == null || (array3 != null && array3.Length < 10)))
					{
						AccountSelection.CopyTo(array2, 0);
						AccountSelection[1] = false;
						AccountSelection[3] = false;
						array4 = ResolveClaimsEntities(entity);
						array2.CopyTo(AccountSelection, 0);
						if ((PrincipalSource & SPPrincipalSource.UserInfoList) == SPPrincipalSource.UserInfoList && (array4 == null || array4.Length == 0 || array4.Length > 1 || array4[0] == null || array4[0].MultipleMatches.Count > 0))
						{
							array4 = ArrEntityAppendEntitiesFromUserInfoList(entity, array4);
						}
					}
					array = MergeEntities(array3, array4);
				}
			}
			if (array != null && array.Length > 1)
			{
				string[] array5 = entity.Key.Split('\\');
				if (array5 != null && array5.Length == 2)
				{
					ArrayList arrayList = new ArrayList();
					PickerEntity[] array6 = array;
					foreach (PickerEntity pickerEntity in array6)
					{
						string[] array7 = pickerEntity.Key.Split('\\');
						if (array7 != null && array7.Length == 2 && array7[0].Equals(array5[0], StringComparison.OrdinalIgnoreCase))
						{
							arrayList.Add(pickerEntity);
						}
					}
					if (arrayList.Count > 0)
					{
						array = new PickerEntity[arrayList.Count];
						arrayList.CopyTo(array);
						if (arrayList.Count == 1)
						{
							entity = arrayList[0] as PickerEntity;
							entity.IsResolved = true;
						}
					}
				}
				if (!entity.IsResolved)
				{
					PickerEntity[] array8 = array;
					foreach (PickerEntity pickerEntity2 in array8)
					{
						if (!string.IsNullOrEmpty(pickerEntity2.ProviderDisplayName))
						{
							pickerEntity2.DisplayText = string.Format(CultureInfo.CurrentUICulture, "{0} [{1}]", new object[2] { pickerEntity2.DisplayText, pickerEntity2.ProviderDisplayName });
						}
					}
				}
			}
		}
		else
		{
			array = ResolveSPEntities(entity, shouldSetExactMatch: true);
		}
		if (array == null || (array != null && array.Length == 0))
		{
			entity.Description = SPResource.GetString("PeoplePickerEntryNotFound");
			entity.IsResolved = false;
		}
		else if (array.Length == 1 && ExactMatch)
		{
			entity = array[0];
			entity.IsResolved = true;
		}
		else
		{
			m_htMoreMatches[entity.Key] = array;
			if (IsIE55Plus())
			{
				entity.Description = SPResource.GetString("PeoplePickerMoreResultsReturned");
			}
			else
			{
				entity.Description = SPResource.GetString("PeoplePickerMoreResultsReturnedDownLevel");
			}
		}
		ExactMatch = true;
		if (AugmentEntitiesFromUserInfo && IsClaimsMode())
		{
			AugmentEntityFromPrincipalInfo(entity);
		}
		return entity;
	}

	private PickerEntity[] ArrEntityAppendEntitiesFromUserInfoList(PickerEntity entity, PickerEntity[] arrEntity)
	{
		PickerEntity[] array = arrEntity;
		if (entity != null)
		{
			IList<SPPrincipalInfo> list = null;
			try
			{
				int maxCount = 20;
				bool reachMaxCount = false;
				list = SPUtility.SearchPrincipals(SPControl.GetContextWeb(Context), entity.Key, SPPrincipalType.User, SPPrincipalSource.UserInfoList, SPUsers, maxCount, out reachMaxCount);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1731803512u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Ignoring failure to get additional UserInfo data for resolved claims entities in PeoplePicker. Error Message: {0}\n Callstack: {1}.", ex.Message, ex.StackTrace);
			}
			List<PickerEntity> list2 = null;
			if (list != null)
			{
				list2 = new List<PickerEntity>();
				foreach (SPPrincipalInfo item2 in list)
				{
					bool flag = false;
					if (item2 == null || item2.PrincipalId == -1)
					{
						continue;
					}
					if (array != null)
					{
						PickerEntity[] array2 = array;
						foreach (PickerEntity pickerEntity in array2)
						{
							if (string.Compare(pickerEntity.Key, item2.LoginName, StringComparison.Ordinal) == 0)
							{
								flag = true;
								break;
							}
						}
					}
					if (!flag)
					{
						PickerEntity item = ConvertPrincipalInfoToPickerEntity(item2);
						list2.Add(item);
					}
				}
			}
			if (list2 != null && list2.Count > 0)
			{
				int num;
				if (array == null)
				{
					array = new PickerEntity[list2.Count];
					num = 0;
				}
				else
				{
					num = array.Length;
					Array.Resize(ref array, array.Length + list2.Count);
				}
				foreach (PickerEntity item3 in list2)
				{
					array[num++] = item3;
				}
			}
		}
		return array;
	}

	private void AugmentEntityFromPrincipalInfo(PickerEntity entityToAugment)
	{
		if (entityToAugment == null || string.IsNullOrEmpty(entityToAugment.Key) || !FEntityNeedsAugmenting(entityToAugment))
		{
			return;
		}
		int maxCount = 20;
		bool reachMaxCount = false;
		IList<SPPrincipalInfo> list = null;
		try
		{
			list = SPUtility.SearchPrincipals(SPControl.GetContextWeb(Context), entityToAugment.Key, SPPrincipalType.User | SPPrincipalType.SecurityGroup, SPPrincipalSource.UserInfoList, SPUsers, maxCount, out reachMaxCount);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1731685689u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Ignoring failure to get additional UserInfo data for resolved claims entities in PeoplePicker. Error Message: {0}\n Callstack: {2}.", ex.Message, ex.StackTrace);
		}
		if (list == null)
		{
			return;
		}
		foreach (SPPrincipalInfo item in list)
		{
			if (item != null && item.PrincipalId != -1 && string.Compare(entityToAugment.Key, item.LoginName, StringComparison.Ordinal) == 0)
			{
				AugmentPickerEntityFieldsFromPrincipalInfo(entityToAugment, item);
				break;
			}
		}
	}

	private static bool FEntityNeedsAugmenting(PickerEntity entity)
	{
		bool flag = false;
		if (entity != null)
		{
			flag = string.IsNullOrEmpty(entity.EntityData[PeopleEditorEntityDataKeys.UserId] as string) && string.IsNullOrEmpty(entity.EntityData[PeopleEditorEntityDataKeys.SharePointGroupId] as string);
			if (!flag)
			{
				string[] arrStrDataKeys = PeopleEditorEntityDataKeys.arrStrDataKeys;
				foreach (string text in arrStrDataKeys)
				{
					if (text != PeopleEditorEntityDataKeys.UserId && text != PeopleEditorEntityDataKeys.SharePointGroupId && string.IsNullOrEmpty(entity.EntityData[text] as string))
					{
						flag = true;
						break;
					}
				}
			}
		}
		return flag;
	}

	private static void AugmentPickerEntityFieldsFromPrincipalInfo(PickerEntity entityToAugment, SPPrincipalInfo pinf)
	{
		PickerEntity pickerEntity = ConvertPrincipalInfoToPickerEntity(pinf);
		string[] arrStrDataKeys = PeopleEditorEntityDataKeys.arrStrDataKeys;
		foreach (string key in arrStrDataKeys)
		{
			if (string.IsNullOrEmpty(entityToAugment.EntityData[key] as string))
			{
				entityToAugment.EntityData[key] = pickerEntity.EntityData[key];
			}
		}
	}

	internal static Uri GetContext(HttpContext httpContext, Guid webApplicationId, SPUrlZone? zone)
	{
		Uri uri = null;
		if (webApplicationId == Guid.Empty)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(httpContext);
			uri = new Uri(contextWeb.Url);
		}
		else
		{
			SPWebApplication sPWebApplication = (SPWebApplication)SPFarm.Local.GetObject(webApplicationId);
			SPUrlZone zone2 = SPUrlZone.Default;
			if (zone.HasValue)
			{
				zone2 = zone.Value;
			}
			uri = sPWebApplication.GetResponseUri(zone2);
			SPThreadContext.Items["SPActiveDirectoryClaimProviderIgnoreContext"] = null;
		}
		return uri;
	}

	internal static SPClaimProviderOperationOptions GetOperationOptions(bool allUrlZones, SPClaimProviderOperationOptions mode)
	{
		SPClaimProviderOperationOptions sPClaimProviderOperationOptions = mode;
		if (allUrlZones)
		{
			sPClaimProviderOperationOptions = sPClaimProviderOperationOptions | SPClaimProviderOperationOptions.AllZones | SPClaimProviderOperationOptions.WindowsRequired;
		}
		return sPClaimProviderOperationOptions;
	}

	internal static bool FIsEntityFromAcceptAnyEmailAddress(PickerEntity entity)
	{
		string text = entity.EntityData[PeopleInfo.PrincipalType] as string;
		if (!string.IsNullOrEmpty(text))
		{
			return string.CompareOrdinal(text, StrPrincipalTypeUnvalidatedEmailAddress) == 0;
		}
		return false;
	}

	internal static bool FIsGuestUserEntity(PickerEntity entity)
	{
		bool result = false;
		if (entity.EntityData[PeopleInfo.PrincipalType] is string strA && string.CompareOrdinal(strA, "GUEST_USER") == 0)
		{
			result = true;
		}
		return result;
	}

	internal static bool FIsEntityPendingGuestUser(PickerEntity entity)
	{
		bool flag = false;
		bool result = false;
		if (flag)
		{
			return result;
		}
		return false;
	}

	private PickerEntity[] ResolveClaimsEntities(PickerEntity entity)
	{
		PickerEntity[] array = null;
		Uri uri = null;
		try
		{
			uri = GetContext(Context, WebApplicationId, UrlZone);
			SPClaimProviderOperationOptions operationOptions = GetOperationOptions(AllUrlZones, ClaimProviderOperationOption);
			string[] entityTypes = ConvertAccountSelectionToEntityTypes(uri, SelectionSet);
			string[] providerNames = ClaimProviderNames(uri, isPickingMode: false);
			PickerEntity[] array2 = null;
			if (entity.Claim != null)
			{
				if (CanResolveEncodedClaim(entity.Key))
				{
					array2 = SPClaimProviderOperations.Resolve(uri, operationOptions, providerNames, entityTypes, entity.Claim);
				}
			}
			else
			{
				array2 = SPClaimProviderOperations.Resolve(uri, operationOptions, providerNames, entityTypes, entity.Key);
			}
			if (array2 != null && array2.Length > 10)
			{
				array = new PickerEntity[10];
				for (int i = 0; i < 10; i++)
				{
					array[i] = array2[i];
				}
			}
			else
			{
				List<PickerEntity> list = new List<PickerEntity>();
				if (array2 != null)
				{
					PickerEntity[] array3 = array2;
					foreach (PickerEntity pickerEntity in array3)
					{
						if (pickerEntity.IsResolved)
						{
							list.Add(pickerEntity);
							continue;
						}
						ExactMatch = false;
						if (pickerEntity.MultipleMatches != null)
						{
							list.AddRange((PickerEntity[])pickerEntity.MultipleMatches.ToArray(typeof(PickerEntity)));
						}
					}
				}
				array = list.ToArray();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1633957239u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "{0}. Error Message: {1}\n Callstack: {2}.", "Claims Resolve call failed", ex.Message, ex.StackTrace);
		}
		if (SPUsers != null && SPUsers.Count > 0 && array != null && array.Length > 0)
		{
			array = ArrPickerEntityFilterBySPUserCollection(array, SPUsers);
		}
		return array;
	}

	internal static PickerEntity[] ArrPickerEntityFilterBySPUserCollection(PickerEntity[] entities, SPUserCollection spuc)
	{
		if (entities.Length == 1)
		{
			if (spuc.TryGetIdByLogin(entities[0].Key) == -1)
			{
				entities = null;
			}
		}
		else
		{
			int num = 0;
			List<PickerEntity> list = null;
			PickerEntity[] array = entities;
			foreach (PickerEntity pickerEntity in array)
			{
				if (spuc.TryGetIdByLogin(pickerEntity.Key) != -1)
				{
					if (list == null)
					{
						list = new List<PickerEntity>(entities.Length);
					}
					list.Add(pickerEntity);
					num++;
				}
			}
			if (list != null)
			{
				if (num != entities.Length)
				{
					entities = list.ToArray();
				}
			}
			else
			{
				entities = null;
			}
		}
		return entities;
	}

	private PickerEntity[] ResolveSPEntities(PickerEntity entity, bool shouldSetExactMatch)
	{
		PickerEntity[] array = null;
		SPPrincipalType sPPrincipalType = ConvertAccountSelectionToPrincipalTypes(AccountSelection);
		SPPrincipalInfo sPPrincipalInfo = null;
		if (WebApplicationId == Guid.Empty)
		{
			sPPrincipalInfo = SPUtility.ResolvePrincipal(SPControl.GetContextWeb(Context), entity.Key, sPPrincipalType, PrincipalSource, SPUsers, inputIsEmailOnly: false);
		}
		else
		{
			SPWebApplication webApp = (SPWebApplication)SPFarm.Local.GetObject(WebApplicationId);
			sPPrincipalInfo = ((!AllUrlZones) ? SPUtility.ResolvePrincipal(webApp, UrlZone, entity.Key, sPPrincipalType, PrincipalSource, inputIsEmailOnly: false) : SPUtility.ResolveWindowsPrincipal(webApp, entity.Key, sPPrincipalType, inputIsEmailOnly: false));
		}
		if (sPPrincipalInfo != null)
		{
			entity = ConvertPrincipalInfoToPickerEntity(sPPrincipalInfo);
			entity.IsResolved = true;
			array = ArrEntityFromSingleEntity(entity);
		}
		if (array == null)
		{
			if ((sPPrincipalType & SPPrincipalType.User) == SPPrincipalType.User && AcceptAnyEmailAddresses && !string.IsNullOrEmpty(entity.Key))
			{
				PickerEntity pickerEntity = EntityTryEmailAddress(entity);
				if (pickerEntity != null)
				{
					if (SPContext.Current != null && SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAExternalSharing))
					{
						if (!pickerEntity.IsBlocked)
						{
							pickerEntity.IsResolved = true;
						}
					}
					else
					{
						pickerEntity.IsResolved = true;
					}
					array = ArrEntityFromSingleEntity(pickerEntity);
				}
			}
			if (array == null)
			{
				int maxCount = 10;
				bool reachMaxCount = false;
				if (shouldSetExactMatch)
				{
					ExactMatch = false;
				}
				IList<SPPrincipalInfo> list;
				if (WebApplicationId == Guid.Empty)
				{
					list = SPUtility.SearchPrincipals(SPControl.GetContextWeb(Context), entity.Key, sPPrincipalType, PrincipalSource, SPUsers, maxCount, out reachMaxCount);
				}
				else
				{
					SPWebApplication webApp2 = (SPWebApplication)SPFarm.Local.GetObject(WebApplicationId);
					list = ((!AllUrlZones) ? SPUtility.SearchPrincipals(webApp2, UrlZone, entity.Key, sPPrincipalType, PrincipalSource, maxCount, out reachMaxCount) : SPUtility.SearchWindowsPrincipals(webApp2, entity.Key, sPPrincipalType, maxCount, out reachMaxCount));
				}
				List<PickerEntity> list2 = new List<PickerEntity>();
				for (int i = 0; i < list.Count; i++)
				{
					PickerEntity pickerEntity2 = ConvertPrincipalInfoToPickerEntity(list[i]);
					pickerEntity2.IsResolved = true;
					list2.Add(pickerEntity2);
				}
				array = list2.ToArray();
			}
		}
		return array;
	}

	private static PickerEntity[] ArrEntityFromSingleEntity(PickerEntity entity)
	{
		return new PickerEntity[1] { entity };
	}

	internal static PickerEntity EntityTryEmailAddress(PickerEntity entity)
	{
		PickerEntity pickerEntity = null;
		MailAddress mailAddress = null;
		try
		{
			mailAddress = new MailAddress(entity.Key);
		}
		catch (FormatException)
		{
		}
		if (mailAddress != null)
		{
			pickerEntity = ConvertEmailAddressToEntity(entity.Key);
			if (SPContext.IsCurrentContextInitialized && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAExternalSharing))
			{
				SPSite site = SPContext.Current.Web.Site;
				if (site != null && site.SiteSubscription != null)
				{
					bool flag = false;
					SPAllowDenyListManager manager = SPAllowDenyListManager.GetManager(site.SiteSubscription);
					bool flag2 = !manager.IsDomainAccessible(mailAddress.Host);
					if (flag || flag2)
					{
						ULS.SendTraceTag(16798817u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Email host name: {0} is not allowed because it's either being blocked at site [{1}] or blocked at tenant [{2}].", mailAddress.Host, flag.ToString(), flag2.ToString());
						pickerEntity.IsBlocked = true;
						pickerEntity.Description = SPResource.GetString("ClientPeoplePickerEmailBlockedByAllowDenyList");
						if (flag2)
						{
							SPAuditContext sPAuditContext = new SPAuditContext();
							sPAuditContext.EventData.Add("Reason", "DomainBlockedOrNotAllowedByOrganization");
							SharePointAuditRecord.WriteSiteItem(SharePointAuditOperation.SharingInvitationBlocked, site, sPAuditContext);
						}
						else if (flag)
						{
							SPAuditContext sPAuditContext2 = new SPAuditContext();
							sPAuditContext2.EventData.Add("Reason", "DomainBlockedOrNotAllowedBySiteCollection");
							SharePointAuditRecord.WriteSiteItem(SharePointAuditOperation.SharingInvitationBlocked, site, sPAuditContext2);
						}
					}
				}
			}
		}
		return pickerEntity;
	}

	internal static bool CanResolveEncodedClaim(string encodedClaim)
	{
		return true;
	}

	protected override PickerEntity[] ResolveErrorBySearch(string unresolvedText)
	{
		return (PickerEntity[])m_htMoreMatches[unresolvedText];
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		base.PickerDialogType = typeof(PeoplePickerDialog);
		UpdateCustomProperty();
		SetAccountSelection(SelectionSet, ref AccountSelection);
		m_onInitCalled = true;
		if (!string.IsNullOrEmpty(m_commaSeparatedAccountsDelayedUntilOnInit))
		{
			UpdateEntities(GetAccountsEntities(m_commaSeparatedAccountsDelayedUntilOnInit));
			m_commaSeparatedAccountsDelayedUntilOnInit = null;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		if (contextWeb.IsADAccountCreationMode && ShowCreateButtonInActiveDirectoryAccountCreationMode)
		{
			string text = IE55PlusDialogFeature;
			if (!IsIE55Plus())
			{
				text = NoneIE55PlusDialogFeature;
			}
			string text2 = contextWeb.ServerRelativeUrl;
			if (!text2.EndsWith("/"))
			{
				text2 += "/";
			}
			text2 = text2 + SPUtility.ContextLayoutsFolder + "/CreateAdAccount.aspx?";
			string text3 = text2;
			text2 = text3 + "MultiSelect=" + SPHttpUtility.UrlKeyValueEncode(base.MultiSelect.ToString()) + "&ForceClaims=" + SPHttpUtility.UrlKeyValueEncode(ForceClaims.ToString()) + "&DisableClaims=" + SPHttpUtility.UrlKeyValueEncode(IsClaimsDisabled.ToString()) + "&EnabledClaimProviders=" + SPHttpUtility.UrlKeyValueEncode(EnabledClaimProviders) + "&MaximumHeight=" + SPHttpUtility.UrlKeyValueEncode(base.MaximumHeight.ToString(CultureInfo.InvariantCulture));
			if (base.EntitySeparator != 0)
			{
				text2 = text2 + "&EntitySeparator=" + SPHttpUtility.UrlKeyValueEncode(base.EntitySeparator.ToString());
			}
			text2 = SPHttpUtility.UrlPathEncode(text2, allowHashParameter: false);
			string script = "\r\n                function CreateAccountCallbackWrapper" + ClientID + "(xml)\r\n                {\r\n                    if(xml==null)\r\n                        return;\r\n\r\n                    var ctx='" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) + "';\r\n                    EntityEditorCallback(xml,ctx);\r\n                }\r\n                \r\n                function CreateAccount" + ClientID + "()\r\n                {\r\n                        var sDialogUrl = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2) + "'\r\n                        var sFeatures='" + text + "';\r\n\r\n                        var rv=commonShowModalDialog(sDialogUrl, sFeatures, CreateAccountCallbackWrapper" + ClientID + ");\r\n                }";
			if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, typeof(PeopleEditor), "CreateAccount" + ClientID))
			{
				SPPageContentManager.RegisterClientScriptBlock(Page, typeof(PeopleEditor), "CreateAccount" + ClientID, script);
			}
		}
		if (string.IsNullOrEmpty(DialogTitle))
		{
			DialogTitle = PeoplePickerDialog.ComposeDefaultTitle(AccountSelection);
		}
		base.OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (DoesUserHavePermissions)
		{
			base.Render(writer);
			return;
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-descriptiontext");
		writer.RenderBeginTag(HtmlTextWriterTag.Span);
		writer.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("PeoplePickerNoPermission")));
		writer.RenderEndTag();
	}

	internal bool IsClaimsMode()
	{
		if (IsClaimsDisabled)
		{
			return false;
		}
		if (ForceClaims)
		{
			return true;
		}
		try
		{
			if (WebApplicationId != Guid.Empty)
			{
				SPWebApplication sPWebApplication = (SPWebApplication)SPFarm.Local.GetObject(WebApplicationId);
				return sPWebApplication.UseClaimsAuthentication;
			}
			if (HttpContext.Current != null && SPContext.Current != null && SPContext.Current.Site != null && SPContext.Current.Site.WebApplication != null)
			{
				return SPContext.Current.Site.WebApplication.UseClaimsAuthentication;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	private string GetResolvedEntityAccounts()
	{
		ArrayList resolvedEntities = base.ResolvedEntities;
		StringBuilder stringBuilder = new StringBuilder(100);
		foreach (PickerEntity item in resolvedEntities)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(GetCommaSeparatorCharArray());
			}
			stringBuilder.Append(item.Key);
		}
		return stringBuilder.ToString();
	}

	private string GetAllEntityAccounts()
	{
		ArrayList entities = base.Entities;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (PickerEntity item in entities)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(GetCommaSeparatorCharArray());
			}
			stringBuilder.Append(item.Key);
		}
		return stringBuilder.ToString();
	}

	private ArrayList GetAccountsEntities(string commaSeparatedAccounts)
	{
		if (!string.IsNullOrEmpty(commaSeparatedAccounts))
		{
			return GetAccountsEntities(commaSeparatedAccounts.Split(GetCommaSeparatorCharArray(), StringSplitOptions.RemoveEmptyEntries));
		}
		return new ArrayList();
	}

	private ArrayList GetAccountsEntities(string[] arrStrKeys)
	{
		ArrayList arrayList = new ArrayList();
		if (arrStrKeys != null && arrStrKeys.Length > 0)
		{
			foreach (string text in arrStrKeys)
			{
				string text2 = text.Trim();
				if (!string.IsNullOrEmpty(text2))
				{
					PickerEntity pickerEntity = new PickerEntity();
					pickerEntity.Key = text2;
					arrayList.Add(pickerEntity);
				}
			}
		}
		return arrayList;
	}

	private void UpdateCustomProperty()
	{
		base.CustomProperty = SelectionSet + CustomPropertySeparator + SharePointGroup + CustomPropertySeparator + ((int)PrincipalSource).ToString(CultureInfo.InvariantCulture) + CustomPropertySeparator + ((WebApplicationId == Guid.Empty) ? string.Empty : WebApplicationId.ToString("N")) + CustomPropertySeparator + ((!UrlZone.HasValue) ? string.Empty : UrlZone.Value.ToString()) + CustomPropertySeparator + AllUrlZones.ToString();
	}

	internal static void SetAccountSelection(string SelectionSet, ref bool[] AccountSelection)
	{
		if (SelectionSet == null)
		{
			return;
		}
		string[] array = SelectionSet.Split(GetCommaSeparatorCharArray());
		for (int i = array.GetLowerBound(0); i <= array.GetUpperBound(0); i++)
		{
			try
			{
				AccountSelection[(int)(AccountType)Enum.Parse(typeof(AccountType), array[i], ignoreCase: true)] = true;
			}
			catch
			{
			}
		}
	}

	internal void ResolveSPObjects(string groupName)
	{
		if (groupName != null && groupName.Length > 0)
		{
			SPGroupValue = ResolveSharePointGroup(groupName);
			SPUsers = ((SPGroupValue != null) ? SPGroupValue.Users : null);
		}
		else
		{
			SPGroupValue = null;
			SPUsers = null;
		}
	}

	internal static SPGroup ResolveSharePointGroup(string groupName)
	{
		SPGroup result = null;
		try
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			SPGroupCollection siteGroups = contextWeb.SiteGroups;
			result = siteGroups[groupName];
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946614839u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "{0}. Error Message: {1}\n Callstack: {2}.", SPResource.GetString("PeoplePickerSPGroupResolveError", groupName), ex.Message, ex.StackTrace);
		}
		return result;
	}

	internal static string GetAccountDescription(PickerEntity entity)
	{
		return entity.Key;
	}

	internal static string GetMembershipProviderWildCard(NameValueCollection wildcards, string providerName)
	{
		if (wildcards == null)
		{
			throw new ArgumentNullException("wildcards");
		}
		if (providerName == null)
		{
			throw new ArgumentNullException("providerName");
		}
		string text = wildcards[providerName];
		if (text != null)
		{
			return text;
		}
		return "";
	}

	internal static string GetMembershipProviderWildCard(string providerName)
	{
		return GetMembershipProviderWildCard(MembershipProviderWildcards, providerName);
	}

	internal static string GetAccountName(byte[] rgbySID)
	{
		string result = null;
		try
		{
			result = GetAccountFromSid(rgbySID);
		}
		catch
		{
		}
		return result;
	}

	internal static byte[] GetSID(ResultPropertyCollection propcol)
	{
		if (propcol == null)
		{
			throw new ArgumentNullException("propcol");
		}
		string sIDPropertyToUse = GetSIDPropertyToUse(propcol);
		ResultPropertyValueCollection resultPropertyValueCollection = propcol[sIDPropertyToUse];
		if (resultPropertyValueCollection != null && resultPropertyValueCollection.Count > 0 && resultPropertyValueCollection[0] != null)
		{
			return (byte[])resultPropertyValueCollection[0];
		}
		return null;
	}

	internal static string GetSIDPropertyToUse(ResultPropertyCollection propcol)
	{
		string result = "objectSID";
		if (propcol.Contains("userAccountControl"))
		{
			ResultPropertyValueCollection resultPropertyValueCollection = propcol["userAccountControl"];
			int num = (int)resultPropertyValueCollection[0];
			if ((num & 2) != 0)
			{
				return MasterSID;
			}
		}
		if (propcol.Contains("objectClass"))
		{
			ResultPropertyValueCollection resultPropertyValueCollection2 = propcol["objectClass"];
			if (resultPropertyValueCollection2.Contains("contact"))
			{
				return MasterSID;
			}
		}
		return result;
	}

	internal static string GetAccountName(ResultPropertyCollection propcol)
	{
		string text = null;
		return GetAccountName(GetSID(propcol));
	}

	internal static string GetAccountName(ResultPropertyCollection propcol, out SPAdvApi32.SID_NAME_USE sidNameUse)
	{
		string result = null;
		sidNameUse = SPAdvApi32.SID_NAME_USE.SidTypeInvalid;
		try
		{
			result = GetAccountFromSid(GetSID(propcol), out var _, out var _, out sidNameUse);
		}
		catch
		{
		}
		return result;
	}

	internal static ResultPropertyCollection GetUserPropCollectionBySID(SPActiveDirectoryDomain gcPath, byte[] rgbySID, string[] rgstrProp, string customFilter)
	{
		if (rgbySID == null)
		{
			return null;
		}
		ResultPropertyCollection result = null;
		ArrayList rgResults = null;
		try
		{
			string strFilter = ((!string.IsNullOrEmpty(customFilter)) ? string.Format(CultureInfo.InvariantCulture, "(&(objectSID={0}){1})", new object[2]
			{
				GetLDAPOctetString(rgbySID, fWithByteSeperator: true),
				customFilter
			}) : string.Format(CultureInfo.InvariantCulture, "(&(objectSID={0}))", new object[1] { GetLDAPOctetString(rgbySID, fWithByteSeperator: true) }));
			SearchFromGC(gcPath, strFilter, rgstrProp, SPUserUtility.DefaultActiveDirectorySearchTimeout, 0, null, out rgResults);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(943224682u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Exception when search SID \"{0}\" from AD \"{1}\". Exception={2}", GetSidHexRepresentation(rgbySID), gcPath.Name, ex.Message);
		}
		if (rgResults != null && rgResults.Count > 0)
		{
			result = ((SearchedADResult)rgResults[0]).ADResult;
		}
		return result;
	}

	internal static int SearchFromGC(SPActiveDirectoryDomain domain, string strFilter, string[] rgstrProp, int nTimeout, int nSizeLimit, SPUserCollection spUsers, out ArrayList rgResults)
	{
		rgResults = new ArrayList(20);
		SearchResultCollection searchResultCollection = null;
		int result = 0;
		if (nSizeLimit <= 0)
		{
			nSizeLimit = 200;
		}
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				DirectorySearcher directorySearcher = domain.GetDirectorySearcher();
				directorySearcher.Filter = strFilter;
				directorySearcher.PageSize = 20;
				directorySearcher.SearchScope = SearchScope.Subtree;
				directorySearcher.SizeLimit = nSizeLimit + 1;
				if (rgstrProp != null)
				{
					directorySearcher.PropertiesToLoad.AddRange(rgstrProp);
				}
				directorySearcher.PropertiesToLoad.Add(MasterSID);
				TimeSpan serverTimeLimit = (directorySearcher.ServerPageTimeLimit = new TimeSpan(0, 0, nTimeout));
				directorySearcher.ServerTimeLimit = serverTimeLimit;
				try
				{
					DateTime dateTime = DateTime.Now.AddSeconds(nTimeout);
					ULS.SendTraceTag(1718907185u, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Verbose, "SearchFromGC name = {0}. start ...", domain.Name);
					ULS.SendTraceTag(4468831u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SearchFromGC query = {0}", strFilter);
					searchResultCollection = directorySearcher.FindAll();
					int num = 0;
					foreach (SearchResult item in searchResultCollection)
					{
						string text = null;
						SPAdvApi32.SID_NAME_USE sidNameUse;
						if (HideInactiveProfiles)
						{
							ResultPropertyValueCollection resultPropertyValueCollection = item.Properties["distinguishedName"];
							if (resultPropertyValueCollection != null && resultPropertyValueCollection.Count == 1)
							{
								string name = resultPropertyValueCollection[0] as string;
								text = SPNtDsApi32.TranslateUserName(name, SPNtDsApi32.DS_NAME_FORMAT.DS_FQDN_1779_NAME, SPNtDsApi32.DS_NAME_FORMAT.DS_NT4_ACCOUNT_NAME);
							}
							GetAccountName(item.Properties, out sidNameUse);
						}
						else
						{
							text = GetAccountName(item.Properties, out sidNameUse);
						}
						if (string.IsNullOrEmpty(text))
						{
							continue;
						}
						int num2 = -1;
						if (spUsers != null)
						{
							num2 = spUsers.TryGetIdByLogin(text);
						}
						if (spUsers == null || num2 != -1)
						{
							if (rgResults.Count < nSizeLimit)
							{
								rgResults.Add(new SearchedADResult(text, sidNameUse, (num2 != -1) ? num2.ToString(CultureInfo.InvariantCulture) : string.Empty, item.Properties));
							}
							else
							{
								result = 1;
							}
						}
						num++;
						if (num > nSizeLimit || DateTime.Now > dateTime)
						{
							break;
						}
					}
					ULS.SendTraceTag(1718907186u, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Verbose, "SearchFromGC name = {0}. returned. Result count = {1}", domain.Name, num);
					return result;
				}
				finally
				{
					searchResultCollection?.Dispose();
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1718907187u, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium, "SearchFromGC name = {0}. Error Message: {1}", domain.Name, ex.Message);
			throw;
		}
	}

	internal static string GetLDAPOctetString(byte[] rgbyBin, bool fWithByteSeperator)
	{
		char value = '\\';
		if (rgbyBin == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(86);
		for (int i = 0; i < rgbyBin.Length; i++)
		{
			if (fWithByteSeperator)
			{
				stringBuilder.Append(value);
			}
			if (rgbyBin[i] < 16)
			{
				stringBuilder.Append('0');
			}
			stringBuilder.Append(rgbyBin[i].ToString("X", CultureInfo.InvariantCulture));
		}
		return stringBuilder.ToString();
	}

	public static string GetSidHexRepresentation(byte[] SID)
	{
		if (SID == null)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder("0x", 60);
		for (int i = 0; i < SID.Length; i++)
		{
			if (SID[i] < 16)
			{
				stringBuilder.Append('0');
			}
			stringBuilder.Append(SID[i].ToString("X", CultureInfo.InvariantCulture));
		}
		return stringBuilder.ToString();
	}

	internal static byte[] GetSIDFromHexRepresentation(string sidHex)
	{
		if (sidHex == null)
		{
			return null;
		}
		if (sidHex.Length < 32 || !sidHex.Substring(0, 2).Equals("0x") || sidHex.Length % 2 != 0)
		{
			throw new ArgumentException("sidHex");
		}
		int num = (sidHex.Length - 2) / 2;
		byte[] array = new byte[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = byte.Parse(sidHex.Substring((i + 1) * 2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
		}
		return array;
	}

	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	internal static string GetAccountFromSid(byte[] bSid, out string domainName, out string userName, out SPAdvApi32.SID_NAME_USE sidUse)
	{
		StringBuilder stringBuilder = new StringBuilder(256);
		StringBuilder stringBuilder2 = new StringBuilder(256);
		sidUse = SPAdvApi32.SID_NAME_USE.SidTypeUnknown;
		int cbDomainName = 256;
		int cbName = 256;
		ULS.SendTraceTag(1718907188u, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Verbose, "GetAccountNameFromSid \"{0}\" start ...", GetSidHexRepresentation(bSid));
		bool flag = NativeMethods.LookupAccountSid(null, bSid, stringBuilder2, ref cbName, stringBuilder, ref cbDomainName, ref sidUse);
		ULS.SendTraceTag(1718907189u, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Verbose, "GetAccountNameFromSid \"{0}\" returned. returnValue={1}", GetSidHexRepresentation(bSid), flag);
		if (!flag)
		{
			throw new Win32Exception();
		}
		domainName = stringBuilder.ToString();
		userName = stringBuilder2.ToString().ToLowerInvariant();
		int num = userName.IndexOf('@');
		if (num > 0)
		{
			userName = userName.Substring(0, num);
		}
		return domainName + '\\' + userName;
	}

	public static string GetAccountFromSid(byte[] bSid)
	{
		string domainName;
		string userName;
		SPAdvApi32.SID_NAME_USE sidUse;
		return GetAccountFromSid(bSid, out domainName, out userName, out sidUse);
	}

	internal static bool SidIsGroup(byte[] bSid)
	{
		GetAccountFromSid(bSid, out var _, out var _, out var sidUse);
		if (SPAdvApi32.SID_NAME_USE.SidTypeWellKnownGroup != sidUse)
		{
			return SPAdvApi32.SID_NAME_USE.SidTypeGroup == sidUse;
		}
		return true;
	}
}
