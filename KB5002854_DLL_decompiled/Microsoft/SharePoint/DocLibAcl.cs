using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class DocLibAcl : ListAcl
{
	public override string StrMailSubject => SPResource.GetString("ACLAddDocLibSubject", StrName);

	public override string StrMailBody => SPResource.GetString("ACLAddDocLibBody", "<a href=\"" + SPHttpUtility.UrlPathEncode(StrMailUrl, allowHashParameter: true, encodeUnicodeCharacters: false) + "\">" + SPHttpUtility.HtmlEncode(StrMailUrl) + "</a>", SPHttpUtility.HtmlEncode(m_cbap.Web.CurrentUser.Name), SPHttpUtility.HtmlEncode(m_cbap.Web.CurrentUser.LoginName), SPHttpUtility.HtmlEncode(m_cbap.StrRoleBindings));

	public override string StrWarningToUnique => m_cbap.GetResourceString("user_UniqueWarningDoclib_Text");

	public override string StrWarningToUniqueHasUniqueColumns
	{
		get
		{
			throw new InvalidOperationException();
		}
	}

	public override string StrUniquePermPageDescription
	{
		get
		{
			if (m_cbap.Web.UIVersion < 4)
			{
				return m_cbap.GetResourceString("user_pagedescriptionDocLibUnique");
			}
			return m_cbap.GetResourceString("user_pagedescriptionDocLibUnique_V4");
		}
	}

	public override string StrInheritedPermPageDescription
	{
		get
		{
			if (m_cbap.Web.UIVersion < 4)
			{
				return m_cbap.GetResourceString("user_pagedescriptionDocLibInherit");
			}
			return string.Empty;
		}
	}

	public override string StrInheritedPermPageStatus => m_cbap.GetResourceString("user_pagestatusDocLibInherit");

	public override string StrUniquePermPageStatus => m_cbap.GetResourceString("user_pagestatusDocLibUnique");

	public override string StrObjectType => m_cbap.GetResourceString("user_object_type_doclib");

	internal DocLibAcl(SharingBase cbap)
		: base(cbap)
	{
	}
}
