using System;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

internal class CAclList : CBaseAcl, IAcl
{
	public string StrWebUrl => ((UnsecuredLayoutsPageBase)m_cbap).Web.Url;

	public virtual string StrMailUrl
	{
		get
		{
			Uri uri = new Uri(((UnsecuredLayoutsPageBase)m_cbap).Web.Url);
			return uri.GetLeftPart(UriPartial.Authority) + m_cbap.m_list.DefaultViewUrl;
		}
	}

	public virtual string StrName => m_cbap.m_list.Title;

	public virtual string StrMailSubject => SPResource.GetString("ACLAddListSubject", new object[1] { StrName });

	public virtual string StrMailBody => SPResource.GetString("ACLAddListBody", new object[4]
	{
		"<a href=\"" + SPHttpUtility.UrlPathEncode(StrMailUrl, true, false) + "\">" + SPHttpUtility.HtmlEncode(StrMailUrl) + "</a>",
		SPHttpUtility.HtmlEncode(((SPPrincipal)((UnsecuredLayoutsPageBase)m_cbap).Web.CurrentUser).Name),
		SPHttpUtility.HtmlEncode(((SPPrincipal)((UnsecuredLayoutsPageBase)m_cbap).Web.CurrentUser).LoginName),
		SPHttpUtility.HtmlEncode(m_cbap.StrRoleBindings)
	});

	public virtual string StrWarningToUnique => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_UniqueWarningList_Text", new object[0]);

	public virtual string StrWarningToUniqueHasUniqueColumns
	{
		get
		{
			throw new InvalidOperationException();
		}
	}

	public virtual string StrWarningToInherit => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_InheritWarningList_TEXT", new object[0]);

	public virtual string StrUniquePermPageDescription
	{
		get
		{
			if (((UnsecuredLayoutsPageBase)m_cbap).Web.UIVersion < 4)
			{
				return ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagedescriptionListUnique", new object[0]);
			}
			return ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagedescriptionListUnique_V4", new object[0]);
		}
	}

	public virtual string StrInheritedPermPageDescription
	{
		get
		{
			if (((UnsecuredLayoutsPageBase)m_cbap).Web.UIVersion < 4)
			{
				return ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagedescriptionListInherit", new object[0]);
			}
			return string.Empty;
		}
	}

	public virtual string StrInheritedPermPageStatus => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagestatusListInherit", new object[0]);

	public virtual string StrUniquePermPageStatus => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagestatusListUnique", new object[0]);

	public virtual string StrObjectType => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_object_type_list", new object[0]);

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

	public CAclList(CBaseAclPage cbap)
		: base(cbap)
	{
	}
}
