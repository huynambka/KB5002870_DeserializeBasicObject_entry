using System;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

internal class CAclDocLib : CAclList
{
	public override string StrMailSubject => SPResource.GetString("ACLAddDocLibSubject", new object[1] { StrName });

	public override string StrMailBody => SPResource.GetString("ACLAddDocLibBody", new object[4]
	{
		"<a href=\"" + SPHttpUtility.UrlPathEncode(StrMailUrl, true, false) + "\">" + SPHttpUtility.HtmlEncode(StrMailUrl) + "</a>",
		SPHttpUtility.HtmlEncode(((SPPrincipal)((UnsecuredLayoutsPageBase)m_cbap).Web.CurrentUser).Name),
		SPHttpUtility.HtmlEncode(((SPPrincipal)((UnsecuredLayoutsPageBase)m_cbap).Web.CurrentUser).LoginName),
		SPHttpUtility.HtmlEncode(m_cbap.StrRoleBindings)
	});

	public override string StrWarningToUnique => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_UniqueWarningDoclib_Text", new object[0]);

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
			if (((UnsecuredLayoutsPageBase)m_cbap).Web.UIVersion < 4)
			{
				return ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagedescriptionDocLibUnique", new object[0]);
			}
			return ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagedescriptionDocLibUnique_V4", new object[0]);
		}
	}

	public override string StrInheritedPermPageDescription
	{
		get
		{
			if (((UnsecuredLayoutsPageBase)m_cbap).Web.UIVersion < 4)
			{
				return ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagedescriptionDocLibInherit", new object[0]);
			}
			return string.Empty;
		}
	}

	public override string StrInheritedPermPageStatus => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagestatusDocLibInherit", new object[0]);

	public override string StrUniquePermPageStatus => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagestatusDocLibUnique", new object[0]);

	public override string StrObjectType => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_object_type_doclib", new object[0]);

	public CAclDocLib(CBaseAclPage cbap)
		: base(cbap)
	{
	}
}
