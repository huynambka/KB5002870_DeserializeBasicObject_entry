using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class ListAcl : AclBase, IAcl
{
	public string StrWebUrl => m_cbap.Web.Url;

	public string StrUrl => StrMailUrl;

	public virtual string StrMailUrl
	{
		get
		{
			Uri uri = new Uri(m_cbap.Web.Url);
			return uri.GetLeftPart(UriPartial.Authority) + m_cbap.m_list.DefaultViewUrl;
		}
	}

	public virtual string StrName => m_cbap.m_list.Title;

	public virtual string StrMailSubject => SPResource.GetString("ACLAddListSubject", StrName);

	public virtual string StrMailBody => SPResource.GetString("ACLAddListBody", "<a href=\"" + SPHttpUtility.UrlPathEncode(StrMailUrl, allowHashParameter: true, encodeUnicodeCharacters: false) + "\">" + SPHttpUtility.HtmlEncode(StrMailUrl) + "</a>", SPHttpUtility.HtmlEncode(m_cbap.Web.CurrentUser.Name), SPHttpUtility.HtmlEncode(m_cbap.Web.CurrentUser.LoginName), SPHttpUtility.HtmlEncode(m_cbap.StrRoleBindings));

	public virtual string StrWarningToUnique => m_cbap.GetResourceString("user_UniqueWarningList_Text");

	public virtual string StrWarningToUniqueHasUniqueColumns
	{
		get
		{
			throw new InvalidOperationException();
		}
	}

	public virtual string StrWarningToInherit => m_cbap.GetResourceString("user_InheritWarningList_TEXT");

	public virtual string StrUniquePermPageDescription
	{
		get
		{
			if (m_cbap.Web.UIVersion < 4)
			{
				return m_cbap.GetResourceString("user_pagedescriptionListUnique");
			}
			return m_cbap.GetResourceString("user_pagedescriptionListUnique_V4");
		}
	}

	public virtual string StrInheritedPermPageDescription
	{
		get
		{
			if (m_cbap.Web.UIVersion < 4)
			{
				return m_cbap.GetResourceString("user_pagedescriptionListInherit");
			}
			return string.Empty;
		}
	}

	public virtual string StrInheritedPermPageStatus => m_cbap.GetResourceString("user_pagestatusListInherit");

	public virtual string StrUniquePermPageStatus => m_cbap.GetResourceString("user_pagestatusListUnique");

	public virtual string StrObjectType => m_cbap.GetResourceString("user_object_type_list");

	public string StrListID
	{
		get
		{
			string result = null;
			if (m_cbap.m_list != null)
			{
				result = m_cbap.m_list.ID.ToString();
			}
			return result;
		}
	}

	public bool IrmEnabled
	{
		get
		{
			bool result = false;
			SPList list = m_cbap.m_list;
			if (list != null)
			{
				result = list.IrmEnabled;
			}
			return result;
		}
	}

	public bool CanManageSharingLink => false;

	internal ListAcl(SharingBase cbap)
		: base(cbap)
	{
	}
}
