using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "WebCollection", CollectionChildItemType = typeof(SPWeb), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Create", ServerTypeId = "{c197d59e-d070-43bf-ad5e-10d6152e38a6}", OnChildItemEnumerated = "{1}.Dispose();")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPWebCollection : SPBaseCollection, IEnumerable<SPWeb>, IEnumerable
{
	internal interface ISPWebCollectionProvider
	{
		Guid SiteId { get; }

		string ParentServerRelativeUrl { get; }

		uint DefaultLanguage { get; }

		string DefaultWebTemplate { get; }

		SPWeb OpenWeb(string strName);

		SPWeb CreateWeb(string strWebUrl, string strTitle, string strDescription, uint nLCID, string strWebTemplate, bool bCreateUniqueSubweb, bool bConvertIfThere);

		SPWeb CreateWeb(string strWebUrl, string strTitle, string strDescription, uint nLCID, string strWebTemplate, bool bCreateUniqueSubweb, bool bConvertIfThere, Guid appInstanceId);

		SPWeb CreateWeb(string strWebUrl);

		void GetWebsData(out string[] strNames, out string[] strServiceRelUrl, out Guid[] guidWebIds, out int[] nLanguages, out string[] strTitles, out string[] strDescriptions, out string[] strCreationTimes, out string[] strModifiedTimes, out string[] strUserModifiedTimes, out bool[] bUserIsWebAdmins, out int[] nWebTemplates, out short[] nProvisionConfigs, out short[] nMeetingCounts, out int[] nUIVersions, out int[] nFlags, out string[] strMasterUrls, out string[] strCustomMasterUrls, out Guid[] guidAppInstanceIds);

		string GetSubWebTemplateName(int templateID, uint language);
	}

	private ISPWebCollectionProvider m_Provider;

	private Guid[] m_guidWebIds;

	private string[] m_strWebNames;

	private string[] m_strServiceRelUrls;

	private int[] m_nLanguages;

	private string[] m_strTitles;

	private string[] m_strDescriptions;

	private string[] m_strCreationTimes;

	private string[] m_strModifiedTimes;

	private string[] m_strUserModifiedTimes;

	private bool[] m_bUserIsWebAdmins;

	private int[] m_nWebTemplates;

	private short[] m_nProvisionConfigs;

	private short[] m_nMeetingCounts;

	private int[] m_uiVersions;

	private int[] m_flags;

	private string[] m_masterUrls;

	private string[] m_customMasterUrls;

	private Guid[] m_appInstanceIds;

	private bool m_bWebsDataInited;

	private Guid m_guidParentWebId;

	private List<SPWebInfo> m_websInfo;

	public string[] Names
	{
		get
		{
			EnsureWebsData();
			return m_strServiceRelUrls;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public List<SPWebInfo> WebsInfo
	{
		get
		{
			EnsureWebsData();
			if (m_websInfo == null)
			{
				m_websInfo = new List<SPWebInfo>();
				for (int i = 0; i < Count; i++)
				{
					SPWebInfo item = new SPWebInfo(url: (!(m_Provider.ParentServerRelativeUrl == "/")) ? ((m_strServiceRelUrls[i].Length != 0) ? (m_Provider.ParentServerRelativeUrl + "/" + m_strServiceRelUrls[i]) : m_Provider.ParentServerRelativeUrl) : ("/" + m_strServiceRelUrls[i]), title: m_strTitles[i], id: m_guidWebIds[i], language: (uint)m_nLanguages[i], description: (m_strDescriptions == null) ? null : m_strDescriptions[i], templateid: (m_nWebTemplates == null) ? (-1) : m_nWebTemplates[i], configid: (short)((m_nProvisionConfigs == null) ? (-1) : m_nProvisionConfigs[i]), lastmodifiedtime: (m_strModifiedTimes == null) ? null : m_strModifiedTimes[i], uiVersion: (m_uiVersions == null) ? (-1) : m_uiVersions[i], flags: (m_flags == null) ? (-1) : m_flags[i], MasterUrl: (m_masterUrls == null) ? null : m_masterUrls[i], CustomMasterUrl: (m_customMasterUrls == null) ? null : m_customMasterUrls[i], appInstanceId: m_appInstanceIds[i], siteId: m_Provider.SiteId, parentWebId: Guid.Empty, timeCreated: DateTime.MinValue, dayLastAccessed: 0);
					m_websInfo.Add(item);
				}
			}
			return m_websInfo;
		}
	}

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			EnsureWebsData();
			return m_strWebNames.Length;
		}
	}

	public SPWeb this[string name]
	{
		get
		{
			if (m_bWebsDataInited)
			{
				if (name.Length > 0 && name[0] == '/')
				{
					name = SPUtility.ConvertToServiceRelUrl(name, m_Provider.ParentServerRelativeUrl);
				}
				for (int i = 0; i < m_strWebNames.Length; i++)
				{
					if (SPUtility.StsCompareStrings(m_strServiceRelUrls[i], name))
					{
						return GetMinimalWeb(i);
					}
				}
				throw new ArgumentException();
			}
			return m_Provider.OpenWeb(name);
		}
	}

	internal override bool IsDirty => !m_bWebsDataInited;

	public SPWeb this[int i]
	{
		get
		{
			EnsureWebsData();
			if (0 <= i && i < m_strWebNames.Length)
			{
				return GetMinimalWeb(i);
			}
			throw new ArgumentOutOfRangeException();
		}
	}

	public SPWeb this[Guid id]
	{
		get
		{
			EnsureWebsData();
			for (int i = 0; i < m_strWebNames.Length; i++)
			{
				if (id == m_guidWebIds[i])
				{
					return GetMinimalWeb(i);
				}
			}
			throw new ArgumentException();
		}
	}

	internal SPWebCollection(ISPWebCollectionProvider provider, Guid parentWebId)
	{
		m_Provider = provider;
		m_guidParentWebId = parentWebId;
	}

	private void EnsureWebsData()
	{
		if (m_bWebsDataInited)
		{
			return;
		}
		m_Provider.GetWebsData(out m_strWebNames, out m_strServiceRelUrls, out m_guidWebIds, out m_nLanguages, out m_strTitles, out m_strDescriptions, out m_strCreationTimes, out m_strModifiedTimes, out m_strUserModifiedTimes, out m_bUserIsWebAdmins, out m_nWebTemplates, out m_nProvisionConfigs, out m_nMeetingCounts, out m_uiVersions, out m_flags, out m_masterUrls, out m_customMasterUrls, out m_appInstanceIds);
		if (m_masterUrls != null)
		{
			for (int i = 0; i < m_strWebNames.Length; i++)
			{
				if (m_masterUrls[i] != null && m_masterUrls[i].Length == 0)
				{
					m_masterUrls[i] = null;
				}
				if (m_customMasterUrls[i] != null && m_customMasterUrls[i].Length == 0)
				{
					m_customMasterUrls[i] = null;
				}
			}
		}
		m_bWebsDataInited = true;
	}

	internal void SetWebsDataAsDirty()
	{
		m_bWebsDataInited = false;
	}

	private SPWeb GetMinimalWeb(int i)
	{
		SPWeb sPWeb = m_Provider.OpenWeb(m_strServiceRelUrls[i]);
		uint num = (uint)m_nLanguages[i];
		int num2 = ((m_nWebTemplates == null) ? (-1) : m_nWebTemplates[i]);
		string strWebTemplateName = null;
		if (num2 != -1)
		{
			strWebTemplateName = m_Provider.GetSubWebTemplateName(num2, num);
		}
		sPWeb.SetSomeProperties(m_Provider.ParentServerRelativeUrl, m_strWebNames[i], m_strServiceRelUrls[i], m_guidWebIds[i], num, m_strTitles[i], (m_strDescriptions == null) ? null : m_strDescriptions[i], (m_strCreationTimes == null) ? null : m_strCreationTimes[i], (m_strModifiedTimes == null) ? null : m_strModifiedTimes[i], (m_strUserModifiedTimes == null) ? null : m_strUserModifiedTimes[i], (m_bUserIsWebAdmins == null) ? TriState.NA : (m_bUserIsWebAdmins[i] ? TriState.True : TriState.False), num2, strWebTemplateName, (short)((m_nProvisionConfigs == null) ? (-1) : m_nProvisionConfigs[i]), (short)((m_nMeetingCounts == null) ? (-2) : m_nMeetingCounts[i]), m_guidParentWebId, (m_uiVersions == null) ? (-1) : m_uiVersions[i], (m_flags == null) ? (-1) : m_flags[i], (m_masterUrls == null) ? null : m_masterUrls[i], (m_customMasterUrls == null) ? null : m_customMasterUrls[i], (m_appInstanceIds == null) ? ((Guid?)null) : new Guid?(m_appInstanceIds[i]));
		return sPWeb;
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	internal override void Undirty()
	{
		EnsureWebsData();
	}

	public SPWeb Add(string strWebUrl, string strTitle, string strDescription, uint nLCID, string strWebTemplate, bool useUniquePermissions, bool bConvertIfThere)
	{
		return Add(strWebUrl, strTitle, strDescription, nLCID, strWebTemplate, useUniquePermissions, bConvertIfThere, Guid.Empty);
	}

	internal SPWeb Add(string strWebUrl, string strTitle, string strDescription, uint nLCID, string strWebTemplate, bool useUniquePermissions, bool bConvertIfThere, Guid appInstanceId)
	{
		if (strWebTemplate != null && bConvertIfThere)
		{
			throw new ArgumentException(SPResource.GetString("CantSetBothWebTemplateAndConvert"));
		}
		if (strWebTemplate != null && (SPUtility.StsCompareStrings(strWebTemplate, "GLOBAL") || SPUtility.StsStartsWith(strWebTemplate, "GLOBAL#")))
		{
			throw new ArgumentException(SPResource.GetString("WebTemplateShouldNotBeGlobal"));
		}
		if (bConvertIfThere && useUniquePermissions)
		{
			throw new ArgumentException(SPResource.GetString("CantSetBotUniquePermAndConvert"));
		}
		SPWeb result = m_Provider.CreateWeb(strWebUrl, strTitle, strDescription, nLCID, strWebTemplate, useUniquePermissions, bConvertIfThere, appInstanceId);
		SetWebsDataAsDirty();
		return result;
	}

	public SPWeb Add(string strWebUrl, string strTitle, string strDescription, uint nLCID, SPWebTemplate WebTemplate, bool useUniquePermissions, bool bConvertIfThere)
	{
		string strWebTemplate = null;
		if (WebTemplate != null)
		{
			strWebTemplate = WebTemplate.Name;
		}
		return Add(strWebUrl, strTitle, strDescription, nLCID, strWebTemplate, useUniquePermissions, bConvertIfThere);
	}

	internal SPWeb Add(string strFullWebUrl, string strWebUrl, string strTitle, string strDescription, uint nLCID, string strWebTemplate, bool useUniquePermissions, bool bConvertIfThere)
	{
		ValidateWebUrl(new Uri(strFullWebUrl));
		return Add(strWebUrl, strTitle, strDescription, nLCID, strWebTemplate, useUniquePermissions, bConvertIfThere);
	}

	public SPWeb Add(string strWebUrl)
	{
		SPWeb result = m_Provider.CreateWeb(strWebUrl);
		SetWebsDataAsDirty();
		return result;
	}

	[ClientCallableExceptionConstraint(FixedId = "c", ErrorType = typeof(SPException), Condition = "Web creation failed because the specified web site address is already in use.", ErrorCode = -2147024713)]
	[ClientCallableMethod(Name = "Add", ReturnObjectIdentity = true, AddReturnValueToCollection = true, ResourceUsageHints = ResourceUsageHints.LongOperation, ClientMethodEndCodeSnippet = "ret.InitFromCreationInformation({0});")]
	internal SPWeb Add_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPWebCreationInformation parameters)
	{
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		string url = parameters.Url;
		string title = parameters.Title;
		string description = parameters.Description;
		uint num = (uint)parameters.Language;
		if (num == 0)
		{
			num = m_Provider.DefaultLanguage;
		}
		string text = parameters.WebTemplate;
		if (string.IsNullOrEmpty(text))
		{
			text = m_Provider.DefaultWebTemplate;
		}
		bool useUniquePermissions = !parameters.UseSamePermissionsAsParentSite;
		using (new SPMaxSPRequestResourcesScope(50))
		{
			return Add(url, title, description, num, text, useUniquePermissions, bConvertIfThere: false);
		}
	}

	public void Delete(string strWebUrl)
	{
		Delete(strWebUrl, bCheckComplianceFlags: false);
	}

	internal void Delete(string strWebUrl, bool bCheckComplianceFlags)
	{
		m_Provider.OpenWeb(strWebUrl).Delete(forceAppWeb: false, bCheckComplianceFlags);
		SetWebsDataAsDirty();
	}

	internal static void ValidateWebUrl(Uri strFullUrl)
	{
		string text = HttpUtility.UrlDecode(strFullUrl.AbsolutePath);
		if (SPGlobal.ContainReservedWebNames(text, bCreate: true))
		{
			throw new SPException(SPResource.GetString("ContainsReservedName", text));
		}
		if (SPConstants.SitePathMaxLength < text.Length)
		{
			throw new SPException(SPResource.GetString("NameTooLong", text, SPConstants.SitePathMaxLength));
		}
	}

	IEnumerator<SPWeb> IEnumerable<SPWeb>.GetEnumerator()
	{
		return GetTypedEnumerator<SPWeb>();
	}
}
