using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPCustomWebTemplate : SPWebTemplate
{
	private SPPersistedFile m_templateImage;

	private string m_strFileName;

	private int m_globalId;

	private bool m_bFarmWideTemplate;

	public string FileName => m_strFileName;

	public int GlobalId => m_globalId;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPPersistedFile TemplateImage => m_templateImage;

	public override bool IsFarmWideTemplate => m_bFarmWideTemplate;

	internal SPCustomWebTemplate(int globalId, int templateId, string strName, string strTitle, string strDescription, string strImageUrl, bool bUnique, bool bHidden, uint LocaleId, string strProvisionAssembly, string strProvisionClass, string strProvisionData, bool bRootWebOnly, bool bSubWebOnly, string sFilterCategories, string sDisplayCategory)
		: base(templateId, strName, strTitle, strDescription, strImageUrl, 3, bUnique, bHidden, LocaleId, strProvisionAssembly, strProvisionClass, strProvisionData, bRootWebOnly, bSubWebOnly, sFilterCategories, sDisplayCategory, null, bAllowGlobalFeatureAssociations: false, Guid.Empty, bSupportsMultilingualUI: true, null)
	{
		m_globalId = globalId;
		m_strFileName = strName;
	}

	internal SPCustomWebTemplate(SPPersistedCustomWebTemplate wt)
		: base(wt.TemplateId, wt.Name, wt.Title, wt.Description, "/" + SPUtility.ContextLayoutsFolder + "/images/custprev.png", 3, bUnique: false, bHidden: false, wt.LocaleId, null, null, null, bRootWebOnly: false, bSubWebOnly: false, null, null, null, bAllowGlobalFeatureAssociations: false, Guid.Empty, bSupportsMultilingualUI: true, null)
	{
		m_templateImage = wt.TemplateImage;
		m_globalId = wt.GlobalId;
		m_strFileName = wt.FileName;
		m_bFarmWideTemplate = true;
	}
}
