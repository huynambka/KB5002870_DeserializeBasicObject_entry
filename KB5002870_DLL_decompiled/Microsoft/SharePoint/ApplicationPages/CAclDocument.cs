using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

internal class CAclDocument : CAclDocLibFolder
{
	public override string StrWarningToUnique => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_UniqueWarningDocument_Text", new object[0]);

	public override string StrWarningToUniqueHasUniqueColumns => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_UniqueWarningDocument_HasUniqueColumns_Text", new object[0]);

	public override string StrUniquePermPageDescription
	{
		get
		{
			if (((UnsecuredLayoutsPageBase)m_cbap).Web.UIVersion < 4)
			{
				return ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagedescriptionDocumentUnique", new object[0]);
			}
			return ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagedescriptionDocumentUnique_V4", new object[0]);
		}
	}

	public override string StrInheritedPermPageDescription
	{
		get
		{
			if (((UnsecuredLayoutsPageBase)m_cbap).Web.UIVersion < 4)
			{
				return ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagedescriptionDocumentInherit", new object[0]);
			}
			return string.Empty;
		}
	}

	public override string StrInheritedPermPageStatus => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagestatusDocumentInherit", new object[0]);

	public override string StrUniquePermPageStatus => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagestatusDocumentUnique", new object[0]);

	public override string StrObjectType => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_object_type_document", new object[0]);

	public CAclDocument(CBaseAclPage cbap)
		: base(cbap)
	{
	}
}
