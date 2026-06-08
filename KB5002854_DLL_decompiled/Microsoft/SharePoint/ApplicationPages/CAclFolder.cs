using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

internal class CAclFolder : CAclItem
{
	public override string StrWarningToUnique => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_UniqueWarningFolder_TEXT", new object[0]);

	public override string StrWarningToUniqueHasUniqueColumns => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_UniqueWarningFolder_HasUniqueColumns_TEXT", new object[0]);

	public override string StrUniquePermPageDescription
	{
		get
		{
			if (((UnsecuredLayoutsPageBase)m_cbap).Web.UIVersion < 4)
			{
				return ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagedescriptionFolderUnique", new object[0]);
			}
			return ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagedescriptionFolderUnique_V4", new object[0]);
		}
	}

	public override string StrInheritedPermPageDescription
	{
		get
		{
			if (((UnsecuredLayoutsPageBase)m_cbap).Web.UIVersion < 4)
			{
				return ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagedescriptionFolderInherit", new object[0]);
			}
			return string.Empty;
		}
	}

	public override string StrInheritedPermPageStatus => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagestatusFolderInherit", new object[0]);

	public override string StrUniquePermPageStatus => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_pagestatusFolderUnique", new object[0]);

	public override string StrObjectType => ((UnsecuredLayoutsPageBase)m_cbap).GetResourceString("user_object_type_folder", new object[0]);

	public CAclFolder(CBaseAclPage cbap)
		: base(cbap)
	{
	}
}
