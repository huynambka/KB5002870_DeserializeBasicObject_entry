using System;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public abstract class CBaseAclPage : WebAdminPageBase
{
	protected const int MAX_RIGHTS_STR_TEXT = 2048;

	protected const int MAX_ADD_USER_TEXT = 1048576;

	protected const int MAX_EMAIL_LIST_TEXT = 4194304;

	public const int MAX_EMAIL_LIST_SIZE = 104857;

	protected const int MAX_EMAIL_TO_LINE_SIZE = 1048576;

	protected const string m_strObjFldName = "obj";

	protected const string m_strAclObjFldName = "acl_obj";

	public SPList m_list;

	public string m_strAclId = string.Empty;

	protected InputFormCheckBoxList cblRoles;

	protected int[] m_CheckedRoleIds = new int[0];

	protected AclUIMode m_auim;

	internal IAcl m_cba;

	protected SPSecurableObject m_securable;

	protected int AnonyPrincipalID = -1;

	private object[] appPolicies;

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
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Expected O, but got Unknown
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			if (appPolicies != null)
			{
				return appPolicies;
			}
			appPolicies = new object[3];
			appPolicies[0] = (object)(SPBasePermissions)long.MaxValue;
			appPolicies[1] = (object)(SPBasePermissions)0;
			appPolicies[2] = (object)(SPBasePermissions)0;
			SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
			try
			{
				SPPolicyCollection val2 = ((UnsecuredLayoutsPageBase)this).Site.WebApplication.ZonePolicies(((UnsecuredLayoutsPageBase)this).Site.Zone);
				if (val2 != null)
				{
					appPolicies = val2.PolicyCache;
				}
			}
			catch (UnauthorizedAccessException)
			{
				appPolicies[0] = (object)(SPBasePermissions)long.MaxValue;
				appPolicies[1] = (object)(SPBasePermissions)0;
				appPolicies[2] = (object)(SPBasePermissions)0;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			return appPolicies;
		}
	}

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)33554432;

	internal string StrRoleBindings
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected O, but got Unknown
			string text = null;
			SPRoleDefinitionBindingCollection roleBindingsFromSelection = GetRoleBindingsFromSelection();
			foreach (SPRoleDefinition item in (SPBaseCollection)roleBindingsFromSelection)
			{
				SPRoleDefinition val = item;
				if (text != null)
				{
					text += ", ";
				}
				text += val.Name;
			}
			return text;
		}
	}

	public CBaseAclPage()
	{
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		ParseAclObjFromRequest();
		InitPage();
	}

	protected abstract void InitPage();

	protected virtual void SetupExternalSharingMembers()
	{
	}

	protected void ParseAclObj(string str)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Invalid comparison between Unknown and I4
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Invalid comparison between Unknown and I4
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Invalid comparison between Unknown and I4
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Invalid comparison between Unknown and I4
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Invalid comparison between I4 and Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Invalid comparison between Unknown and I4
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		SPListItem val = null;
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
			if ((int)m_auim == 1 || (int)m_auim == 3)
			{
				Guid guid = new Guid(m_strAclId);
				m_list = ((UnsecuredLayoutsPageBase)this).Web.Lists.GetList(guid, true);
			}
			else if ((int)m_auim == 4 || (int)m_auim == 6 || (int)m_auim == 5 || (int)m_auim == 7)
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
				Guid guid2 = new Guid(m_strAclId.Substring(0, num));
				SPList val2 = (m_list = ((UnsecuredLayoutsPageBase)this).Web.Lists[guid2]);
				val = FindItem(text, val2);
				if (1 == (int)val2.BaseType)
				{
					if ((string)((SPItem)val)["FSObjType"] == "1")
					{
						string text2 = "";
						if (((SPItem)val)["HTML_x0020_File_x0020_Type"] != null)
						{
							text2 = ((SPItem)val)["HTML_x0020_File_x0020_Type"].ToString();
						}
						string value2 = SPUtility.MapToControl(((UnsecuredLayoutsPageBase)this).Web, val.Url, text2);
						if (!string.IsNullOrEmpty(value2))
						{
							m_auim = (AclUIMode)4;
						}
						else
						{
							m_auim = (AclUIMode)7;
						}
					}
					else
					{
						m_auim = (AclUIMode)4;
					}
				}
				else if ((string)((SPItem)val)["FSObjType"] == "1")
				{
					m_auim = (AclUIMode)5;
				}
				else
				{
					m_auim = (AclUIMode)6;
				}
			}
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				SetupExternalSharingMembers();
			}
		}
		catch
		{
			throw new InvalidOperationException();
		}
		SetupSecurable(val);
		if (Securable != null)
		{
			((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)Securable;
		}
	}

	private void ParseAclUrlObj(string sharingUrlObj)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		SPListItem val = null;
		try
		{
			string text = SPHttpUtility.UrlPathEncode(sharingUrlObj, false);
			Uri uri = new Uri(text);
			bool flag = default(bool);
			SPSecurableObject itemFromWopiUrl = (SPSecurableObject)(object)SPUtility.GetItemFromWopiUrl(uri, ref flag, (SPWeb)null);
			if (flag)
			{
				if (itemFromWopiUrl == null)
				{
					ULS.SendTraceTag(4272857u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Trying to parse wopiframe.aspx url to a document failed. We cannot display the sharing pages. {0}", new object[1] { uri.ToString() });
					throw new InvalidOperationException();
				}
				val = (SPListItem)(object)((itemFromWopiUrl is SPListItem) ? itemFromWopiUrl : null);
				SetupListItemContext(val);
			}
			else
			{
				Guid empty = Guid.Empty;
				SPSite val2 = new SPSite(text);
				SPWeb val3 = val2.OpenWeb();
				try
				{
					object objectForUrl = val3.GetObjectForUrl(text, true, ref empty);
					val = (SPListItem)((objectForUrl is SPListItem) ? objectForUrl : null);
					if (val != null)
					{
						SetupListItemContext(val);
					}
					else if (empty != Guid.Empty)
					{
						string g = empty.ToString();
						Guid guid = new Guid(g);
						m_list = ((UnsecuredLayoutsPageBase)this).Web.Lists.GetList(guid, true);
					}
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			if (val != null && val.Web.ID != ((UnsecuredLayoutsPageBase)this).Web.ID)
			{
				throw new InvalidOperationException();
			}
			SetupExternalSharingMembers();
			SetupSecurable(val);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4272858u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Exception while creating object for aclinv sharing page:" + ex.Message);
			throw;
		}
		if (Securable != null)
		{
			((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)Securable;
		}
	}

	private void SetupListItemContext(SPListItem item)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between I4 and Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		SPList parentList = item.ParentList;
		m_list = parentList;
		if (1 == (int)m_list.BaseType)
		{
			if ((string)((SPItem)item)["FSObjType"] == "1")
			{
				string text = string.Empty;
				if (((SPItem)item)["HTML_x0020_File_x0020_Type"] != null)
				{
					text = ((SPItem)item)["HTML_x0020_File_x0020_Type"].ToString();
				}
				string value = SPUtility.MapToControl(((UnsecuredLayoutsPageBase)this).Web, item.Url, text);
				if (!string.IsNullOrEmpty(value))
				{
					m_auim = (AclUIMode)4;
				}
				else
				{
					m_auim = (AclUIMode)7;
				}
			}
			else
			{
				m_auim = (AclUIMode)4;
			}
		}
		else if ((string)((SPItem)item)["FSObjType"] == "1")
		{
			m_auim = (AclUIMode)5;
		}
		else
		{
			m_auim = (AclUIMode)6;
		}
	}

	protected void ParseAclObjFromRequest()
	{
		if (CUtil.FValidString(SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "acl_obj", (SPRequestParameterSource)1)))
		{
			ParseAclObj(SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "acl_obj", (SPRequestParameterSource)1));
		}
		else if (CUtil.FValidString(SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "obj")))
		{
			ParseAclObj(SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "obj"));
		}
		else if (CUtil.FValidString(SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "objURL")))
		{
			ParseAclUrlObj(SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "objURL"));
		}
		else
		{
			ParseInferredAclObj();
		}
	}

	protected void ParseInferredAclObj()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "List");
		if (CUtil.FValidString(value))
		{
			SPContext current = SPContext.Current;
			string text = ((current.List == null || (int)current.List.BaseType != 1) ? ",list" : ",doclib");
			ParseAclObj(value + text);
		}
		else
		{
			ParseAclObj(((UnsecuredLayoutsPageBase)this).Web.Url + ",web");
		}
	}

	protected static string StrGetRoles(SPRoleDefinitionBindingCollection roles, bool includeLimitedAccessUsers, out bool limitedAccessDetected)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		limitedAccessDetected = false;
		foreach (SPRoleDefinition item in (SPBaseCollection)roles)
		{
			SPRoleDefinition val = item;
			if ((int)val.Type == 1)
			{
				limitedAccessDetected = true;
			}
			if (!SPUtility.IsCompatibilityLevel15Up || (int)val.Type != 1 || includeLimitedAccessUsers)
			{
				if (!flag)
				{
					stringBuilder.Append(SPResource.GetString("CommaSeparatorWithSpace", new object[0]));
				}
				stringBuilder.Append(val.Name);
				flag = false;
			}
		}
		return stringBuilder.ToString();
	}

	protected internal string GetWebAnony()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected I4, but got Unknown
		WebAnonymousState anonymousState = ((UnsecuredLayoutsPageBase)this).Web.AnonymousState;
		return (int)anonymousState switch
		{
			2 => ((UnsecuredLayoutsPageBase)this).GetResourceString("setanon_anonacc_entirewebsite", new object[0]), 
			1 => ((UnsecuredLayoutsPageBase)this).GetResourceString("setanon_anonacc_listsandlib", new object[0]), 
			_ => string.Empty, 
		};
	}

	protected internal string GetPermissionString(SPBasePermissions permMaskForDisplay)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I8
		string text = string.Empty;
		CPerms.PermNameDescMap[] permNameDesc = CPerms.permNameDesc;
		for (int i = 0; i < permNameDesc.Length; i++)
		{
			CPerms.PermNameDescMap permNameDescMap = permNameDesc[i];
			if ((long)(permNameDescMap.BasePerm & permMaskForDisplay) != 0)
			{
				text = text + ", " + ((UnsecuredLayoutsPageBase)this).GetResourceString(permNameDescMap.PermName, new object[0]);
			}
		}
		return text.TrimStart(',');
	}

	protected internal SPBasePermissions GetItemAnonymousPermission(SPListItem listItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		SPBasePermissions result = (SPBasePermissions)0;
		if (listItem == null)
		{
			return result;
		}
		SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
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
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return result;
	}

	protected internal string GetListAnony()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I8
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Invalid comparison between Unknown and I8
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Invalid comparison between Unknown and I8
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Invalid comparison between Unknown and I8
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Invalid comparison between Unknown and I8
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Invalid comparison between Unknown and I8
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Invalid comparison between Unknown and I8
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Invalid comparison between Unknown and I8
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Invalid comparison between Unknown and I8
		StringBuilder stringBuilder = new StringBuilder();
		SPBasePermissions val = (SPBasePermissions)(-134217729 & ((UnsecuredLayoutsPageBase)this).Web.RoleDefinitions.GetByType((SPRoleType)1).BasePermissions);
		val = (SPBasePermissions)(((int)m_auim != 3) ? (val | 0xF) : (val | 1));
		SPBasePermissions val2 = m_list.AnonymousPermMask64;
		if ((long)(val2 & 6) != 0)
		{
			val2 = (SPBasePermissions)(val2 | 1);
		}
		val2 &= val;
		if (ShouldShortCircuitAnonListSettings(val, val2))
		{
			if ((long)(val & 2) != 0 && (long)(val2 & 2) != 0)
			{
				stringBuilder.Append(((UnsecuredLayoutsPageBase)this).GetResourceString("setanon_additems_display", new object[0]));
				stringBuilder.Append(", ");
			}
			if ((long)(val & 4) != 0 && (long)(val2 & 4) != 0)
			{
				stringBuilder.Append(((UnsecuredLayoutsPageBase)this).GetResourceString("setanon_edititems_display", new object[0]));
				stringBuilder.Append(", ");
			}
			if ((long)(val & 8) != 0 && (long)(val2 & 8) != 0)
			{
				stringBuilder.Append(((UnsecuredLayoutsPageBase)this).GetResourceString("setanon_deleteitems_display", new object[0]));
				stringBuilder.Append(", ");
			}
			if ((long)(val & 1) != 0 && (long)(val2 & 1) != 0)
			{
				stringBuilder.Append(((UnsecuredLayoutsPageBase)this).GetResourceString("setanon_viewitems_display", new object[0]));
			}
		}
		return stringBuilder.ToString();
	}

	protected bool ShouldShortCircuitAnonListSettings(SPBasePermissions nSiteAnonPerms, SPBasePermissions nListAnonPerms)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I8
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I8
		if (((UnsecuredLayoutsPageBase)this).Site.IISAllowsAnonymous && SPSecurity.WebConfigAllowsAnonymous && ((int)((UnsecuredLayoutsPageBase)this).Web.AnonymousState != 0 || (0x7FFFFFFFFFFFFFFFL & nListAnonPerms) > 0L) && ((int)m_auim != 1 || m_list.ReadSecurity == 1))
		{
			return (long)nSiteAnonPerms != 0;
		}
		return false;
	}

	protected string StrAclObj()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return m_strAclId + "," + ((object)m_auim).ToString();
	}

	public void PageTitleUrl()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		string text = m_cba.StrName;
		if ((int)m_auim == 6 || (int)m_auim == 5)
		{
			text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("aclinv_pagetitleitem", new object[1] { text }));
		}
		SPHttpUtility.NoEncode((object)("<a href=\"" + SPHttpUtility.UrlPathEncode(m_cba.StrMailUrl, true) + "\" id=\"objlink\">" + SPHttpUtility.HtmlEncode(text) + "</a>"), ((Page)(object)this).Response.Output);
	}

	public void PageTitle()
	{
		string strName = m_cba.StrName;
		strName = SPHttpUtility.HtmlEncode(strName);
		SPHttpUtility.NoEncode((object)strName, ((Page)(object)this).Response.Output);
	}

	public string StrLenCheck(string str, int nMaxLength, bool fTruncate)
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

	protected void RedirectToUsersPage(string responseScript)
	{
		RedirectToUsersPage(useSource: true, responseScript);
	}

	protected void RedirectToUsersPage(bool useSource, string responseScript)
	{
		RedirectToPage(GetUsersPage("user.aspx"), useSource, responseScript);
	}

	protected void RedirectToPage(string page, bool useSource, string responseScript)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		SPRedirectFlags val = (SPRedirectFlags)65;
		if (useSource)
		{
			val = (SPRedirectFlags)(val | 0x10);
		}
		if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			string empty = string.Empty;
			SPUtility.DetermineRedirectUrl(page, val, ((Control)(object)this).Context, (string)null, ref empty);
			string text = "<script type='text/javascript'>";
			if (responseScript != null)
			{
				text += responseScript;
			}
			text = text + "window.frameElement.commitPopup('" + empty + "');</script>";
			((Control)(object)this).Context.Response.Write(text);
			((Control)(object)this).Context.Response.Flush();
			((Control)(object)this).Context.Response.End();
		}
		else
		{
			SPUtility.Redirect(page, val, ((Control)(object)this).Context);
		}
	}

	protected string GetUsersPage(string pageBase)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		if ((int)m_auim == 0)
		{
			return CUtil.StrGetWebRelativePath((Page)(object)this) + pageBase;
		}
		if ((int)m_auim == 2)
		{
			return CUtil.StrGetRelativeUrl((Page)(object)this, "people.aspx", m_strAclId);
		}
		string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "List");
		if (value != null)
		{
			return CUtil.StrGetWebRelativePath((Page)(object)this) + pageBase + "?obj=" + SPEncode.UrlEncodeAsUrl(StrAclObj()) + "&List=" + SPHttpUtility.UrlKeyValueEncode(value);
		}
		return CUtil.StrGetWebRelativePath((Page)(object)this) + pageBase + "?obj=" + SPEncode.UrlEncodeAsUrl(StrAclObj());
	}

	internal virtual SPRoleDefinitionBindingCollection GetRoleBindingsFromSelection()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPRoleDefinitionBindingCollection val = new SPRoleDefinitionBindingCollection();
		SPRoleDefinitionCollection roleDefinitions = ((UnsecuredLayoutsPageBase)this).Web.RoleDefinitions;
		foreach (ListItem item in ((ListControl)(object)cblRoles).Items)
		{
			if (item.Selected && item.Enabled)
			{
				val.Add(roleDefinitions.GetById(int.Parse(item.Value)));
			}
		}
		return val;
	}

	private void SetupSecurable(SPListItem item)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected I4, but got Unknown
		AclUIMode auim = m_auim;
		switch ((int)auim)
		{
		case 0:
			Securable = (SPSecurableObject)(object)((UnsecuredLayoutsPageBase)this).Web;
			m_cba = new CAclWeb(this);
			break;
		case 1:
			Securable = (SPSecurableObject)(object)m_list;
			m_cba = new CAclList(this);
			break;
		case 3:
			Securable = (SPSecurableObject)(object)m_list;
			m_cba = new CAclDocLib(this);
			break;
		case 5:
			Securable = (SPSecurableObject)(object)item;
			m_cba = new CAclFolder(this);
			break;
		case 6:
			Securable = (SPSecurableObject)(object)item;
			m_cba = new CAclItem(this);
			break;
		case 7:
			Securable = (SPSecurableObject)(object)item;
			m_cba = new CAclDocLibFolder(this);
			break;
		case 4:
			Securable = (SPSecurableObject)(object)item;
			m_cba = new CAclDocument(this);
			break;
		case 2:
			break;
		}
	}

	private SPListItem FindItem(string strid, SPList list)
	{
		int result = -1;
		Guid result2 = Guid.Empty;
		SPListItem val = null;
		if (int.TryParse(strid, NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
		{
			return list.GetItemById(strid, result, (SPResourcePath)null, false, (string)null, false, (bool?)true, false);
		}
		if (Guid.TryParse(strid, out result2) && result2 != Guid.Empty)
		{
			return list.GetItemByUniqueId(result2, (string)null, false, true);
		}
		throw new InvalidOperationException();
	}
}
