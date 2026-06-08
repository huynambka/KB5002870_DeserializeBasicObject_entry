using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ValidationProperty("InitialUserAccounts")]
public class ClientPeoplePicker : WebControl, IValidator, IPostBackDataHandler
{
	internal class ClientPeoplePickerClaimsResolutionResult
	{
		internal bool IsResolved { get; set; }

		internal List<PickerEntity> EntityResults { get; set; }

		internal ClientPeoplePickerClaimsResolutionResult()
		{
			IsResolved = false;
			EntityResults = new List<PickerEntity>();
		}

		internal ClientPeoplePickerClaimsResolutionResult(bool bResolved, List<PickerEntity> results)
		{
			IsResolved = bResolved;
			EntityResults = results;
		}
	}

	internal class ClientPeoplePickerEntityKeyParseResult
	{
		internal List<PickerEntity> AllEntities { get; set; }

		internal Hashtable AllEntityKeys { get; set; }

		internal ClientPeoplePickerEntityKeyParseResult()
		{
			AllEntities = new List<PickerEntity>();
			AllEntityKeys = new Hashtable(StringComparer.CurrentCultureIgnoreCase);
		}
	}

	internal class ClientPeoplePickerEntityValidationResult
	{
		internal bool Valid { get; set; }

		internal string ErrorMessage { get; set; }

		internal ClientPeoplePickerEntityKeyParseResult AllEntityInfo { get; set; }

		internal ClientPeoplePickerEntityValidationResult()
		{
			Valid = true;
			ErrorMessage = string.Empty;
			AllEntityInfo = new ClientPeoplePickerEntityKeyParseResult();
		}
	}

	private const int MAXIMUMENTITYSUGGESTIONS = 30;

	private const string EwsApiEndpoint = "/EWS/Exchange.asmx";

	private const string ConfigureExchangeOnlineDomain = "ExternalService_ExchangeOnlineDomain";

	private const string MembershipProviderName = "membership";

	private static readonly Guid IncludeQuerySettingsKSId = new Guid("0F4C8F40-AA51-4D9A-BDED-F4FF91A690A9");

	private static readonly Guid ValidateQueryParamsKSId = new Guid("6FFB8C05-1B0E-498E-9363-E1D8EFCCEA04");

	private static string[] PersonTypeAllowedList = new string[3] { "Person", "ModernGroup", "DistributionList" };

	private static string PersonTypePerson = "Person";

	private static string PersonTypeDistributionList = "DistributionList";

	private static string PersonTypeModernGroup = "ModernGroup";

	private static readonly string[] PickerEntityPIIFields = new string[4]
	{
		PeopleEditor.PeopleInfo.MobilePhone,
		PeopleEditor.PeopleInfo.JobTitle,
		PeopleEditor.PeopleInfo.SIPAddress,
		PeopleEditor.PeopleInfo.Department
	};

	private static readonly Guid TestTreeForNullClaimKillSwitchId = new Guid("76ACC242-5D5B-42F2-A3D8-EBE0871F74C3");

	private bool m_bAllowMultipleEntities = true;

	private int? m_iMaximumEntitySuggestions;

	private int m_sharePointGroupID;

	private string m_strPrincipalAccountType = "User";

	private SPPrincipalSource? m_spPrincipalSource = null;

	private bool m_bValidationEnabled = true;

	private string m_strDirection = "none";

	private bool m_bAutoFillEnabled = true;

	private int m_visibleSuggestions = 5;

	private bool m_useLocalSuggestionCache = true;

	private Dictionary<string, object> m_dictControlSchema;

	private SPWeb m_web;

	private bool m_initComplete;

	private string m_initialUserAccounts;

	private List<PickerEntity> m_listAllEntities = new List<PickerEntity>();

	private Hashtable m_dictAllEntityKeys = new Hashtable(StringComparer.CurrentCultureIgnoreCase);

	private List<PickerEntity> m_initialSuggestions;

	private bool? m_bIsValid;

	public bool Required { get; set; }

	public bool AllowMultipleEntities
	{
		get
		{
			return m_bAllowMultipleEntities;
		}
		set
		{
			m_bAllowMultipleEntities = value;
		}
	}

	public int MaximumEntitySuggestions
	{
		get
		{
			if (!m_iMaximumEntitySuggestions.HasValue)
			{
				return 30;
			}
			return m_iMaximumEntitySuggestions.Value;
		}
		set
		{
			m_iMaximumEntitySuggestions = value;
		}
	}

	public bool AllowEmailAddresses { get; set; }

	public bool AllowOnlyEmailAddresses { get; set; }

	public int SharePointGroupID
	{
		get
		{
			return m_sharePointGroupID;
		}
		set
		{
			m_sharePointGroupID = value;
		}
	}

	public string PrincipalAccountType
	{
		get
		{
			return m_strPrincipalAccountType;
		}
		set
		{
			m_strPrincipalAccountType = value;
		}
	}

	public SPPrincipalSource PrincipalSource
	{
		get
		{
			if (!m_spPrincipalSource.HasValue)
			{
				return SPPrincipalSource.All;
			}
			return m_spPrincipalSource.Value;
		}
		set
		{
			m_spPrincipalSource = value;
		}
	}

	public bool ValidationEnabled
	{
		get
		{
			return m_bValidationEnabled;
		}
		set
		{
			m_bValidationEnabled = value;
		}
	}

	public bool AllUrlZones { get; set; }

	public SPUrlZone? UrlZone { get; set; }

	public Guid WebApplicationID { get; set; }

	public string EnabledClaimProviders { get; set; }

	public bool ForceClaims { get; set; }

	public bool SetFocus { get; set; }

	public string Title { get; set; }

	public string Description { get; set; }

	public string Direction
	{
		get
		{
			return m_strDirection;
		}
		set
		{
			m_strDirection = value;
		}
	}

	public bool AutoFillEnabled
	{
		get
		{
			return m_bAutoFillEnabled;
		}
		set
		{
			m_bAutoFillEnabled = value;
		}
	}

	public string OnValueChangedClientScript { get; set; }

	public string OnUserResolvedClientScript { get; set; }

	public string OnControlValidateClientScript { get; set; }

	public int Rows { get; set; }

	public int VisibleSuggestions
	{
		get
		{
			return m_visibleSuggestions;
		}
		set
		{
			m_visibleSuggestions = value;
		}
	}

	public string InitialHelpText { get; set; }

	public bool UseLocalSuggestionCache
	{
		get
		{
			return m_useLocalSuggestionCache;
		}
		set
		{
			m_useLocalSuggestionCache = value;
		}
	}

	internal PeoplePickerQuerySettings PickerQuerySettings { get; set; }

	private Dictionary<string, object> ControlSchema
	{
		get
		{
			if (m_dictControlSchema == null)
			{
				m_dictControlSchema = new Dictionary<string, object>();
				m_dictControlSchema["UrlZone"] = UrlZone;
				m_dictControlSchema["AllUrlZones"] = AllUrlZones;
				m_dictControlSchema["ForceClaims"] = ForceClaims;
				m_dictControlSchema["WebApplicationID"] = WebApplicationID.ToString("B");
				m_dictControlSchema["SharePointGroupID"] = SharePointGroupID;
				m_dictControlSchema["AllowEmailAddresses"] = AllowEmailAddresses;
				m_dictControlSchema["AllowOnlyEmailAddresses"] = AllowOnlyEmailAddresses;
				m_dictControlSchema["PrincipalAccountType"] = PrincipalAccountType;
				m_dictControlSchema["EnabledClaimProviders"] = EnabledClaimProviders;
				m_dictControlSchema["SearchPrincipalSource"] = SearchPrincipalSource;
				m_dictControlSchema["ResolvePrincipalSource"] = ResolvePrincipalSource;
				m_dictControlSchema["MaximumEntitySuggestions"] = MaximumEntitySuggestions;
				m_dictControlSchema["Required"] = Required;
				m_dictControlSchema["AutoFillEnabled"] = AutoFillEnabled;
				m_dictControlSchema["VisibleSuggestions"] = VisibleSuggestions;
				m_dictControlSchema["AllowMultipleValues"] = AllowMultipleEntities;
				m_dictControlSchema["OnValueChangedClientScript"] = OnValueChangedClientScript;
				m_dictControlSchema["OnUserResolvedClientScript"] = OnUserResolvedClientScript;
				m_dictControlSchema["OnControlValidateClientScript"] = OnControlValidateClientScript;
				m_dictControlSchema["InitialSuggestions"] = m_initialSuggestions;
				m_dictControlSchema["UseLocalSuggestionCache"] = UseLocalSuggestionCache;
				m_dictControlSchema["Rows"] = Rows;
				m_dictControlSchema["Width"] = Width.ToString();
				m_dictControlSchema["Type"] = "User";
				m_dictControlSchema["Direction"] = Direction;
				m_dictControlSchema["FieldType"] = FieldType;
				m_dictControlSchema["Description"] = Description;
				Dictionary<string, object> dictControlSchema = m_dictControlSchema;
				object value = (m_dictControlSchema["Name"] = Title);
				dictControlSchema["Title"] = value;
				m_dictControlSchema["SetFocus"] = SetFocus;
				m_dictControlSchema["ErrorMessage"] = ErrorMessage;
				m_dictControlSchema["ServerInputName"] = UniqueID;
				m_dictControlSchema["InitialHelpText"] = InitialHelpText;
				if (!SPKillSwitch.IsActivated(IncludeQuerySettingsKSId, "11/28/2017", "IncludeQuerySettings"))
				{
					m_dictControlSchema["QuerySettings"] = PickerQuerySettings;
				}
			}
			return m_dictControlSchema;
		}
	}

	private string FieldType
	{
		get
		{
			if (!AllowMultipleEntities)
			{
				return "User";
			}
			return "UserMulti";
		}
	}

	private SPPrincipalSource SearchPrincipalSource
	{
		get
		{
			if (m_spPrincipalSource.HasValue)
			{
				return m_spPrincipalSource.Value;
			}
			return SPPrincipalSource.All;
		}
	}

	private SPPrincipalSource ResolvePrincipalSource
	{
		get
		{
			if (m_spPrincipalSource.HasValue)
			{
				return m_spPrincipalSource.Value;
			}
			if (Web != null && Web.IsADAccountCreationMode)
			{
				return SPPrincipalSource.UserInfoList;
			}
			return SPPrincipalSource.All;
		}
	}

	private SPPrincipalType PrincipalType
	{
		get
		{
			bool[] AccountSelection = new bool[4] { true, false, false, false };
			PeopleEditor.SetAccountSelection(PrincipalAccountType, ref AccountSelection);
			return PeopleEditor.ConvertAccountSelectionToPrincipalTypes(AccountSelection);
		}
	}

	private SPWeb Web
	{
		get
		{
			if (m_web == null)
			{
				m_web = SPControl.GetContextWeb(HttpContext.Current);
			}
			return m_web;
		}
	}

	public string InitialUserAccounts
	{
		get
		{
			return AllEntityKeysString;
		}
		set
		{
			if (m_initComplete)
			{
				AddEntitiesFromUserKeys(value);
				Validate();
			}
			else
			{
				m_initialUserAccounts = value;
			}
		}
	}

	public List<PickerEntity> AllEntities => m_listAllEntities;

	public ArrayList ResolvedEntities
	{
		get
		{
			ArrayList arrayList = new ArrayList();
			foreach (PickerEntity listAllEntity in m_listAllEntities)
			{
				if (listAllEntity.IsResolved)
				{
					arrayList.Add(listAllEntity);
				}
			}
			return arrayList;
		}
	}

	private string AllEntityKeysString
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (PickerEntity listAllEntity in m_listAllEntities)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(";");
				}
				stringBuilder.Append(listAllEntity.Key);
			}
			return stringBuilder.ToString();
		}
	}

	public bool IsValid
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (!m_bIsValid.HasValue)
			{
				return true;
			}
			return m_bIsValid.Value;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			m_bIsValid = value;
		}
	}

	public string ErrorMessage
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get;
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set;
	}

	public void SetPrincipalSource(SPPrincipalSource source)
	{
		m_spPrincipalSource = source;
	}

	internal void SetPrincipalAsResolveEntity(SPPrincipal principal)
	{
		if (principal == null)
		{
			return;
		}
		ArrayList arrayList = PeopleEditor.ConvertSPPrincipalToPickerEntity(principal);
		List<PickerEntity> list = new List<PickerEntity>();
		foreach (PickerEntity item in arrayList)
		{
			list.Add(item);
		}
		AddEntities(list);
	}

	public void AddEntities(List<PickerEntity> newEntities)
	{
		foreach (PickerEntity newEntity in newEntities)
		{
			string text = newEntity.Key.Trim();
			if (!string.IsNullOrEmpty(text) && !m_dictAllEntityKeys.ContainsKey(text))
			{
				m_listAllEntities.Add(newEntity);
				m_dictAllEntityKeys.Add(text, newEntity);
			}
		}
		Validate();
	}

	public void SetInitialSuggestions(List<PickerEntity> suggestions)
	{
		m_initialSuggestions = suggestions;
	}

	private ClientPeoplePickerQueryParameters GetQueryParams(bool bResolve)
	{
		SPGroup groupById = GetGroupById(Web, SharePointGroupID);
		SPPrincipalSource principalSource = (bResolve ? ResolvePrincipalSource : SearchPrincipalSource);
		if (bResolve && PeopleEditor.LimitResolvePrincipalSourceToSiteCollection(SPContext.Current, WebApplicationID))
		{
			principalSource = SPPrincipalSource.UserInfoList;
		}
		if (!bResolve && PeopleEditor.LimitSearchPrincipalSourceToSiteCollection(SPContext.Current, WebApplicationID))
		{
			principalSource = SPPrincipalSource.UserInfoList;
		}
		ClientPeoplePickerQueryParameters clientPeoplePickerQueryParameters = new ClientPeoplePickerQueryParameters();
		clientPeoplePickerQueryParameters.Web = Web;
		clientPeoplePickerQueryParameters.SharePointGroup = groupById;
		clientPeoplePickerQueryParameters.SharePointGroupUsers = GetUsersFromGroup(groupById);
		clientPeoplePickerQueryParameters.Required = Required;
		clientPeoplePickerQueryParameters.AllowMultipleEntities = AllowMultipleEntities;
		clientPeoplePickerQueryParameters.PrincipalSource = principalSource;
		clientPeoplePickerQueryParameters.UrlZone = (UrlZone.HasValue ? UrlZone.Value : SPUrlZone.Default);
		clientPeoplePickerQueryParameters.UrlZoneSpecified = UrlZone.HasValue;
		clientPeoplePickerQueryParameters.ForceClaims = ForceClaims;
		clientPeoplePickerQueryParameters.AllUrlZones = AllUrlZones;
		clientPeoplePickerQueryParameters.PrincipalType = PrincipalType;
		clientPeoplePickerQueryParameters.WebApplicationID = WebApplicationID;
		clientPeoplePickerQueryParameters.SharePointGroupID = SharePointGroupID;
		clientPeoplePickerQueryParameters.AllowEmailAddresses = AllowEmailAddresses;
		clientPeoplePickerQueryParameters.AllowOnlyEmailAddresses = AllowOnlyEmailAddresses;
		clientPeoplePickerQueryParameters.EnabledClaimProviders = EnabledClaimProviders;
		clientPeoplePickerQueryParameters.MaximumEntitySuggestions = MaximumEntitySuggestions;
		return clientPeoplePickerQueryParameters;
	}

	private static SPGroup GetGroupById(SPWeb web, int groupId)
	{
		try
		{
			if (web != null && groupId > 0)
			{
				return web.SiteGroups.GetByID(groupId);
			}
		}
		catch
		{
		}
		return null;
	}

	private static SPUserCollection GetUsersFromGroup(SPGroup group)
	{
		return group?.Users;
	}

	public static bool DoesUserHavePermissions(SPWeb web, SPGroup group)
	{
		if (!SPUtilityInternal.IsUserAuthenticated)
		{
			return false;
		}
		if (web == null || !web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
		{
			return false;
		}
		if (group != null && !group.CanCurrentUserViewMembership)
		{
			return false;
		}
		return true;
	}

	private static bool IsClaimsMode(ClientPeoplePickerQueryParameters qParams)
	{
		try
		{
			if (qParams.ForceClaims)
			{
				return true;
			}
			Guid webApplicationID = qParams.WebApplicationID;
			if (webApplicationID != Guid.Empty)
			{
				SPWebApplication sPWebApplication = (SPWebApplication)SPFarm.Local.GetObject(webApplicationID);
				if (sPWebApplication != null)
				{
					return sPWebApplication.UseClaimsAuthentication;
				}
			}
			SPWeb web = qParams.Web;
			if (web != null && web.Site != null && web.Site.WebApplication != null)
			{
				return web.Site.WebApplication.UseClaimsAuthentication;
			}
		}
		catch
		{
		}
		return false;
	}

	private static bool AcceptAnyEmail(ClientPeoplePickerQueryParameters qParams)
	{
		if (qParams.AllowEmailAddresses)
		{
			return PeopleEditor.PrincipalTypeSet(qParams.PrincipalType, SPPrincipalType.User);
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Page.Validators.Add(this);
		if (!string.IsNullOrEmpty(m_initialUserAccounts))
		{
			AddEntitiesFromUserKeys(m_initialUserAccounts);
			Validate();
		}
		m_initComplete = true;
		m_initialUserAccounts = null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (DoesUserHavePermissions(Web, GetGroupById(Web, SharePointGroupID)))
		{
			if (Page != null)
			{
				Page.RegisterRequiresPostBack(this);
			}
			ScriptLink.RegisterOnDemand(this, Page, "autofill.js", localizable: false);
			ScriptLink.RegisterOnDemand(this, Page, "clientpeoplepicker.js", localizable: false);
			ScriptLink.RegisterOnDemand(this, Page, "SP.js", localizable: false);
			ScriptLink.Register(this, Page, "clienttemplates.js", localizable: false, defer: false);
			ScriptLink.Register(this, Page, "clientforms.js", localizable: false, defer: false);
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			string value = SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SPClientPeoplePicker_InitStandaloneControlWrapper('");
			stringBuilder.Append(value);
			stringBuilder.Append("', ");
			stringBuilder.Append(javaScriptSerializer.Serialize(AllEntities));
			stringBuilder.Append(", ");
			stringBuilder.Append(javaScriptSerializer.Serialize(ControlSchema));
			stringBuilder.Append(");");
			string key = "InitPeoplePicker" + ClientID;
			if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, typeof(ClientPeoplePicker), key))
			{
				SPPageContentManager.RegisterStartupScript(Page, typeof(ClientPeoplePicker), key, stringBuilder.ToString());
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (DoesUserHavePermissions(Web, GetGroupById(Web, SharePointGroupID)))
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Id, ClientID);
			writer.AddAttribute(HtmlTextWriterAttribute.Name, UniqueID);
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.RenderEndTag();
		}
		else
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-descriptiontext");
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
			writer.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("PeoplePickerNoPermission")));
			writer.RenderEndTag();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void RaisePostDataChangedEvent()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual bool LoadPostData(string postDataKey, NameValueCollection values)
	{
		return LoadPostDataFromJSON(values[postDataKey]);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal bool LoadPostDataFromJSON(string values)
	{
		AddEntitiesInternal(LoadSerializedEntities(values));
		ClientPeoplePickerEntityValidationResult clientPeoplePickerEntityValidationResult = ValidateEntities(GetQueryParams(bResolve: true), m_listAllEntities);
		m_listAllEntities = clientPeoplePickerEntityValidationResult.AllEntityInfo.AllEntities;
		m_dictAllEntityKeys = clientPeoplePickerEntityValidationResult.AllEntityInfo.AllEntityKeys;
		return false;
	}

	private void AddEntitiesFromUserKeys(string userKeys)
	{
		ClientPeoplePickerEntityKeyParseResult clientPeoplePickerEntityKeyParseResult = ParseEntityKeys(userKeys);
		AddEntitiesInternal(clientPeoplePickerEntityKeyParseResult.AllEntities);
	}

	private void AddEntitiesInternal(List<PickerEntity> allEntities)
	{
		foreach (PickerEntity allEntity in allEntities)
		{
			if (!m_dictAllEntityKeys.ContainsKey(allEntity.Key))
			{
				m_listAllEntities.Add(allEntity);
				m_dictAllEntityKeys.Add(allEntity.Key, allEntity);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void Validate()
	{
		if (ValidationEnabled)
		{
			if (!Visible)
			{
				IsValid = true;
				return;
			}
			ClientPeoplePickerQueryParameters queryParams = GetQueryParams(bResolve: true);
			ClientPeoplePickerEntityValidationResult clientPeoplePickerEntityValidationResult = ValidateEntities(queryParams, m_listAllEntities);
			m_listAllEntities = clientPeoplePickerEntityValidationResult.AllEntityInfo.AllEntities;
			m_dictAllEntityKeys = clientPeoplePickerEntityValidationResult.AllEntityInfo.AllEntityKeys;
			IsValid = clientPeoplePickerEntityValidationResult.Valid;
			ErrorMessage = clientPeoplePickerEntityValidationResult.ErrorMessage;
		}
	}

	public static List<PickerEntity> ValidateEntities(ClientPeoplePickerQueryParameters qParams, List<PickerEntity> unresolvedEntities, bool bThrowOnValidationError)
	{
		ClientPeoplePickerEntityValidationResult clientPeoplePickerEntityValidationResult = ValidateEntities(qParams, unresolvedEntities);
		if (bThrowOnValidationError && !clientPeoplePickerEntityValidationResult.Valid)
		{
			throw new SPFieldUserValidationException(clientPeoplePickerEntityValidationResult.ErrorMessage, clientPeoplePickerEntityValidationResult.AllEntityInfo.AllEntities);
		}
		return clientPeoplePickerEntityValidationResult.AllEntityInfo.AllEntities;
	}

	private static ClientPeoplePickerEntityValidationResult ValidateEntities(ClientPeoplePickerQueryParameters qParams, List<PickerEntity> unresolvedEntities)
	{
		ClientPeoplePickerEntityValidationResult clientPeoplePickerEntityValidationResult = new ClientPeoplePickerEntityValidationResult();
		if (qParams == null || unresolvedEntities == null)
		{
			return clientPeoplePickerEntityValidationResult;
		}
		if (!DoesUserHavePermissions(qParams.Web, qParams.SharePointGroup))
		{
			clientPeoplePickerEntityValidationResult.Valid = false;
			clientPeoplePickerEntityValidationResult.ErrorMessage = SPResource.GetString("PeoplePickerUnableToQueryUsers");
			return clientPeoplePickerEntityValidationResult;
		}
		foreach (PickerEntity unresolvedEntity in unresolvedEntities)
		{
			PickerEntity pickerEntity = unresolvedEntity;
			if (!pickerEntity.IsResolved)
			{
				try
				{
					using (new SPMonitoredScope("Validate entity", 250u))
					{
						qParams.QueryString = unresolvedEntity.Key;
						pickerEntity = ResolveEntity(qParams);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1635791u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ClientPeoplePicker: Exception when resolving user. Error Message: {0}\n Callstack: {1}.", ex.Message, ex.StackTrace);
				}
			}
			if (!clientPeoplePickerEntityValidationResult.AllEntityInfo.AllEntityKeys.ContainsKey(pickerEntity.Key))
			{
				clientPeoplePickerEntityValidationResult.AllEntityInfo.AllEntities.Add(pickerEntity);
				clientPeoplePickerEntityValidationResult.AllEntityInfo.AllEntityKeys.Add(pickerEntity.Key, pickerEntity);
				clientPeoplePickerEntityValidationResult.Valid = clientPeoplePickerEntityValidationResult.Valid && pickerEntity.IsResolved;
				if (!pickerEntity.IsResolved && !string.IsNullOrEmpty(pickerEntity.Description))
				{
					clientPeoplePickerEntityValidationResult.ErrorMessage = pickerEntity.Description;
				}
			}
		}
		if (clientPeoplePickerEntityValidationResult.AllEntityInfo.AllEntities.Count == 0 && qParams.Required)
		{
			clientPeoplePickerEntityValidationResult.Valid = false;
			clientPeoplePickerEntityValidationResult.ErrorMessage = SPResource.GetString("ErrorMessageFriendlyRequiredField");
			return clientPeoplePickerEntityValidationResult;
		}
		if (clientPeoplePickerEntityValidationResult.AllEntityInfo.AllEntities.Count > 1 && !qParams.AllowMultipleEntities)
		{
			clientPeoplePickerEntityValidationResult.Valid = false;
			clientPeoplePickerEntityValidationResult.ErrorMessage = SPResource.GetString("ClientPeoplePickerSelectedTooMany");
			return clientPeoplePickerEntityValidationResult;
		}
		if (!clientPeoplePickerEntityValidationResult.Valid && string.IsNullOrEmpty(clientPeoplePickerEntityValidationResult.ErrorMessage))
		{
			clientPeoplePickerEntityValidationResult.ErrorMessage = SPResource.GetString("ClientPeoplePickerEntityNotFound");
		}
		return clientPeoplePickerEntityValidationResult;
	}

	internal static List<PickerEntity> PickerEntityListFromUserCollection(SPFieldUserValueCollection users)
	{
		List<PickerEntity> list = new List<PickerEntity>();
		if (users == null)
		{
			return list;
		}
		foreach (SPFieldUserValue user in users)
		{
			list.Add(user.ConvertToPickerEntity());
		}
		return list;
	}

	internal static List<PickerEntity> LoadSerializedEntities(string userStr)
	{
		if (string.IsNullOrEmpty(userStr))
		{
			return new List<PickerEntity>();
		}
		try
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			return javaScriptSerializer.Deserialize<List<PickerEntity>>(userStr);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1856288u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ClientPeoplePicker: Deserialize Failure: {0} - JSON: {1}\n", ex.Message, userStr);
			return new List<PickerEntity>();
		}
	}

	private static ClientPeoplePickerEntityKeyParseResult ParseEntityKeys(string strValue)
	{
		ClientPeoplePickerEntityKeyParseResult clientPeoplePickerEntityKeyParseResult = new ClientPeoplePickerEntityKeyParseResult();
		if (string.IsNullOrEmpty(strValue))
		{
			return clientPeoplePickerEntityKeyParseResult;
		}
		string[] array = strValue.Split(new char[2] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
		if (array == null || array.Length == 0)
		{
			return clientPeoplePickerEntityKeyParseResult;
		}
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i];
			text = text.Trim();
			if (!string.IsNullOrEmpty(text) && !clientPeoplePickerEntityKeyParseResult.AllEntityKeys.ContainsKey(text))
			{
				PickerEntity pickerEntity = new PickerEntity();
				pickerEntity.Key = text;
				pickerEntity.IsResolved = false;
				clientPeoplePickerEntityKeyParseResult.AllEntities.Add(pickerEntity);
				clientPeoplePickerEntityKeyParseResult.AllEntityKeys.Add(text, pickerEntity);
			}
		}
		return clientPeoplePickerEntityKeyParseResult;
	}

	internal static ClientPeoplePickerQueryParameters GetQueryParametersFromSPField(SPFieldUser fieldUser)
	{
		ClientPeoplePickerQueryParameters clientPeoplePickerQueryParameters = new ClientPeoplePickerQueryParameters();
		if (fieldUser == null)
		{
			return clientPeoplePickerQueryParameters;
		}
		clientPeoplePickerQueryParameters.Web = fieldUser.Fields.Web;
		clientPeoplePickerQueryParameters.Required = fieldUser.Required;
		clientPeoplePickerQueryParameters.AllowMultipleEntities = fieldUser.AllowMultipleValues;
		clientPeoplePickerQueryParameters.PrincipalSource = SPPrincipalSource.All;
		clientPeoplePickerQueryParameters.MaximumEntitySuggestions = 30;
		SPGroup selectionGroupObject = fieldUser.SelectionGroupObject;
		if (selectionGroupObject != null)
		{
			clientPeoplePickerQueryParameters.SharePointGroup = selectionGroupObject;
			clientPeoplePickerQueryParameters.SharePointGroupID = selectionGroupObject.ID;
			clientPeoplePickerQueryParameters.SharePointGroupUsers = selectionGroupObject.Users;
		}
		bool[] array = new bool[4];
		bool[] AccountSelection = array;
		PeopleEditor.SetAccountSelection(fieldUser.PrincipalAccountType, ref AccountSelection);
		clientPeoplePickerQueryParameters.PrincipalType = PeopleEditor.ConvertAccountSelectionToPrincipalTypes(AccountSelection);
		return clientPeoplePickerQueryParameters;
	}

	internal static Dictionary<string, object> GetReliabilityProperties(ClientPeoplePickerQueryParameters queryParameters)
	{
		if (queryParameters == null)
		{
			return null;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("queryTextLength", (queryParameters.QueryString != null) ? queryParameters.QueryString.Length : 0);
		dictionary.Add("principalSource", queryParameters.PrincipalSource);
		dictionary.Add("principalType", queryParameters.PrincipalType);
		return dictionary;
	}

	private static PickerEntity ResolveEntity(ClientPeoplePickerQueryParameters qParams)
	{
		if (!ValidatePeoplePickerQueryParameters(qParams))
		{
			return CreatePickerEntityNotFound(string.Empty);
		}
		List<PickerEntity> list = null;
		list = ((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseFindPeopleInPeoplePicker) || !SPUtility.ShouldUseFindPeopleInPeoplePicker()) ? ExecuteResolveQuery(qParams) : ResolveEntityUsingFindPeople(qParams));
		if (list == null || list.Count == 0)
		{
			PickerEntity pickerEntity = new PickerEntity();
			pickerEntity.IsResolved = false;
			pickerEntity.Key = qParams.QueryString;
			pickerEntity.Description = SPResource.GetString("ClientPeoplePickerEntityNotFound");
			PickerEntity pickerEntity2 = pickerEntity;
			if (!qParams.AllowEmailAddresses)
			{
				ClientPeoplePickerQueryParameters clientPeoplePickerQueryParameters = new ClientPeoplePickerQueryParameters(qParams);
				clientPeoplePickerQueryParameters.AllowEmailAddresses = true;
				if (TryResolveSPEntityAsAnyEmail(clientPeoplePickerQueryParameters) != null)
				{
					pickerEntity2.Description = SPResource.GetString("ClientPeoplePickerCannotResolveEmailOnPrem");
				}
			}
			return pickerEntity2;
		}
		if (SPContext.Current != null && SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAExternalSharing))
		{
			if (list.Count == 1 && (list[0].IsResolved || list[0].IsBlocked))
			{
				return list[0];
			}
		}
		else if (list.Count == 1 && list[0].IsResolved)
		{
			return list[0];
		}
		PickerEntity pickerEntity3 = new PickerEntity();
		pickerEntity3.IsResolved = false;
		pickerEntity3.Key = qParams.QueryString;
		pickerEntity3.MultipleMatches = new ArrayList(list);
		pickerEntity3.Description = SPResource.GetString("PeoplePickerMoreResultsReturned");
		return pickerEntity3;
	}

	private static List<PickerEntity> ExecuteResolveQuery(ClientPeoplePickerQueryParameters qParams)
	{
		if (qParams.PrincipalSource == SPPrincipalSource.UserInfoList || !IsClaimsMode(qParams))
		{
			return ResolveSharePointEntity(qParams);
		}
		return ResolveClaimsEntity(qParams);
	}

	private static List<PickerEntity> ResolveSharePointEntity(ClientPeoplePickerQueryParameters qParams)
	{
		List<PickerEntity> list = TryResolveUniqueSPEntity(qParams);
		if (list != null)
		{
			return list;
		}
		list = TryResolveSPEntityAsAnyEmail(qParams);
		if (list != null)
		{
			return list;
		}
		return SearchSharePointEntities(qParams);
	}

	private static List<PickerEntity> TryResolveUniqueSPEntity(ClientPeoplePickerQueryParameters qParams)
	{
		ULS.SendTraceTag(1635792u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ClientPeoplePicker: Resolving user against SP: {0}\n", qParams.QueryString);
		SPPrincipalInfo sPPrincipalInfo = null;
		if (qParams.WebApplicationID == Guid.Empty)
		{
			sPPrincipalInfo = SPUtility.ResolvePrincipal(qParams.Web, qParams.QueryString, qParams.PrincipalType, qParams.PrincipalSource, qParams.SharePointGroupUsers, inputIsEmailOnly: false);
		}
		else
		{
			SPWebApplication webApp = (SPWebApplication)SPFarm.Local.GetObject(qParams.WebApplicationID);
			if (qParams.AllUrlZones)
			{
				sPPrincipalInfo = SPUtility.ResolveWindowsPrincipal(webApp, qParams.QueryString, qParams.PrincipalType, inputIsEmailOnly: false);
			}
			else
			{
				SPUrlZone? urlZone = null;
				if (qParams.UrlZoneSpecified)
				{
					urlZone = qParams.UrlZone;
				}
				sPPrincipalInfo = SPUtility.ResolvePrincipal(webApp, urlZone, qParams.QueryString, qParams.PrincipalType, qParams.PrincipalSource, inputIsEmailOnly: false);
			}
		}
		if (sPPrincipalInfo != null)
		{
			PickerEntity pickerEntity = PeopleEditor.ConvertPrincipalInfoToPickerEntity(sPPrincipalInfo);
			pickerEntity.IsResolved = true;
			List<PickerEntity> list = new List<PickerEntity>();
			list.Add(pickerEntity);
			return list;
		}
		return null;
	}

	private static List<PickerEntity> TryResolveSPEntityAsAnyEmail(ClientPeoplePickerQueryParameters qParams)
	{
		if (AcceptAnyEmail(qParams))
		{
			PickerEntity pickerEntity = new PickerEntity();
			pickerEntity.IsResolved = false;
			pickerEntity.Key = qParams.QueryString;
			PickerEntity entity = pickerEntity;
			PickerEntity pickerEntity2 = PeopleEditor.EntityTryEmailAddress(entity);
			if (pickerEntity2 != null)
			{
				if (SPContext.Current != null && SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAExternalSharing))
				{
					if (!pickerEntity2.IsBlocked)
					{
						pickerEntity2.IsResolved = true;
					}
				}
				else
				{
					pickerEntity2.IsResolved = true;
				}
				List<PickerEntity> list = new List<PickerEntity>();
				list.Add(pickerEntity2);
				return list;
			}
		}
		return null;
	}

	private static List<PickerEntity> ResolveClaimsEntity(ClientPeoplePickerQueryParameters qParams)
	{
		ClientPeoplePickerClaimsResolutionResult clientPeoplePickerClaimsResolutionResult = TryResolveClaimsEntityAsAnyEmail(qParams);
		if (clientPeoplePickerClaimsResolutionResult.IsResolved)
		{
			return clientPeoplePickerClaimsResolutionResult.EntityResults;
		}
		ClientPeoplePickerClaimsResolutionResult clientPeoplePickerClaimsResolutionResult2 = TryResolveClaimsEntityMatchSPGroup(qParams);
		if (clientPeoplePickerClaimsResolutionResult2.IsResolved)
		{
			return clientPeoplePickerClaimsResolutionResult2.EntityResults;
		}
		ClientPeoplePickerClaimsResolutionResult clientPeoplePickerClaimsResolutionResult3 = ResolveClaimsEntityCore(qParams);
		if (clientPeoplePickerClaimsResolutionResult3.IsResolved)
		{
			return clientPeoplePickerClaimsResolutionResult3.EntityResults;
		}
		List<PickerEntity> list = MergeEntityResults(clientPeoplePickerClaimsResolutionResult2.EntityResults, clientPeoplePickerClaimsResolutionResult3.EntityResults);
		int num = list.Count - qParams.MaximumEntitySuggestions;
		if (num > 0)
		{
			list.RemoveRange(qParams.MaximumEntitySuggestions, num);
		}
		return list;
	}

	private static ClientPeoplePickerClaimsResolutionResult TryResolveUniqueClaimsEntity(ClientPeoplePickerQueryParameters qParams)
	{
		List<PickerEntity> list = new List<PickerEntity>();
		ClientPeoplePickerClaimsResolutionResult clientPeoplePickerClaimsResolutionResult = new ClientPeoplePickerClaimsResolutionResult();
		ULS.SendTraceTag(1635793u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ClientPeoplePicker: Resolving user in Claims Mode: {0}\n", qParams.QueryString);
		try
		{
			SPUrlZone? sPUrlZone = null;
			if (qParams.UrlZoneSpecified)
			{
				sPUrlZone = qParams.UrlZone;
			}
			string enabledClaimProviders = qParams.EnabledClaimProviders;
			Uri context = PeopleEditor.GetContext(HttpContext.Current, qParams.WebApplicationID, sPUrlZone);
			SPClaimProviderOperationOptions sPClaimProviderOperationOptions = PeopleEditor.DetermineClaimProviderOperationOption(qParams.ForceClaims, enabledClaimProviders, qParams.WebApplicationID, qParams.AllUrlZones, sPUrlZone);
			SPClaimProviderOperationOptions operationOptions = PeopleEditor.GetOperationOptions(qParams.AllUrlZones, sPClaimProviderOperationOptions);
			string selectionSet = PeopleEditor.ConvertPrincipalTypeToSelectionSet(qParams.PrincipalType);
			string[] entityTypes = PeopleEditor.ConvertAccountSelectionToEntityTypes(context, selectionSet);
			string[] providerNames = PeopleEditor.ComputeClaimProviderNames(context, isPickingMode: false, enabledClaimProviders, sPClaimProviderOperationOptions, qParams.QuerySettings);
			PickerEntity[] array = null;
			if (SPClaimProviderManager.IsEncodedClaim(qParams.QueryString))
			{
				if (PeopleEditor.CanResolveEncodedClaim(qParams.QueryString))
				{
					SPClaim resolveInput = SPClaimProviderManager.Local.DecodeClaim(qParams.QueryString);
					array = SPClaimProviderOperations.Resolve(context, operationOptions, providerNames, entityTypes, resolveInput);
				}
			}
			else
			{
				array = SPClaimProviderOperations.Resolve(context, operationOptions, providerNames, entityTypes, qParams.QueryString);
			}
			if (array != null && array.Length != 0)
			{
				bool flag = true;
				PickerEntity[] array2 = array;
				foreach (PickerEntity pickerEntity in array2)
				{
					if (pickerEntity.IsResolved)
					{
						list.Add(pickerEntity);
					}
					else
					{
						flag = false;
						if (pickerEntity.MultipleMatches != null)
						{
							list.AddRange((PickerEntity[])pickerEntity.MultipleMatches.ToArray(typeof(PickerEntity)));
						}
					}
					int num = list.Count - qParams.MaximumEntitySuggestions;
					if (num >= 0)
					{
						list.RemoveRange(qParams.MaximumEntitySuggestions, num);
						break;
					}
				}
				clientPeoplePickerClaimsResolutionResult.EntityResults = list;
				clientPeoplePickerClaimsResolutionResult.IsResolved = flag && list.Count == 1;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1635794u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "ClientPeoplePicker: Exception resolving user in Claims mode.  Error message: {0} at {1}\n", ex.Message, ex.StackTrace);
		}
		bool flag2 = qParams.SharePointGroupUsers != null;
		bool flag3 = list != null && list.Count > 0;
		if (flag2 && flag3)
		{
			SPUserCollection sharePointGroupUsers = qParams.SharePointGroupUsers;
			PickerEntity[] entities = list.ToArray();
			PickerEntity[] array3 = PeopleEditor.ArrPickerEntityFilterBySPUserCollection(entities, sharePointGroupUsers);
			clientPeoplePickerClaimsResolutionResult.IsResolved &= array3 != null && array3.Length == 1;
			clientPeoplePickerClaimsResolutionResult.EntityResults = ((array3 == null) ? new List<PickerEntity>() : new List<PickerEntity>(array3));
		}
		return clientPeoplePickerClaimsResolutionResult;
	}

	private static ClientPeoplePickerClaimsResolutionResult TryResolveClaimsEntityAsAnyEmail(ClientPeoplePickerQueryParameters qParams)
	{
		if (AcceptAnyEmail(qParams))
		{
			ClientPeoplePickerQueryParameters clientPeoplePickerQueryParameters = new ClientPeoplePickerQueryParameters(qParams);
			clientPeoplePickerQueryParameters.PrincipalType &= SPPrincipalType.User | SPPrincipalType.DistributionList | SPPrincipalType.SecurityGroup;
			List<PickerEntity> list = ResolveSharePointEntity(clientPeoplePickerQueryParameters);
			if (list != null && list.Count == 1 && PeopleEditor.FIsEntityFromAcceptAnyEmailAddress(list[0]))
			{
				return new ClientPeoplePickerClaimsResolutionResult(bResolved: true, list);
			}
		}
		return new ClientPeoplePickerClaimsResolutionResult();
	}

	private static ClientPeoplePickerClaimsResolutionResult TryResolveClaimsEntityMatchSPGroup(ClientPeoplePickerQueryParameters qParams)
	{
		ClientPeoplePickerClaimsResolutionResult clientPeoplePickerClaimsResolutionResult = new ClientPeoplePickerClaimsResolutionResult();
		if (PeopleEditor.PrincipalTypeSet(qParams.PrincipalType, SPPrincipalType.SharePointGroup))
		{
			ClientPeoplePickerQueryParameters clientPeoplePickerQueryParameters = new ClientPeoplePickerQueryParameters(qParams);
			clientPeoplePickerQueryParameters.PrincipalType = SPPrincipalType.SharePointGroup;
			List<PickerEntity> entityResults = ResolveSharePointEntity(clientPeoplePickerQueryParameters);
			clientPeoplePickerClaimsResolutionResult.EntityResults = entityResults;
			if (ClaimsResultMatchesExactSPGroup(qParams.QueryString, clientPeoplePickerClaimsResolutionResult.EntityResults))
			{
				clientPeoplePickerClaimsResolutionResult.IsResolved = true;
			}
		}
		return clientPeoplePickerClaimsResolutionResult;
	}

	private static ClientPeoplePickerClaimsResolutionResult ResolveClaimsEntityCore(ClientPeoplePickerQueryParameters qParams)
	{
		ClientPeoplePickerQueryParameters clientPeoplePickerQueryParameters = new ClientPeoplePickerQueryParameters(qParams);
		clientPeoplePickerQueryParameters.PrincipalType &= SPPrincipalType.User | SPPrincipalType.DistributionList | SPPrincipalType.SecurityGroup;
		ClientPeoplePickerClaimsResolutionResult clientPeoplePickerClaimsResolutionResult = TryResolveUniqueClaimsEntity(clientPeoplePickerQueryParameters);
		if (clientPeoplePickerClaimsResolutionResult.IsResolved)
		{
			return clientPeoplePickerClaimsResolutionResult;
		}
		List<PickerEntity> listB = null;
		if (PeopleEditor.PrincipalSourceSet(qParams.PrincipalSource, SPPrincipalSource.UserInfoList))
		{
			listB = SearchUserInfoListEntities(qParams);
		}
		clientPeoplePickerClaimsResolutionResult.EntityResults = MergeEntityResults(clientPeoplePickerClaimsResolutionResult.EntityResults, listB);
		return clientPeoplePickerClaimsResolutionResult;
	}

	private static List<PickerEntity> SearchUserInfoListEntities(ClientPeoplePickerQueryParameters qParams)
	{
		ULS.SendTraceTag(1635795u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ClientPeoplePicker: Searching User Info List for entities in Claims Mode: {0}\n", qParams.QueryString);
		List<PickerEntity> list = null;
		IList<SPPrincipalInfo> list2 = new List<SPPrincipalInfo>();
		try
		{
			bool reachMaxCount = false;
			list2 = SPUtility.SearchPrincipals(qParams.Web, qParams.QueryString, SPPrincipalType.User, SPPrincipalSource.UserInfoList, qParams.SharePointGroupUsers, qParams.MaximumEntitySuggestions, out reachMaxCount);
		}
		catch
		{
		}
		foreach (SPPrincipalInfo item2 in list2)
		{
			if (list == null)
			{
				list = new List<PickerEntity>();
			}
			if (item2.PrincipalId != -1)
			{
				PickerEntity item = PeopleEditor.ConvertPrincipalInfoToPickerEntity(item2);
				list.Add(item);
			}
		}
		return list;
	}

	private static List<PickerEntity> MergeEntityResults(List<PickerEntity> listA, List<PickerEntity> listB)
	{
		if (listA == null && listB == null)
		{
			return new List<PickerEntity>();
		}
		if (listA == null)
		{
			return listB;
		}
		if (listB == null)
		{
			return listA;
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (PickerEntity listum in listA)
		{
			hashSet.Add(listum.Key);
		}
		foreach (PickerEntity item in listB)
		{
			if (!hashSet.Contains(item.Key))
			{
				listA.Add(item);
			}
		}
		return listA;
	}

	private static bool ClaimsResultMatchesExactSPGroup(string originalKey, List<PickerEntity> results)
	{
		if (results == null || results.Count == 0)
		{
			return false;
		}
		bool flag = results.Count == 1;
		bool isResolved = results[0].IsResolved;
		bool result = string.Compare(originalKey, results[0].Key, StringComparison.OrdinalIgnoreCase) == 0;
		if (flag && isResolved)
		{
			return result;
		}
		return false;
	}

	private static List<PickerEntity> SearchEntity(ClientPeoplePickerQueryParameters qParams)
	{
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseFindPeopleInPeoplePicker))
		{
			List<PickerEntity> list = new List<PickerEntity>();
			if (SPUtility.ShouldUseFindPeopleInPeoplePicker())
			{
				ULS.SendTraceTag(18429383u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "SearchEntity: Searching people using FindPeople.");
				return SearchEntityUsingFindPeople(qParams);
			}
			ULS.SendTraceTag(18429384u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "SearchEntity: Searching people in SharePoint.");
			return SearchEntityInSharePoint(qParams);
		}
		List<PickerEntity> list2 = ((qParams.PrincipalSource == SPPrincipalSource.UserInfoList || !IsClaimsMode(qParams)) ? SearchSharePointEntities(qParams) : SearchClaimsEntity(qParams));
		if (list2.Count == 0 && qParams.AllowEmailAddresses)
		{
			List<PickerEntity> list3 = TryResolveSPEntityAsAnyEmail(qParams);
			if (list3 != null)
			{
				list2 = list3;
			}
		}
		IEnumerable<PickerEntity> enumerable = null;
		bool isUserAuthenticated = SPUtilityInternal.IsUserAuthenticated;
		if (list2 != null && !isUserAuthenticated)
		{
			enumerable = list2.Select(delegate(PickerEntity entity)
			{
				string[] pickerEntityPIIFields = PickerEntityPIIFields;
				foreach (string key in pickerEntityPIIFields)
				{
					if (!string.IsNullOrEmpty(entity.GetEntityData(key)))
					{
						entity.SetEntityData(key, string.Empty);
					}
				}
				return entity;
			});
		}
		if (enumerable != null)
		{
			list2 = enumerable.ToList();
		}
		return list2;
	}

	private static bool IsFullEmailAddressQuery(ClientPeoplePickerQueryParameters qParams)
	{
		bool result = true;
		try
		{
			new MailAddress(qParams.QueryString);
		}
		catch (FormatException)
		{
			result = false;
		}
		return result;
	}

	internal static List<PickerEntity> ResolveEntityUsingFindPeople(ClientPeoplePickerQueryParameters qParams)
	{
		List<PickerEntity> list = null;
		if (IsFullEmailAddressQuery(qParams) || SPClaimProviderManager.IsEncodedClaim(qParams.QueryString))
		{
			ULS.SendTraceTag(19400065u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "FindPeople: Resolve query is full email address or an encoded claim. Trying to resolve People out of ABP. Query string = {0}", qParams.QueryString);
			list = ResolveClaimsEntityForFindPeople(qParams);
			if (list == null || list.Count == 0)
			{
				ULS.SendTraceTag(19256152u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "FindPeople: Can't resolve unique SP Entity, trying to resolve PickerEntity as any email.");
				list = TryResolveSPEntityAsAnyEmail(qParams);
			}
			else
			{
				PickerEntity pickerEntity = list[0];
				string text = pickerEntity.EntityData[PeopleEditorEntityDataKeys.PrincipalType] as string;
				if (text == "GUEST_USER" && !qParams.AllowEmailAddresses)
				{
					ULS.SendTraceTag(19400066u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "FindPeople: Can't resolve as Guest entity, removing this entity from suggestions list.");
					list = null;
				}
				else
				{
					ULS.SendTraceTag(19523093u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "FindPeople: Resolved Unique internal SP user. Email Address: '{0}'. Key: '{1}'. Title: '{2}'.", pickerEntity.Description, pickerEntity.Key, pickerEntity.EntityData[PeopleEditor.PeopleInfo.JobTitle]);
				}
			}
			if (list != null)
			{
				return list;
			}
		}
		else
		{
			List<PickerEntity> list2 = SearchEntityUsingFindPeopleCore(qParams);
			if (list2 != null && list2.Count != 0)
			{
				list = new List<PickerEntity>();
				foreach (PickerEntity item in list2)
				{
					if (PersonTypePerson != item.EntityType)
					{
						ULS.SendTraceTag(19693891u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "FindPeople: This NOT user entity type, resolving this in SPODS.");
						qParams.QueryString = item.Key;
						List<PickerEntity> list3 = ResolveClaimsEntity(qParams);
						if (list3 == null || list3.Count == 0)
						{
							ULS.SendTraceTag(19693892u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "FindPeople: Can't resolve unique SP Group Entity.");
							continue;
						}
						ULS.SendTraceTag(19693893u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "FindPeople: Resolved unique SP Group Entity.");
						list.Add(list3[0]);
					}
					else
					{
						ULS.SendTraceTag(19693894u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "FindPeople: This is user entity.");
						list.Add(item);
					}
				}
			}
		}
		return list;
	}

	internal static List<PickerEntity> SearchEntityUsingFindPeople(ClientPeoplePickerQueryParameters qParams)
	{
		List<PickerEntity> list = SearchEntityUsingFindPeopleCore(qParams);
		if ((list == null || list.Count == 0) && IsFullEmailAddressQuery(qParams))
		{
			ULS.SendTraceTag(19523094u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "FindPeople: Try search unique internal SP user from SPClaimProvider.");
			list = ResolveClaimsEntityForFindPeople(qParams);
			if (list == null || list.Count == 0)
			{
				ULS.SendTraceTag(19523095u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "FindPeople: Can NOT search unique internal SP user from SPClaimProvider.");
			}
			else
			{
				PickerEntity pickerEntity = list[0];
				string text = pickerEntity.EntityData[PeopleEditorEntityDataKeys.PrincipalType] as string;
				if (text == "GUEST_USER" && !qParams.AllowEmailAddresses)
				{
					ULS.SendTraceTag(19523096u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "FindPeople: Can't search as Guest entity, removing this entity from suggestions list.");
					list = null;
				}
				else
				{
					ULS.SendTraceTag(19523097u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "FindPeople: Searched Unique internal SP user. Email Address: '{0}'. Key: '{1}'. Title: '{2}'.", pickerEntity.Description, pickerEntity.Key, pickerEntity.EntityData[PeopleEditor.PeopleInfo.JobTitle]);
				}
			}
		}
		return list;
	}

	private static List<PickerEntity> ResolveClaimsEntityForFindPeople(ClientPeoplePickerQueryParameters qParams)
	{
		ClientPeoplePickerQueryParameters clientPeoplePickerQueryParameters = new ClientPeoplePickerQueryParameters(qParams);
		clientPeoplePickerQueryParameters.PrincipalType &= SPPrincipalType.User | SPPrincipalType.DistributionList | SPPrincipalType.SecurityGroup;
		ClientPeoplePickerClaimsResolutionResult clientPeoplePickerClaimsResolutionResult = TryResolveUniqueClaimsEntity(clientPeoplePickerQueryParameters);
		if (clientPeoplePickerClaimsResolutionResult.IsResolved)
		{
			return clientPeoplePickerClaimsResolutionResult.EntityResults;
		}
		return null;
	}

	private static string TransferSPClaimEntityTypesFromFindPeopleEntity(string personType)
	{
		string result = null;
		if (PersonTypePerson == personType)
		{
			result = SPClaimEntityTypes.User;
		}
		else if (PersonTypeModernGroup == personType)
		{
			result = SPClaimEntityTypes.DistributionList;
		}
		else if (PersonTypeDistributionList == personType)
		{
			result = SPClaimEntityTypes.SecurityGroup;
		}
		return result;
	}

	private static List<PickerEntity> SearchEntityUsingFindPeopleCore(ClientPeoplePickerQueryParameters qParams)
	{
		return new List<PickerEntity>();
	}

	private static void LogAndThrowInvalidOperationException(string formatString, params object[] args)
	{
		string empty = string.Empty;
		try
		{
			empty = string.Format(CultureInfo.InvariantCulture, formatString, args);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18429393u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Format failed with exception. Format string: '{0}' Exception: '{1}'.", formatString ?? "Null", ex);
			empty = formatString ?? string.Empty;
		}
		ULS.SendTraceTag(18429394u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, empty);
		throw new InvalidOperationException(empty);
	}

	private static bool ValidatePeoplePickerQueryParameters(ClientPeoplePickerQueryParameters queryParams)
	{
		if (!SPKillSwitch.IsActivated(ValidateQueryParamsKSId, "4/13/2018", "Validate people picker query params"))
		{
			if (queryParams == null)
			{
				ULS.SendTraceTag(36844554u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ValidatePeoplePickerQueryParameters. queryParams is null.");
				return false;
			}
			if (string.IsNullOrWhiteSpace(queryParams.QueryString))
			{
				ULS.SendTraceTag(36844555u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ValidatePeoplePickerQueryParameters. queryParams.QueryString is null or empty.");
				return false;
			}
		}
		return true;
	}

	private static PickerEntity CreatePickerEntityNotFound(string queryString)
	{
		PickerEntity pickerEntity = new PickerEntity();
		pickerEntity.IsResolved = false;
		pickerEntity.Key = queryString;
		pickerEntity.Description = SPResource.GetString("ClientPeoplePickerEntityNotFound");
		return pickerEntity;
	}

	private static List<PickerEntity> SearchEntityInSharePoint(ClientPeoplePickerQueryParameters qParams)
	{
		List<PickerEntity> list = ((qParams.PrincipalSource == SPPrincipalSource.UserInfoList || !IsClaimsMode(qParams)) ? SearchSharePointEntities(qParams) : SearchClaimsEntity(qParams));
		if (list.Count == 0 && qParams.AllowEmailAddresses)
		{
			List<PickerEntity> list2 = TryResolveSPEntityAsAnyEmail(qParams);
			if (list2 != null)
			{
				return list2;
			}
		}
		return list;
	}

	private static List<PickerEntity> SearchSharePointEntities(ClientPeoplePickerQueryParameters qParams)
	{
		ULS.SendTraceTag(1635796u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ClientPeoplePicker. Searching for user within SP: {0}\n", qParams.QueryString);
		bool reachMaxCount = false;
		IList<SPPrincipalInfo> list;
		if (qParams.WebApplicationID == Guid.Empty)
		{
			list = SPUtility.SearchPrincipals(qParams.Web, qParams.QueryString, qParams.PrincipalType, qParams.PrincipalSource, qParams.SharePointGroupUsers, qParams.MaximumEntitySuggestions, out reachMaxCount);
		}
		else
		{
			SPWebApplication webApp = (SPWebApplication)SPFarm.Local.GetObject(qParams.WebApplicationID);
			if (qParams.AllUrlZones)
			{
				list = SPUtility.SearchWindowsPrincipals(webApp, qParams.QueryString, qParams.PrincipalType, qParams.MaximumEntitySuggestions, out reachMaxCount);
			}
			else
			{
				SPUrlZone? urlZone = null;
				if (qParams.UrlZoneSpecified)
				{
					urlZone = qParams.UrlZone;
				}
				list = SPUtility.SearchPrincipals(webApp, urlZone, qParams.QueryString, qParams.PrincipalType, qParams.PrincipalSource, qParams.MaximumEntitySuggestions, out reachMaxCount);
			}
		}
		List<PickerEntity> list2 = new List<PickerEntity>();
		foreach (SPPrincipalInfo item in list)
		{
			PickerEntity pickerEntity = PeopleEditor.ConvertPrincipalInfoToPickerEntity(item);
			pickerEntity.IsResolved = false;
			list2.Add(pickerEntity);
		}
		return list2;
	}

	private static List<PickerEntity> SearchClaimsEntity(ClientPeoplePickerQueryParameters qParams)
	{
		List<PickerEntity> list = null;
		if (PeopleEditor.PrincipalTypeSet(qParams.PrincipalType, SPPrincipalType.SharePointGroup))
		{
			ClientPeoplePickerQueryParameters clientPeoplePickerQueryParameters = new ClientPeoplePickerQueryParameters(qParams);
			clientPeoplePickerQueryParameters.PrincipalType = SPPrincipalType.SharePointGroup;
			list = SearchSharePointEntities(clientPeoplePickerQueryParameters);
		}
		List<PickerEntity> list2 = SearchClaimsEntityCore(qParams);
		if (list != null)
		{
			list2.AddRange(list);
			list2.Sort((PickerEntity a, PickerEntity b) => string.Compare(a.DisplayText, b.DisplayText, StringComparison.CurrentCulture));
		}
		return list2;
	}

	private static List<PickerEntity> SearchClaimsEntityCore(ClientPeoplePickerQueryParameters qParams)
	{
		List<PickerEntity> list = new List<PickerEntity>();
		ULS.SendTraceTag(1635797u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ClientPeoplePicker: Searching for user in Claims Mode: {0}\n", qParams.QueryString);
		try
		{
			SPUrlZone? sPUrlZone = null;
			if (qParams.UrlZoneSpecified)
			{
				sPUrlZone = qParams.UrlZone;
			}
			string enabledClaimProviders = qParams.EnabledClaimProviders;
			Uri context = PeopleEditor.GetContext(HttpContext.Current, qParams.WebApplicationID, sPUrlZone);
			SPClaimProviderOperationOptions sPClaimProviderOperationOptions = PeopleEditor.DetermineClaimProviderOperationOption(qParams.ForceClaims, enabledClaimProviders, qParams.WebApplicationID, qParams.AllUrlZones, sPUrlZone);
			SPClaimProviderOperationOptions operationOptions = PeopleEditor.GetOperationOptions(qParams.AllUrlZones, sPClaimProviderOperationOptions);
			operationOptions |= SPClaimProviderOperationOptions.DisableHierarchyAugmentation;
			string selectionSet = PeopleEditor.ConvertPrincipalTypeToSelectionSet(qParams.PrincipalType);
			string[] entityTypes = PeopleEditor.ConvertAccountSelectionToEntityTypes(context, selectionSet);
			string[] providerNames = PeopleEditor.ComputeClaimProviderNames(context, isPickingMode: false, enabledClaimProviders, sPClaimProviderOperationOptions, qParams.QuerySettings);
			SPProviderHierarchyTree[] array = SPClaimProviderOperations.Search(context, operationOptions, providerNames, entityTypes, qParams.QueryString, qParams.MaximumEntitySuggestions);
			if (array != null)
			{
				SPProviderHierarchyTree[] array2 = array;
				foreach (SPProviderHierarchyTree elm in array2)
				{
					FlattenSearchResultTree(elm, list);
				}
			}
			list.Sort((PickerEntity a, PickerEntity b) => string.Compare(a.DisplayText, b.DisplayText, StringComparison.CurrentCulture));
		}
		catch
		{
		}
		bool flag = qParams.SharePointGroupUsers != null;
		bool flag2 = list != null && list.Count > 0;
		if (flag && flag2)
		{
			SPUserCollection sharePointGroupUsers = qParams.SharePointGroupUsers;
			PickerEntity[] entities = list.ToArray();
			PickerEntity[] array3 = PeopleEditor.ArrPickerEntityFilterBySPUserCollection(entities, sharePointGroupUsers);
			if (array3 == null)
			{
				return new List<PickerEntity>();
			}
			return new List<PickerEntity>(array3);
		}
		return list;
	}

	private static void FlattenSearchResultTree(SPProviderHierarchyElement elm, List<PickerEntity> result)
	{
		if (elm == null)
		{
			return;
		}
		if (elm.EntityData != null && elm.EntityData.Count != 0)
		{
			if (!SPKillSwitch.IsActivated(TestTreeForNullClaimKillSwitchId, "03/30/2017", "Test tree for children"))
			{
				SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(22389903u), ULSCat.msoulscat_WSS_WebControls, "result", result);
			}
			result.AddRange(elm.EntityData);
		}
		if (SPKillSwitch.IsActivated(TestTreeForNullClaimKillSwitchId, "03/30/2017", "Test tree for children"))
		{
			SPProviderHierarchyNode[] children = elm.Children;
			foreach (SPProviderHierarchyNode elm2 in children)
			{
				FlattenSearchResultTree(elm2, result);
			}
		}
		else if (elm.Children != null)
		{
			SPProviderHierarchyNode[] children2 = elm.Children;
			foreach (SPProviderHierarchyNode elm3 in children2)
			{
				FlattenSearchResultTree(elm3, result);
			}
		}
	}

	internal static bool TryFlattenSearchResultTree(SPProviderHierarchyElement elm, List<PickerEntity> list)
	{
		bool flag = false;
		try
		{
			FlattenSearchResultTree(elm, list);
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22389904u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Failed to flatten search tree. Exception: '{0}'.", ex);
			return false;
		}
	}

	internal static List<PickerEntity> ClientPeoplePickerSearchUser_Client(ClientPeoplePickerQueryParameters queryParams)
	{
		if (!ValidatePeoplePickerQueryParameters(queryParams))
		{
			return new List<PickerEntity>();
		}
		if (PeopleEditor.LimitSearchPrincipalSourceToSiteCollection(SPContext.Current, queryParams.WebApplicationID))
		{
			queryParams.PrincipalSource = SPPrincipalSource.UserInfoList;
		}
		queryParams.SharePointGroup = GetGroupById(queryParams.Web, queryParams.SharePointGroupID);
		queryParams.SharePointGroupUsers = GetUsersFromGroup(queryParams.SharePointGroup);
		if (!DoesUserHavePermissions(queryParams.Web, queryParams.SharePointGroup))
		{
			return new List<PickerEntity>();
		}
		return SearchEntity(queryParams);
	}

	internal static PickerEntity ClientPeoplePickerResolveUser_Client(ClientPeoplePickerQueryParameters queryParams)
	{
		if (!ValidatePeoplePickerQueryParameters(queryParams))
		{
			return CreatePickerEntityNotFound(string.Empty);
		}
		if (PeopleEditor.LimitResolvePrincipalSourceToSiteCollection(SPContext.Current, queryParams.WebApplicationID))
		{
			queryParams.PrincipalSource = SPPrincipalSource.UserInfoList;
		}
		queryParams.SharePointGroup = GetGroupById(queryParams.Web, queryParams.SharePointGroupID);
		queryParams.SharePointGroupUsers = GetUsersFromGroup(queryParams.SharePointGroup);
		if (!DoesUserHavePermissions(queryParams.Web, queryParams.SharePointGroup))
		{
			PickerEntity pickerEntity = new PickerEntity();
			pickerEntity.IsResolved = false;
			pickerEntity.Key = queryParams.QueryString;
			pickerEntity.Description = SPResource.GetString("PeoplePickerUnableToQueryUsers");
			return pickerEntity;
		}
		return ResolveEntity(queryParams);
	}

	internal static string SerializePickerEntityListJSON(List<PickerEntity> entities, ClientPeoplePickerQueryParameters qParams)
	{
		if (entities == null)
		{
			return "[]";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[");
		foreach (PickerEntity entity in entities)
		{
			if (SPContext.Current == null || !SPContext.IsCurrentContextInitialized || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAExternalSharing) || !entity.IsBlocked)
			{
				if (stringBuilder.Length > 1)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(SerializePickerEntityJSON(entity, qParams));
			}
		}
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}

	internal static string SerializePickerEntityJSON(PickerEntity entity, ClientPeoplePickerQueryParameters qParams)
	{
		if (entity == null || string.IsNullOrEmpty(entity.Key))
		{
			return "{}";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{\"Key\" : \"");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(entity.Key));
		stringBuilder.Append("\", \"Description\" : \"");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(entity.Description));
		stringBuilder.Append("\", \"DisplayText\" : \"");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(entity.DisplayText));
		stringBuilder.Append("\", \"EntityType\" : \"");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(entity.EntityType));
		stringBuilder.Append("\", \"ProviderDisplayName\" : \"");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(entity.ProviderDisplayName));
		stringBuilder.Append("\", \"ProviderName\" : \"");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(entity.ProviderName));
		stringBuilder.Append("\", \"IsResolved\" : ");
		stringBuilder.Append(entity.IsResolved ? "true" : "false");
		stringBuilder.Append(", \"EntityData\" : {");
		StringBuilder stringBuilder2 = new StringBuilder();
		foreach (Pair entityDataElement in entity.EntityDataElements)
		{
			object first = entityDataElement.First;
			string scriptLiteralToEncode = ((first == null) ? string.Empty : first.ToString());
			object second = entityDataElement.Second;
			string scriptLiteralToEncode2 = ((second == null) ? string.Empty : second.ToString());
			if (stringBuilder2.Length != 0)
			{
				stringBuilder2.Append(", ");
			}
			stringBuilder2.Append("\"");
			stringBuilder2.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode));
			stringBuilder2.Append("\" : \"");
			stringBuilder2.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode2));
			stringBuilder2.Append("\"");
		}
		stringBuilder.Append(stringBuilder2.ToString());
		stringBuilder.Append("}, \"MultipleMatches\" : [");
		StringBuilder stringBuilder3 = new StringBuilder();
		foreach (PickerEntity multipleMatch in entity.MultipleMatches)
		{
			if (stringBuilder3.Length != 0)
			{
				stringBuilder3.Append(", ");
			}
			stringBuilder3.Append(SerializePickerEntityJSON(multipleMatch, qParams));
		}
		stringBuilder.Append(stringBuilder3.ToString());
		stringBuilder.Append("]}");
		return stringBuilder.ToString();
	}
}
