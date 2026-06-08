using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class ItemAcl : AclBase, IAcl
{
	public virtual string StrName
	{
		get
		{
			SPListItem sPListItem = m_cbap.Securable as SPListItem;
			return sPListItem.DisplayName;
		}
	}

	public string StrWebUrl => m_cbap.Web.Url;

	public string StrUrl
	{
		get
		{
			SPListItem sPListItem = m_cbap.Securable as SPListItem;
			string urlToEncode = m_cbap.Web.Url + "/" + sPListItem.Url;
			return SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter: false);
		}
	}

	public virtual string StrMailUrl
	{
		get
		{
			SPListItem sPListItem = m_cbap.Securable as SPListItem;
			return m_cbap.Web.Url + "/" + sPListItem.ParentList.Forms[PAGETYPE.PAGE_DISPLAYFORM].Url + "?ID=" + sPListItem.ID;
		}
	}

	public virtual string StrMailSubject => SPResource.GetString("ACLAddItemSubject", StrName);

	public virtual string StrMailBody => SPResource.GetString("ACLAddItemBody", "<a href=\"" + SPHttpUtility.UrlPathEncode(StrMailUrl, allowHashParameter: true, encodeUnicodeCharacters: false) + "\">" + SPHttpUtility.HtmlEncode(StrMailUrl) + "</a>", SPHttpUtility.HtmlEncode(m_cbap.Web.CurrentUser.Name), SPHttpUtility.HtmlEncode(m_cbap.Web.CurrentUser.LoginName), SPHttpUtility.HtmlEncode(m_cbap.StrRoleBindings));

	public virtual string StrWarningToUnique => m_cbap.GetResourceString("user_UniqueWarningItem_TEXT");

	public virtual string StrWarningToUniqueHasUniqueColumns => m_cbap.GetResourceString("user_UniqueWarningItem_HasUniqueColumns_TEXT");

	public virtual string StrWarningToInherit => m_cbap.GetResourceString("user_InheritWarningItem_TEXT");

	public virtual string StrUniquePermPageDescription
	{
		get
		{
			if (m_cbap.Web.UIVersion < 4)
			{
				return m_cbap.GetResourceString("user_pagedescriptionListItemUnique");
			}
			return m_cbap.GetResourceString("user_pagedescriptionListItemUnique_V4");
		}
	}

	public virtual string StrInheritedPermPageDescription
	{
		get
		{
			if (m_cbap.Web.UIVersion < 4)
			{
				return m_cbap.GetResourceString("user_pagedescriptionListItemInherit");
			}
			return string.Empty;
		}
	}

	public virtual string StrInheritedPermPageStatus => m_cbap.GetResourceString("user_pagestatusListItemInherit");

	public virtual string StrUniquePermPageStatus => m_cbap.GetResourceString("user_pagestatusListItemUnique");

	public virtual string StrObjectType => m_cbap.GetResourceString("user_object_type_item");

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

	public virtual bool CanManageSharingLink => false;

	public string StrItemID
	{
		get
		{
			string result = null;
			if (m_cbap.Securable is SPListItem { ID: var iD })
			{
				result = iD.ToString(CultureInfo.InvariantCulture);
			}
			return result;
		}
	}

	internal ItemAcl(SharingBase cbap)
		: base(cbap)
	{
	}
}
