using System;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

internal class CAclWeb : CBaseAcl, IAcl
{
	public string StrName
	{
		get
		{
			SPSecurableObject securable = m_cbap.Securable;
			SPWeb val = (SPWeb)(object)((securable is SPWeb) ? securable : null);
			return val.Title;
		}
	}

	public string StrWebUrl => ((UnsecuredLayoutsPageBase)m_cbap).Web.Url;

	public string StrMailUrl => ((UnsecuredLayoutsPageBase)m_cbap).Web.Url;

	public string StrMailSubject => SPResource.GetString("ACLAddWebSubject", new object[1] { StrName });

	public string StrMailBody => SPResource.GetString("ACLAddWebBody", new object[4]
	{
		"<a href=\"" + SPHttpUtility.UrlPathEncode(StrMailUrl, true, false) + "\">" + SPHttpUtility.HtmlEncode(StrMailUrl) + "</a>",
		SPHttpUtility.HtmlEncode(((SPPrincipal)((UnsecuredLayoutsPageBase)m_cbap).Web.CurrentUser).Name),
		SPHttpUtility.HtmlEncode(((SPPrincipal)((UnsecuredLayoutsPageBase)m_cbap).Web.CurrentUser).LoginName),
		SPHttpUtility.HtmlEncode(m_cbap.StrRoleBindings)
	});

	public string StrWarningToUnique => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_UniqueWarningWeb_Text", new object[0]);

	public string StrWarningToUniqueHasUniqueColumns
	{
		get
		{
			throw new InvalidOperationException();
		}
	}

	public string StrWarningToInherit => ((UnsecuredLayoutsPageBase)m_cbap).GetVersionedResourceString15("user_InheritWarningWeb_Text", new object[0]);

	public string StrUniquePermPageDescription
	{
		get
		{
			if (((UnsecuredLayoutsPageBase)m_cbap).Web.UIVersion < 4)
			{
				if (!((UnsecuredLayoutsPageBase)m_cbap).Web.IsRootWeb)
				{
					return ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagedescriptionWebUnique", new object[0]);
				}
				return ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagedescriptionWebRoot", new object[0]);
			}
			return ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagedescriptionWebUnique_V4", new object[0]);
		}
	}

	public string StrInheritedPermPageDescription
	{
		get
		{
			if (((UnsecuredLayoutsPageBase)m_cbap).Web.UIVersion < 4)
			{
				return ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagedescriptionWebInherit", new object[0]);
			}
			return string.Empty;
		}
	}

	public string StrInheritedPermPageStatus => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagestatusWebInherit", new object[0]);

	public string StrUniquePermPageStatus
	{
		get
		{
			if (!((UnsecuredLayoutsPageBase)m_cbap).Web.IsRootWeb)
			{
				return ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagestatusWebUnique", new object[0]);
			}
			return ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagestatusWebRoot", new object[0]);
		}
	}

	public string StrObjectType => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_object_type_web", new object[0]);

	public bool IrmEnabled => false;

	public bool CanManageSharingLink => false;

	public CAclWeb(CBaseAclPage cbap)
		: base(cbap)
	{
	}
}
