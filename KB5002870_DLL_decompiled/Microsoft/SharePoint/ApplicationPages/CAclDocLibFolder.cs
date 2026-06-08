using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

internal class CAclDocLibFolder : CAclItem
{
	public override string StrWarningToUnique => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_UniqueWarningDocLibFolder_TEXT", new object[0]);

	public override string StrWarningToUniqueHasUniqueColumns => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_UniqueWarningDocLibFolder_HasUniqueColumns_TEXT", new object[0]);

	public override string StrWarningToInherit => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_InheritWarningDocument_TEXT", new object[0]);

	public override string StrUniquePermPageDescription
	{
		get
		{
			if (((UnsecuredLayoutsPageBase)m_cbap).Web.UIVersion < 4)
			{
				return ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagedescriptionFolderInDoclibUnique", new object[0]);
			}
			return ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagedescriptionFolderInDoclibUnique_V4", new object[0]);
		}
	}

	public override string StrInheritedPermPageDescription
	{
		get
		{
			if (((UnsecuredLayoutsPageBase)m_cbap).Web.UIVersion < 4)
			{
				return ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagedescriptionFolderInDoclibInherit", new object[0]);
			}
			return string.Empty;
		}
	}

	public override string StrInheritedPermPageStatus => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagestatusFolderInDoclibInherit", new object[0]);

	public override string StrUniquePermPageStatus => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagestatusFolderInDoclibUnique", new object[0]);

	public override string StrObjectType => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_object_type_folder", new object[0]);

	public override bool CanManageSharingLink
	{
		get
		{
			SPSecurableObject securable = m_cbap.Securable;
			SPListItem val = (SPListItem)(object)((securable is SPListItem) ? securable : null);
			ISPShareableByLinkObject iSPShareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(val);
			if (iSPShareableByLinkObject != null)
			{
				return iSPShareableByLinkObject.CanManageSharingLink(false);
			}
			return false;
		}
	}

	public CAclDocLibFolder(CBaseAclPage cbap)
		: base(cbap)
	{
	}
}
