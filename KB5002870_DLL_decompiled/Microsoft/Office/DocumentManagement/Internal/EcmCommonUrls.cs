using System;
using System.IO;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.DocumentManagement.Internal;

internal static class EcmCommonUrls
{
	public enum Id
	{
		DocumentsLib,
		DocumentsLibQuickLaunch,
		DropOffZone,
		RoutingRules,
		EmailRouting,
		HoldReports,
		HoldsList,
		TasksList,
		TasksListQuickLaunch,
		UploadExPageUrl,
		RecordsLib,
		ReportTemplatesLib,
		ReportMetadata,
		EDiscoverySourcesList,
		EDiscoverySourceGroupsList,
		EDiscoverySourceInstancesList,
		EDiscoveryCustodiansList,
		EDiscoverySavedSearchesList,
		EDiscoveryExportsList,
		EDiscoveryRootWebHoldList,
		DlpQueryMainPage,
		PreservationList,
		PolicyAssociationList,
		PolicyBindingList,
		PolicyDefinitionList,
		PolicyRuleList,
		DarTaskList,
		PolicyEventList,
		ProjectPolicyItemList,
		ReviewItemsList,
		Count
	}

	private static Guid s_guidUseSPResourcePath = new Guid("{502F5ACE-831B-4108-BA2E-A5C811E0A088}");

	private static readonly string[] s_rgstrUrls = new string[30]
	{
		"$Resources:dlccore,DocumentsFolder;", "$Resources:dlccore,DocumentsFolder;/Forms/AllItems.aspx", "$Resources:dlccore,DropOffZone_ListFolder;", "$Resources:dlccore,RoutingRuleList_ListFolder;", "$Resources:core,lists_Folder;/$Resources:dlccore,EmailRouting_EmailListFolder;", "$Resources:dlccore,HoldReportsListFolder;", "$Resources:core,lists_Folder;/$Resources:dlccore,HoldsListFolder;", "$Resources:core,lists_Folder;/$Resources:core,tasks_Folder;", "$Resources:core,lists_Folder;/$Resources:core,tasks_Folder;/AllItems.aspx", "UploadEx.aspx",
		"$Resources:dlccore,RecordsLib_ListFolder;", "$Resources:dlccore,Reporting_TemplateListFolder;", "$Resources:core,lists_Folder;/$Resources:dlccore,Reporting_MetadataListFolder;", "$Resources:core,lists_Folder;/$Resources:dlccore,SourcesListUrl;", "$Resources:core,lists_Folder;/$Resources:dlccore,SourceGroupsListUrl;", "$Resources:core,lists_Folder;/$Resources:dlccore,SourceInstancesListUrl;", "$Resources:core,lists_Folder;/$Resources:dlccore,CustodiansListUrl;", "$Resources:core,lists_Folder;/$Resources:dlccore,SavedSearchesListUrl;", "$Resources:core,lists_Folder;/$Resources:dlccore,ExportsListUrl;", "$Resources:dlccore,RootWebHoldListUrl;",
		"DlpSearchExport.aspx", "$Resources:dlccore,PreservationListUrl;", "$Resources:core,lists_Folder;/$Resources:dlccore,IPPolicyAssociationListUrl;", "$Resources:core,lists_Folder;/$Resources:dlccore,IPPolicyBindingListUrl;", "$Resources:core,lists_Folder;/$Resources:dlccore,IPPolicyDefinitionListUrl;", "$Resources:core,lists_Folder;/$Resources:dlccore,IPPolicyRuleListUrl;", "$Resources:core,lists_Folder;/$Resources:dlccore,IPDarTaskListUrl;", "$Resources:core,lists_Folder;/$Resources:dlccore,IPPolicyEventListUrl;", "$Resources:dlccore,ProjectPolicyItemListUrl;", "ReviewItems"
	};

	internal static string GetUrlRaw(Id id)
	{
		return s_rgstrUrls[(int)id];
	}

	[PoundPercentUnsafe("Use GetUrl(SPWeb web, Id id) instead", "668f6607-4c56-4fbf-918e-2fe4a3e6f6f2")]
	public static string GetUrl(SPWeb web, Id id)
	{
		return GetPath(web, id).DecodedUrl;
	}

	public static SPResourcePath GetPath(SPWeb web, Id id)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		string localizedString = SPUtility.GetLocalizedString(GetUrlRaw(id), (string)null, web.Language);
		return SPResourcePath.FromDecodedUrl(localizedString);
	}

	internal static string GetLayoutsUrl(SPWeb web, Id id)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		return "/" + SPUtility.GetLayoutsFolder(web) + "/" + GetUrlRaw(id);
	}

	[PoundPercentUnsafe("Use GetServerRelativePath(SPWeb web, Id id) instead", "79aaf32f-66bd-4f33-a8ee-19af5c9fbe62")]
	public static string GetServerRelativeUrl(SPWeb web, Id id)
	{
		return GetServerRelativePath(web, id).DecodedUrl;
	}

	public static SPResourcePath GetServerRelativePath(SPWeb web, Id id)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		return SPUrlUtility.CombineUrl(web.ServerRelativePath, GetPath(web, id));
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "79aaf32f-66bd-4f33-a8ee-19af5c9fbe62", "9ce3745c-a049-4e2f-86ca-14ed4cfedc03" })]
	public static SPList GetList(SPWeb web, Id id)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "EcmCommonUrls.GetServerRelativePathKillSwitchId"))
		{
			SPResourcePath serverRelativePath = GetServerRelativePath(web, id);
			return web.GetList(serverRelativePath);
		}
		string serverRelativeUrl = GetServerRelativeUrl(web, id);
		return web.GetList(serverRelativeUrl);
	}

	public static bool TryGetList(SPWeb web, Id id, out SPList list)
	{
		list = null;
		try
		{
			list = GetList(web, id);
			return list != null;
		}
		catch
		{
		}
		return false;
	}

	public static bool DoesListExist(SPWeb web, Id id)
	{
		try
		{
			return GetList(web, id) != null;
		}
		catch (FileNotFoundException)
		{
		}
		return false;
	}
}
