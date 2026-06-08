using System;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal abstract class SharingBase : IDisposable
{
	protected const int MAX_RIGHTS_STR_TEXT = 2048;

	protected const int MAX_ADD_USER_TEXT = 1048576;

	protected const int MAX_EMAIL_LIST_TEXT = 4194304;

	protected const int MAX_EMAIL_LIST_SIZE = 104857;

	protected const int MAX_EMAIL_TO_LINE_SIZE = 1048576;

	protected const string OBJECT_FIELD_NAME = "obj";

	protected const string ACL_OBJECT_FIELD_NAME = "acl_obj";

	protected internal SPList m_list;

	protected internal string m_strAclId = string.Empty;

	protected int[] m_CheckedRoleIds = new int[0];

	private AclUIMode m_auim;

	internal IAcl m_cba;

	protected SPSecurableObject m_securable;

	private SPSecurableObject m_PageTarget;

	protected int AnonyPrincipalID = -1;

	private object[] appPolicies;

	private ObjectSharingSettings m_settings;

	private SharingInput m_sharingInput;

	internal AclUIMode UIMode
	{
		get
		{
			return m_auim;
		}
		set
		{
			m_auim = value;
		}
	}

	internal bool SupportAclPropagation
	{
		get
		{
			if (SPUtility.IsCompatibilityLevel15Up && Web != null && Web.Site != null && Web.Site.ContentDatabase != null && Web.Site.ContentDatabase.SupportsAclPropagation)
			{
				if (UIMode != AclUIMode.DOCLIBFOLDER && UIMode != AclUIMode.FOLDER)
				{
					return UIMode == AclUIMode.DOCLIB;
				}
				return true;
			}
			return false;
		}
	}

	internal virtual SPSecurableObject Securable
	{
		get
		{
			return m_securable;
		}
		set
		{
			m_securable = value;
		}
	}

	internal object[] ApplicationPolicies
	{
		get
		{
			if (appPolicies != null)
			{
				return appPolicies;
			}
			appPolicies = new object[3];
			appPolicies[0] = SPBasePermissions.FullMask;
			appPolicies[1] = SPBasePermissions.EmptyMask;
			appPolicies[2] = SPBasePermissions.EmptyMask;
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					SPPolicyCollection sPPolicyCollection = Web.Site.WebApplication.ZonePolicies(Web.Site.Zone);
					if (sPPolicyCollection != null)
					{
						appPolicies = sPPolicyCollection.PolicyCache;
					}
				}
				catch (UnauthorizedAccessException)
				{
					appPolicies[0] = SPBasePermissions.FullMask;
					appPolicies[1] = SPBasePermissions.EmptyMask;
					appPolicies[2] = SPBasePermissions.EmptyMask;
				}
			}
			return appPolicies;
		}
	}

	internal ObjectSharingSettings SharingSettings
	{
		get
		{
			if (m_settings == null)
			{
				m_settings = new ObjectSharingSettings();
			}
			return m_settings;
		}
	}

	internal PickerSettings PickerSettings
	{
		get
		{
			return SharingSettings.SharePointSettings.PickerProperties;
		}
		set
		{
			SharingSettings.SharePointSettings.PickerProperties = value;
		}
	}

	internal SharingInput SharingInputs => m_sharingInput;

	internal SPWeb Web => m_sharingInput.Web;

	protected internal SPSecurableObject PageTarget
	{
		get
		{
			return PageTargetSecurableObject;
		}
		set
		{
			PageTargetSecurableObject = value;
		}
	}

	protected internal SPSecurableObject PageTargetSecurableObject
	{
		get
		{
			if (m_PageTarget == null)
			{
				m_PageTarget = Web;
			}
			return m_PageTarget;
		}
		set
		{
			m_PageTarget = value;
			SPContext.Current.UpdateContextFromTarget(value);
		}
	}

	protected internal virtual SPBasePermissions RightsRequired => SPBasePermissions.ManagePermissions;

	protected internal SPRoleDefinitionBindingCollection RoleBindings14 { get; set; }

	internal string StrRoleBindings
	{
		get
		{
			string text = null;
			SPRoleDefinitionBindingCollection roleBindingsFromSelection = GetRoleBindingsFromSelection();
			foreach (SPRoleDefinition item in roleBindingsFromSelection)
			{
				if (text != null)
				{
					text += ", ";
				}
				text += item.Name;
			}
			return text;
		}
	}

	internal string GetResourceString(string strId, params object[] values)
	{
		return SPSharingUtility.GetResourceString(strId, values);
	}

	internal string GetVersionedResourceString15(string strId, params object[] values)
	{
		return SPSharingUtility.GetVersionedResourceString15(strId, values);
	}

	internal SharingBase(SharingInput sharingInput)
	{
		m_sharingInput = sharingInput;
	}

	internal SharingBase(SPSecurableObject securableObject, bool useSimplifiedRoles)
	{
		m_sharingInput = new SharingInput(securableObject, 0, useSimplifiedRoles);
		m_securable = securableObject;
		m_auim = SharingInputs.AclMode;
		m_list = SharingInputs.List;
		SetupSecurable(SharingInputs.ListItem);
		if (Securable != null)
		{
			PageTarget = Securable;
		}
	}

	protected internal void LoadAndInit()
	{
		ParseAclObjFromRequest();
		InitPage();
	}

	protected internal abstract void InitPage();

	protected internal virtual void SetupExternalSharingMembers()
	{
	}

	protected internal void ParseAclObj(string str)
	{
		SPListItem sPListItem = null;
		int num = str.LastIndexOf(',');
		if (num == -1)
		{
			throw new InvalidOperationException();
		}
		m_strAclId = str.Substring(0, num);
		string value = str.Substring(num + 1).ToUpper(CultureInfo.InvariantCulture);
		try
		{
			m_auim = (AclUIMode)Enum.Parse(typeof(AclUIMode), value);
			if (m_auim == AclUIMode.LIST || m_auim == AclUIMode.DOCLIB)
			{
				Guid uniqueId = new Guid(m_strAclId);
				m_list = Web.Lists.GetList(uniqueId, fetchMetadata: true);
			}
			else if (m_auim == AclUIMode.DOCUMENT || m_auim == AclUIMode.LISTITEM || m_auim == AclUIMode.FOLDER || m_auim == AclUIMode.DOCLIBFOLDER)
			{
				num = m_strAclId.LastIndexOf(',');
				if (num == -1)
				{
					throw new InvalidOperationException();
				}
				string text = m_strAclId.Substring(num + 1);
				int num2 = text.IndexOf('.');
				if (num2 != -1)
				{
					text = text.Substring(0, num2);
				}
				Guid uniqueID = new Guid(m_strAclId.Substring(0, num));
				SPList sPList = (m_list = Web.Lists[uniqueID]);
				sPListItem = FindItem(text, sPList);
				if (SPBaseType.DocumentLibrary == sPList.BaseType)
				{
					if ((string)sPListItem["FSObjType"] == "1")
					{
						string strProgID = "";
						if (sPListItem["HTML_x0020_File_x0020_Type"] != null)
						{
							strProgID = sPListItem["HTML_x0020_File_x0020_Type"].ToString();
						}
						string value2 = SPUtility.MapToControl(Web, sPListItem.Url, strProgID);
						if (!string.IsNullOrEmpty(value2))
						{
							m_auim = AclUIMode.DOCUMENT;
						}
						else
						{
							m_auim = AclUIMode.DOCLIBFOLDER;
						}
					}
					else
					{
						m_auim = AclUIMode.DOCUMENT;
					}
				}
				else if ((string)sPListItem["FSObjType"] == "1")
				{
					m_auim = AclUIMode.FOLDER;
				}
				else
				{
					m_auim = AclUIMode.LISTITEM;
				}
			}
		}
		catch
		{
			throw new InvalidOperationException();
		}
		SetupSecurable(sPListItem);
		if (Securable != null)
		{
			PageTarget = Securable;
		}
	}

	private void ParseAclUrlObj(string sharingUrlObj)
	{
		SPListItem sPListItem = null;
		try
		{
			string text = SPHttpUtility.UrlPathEncode(sharingUrlObj, allowHashParameter: false);
			Uri uri = new Uri(text);
			bool isWopiUrl;
			SPSecurableObject itemFromWopiUrl = SPUtility.GetItemFromWopiUrl(uri, out isWopiUrl);
			if (isWopiUrl)
			{
				if (itemFromWopiUrl == null)
				{
					ULS.SendTraceTag(7115270u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Trying to parse wopiframe.aspx url to a document failed. We cannot display the sharing pages. {0}", uri.ToString());
					throw new InvalidOperationException();
				}
				sPListItem = itemFromWopiUrl as SPListItem;
				SetupListItemContext(sPListItem);
			}
			else
			{
				Guid listId = Guid.Empty;
				SPSite sPSite = new SPSite(text);
				using SPWeb sPWeb = sPSite.OpenWeb();
				object objectForUrl = sPWeb.GetObjectForUrl(text, out listId);
				sPListItem = objectForUrl as SPListItem;
				if (sPListItem != null)
				{
					SetupListItemContext(sPListItem);
				}
				else if (listId != Guid.Empty)
				{
					string g = listId.ToString();
					Guid uniqueId = new Guid(g);
					m_list = Web.Lists.GetList(uniqueId, fetchMetadata: true);
				}
			}
			if (sPListItem != null && sPListItem.Web.ID != Web.ID)
			{
				throw new InvalidOperationException();
			}
			SetupSecurable(sPListItem);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7115271u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception while creating object for aclinv sharing page:" + ex.Message);
			throw;
		}
		if (Securable != null)
		{
			PageTarget = Securable;
		}
	}

	private void SetupListItemContext(SPListItem item)
	{
		SPList parentList = item.ParentList;
		m_list = parentList;
		if (SPBaseType.DocumentLibrary == m_list.BaseType)
		{
			if ((string)item["FSObjType"] == "1")
			{
				string strProgID = string.Empty;
				if (item["HTML_x0020_File_x0020_Type"] != null)
				{
					strProgID = item["HTML_x0020_File_x0020_Type"].ToString();
				}
				string value = SPUtility.MapToControl(Web, item.Url, strProgID);
				if (!string.IsNullOrEmpty(value))
				{
					m_auim = AclUIMode.DOCUMENT;
				}
				else
				{
					m_auim = AclUIMode.DOCLIBFOLDER;
				}
			}
			else
			{
				m_auim = AclUIMode.DOCUMENT;
			}
		}
		else if ((string)item["FSObjType"] == "1")
		{
			m_auim = AclUIMode.FOLDER;
		}
		else
		{
			m_auim = AclUIMode.LISTITEM;
		}
	}

	protected internal void ParseAclObjFromRequest()
	{
		if (SharingInputs.PathInfo != null)
		{
			m_auim = SharingInputs.AclMode;
			m_list = SharingInputs.List;
			SetupSecurable(SharingInputs.ListItem);
			if (Securable != null)
			{
				PageTarget = Securable;
			}
		}
		else if (SharingInputs.ShareObjectType == ShareObjectType.ObjectName)
		{
			ParseAclObj(SharingInputs.ShareObjectString);
		}
		else
		{
			ParseAclUrlObj(SharingInputs.ShareObjectString);
		}
		SetupExternalSharingMembers();
	}

	protected internal static string StrGetRoles(SPRoleDefinitionBindingCollection roles, bool includeLimitedAccessUsers, out bool limitedAccessDetected)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		limitedAccessDetected = false;
		foreach (SPRoleDefinition role in roles)
		{
			if (role.Type == SPRoleType.Guest)
			{
				limitedAccessDetected = true;
			}
			if (!SPUtility.IsCompatibilityLevel15Up || role.Type != SPRoleType.Guest || includeLimitedAccessUsers)
			{
				if (!flag)
				{
					stringBuilder.Append(SPResource.GetString("CommaSeparatorWithSpace"));
				}
				stringBuilder.Append(role.Name);
				flag = false;
			}
		}
		return stringBuilder.ToString();
	}

	protected internal string GetWebAnony()
	{
		return Web.AnonymousState switch
		{
			SPWeb.WebAnonymousState.On => GetResourceString("setanon_anonacc_entirewebsite"), 
			SPWeb.WebAnonymousState.Enabled => GetResourceString("setanon_anonacc_listsandlib"), 
			_ => string.Empty, 
		};
	}

	protected internal string GetPermissionString(SPBasePermissions permMaskForDisplay)
	{
		string text = string.Empty;
		SharingPerms.PermNameDescMap[] permNameDesc = SharingPerms.permNameDesc;
		for (int i = 0; i < permNameDesc.Length; i++)
		{
			SharingPerms.PermNameDescMap permNameDescMap = permNameDesc[i];
			if ((permNameDescMap.BasePerm & permMaskForDisplay) != 0)
			{
				text = text + ", " + GetResourceString(permNameDescMap.PermName);
			}
		}
		return text.TrimStart(',');
	}

	protected internal SPBasePermissions GetItemAnonymousPermission(SPListItem listItem)
	{
		SPBasePermissions result = SPBasePermissions.EmptyMask;
		if (listItem == null)
		{
			return result;
		}
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			try
			{
				SPSecurableObject firstUniqueAncestorSecurableObject = Securable.FirstUniqueAncestorSecurableObject;
				if ((firstUniqueAncestorSecurableObject is SPWeb || firstUniqueAncestorSecurableObject is SPList) && listItem.ParentList != null)
				{
					result = listItem.ParentList.AnonymousPermMask64;
				}
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
		return result;
	}

	protected internal string GetListAnony()
	{
		StringBuilder stringBuilder = new StringBuilder();
		SPBasePermissions sPBasePermissions = (SPBasePermissions)(0xFFFFFFFFF7FFFFFFuL & (ulong)Web.RoleDefinitions.GetByType(SPRoleType.Guest).BasePermissions);
		sPBasePermissions = ((m_auim != AclUIMode.DOCLIB) ? (sPBasePermissions | (SPBasePermissions.ViewListItems | SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.DeleteListItems)) : (sPBasePermissions | SPBasePermissions.ViewListItems));
		SPBasePermissions sPBasePermissions2 = m_list.AnonymousPermMask64;
		if ((sPBasePermissions2 & (SPBasePermissions.AddListItems | SPBasePermissions.EditListItems)) != 0)
		{
			sPBasePermissions2 |= SPBasePermissions.ViewListItems;
		}
		sPBasePermissions2 &= sPBasePermissions;
		if (ShouldShortCircuitAnonListSettings(sPBasePermissions, sPBasePermissions2))
		{
			if ((sPBasePermissions & SPBasePermissions.AddListItems) != 0 && (sPBasePermissions2 & SPBasePermissions.AddListItems) != 0)
			{
				stringBuilder.Append(GetResourceString("setanon_additems_display"));
				stringBuilder.Append(", ");
			}
			if ((sPBasePermissions & SPBasePermissions.EditListItems) != 0 && (sPBasePermissions2 & SPBasePermissions.EditListItems) != 0)
			{
				stringBuilder.Append(GetResourceString("setanon_edititems_display"));
				stringBuilder.Append(", ");
			}
			if ((sPBasePermissions & SPBasePermissions.DeleteListItems) != 0 && (sPBasePermissions2 & SPBasePermissions.DeleteListItems) != 0)
			{
				stringBuilder.Append(GetResourceString("setanon_deleteitems_display"));
				stringBuilder.Append(", ");
			}
			if ((sPBasePermissions & SPBasePermissions.ViewListItems) != 0 && (sPBasePermissions2 & SPBasePermissions.ViewListItems) != 0)
			{
				stringBuilder.Append(GetResourceString("setanon_viewitems_display"));
			}
		}
		return stringBuilder.ToString();
	}

	protected internal bool ShouldShortCircuitAnonListSettings(SPBasePermissions nSiteAnonPerms, SPBasePermissions nListAnonPerms)
	{
		if (Web.Site.IISAllowsAnonymous && SPSecurity.WebConfigAllowsAnonymous && (Web.AnonymousState != SPWeb.WebAnonymousState.Disabled || (SPBasePermissions.FullMask & nListAnonPerms) != 0) && (m_auim != AclUIMode.LIST || m_list.ReadSecurity == 1))
		{
			return nSiteAnonPerms != SPBasePermissions.EmptyMask;
		}
		return false;
	}

	protected internal string StrAclObj()
	{
		return m_strAclId + "," + m_auim;
	}

	internal void PageTitleUrl()
	{
		string text = m_cba.StrName;
		if (m_auim == AclUIMode.LISTITEM || m_auim == AclUIMode.FOLDER)
		{
			text = SPHttpUtility.HtmlEncode(GetResourceString("aclinv_pagetitleitem", text));
		}
		SPHttpUtility.NoEncode("<a href=\"" + SPHttpUtility.UrlPathEncode(m_cba.StrMailUrl, allowHashParameter: true) + "\" id=\"objlink\">" + SPHttpUtility.HtmlEncode(text) + "</a>", m_sharingInput.Context.Response.Output);
	}

	internal void PageTitle()
	{
		string strName = m_cba.StrName;
		strName = SPHttpUtility.HtmlEncode(strName);
		SPHttpUtility.NoEncode(strName, m_sharingInput.Context.Response.Output);
	}

	internal string StrLenCheck(string str, int nMaxLength, bool fTruncate)
	{
		if (str == null)
		{
			return "";
		}
		if (str.Length > nMaxLength)
		{
			if (fTruncate)
			{
				return str.Substring(0, nMaxLength);
			}
			throw new ArgumentException();
		}
		return str;
	}

	protected internal string GetUsersPage(string pageBase)
	{
		if (m_auim == AclUIMode.WEB)
		{
			return pageBase;
		}
		if (m_auim == AclUIMode.GROUP)
		{
			return "people.aspx?" + SPHttpUtility.UrlKeyValueEncode("Group") + "=" + SPHttpUtility.UrlKeyValueEncode(m_strAclId);
		}
		string value = SPRequestParameterUtility.GetValue<string>(m_sharingInput.Context.Request, "List");
		if (value != null)
		{
			return pageBase + "?obj=" + SPEncode.UrlEncodeAsUrl(StrAclObj()) + "&List=" + SPHttpUtility.UrlKeyValueEncode(value);
		}
		return pageBase + "?obj=" + SPEncode.UrlEncodeAsUrl(StrAclObj());
	}

	internal virtual SPRoleDefinitionBindingCollection GetRoleBindingsFromSelection()
	{
		return RoleBindings14;
	}

	private void SetupSecurable(SPListItem item)
	{
		switch (m_auim)
		{
		case AclUIMode.WEB:
			Securable = Web;
			m_cba = new WebAcl(this);
			break;
		case AclUIMode.LIST:
			Securable = m_list;
			m_cba = new ListAcl(this);
			break;
		case AclUIMode.DOCLIB:
			Securable = m_list;
			m_cba = new DocLibAcl(this);
			break;
		case AclUIMode.FOLDER:
			Securable = item;
			m_cba = new FolderAcl(this);
			break;
		case AclUIMode.LISTITEM:
			Securable = item;
			m_cba = new ItemAcl(this);
			break;
		case AclUIMode.DOCLIBFOLDER:
			Securable = item;
			m_cba = new DocLibFolderAcl(this);
			break;
		case AclUIMode.DOCUMENT:
			Securable = item;
			m_cba = new DocumentAcl(this);
			break;
		case AclUIMode.GROUP:
			break;
		}
	}

	private SPListItem FindItem(string strid, SPList list)
	{
		int result = -1;
		Guid result2 = Guid.Empty;
		SPListItem sPListItem = null;
		if (int.TryParse(strid, NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
		{
			return list.GetItemById(result);
		}
		if (Guid.TryParse(strid, out result2) && result2 != Guid.Empty)
		{
			return list.GetItemByUniqueId(result2);
		}
		throw new InvalidOperationException();
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing && m_sharingInput != null)
		{
			m_sharingInput.Dispose();
			m_sharingInput = null;
		}
	}
}
