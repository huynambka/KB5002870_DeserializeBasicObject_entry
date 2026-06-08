namespace Microsoft.SharePoint;

internal class DocumentAcl : DocLibFolderAcl
{
	public override string StrWarningToUnique => m_cbap.GetResourceString("user_UniqueWarningDocument_Text");

	public override string StrWarningToUniqueHasUniqueColumns => m_cbap.GetResourceString("user_UniqueWarningDocument_HasUniqueColumns_Text");

	public override string StrUniquePermPageDescription
	{
		get
		{
			if (m_cbap.Web.UIVersion < 4)
			{
				return m_cbap.GetResourceString("user_pagedescriptionDocumentUnique");
			}
			return m_cbap.GetResourceString("user_pagedescriptionDocumentUnique_V4");
		}
	}

	public override string StrInheritedPermPageDescription
	{
		get
		{
			if (m_cbap.Web.UIVersion < 4)
			{
				return m_cbap.GetResourceString("user_pagedescriptionDocumentInherit");
			}
			return string.Empty;
		}
	}

	public override string StrInheritedPermPageStatus => m_cbap.GetResourceString("user_pagestatusDocumentInherit");

	public override string StrUniquePermPageStatus => m_cbap.GetResourceString("user_pagestatusDocumentUnique");

	public override string StrObjectType => m_cbap.GetResourceString("user_object_type_document");

	internal DocumentAcl(SharingBase cbap)
		: base(cbap)
	{
	}
}
