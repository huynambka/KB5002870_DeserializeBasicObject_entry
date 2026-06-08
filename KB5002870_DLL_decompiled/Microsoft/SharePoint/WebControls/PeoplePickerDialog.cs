using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PeoplePickerDialog : PickerDialog
{
	internal const string SPGroupAccountTypeName = "SPGroup";

	internal bool[] AccountSelection = new bool[4];

	private string m_strAccountTypes = "User";

	private string m_strSPGroup = string.Empty;

	private SPPrincipalSource m_principalSource;

	private Guid m_webApplicationId = Guid.Empty;

	private SPUrlZone? m_urlZone;

	private bool m_allUrlZones;

	internal SPGroup m_SPGroup;

	internal SPUserCollection m_SPUsers;

	public string SelectionSet
	{
		get
		{
			return m_strAccountTypes;
		}
		set
		{
			m_strAccountTypes = value;
			PeopleEditor.SetAccountSelection(value, ref AccountSelection);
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
			m_strSPGroup = ((m_SPGroup != null) ? m_SPGroup.Name : string.Empty);
		}
	}

	public SPPrincipalSource PrincipalSource
	{
		get
		{
			return m_principalSource;
		}
		set
		{
			m_principalSource = value;
		}
	}

	public Guid WebApplicationId
	{
		get
		{
			return m_webApplicationId;
		}
		set
		{
			m_webApplicationId = value;
		}
	}

	public SPUrlZone? UrlZone
	{
		get
		{
			return m_urlZone;
		}
		set
		{
			m_urlZone = value;
		}
	}

	public bool AllUrlZones
	{
		get
		{
			return m_allUrlZones;
		}
		set
		{
			m_allUrlZones = value;
		}
	}

	public PeoplePickerDialog()
		: base(new PeopleQueryControl(), new HierarchyResultControl(), new PeopleEditor(), fPeoplePicker: true)
	{
		if (HttpContext.Current != null && HttpContext.Current.Request != null)
		{
			string text = HttpContext.Current.Request["ForceClaims"];
			if (text != null)
			{
				((PeopleEditor)base.EditorControl).ForceClaims = bool.Parse(text);
			}
			string text2 = HttpContext.Current.Request["DisableClaims"];
			if (text2 != null)
			{
				((PeopleEditor)base.EditorControl).IsClaimsDisabled = bool.Parse(text2);
			}
			string text3 = HttpContext.Current.Request["EnabledClaimProviders"];
			if (text3 != null)
			{
				((PeopleEditor)base.EditorControl).EnabledClaimProviders = text3;
			}
			string text4 = HttpContext.Current.Request["CustomProperty"];
			if (text4 != null)
			{
				base.CustomProperty = text4;
				UpdateCustomProperty();
			}
		}
		((HierarchyResultControl)base.ResultControl).PickerInitialData = GetInitialData();
		((HierarchyResultControl)base.ResultControl).PickerInitialData.DetailedViewEnabled = false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		SPWeb web = SPContext.Current.Web;
		if (!web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
		{
			SPUtility.HandleAccessDenied(new UnauthorizedAccessException());
		}
		if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null && SPContext.Current.Web.CurrentUser.IsShareByEmailGuestUser)
		{
			PrincipalSource = SPPrincipalSource.UserInfoList;
		}
		base.DialogTitle = ComposeDefaultTitle();
		base.Description = ComposeDefaultDescription();
	}

	private void UpdateCustomProperty()
	{
		string[] array = base.CustomProperty.Split(PeopleEditor.CustomPropertySeparator);
		SelectionSet = array[0];
		SharePointGroup = array[1];
		string s = array[2];
		int principalSource = int.Parse(s, CultureInfo.InvariantCulture);
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		if (contextWeb.Site.WebApplication.PeoplePickerSettings.OnlySearchWithinSiteCollection)
		{
			PrincipalSource = SPPrincipalSource.UserInfoList;
		}
		else
		{
			PrincipalSource = (SPPrincipalSource)principalSource;
		}
		if (string.IsNullOrEmpty(array[3]))
		{
			WebApplicationId = Guid.Empty;
		}
		else
		{
			WebApplicationId = new Guid(array[3]);
		}
		if (string.IsNullOrEmpty(array[4]))
		{
			UrlZone = null;
		}
		else
		{
			UrlZone = (SPUrlZone)Enum.Parse(typeof(SPUrlZone), array[4], ignoreCase: true);
		}
		AllUrlZones = bool.Parse(array[5]);
		((PeopleEditor)base.EditorControl).SelectionSet = SelectionSet;
		((PeopleEditor)base.EditorControl).SharePointGroup = SharePointGroup;
		((PeopleEditor)base.EditorControl).PrincipalSource = PrincipalSource;
		((PeopleEditor)base.EditorControl).WebApplicationId = WebApplicationId;
		((PeopleEditor)base.EditorControl).UrlZone = UrlZone;
		((PeopleEditor)base.EditorControl).AllUrlZones = AllUrlZones;
	}

	internal SPProviderInitialData GetInitialData()
	{
		SPProviderInitialData sPProviderInitialData = new SPProviderInitialData();
		sPProviderInitialData.Description = SPResource.GetString("PikcerEmptyResultText");
		sPProviderInitialData.DefaultImageUrl = "Images/PICKERDEFAULT.GIF";
		sPProviderInitialData.DefaultSipUrl = "images/SHAREPOINTFOUNDATION16.PNG";
		sPProviderInitialData.PickerEnabled = true;
		sPProviderInitialData.ResultTypeIsJson = true;
		base.ResultTypeIsJson = true;
		if (((PeopleEditor)base.EditorControl).IsClaimsMode())
		{
			try
			{
				Uri context = PeopleEditor.GetContext(Context, WebApplicationId, UrlZone);
				sPProviderInitialData.ContextUrl = ((null == context) ? string.Empty : context.ToString());
				string[] providerNames = ClaimProviderNames(isPickingMode: true);
				SPClaimProviderOperationOptions operationOptions = PeopleEditor.GetOperationOptions(((PeopleEditor)base.EditorControl).AllUrlZones, ((PeopleEditor)base.EditorControl).ClaimProviderOperationOption);
				SPProviderSchema[] array = SPClaimProviderOperations.ProviderSchemas(context, operationOptions, providerNames);
				SPProviderSchema sPProviderSchema = SPClaimProviderOperations.HierarchyProviderSchema();
				if (sPProviderSchema != null)
				{
					array = ((array == null) ? new SPProviderSchema[1] { sPProviderSchema } : array.Union(new SPProviderSchema[1] { sPProviderSchema }).ToArray());
				}
				if (AccountSelection[3])
				{
					SPProviderSchema sPProviderSchema2 = new SPProviderSchema();
					sPProviderSchema2.ProviderName = "SPGroup";
					sPProviderSchema2.DisplayName = SPResource.GetString("PeoplePickerTitleSPGroup");
					array = array.Union(new SPProviderSchema[1] { sPProviderSchema2 }).ToArray();
				}
				sPProviderInitialData.InitialSchema = array.ToArray();
				if (sPProviderInitialData != null && (sPProviderInitialData.InitialSchema.Length > 1 || (sPProviderInitialData.InitialSchema.Length > 0 && SupportsHierarchy(sPProviderInitialData.InitialSchema))))
				{
					sPProviderInitialData.HierarchialDisplayEnabled = true;
					base.HierarchyDisplayEnabled = true;
				}
				sPProviderInitialData.DetailedViewEnabled = true;
				base.DetailedViewEnabled = true;
				sPProviderInitialData.ResultDisplay = SPDefaultResultDisplayType.TableView;
				string[] entityTypes = PeopleEditor.ConvertAccountSelectionToEntityTypes(context, SelectionSet);
				SPProviderHierarchyTree[] array2 = SPClaimProviderOperations.GetHierarchy(context, operationOptions, providerNames, entityTypes, 2, restrictUserSpecificHierarchy: true);
				if (AccountSelection[3])
				{
					SPProviderHierarchyTree sPProviderHierarchyTree = new SPProviderHierarchyTree("SPGroup");
					sPProviderHierarchyTree.Name = SPResource.GetString("PeoplePickerTitleSPGroup");
					if (array2 != null)
					{
						array2 = array2.Union(new SPProviderHierarchyTree[1] { sPProviderHierarchyTree }).ToArray();
					}
				}
				sPProviderInitialData.InitialHierarchy = HierarchyResultControl.PopulateTreeWithName(array2);
				Dictionary<string, string> columns = (sPProviderInitialData.TableViewColumns = GetProviderInitialColumns(sPProviderInitialData.InitialSchema));
				sPProviderInitialData.TableIndexer = GetColumnIndexer(columns);
				sPProviderInitialData.ResultTypes = SPClaimProviderOperations.ClaimTypes(context, operationOptions, null);
				sPProviderInitialData.EntityTypes = SelectionSet;
				if (!base.HierarchyDisplayEnabled)
				{
					DisableHierarchyLoad(array2);
				}
			}
			catch (ArgumentNullException ex)
			{
				bool flag = false;
				sPProviderInitialData.PickerEnabled = false;
				((PeopleEditor)base.EditorControl).IsClaimsDisabled = true;
				ULS.SendTraceTag(1633957242u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "{0}. Error Message: {1}\n Callstack: {2}.", "Claims Mode call failed", ex.Message, ex.StackTrace);
			}
			catch (Exception ex2)
			{
				bool flag = false;
				sPProviderInitialData.PickerEnabled = false;
				((PeopleEditor)base.EditorControl).IsClaimsDisabled = true;
				ULS.SendTraceTag(1633957424u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "{0}. Error Message: {1}\n Callstack: {2}.", "Claims Mode call failed", ex2.Message, ex2.StackTrace);
			}
		}
		else
		{
			List<string> list = new List<string>();
			list.Add(PeopleEditor.PeopleInfo.JobTitle);
			list.Add(PeopleEditor.PeopleInfo.Department);
			list.Add(PeopleEditor.PeopleInfo.Email);
			list.Add(PeopleEditor.PeopleInfo.MobilePhone);
			list.Add(PeopleEditor.PeopleInfo.AccountName);
			sPProviderInitialData.TableIndexer = list.ToArray();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add(PeopleEditor.PeopleInfo.JobTitle, SPResource.GetString("PeoplePickerColumnTitle"));
			dictionary.Add(PeopleEditor.PeopleInfo.Department, SPResource.GetString("PeoplePickerColumnDepartment"));
			dictionary.Add(PeopleEditor.PeopleInfo.Email, SPResource.GetString("PeoplePickerColumnEmail"));
			dictionary.Add(PeopleEditor.PeopleInfo.MobilePhone, SPResource.GetString("PeoplePickerColumnMobilePhone"));
			dictionary.Add(PeopleEditor.PeopleInfo.AccountName, SPResource.GetString("PeoplePickerColumnAccountName"));
			sPProviderInitialData.TableViewColumns = dictionary;
			sPProviderInitialData.ResultTypes = new string[1] { PickerDialog.DefaultTreeName };
			sPProviderInitialData.ResultDisplay = SPDefaultResultDisplayType.TableView;
			sPProviderInitialData.DetailedViewEnabled = false;
			sPProviderInitialData.HierarchialDisplayEnabled = false;
			base.DetailedViewEnabled = false;
			base.HierarchyDisplayEnabled = false;
		}
		return sPProviderInitialData;
	}

	private static void DisableHierarchyLoad(SPProviderHierarchyTree[] initialHierarchy)
	{
		for (int i = 0; i < initialHierarchy.Length; i++)
		{
			initialHierarchy[i].IsLeaf = true;
		}
	}

	private bool SupportsHierarchy(SPProviderSchema[] schema)
	{
		for (int i = 0; i < schema.Length; i++)
		{
			if (schema[i].SupportsHierarchy)
			{
				return true;
			}
		}
		return false;
	}

	internal SPProviderSchema[] GetFilteredProviderSchema(SPProviderSchema[] schema)
	{
		try
		{
			List<string> list = ((PeopleEditor)base.EditorControl).EnabledClaimProviderList();
			if (schema != null && list != null && schema.Length != 0 && list.Count != 0)
			{
				List<SPProviderSchema> list2 = new List<SPProviderSchema>();
				for (int i = 0; i < schema.Length; i++)
				{
					if (list.Contains(schema[i].ProviderName))
					{
						list2.Add(schema[i]);
					}
				}
				schema = list2.ToArray();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1633957425u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "{0}. Error Message: {1}\n Callstack: {2}.", "Filter claims mode failed", ex.Message, ex.StackTrace);
		}
		return schema;
	}

	internal string[] ClaimProviderNames(bool isPickingMode)
	{
		return ((PeopleEditor)base.EditorControl).ClaimProviderNames(PeopleEditor.GetContext(Context, WebApplicationId, UrlZone), isPickingMode);
	}

	internal SPProviderHierarchyTree[] GetFilteredHierarchy(SPProviderHierarchyTree[] hierarchy)
	{
		try
		{
			List<string> list = ((PeopleEditor)base.EditorControl).EnabledClaimProviderList();
			if (hierarchy != null && list != null && hierarchy.Length != 0 && list.Count != 0)
			{
				List<SPProviderHierarchyTree> list2 = new List<SPProviderHierarchyTree>();
				for (int i = 0; i < hierarchy.Length; i++)
				{
					if (list.Contains(hierarchy[i].ProviderName))
					{
						list2.Add(hierarchy[i]);
					}
				}
				hierarchy = list2.ToArray();
			}
		}
		catch (ArgumentNullException ex)
		{
			ULS.SendTraceTag(1633957426u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "{0}. Error Message: {1}\n Callstack: {2}.", "Filter hierarchy failed", ex.Message, ex.StackTrace);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1633957427u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "{0}. Error Message: {1}\n Callstack: {2}.", "Filter hierarchy failed", ex2.Message, ex2.StackTrace);
		}
		return hierarchy;
	}

	internal static Dictionary<string, string> GetProviderInitialColumns(SPProviderSchema[] ProviderSchema)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		for (int i = 0; i < ProviderSchema.Length; i++)
		{
			SPSchemaElement[] providerSchema = ProviderSchema[i].ProviderSchema;
			for (int j = 0; j < providerSchema.Length; j++)
			{
				if ((providerSchema[j].Type == SPSchemaElementType.TableViewOnly || providerSchema[j].Type == SPSchemaElementType.Both) && !dictionary.ContainsKey(providerSchema[j].Name))
				{
					dictionary.Add(providerSchema[j].Name, providerSchema[j].DisplayName);
				}
			}
		}
		return dictionary;
	}

	internal static string[] GetColumnIndexer(Dictionary<string, string> columns)
	{
		List<string> list = new List<string>();
		if (columns != null)
		{
			foreach (KeyValuePair<string, string> column in columns)
			{
				list.Add(column.Key);
			}
		}
		return list.ToArray();
	}

	internal void ResolveSPObjects(string groupName)
	{
		if (!string.IsNullOrEmpty(groupName) && SPContext.Current.Web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
		{
			m_SPGroup = PeopleEditor.ResolveSharePointGroup(groupName);
			m_SPUsers = ((m_SPGroup != null) ? m_SPGroup.Users : null);
		}
		else
		{
			m_SPGroup = null;
			m_SPUsers = null;
		}
	}

	private string GetSelectionTitle(bool upcase)
	{
		return GetSelectionTitle(AccountSelection, upcase);
	}

	internal static string GetSelectionTitle(bool[] AccountSelection, bool upcase)
	{
		string name = ((AccountSelection[0] && !AccountSelection[2] && !AccountSelection[1] && !AccountSelection[3]) ? (upcase ? "PeoplePickerTitlePerson" : "PeoplePickerTitlePersonNormal") : ((!AccountSelection[0] && !AccountSelection[2] && !AccountSelection[1] && AccountSelection[3]) ? (upcase ? "PeoplePickerTitleSPGroup" : "PeoplePickerTitleSPGroupNormal") : ((AccountSelection[0] || (!AccountSelection[2] && !AccountSelection[1]) || AccountSelection[3]) ? (upcase ? "PeoplePickerTitlePeopleAndGroup" : "PeoplePickerTitlePeopleAndGroupNormal") : (upcase ? "PeoplePickerTitleGroup" : "PeoplePickerTitleGroupNormal"))));
		return SPResource.GetString(name);
	}

	private string ComposeDefaultTitle()
	{
		return ComposeDefaultTitle(AccountSelection);
	}

	internal static string ComposeDefaultTitle(bool[] AccountSelection)
	{
		string selectionTitle = GetSelectionTitle(AccountSelection, upcase: true);
		return SPHttpUtility.HtmlEncode(SPResource.GetString("PeoplePickerTitleCombination1", selectionTitle));
	}

	private string ComposeDefaultDescription()
	{
		string selectionTitle = GetSelectionTitle(upcase: false);
		SPPrincipalSource sPPrincipalSource = PrincipalSource;
		if (WebApplicationId == Guid.Empty)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(Context);
			if (contextWeb.IsADAccountCreationMode || contextWeb.Site.WebApplication.PeoplePickerSettings.OnlySearchWithinSiteCollection)
			{
				sPPrincipalSource = SPPrincipalSource.UserInfoList;
			}
		}
		string text = ((!AccountSelection[0] && !AccountSelection[2] && !AccountSelection[1] && AccountSelection[3]) ? SPResource.GetString("PeoplePickerSharePointSource") : ((!string.IsNullOrEmpty(SharePointGroup)) ? SPResource.GetString("PeoplePickerSPGroupSource", SharePointGroup) : ((sPPrincipalSource != SPPrincipalSource.UserInfoList) ? SPResource.GetString("PeoplePickerADSource") : SPResource.GetString("PeoplePickerSharePointSource"))));
		string name = (base.EditorControl.MultiSelect ? "MultiPeoplePickerDescription" : "PeoplePickerDescription");
		return SPResource.GetString(name, selectionTitle, text);
	}

	internal string StrJsonHierarchyTreeFromSPGroup()
	{
		string result = null;
		if (m_SPGroup != null && m_SPUsers != null && m_SPUsers.Count > 0)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			bool reachMaxCount;
			List<SPPrincipalInfo> principalsInLocalGroup = SPUserUtility.GetPrincipalsInLocalGroup(contextWeb, m_SPGroup, base.EditorControl.MaximumEntities, out reachMaxCount);
			List<PickerEntity> list = new List<PickerEntity>(principalsInLocalGroup.Count);
			foreach (SPPrincipalInfo item2 in principalsInLocalGroup)
			{
				PickerEntity item = PeopleEditor.ConvertPrincipalInfoToPickerEntity(item2);
				list.Add(item);
			}
			List<SPProviderHierarchyTree> list2 = new List<SPProviderHierarchyTree>();
			list2.Add(PeopleQueryControl.GetPlaceholderTree("", list, "0"));
			SPProviderHierarchyTree[] objLookupData = list2.ToArray();
			if (reachMaxCount)
			{
				base.ErrorMessage = SPResource.GetString("PeoplePickerTooManyResults");
			}
			result = HierarchyResultControl.SerializeObjectToJson(objLookupData, typeof(SPProviderHierarchyTree[]));
		}
		return result;
	}

	internal static SPProviderHierarchyTree CreateClaimHierarchyProviderTree(SPClaimHierarchyProvider hierarchyProvider)
	{
		SPProviderHierarchyTree sPProviderHierarchyTree = new SPProviderHierarchyTree(SPClaimHierarchyProvider.ProviderNamePrefix + hierarchyProvider.Name);
		sPProviderHierarchyTree.Name = hierarchyProvider.GetLocalizedDisplayName();
		return sPProviderHierarchyTree;
	}

	internal static bool IsClaimHierarchyProvider(string providerID)
	{
		return providerID.StartsWith(SPClaimHierarchyProvider.ProviderNamePrefix, StringComparison.OrdinalIgnoreCase);
	}
}
