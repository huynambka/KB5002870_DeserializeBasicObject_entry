using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class WebAcl : AclBase, IAcl
{
	public string StrName
	{
		get
		{
			SPWeb sPWeb = m_cbap.Securable as SPWeb;
			return sPWeb.Title;
		}
	}

	public string StrWebUrl => m_cbap.Web.Url;

	public string StrUrl => m_cbap.Web.Url;

	public string StrMailUrl => m_cbap.Web.Url;

	public string StrMailSubject => SPResource.GetString("ACLAddWebSubject", StrName);

	public string StrMailBody => SPResource.GetString("ACLAddWebBody", "<a href=\"" + SPHttpUtility.UrlPathEncode(StrMailUrl, allowHashParameter: true, encodeUnicodeCharacters: false) + "\">" + SPHttpUtility.HtmlEncode(StrMailUrl) + "</a>", SPHttpUtility.HtmlEncode(m_cbap.Web.CurrentUser.Name), SPHttpUtility.HtmlEncode(m_cbap.Web.CurrentUser.LoginName), SPHttpUtility.HtmlEncode(m_cbap.StrRoleBindings));

	public string StrWarningToUnique => m_cbap.GetResourceString("user_UniqueWarningWeb_Text");

	public string StrWarningToUniqueHasUniqueColumns
	{
		get
		{
			throw new InvalidOperationException();
		}
	}

	public string StrWarningToInherit => m_cbap.GetVersionedResourceString15("user_InheritWarningWeb_Text");

	public string StrUniquePermPageDescription
	{
		get
		{
			if (m_cbap.Web.UIVersion < 4)
			{
				if (!m_cbap.Web.IsRootWeb)
				{
					return m_cbap.GetResourceString("user_pagedescriptionWebUnique");
				}
				return m_cbap.GetResourceString("user_pagedescriptionWebRoot");
			}
			return m_cbap.GetResourceString("user_pagedescriptionWebUnique_V4");
		}
	}

	public string StrInheritedPermPageDescription
	{
		get
		{
			if (m_cbap.Web.UIVersion < 4)
			{
				return m_cbap.GetResourceString("user_pagedescriptionWebInherit");
			}
			return string.Empty;
		}
	}

	public string StrInheritedPermPageStatus => m_cbap.GetResourceString("user_pagestatusWebInherit");

	public string StrUniquePermPageStatus
	{
		get
		{
			if (!m_cbap.Web.IsRootWeb)
			{
				return m_cbap.GetResourceString("user_pagestatusWebUnique");
			}
			return m_cbap.GetResourceString("user_pagestatusWebRoot");
		}
	}

	public string StrObjectType => m_cbap.GetResourceString("user_object_type_web");

	public bool IrmEnabled => false;

	public bool CanManageSharingLink => false;

	internal WebAcl(SharingBase cbap)
		: base(cbap)
	{
	}
}
