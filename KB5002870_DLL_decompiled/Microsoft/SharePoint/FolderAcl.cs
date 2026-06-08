namespace Microsoft.SharePoint;

internal class FolderAcl : ItemAcl
{
	public override string StrWarningToUnique => m_cbap.GetResourceString("user_UniqueWarningFolder_TEXT");

	public override string StrWarningToUniqueHasUniqueColumns => m_cbap.GetResourceString("user_UniqueWarningFolder_HasUniqueColumns_TEXT");

	public override string StrUniquePermPageDescription
	{
		get
		{
			if (m_cbap.Web.UIVersion < 4)
			{
				return m_cbap.GetResourceString("user_pagedescriptionFolderUnique");
			}
			return m_cbap.GetResourceString("user_pagedescriptionFolderUnique_V4");
		}
	}

	public override string StrInheritedPermPageDescription
	{
		get
		{
			if (m_cbap.Web.UIVersion < 4)
			{
				return m_cbap.GetResourceString("user_pagedescriptionFolderInherit");
			}
			return string.Empty;
		}
	}

	public override string StrInheritedPermPageStatus => m_cbap.GetResourceString("user_pagestatusFolderInherit");

	public override string StrUniquePermPageStatus => m_cbap.GetResourceString("user_pagestatusFolderUnique");

	public override string StrObjectType => m_cbap.GetResourceString("user_object_type_folder");

	internal FolderAcl(SharingBase cbap)
		: base(cbap)
	{
	}
}
