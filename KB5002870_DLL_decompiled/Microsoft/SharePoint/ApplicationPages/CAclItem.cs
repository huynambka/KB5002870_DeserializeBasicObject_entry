using System.Globalization;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

internal class CAclItem : CBaseAcl, IAcl
{
	public virtual string StrName
	{
		get
		{
			SPSecurableObject securable = m_cbap.Securable;
			SPListItem val = (SPListItem)(object)((securable is SPListItem) ? securable : null);
			return val.DisplayName;
		}
	}

	public string StrWebUrl => ((UnsecuredLayoutsPageBase)m_cbap).Web.Url;

	public virtual string StrMailUrl
	{
		get
		{
			SPSecurableObject securable = m_cbap.Securable;
			SPListItem val = (SPListItem)(object)((securable is SPListItem) ? securable : null);
			return ((UnsecuredLayoutsPageBase)m_cbap).Web.Url + "/" + val.ParentList.Forms[(PAGETYPE)4].Url + "?ID=" + ((SPItem)val).ID;
		}
	}

	public virtual string StrMailSubject => SPResource.GetString("ACLAddItemSubject", new object[1] { StrName });

	public virtual string StrMailBody => SPResource.GetString("ACLAddItemBody", new object[4]
	{
		"<a href=\"" + SPHttpUtility.UrlPathEncode(StrMailUrl, true, false) + "\">" + SPHttpUtility.HtmlEncode(StrMailUrl) + "</a>",
		SPHttpUtility.HtmlEncode(((SPPrincipal)((UnsecuredLayoutsPageBase)m_cbap).Web.CurrentUser).Name),
		SPHttpUtility.HtmlEncode(((SPPrincipal)((UnsecuredLayoutsPageBase)m_cbap).Web.CurrentUser).LoginName),
		SPHttpUtility.HtmlEncode(m_cbap.StrRoleBindings)
	});

	public virtual string StrWarningToUnique => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_UniqueWarningItem_TEXT", new object[0]);

	public virtual string StrWarningToUniqueHasUniqueColumns => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_UniqueWarningItem_HasUniqueColumns_TEXT", new object[0]);

	public virtual string StrWarningToInherit => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_InheritWarningItem_TEXT", new object[0]);

	public virtual string StrUniquePermPageDescription
	{
		get
		{
			if (((UnsecuredLayoutsPageBase)m_cbap).Web.UIVersion < 4)
			{
				return ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagedescriptionListItemUnique", new object[0]);
			}
			return ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagedescriptionListItemUnique_V4", new object[0]);
		}
	}

	public virtual string StrInheritedPermPageDescription
	{
		get
		{
			if (((UnsecuredLayoutsPageBase)m_cbap).Web.UIVersion < 4)
			{
				return ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagedescriptionListItemInherit", new object[0]);
			}
			return string.Empty;
		}
	}

	public virtual string StrInheritedPermPageStatus => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagestatusListItemInherit", new object[0]);

	public virtual string StrUniquePermPageStatus => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagestatusListItemUnique", new object[0]);

	public virtual string StrObjectType => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_object_type_item", new object[0]);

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
			SPSecurableObject securable = m_cbap.Securable;
			SPListItem val = (SPListItem)(object)((securable is SPListItem) ? securable : null);
			if (val != null)
			{
				result = ((SPItem)val).ID.ToString(CultureInfo.InvariantCulture);
			}
			return result;
		}
	}

	public CAclItem(CBaseAclPage cbap)
		: base(cbap)
	{
	}
}
