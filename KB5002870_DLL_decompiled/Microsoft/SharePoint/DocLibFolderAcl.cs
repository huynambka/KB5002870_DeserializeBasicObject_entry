using Microsoft.SharePoint.Sharing;

namespace Microsoft.SharePoint;

internal class DocLibFolderAcl : ItemAcl
{
	public override string StrWarningToUnique => m_cbap.GetResourceString("user_UniqueWarningDocLibFolder_TEXT");

	public override string StrWarningToUniqueHasUniqueColumns => m_cbap.GetResourceString("user_UniqueWarningDocLibFolder_HasUniqueColumns_TEXT");

	public override string StrWarningToInherit => m_cbap.GetResourceString("user_InheritWarningDocument_TEXT");

	public override string StrUniquePermPageDescription
	{
		get
		{
			if (m_cbap.Web.UIVersion < 4)
			{
				return m_cbap.GetResourceString("user_pagedescriptionFolderInDoclibUnique");
			}
			return m_cbap.GetResourceString("user_pagedescriptionFolderInDoclibUnique_V4");
		}
	}

	public override string StrInheritedPermPageDescription
	{
		get
		{
			if (m_cbap.Web.UIVersion < 4)
			{
				return m_cbap.GetResourceString("user_pagedescriptionFolderInDoclibInherit");
			}
			return string.Empty;
		}
	}

	public override string StrInheritedPermPageStatus => m_cbap.GetResourceString("user_pagestatusFolderInDoclibInherit");

	public override string StrUniquePermPageStatus => m_cbap.GetResourceString("user_pagestatusFolderInDoclibUnique");

	public override string StrObjectType => m_cbap.GetResourceString("user_object_type_folder");

	public override bool CanManageSharingLink
	{
		get
		{
			SPListItem item = m_cbap.Securable as SPListItem;
			return SPShareByLinkHelper.GetISPShareableByLinkObject(item)?.CanManageSharingLink(isReadWrite: false) ?? false;
		}
	}

	internal DocLibFolderAcl(SharingBase cbap)
		: base(cbap)
	{
	}
}
