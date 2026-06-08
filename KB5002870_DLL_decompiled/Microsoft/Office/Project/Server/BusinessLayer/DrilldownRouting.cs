using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class DrilldownRouting : BusinessObject
{
	internal DrilldownRouting(IPlatformContext context)
		: base(context)
	{
	}

	internal ProjectDrillDownInfo GetProjectDrilldownInformation(Guid projectUid, string userPropToClear, int returnLocationId, bool useProjectVisibilityMode)
	{
		_context.Error.SendTraceTag(6333262u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Entering GetProjectDrilldownInformation");
		Workflow workflow = new Workflow(_context);
		ProjectDrillDownInfo projectDrillDownInfo = new ProjectDrillDownInfo();
		bool flag = workflow.GetSecurityWorkerObject().CheckUserProjectPermission(projectUid, PSSecurityCategoryPermission.OpenProject);
		bool flag2 = workflow.GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.ViewProjectView) && workflow.GetSecurityWorkerObject().CheckUserProjectPermission(projectUid, PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter);
		if (!flag && !flag2)
		{
			projectDrillDownInfo.HasPermission = false;
			_context.Error.ClearAllErrors();
			return projectDrillDownInfo;
		}
		projectDrillDownInfo.HasPermission = true;
		int projectType = _context.Dal.Working.Project.GetProjectType(projectUid);
		if (!Workflow.IsProjectTypeValid(projectType))
		{
			_context.Error.AddGeneralErrorTag(6333263u, ULSCat.msoulscat_PS_PWAWorkflow, "GetProjectDrilldownInformation", PSErrorID.WorkflowOnlyProjectsHaveWorkflow);
			projectDrillDownInfo.HasPermission = false;
			return projectDrillDownInfo;
		}
		workflow.GetWorkflowState(projectUid, projectDrillDownInfo);
		if (!string.IsNullOrEmpty(userPropToClear))
		{
			Admin admin = new Admin(_context);
			admin.SetUserProperty(userPropToClear, null, Guid.Empty);
		}
		IReadOnlyDictionary<Guid, RoutingUrl> projectLandingUrls = GetProjectLandingUrls(new Guid[1] { projectUid }, useProjectVisibilityMode, returnLocationId);
		if (!projectLandingUrls.TryGetValue(projectUid, out var value) || value == null)
		{
			_context.Error.SendTraceTag(22045901u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Cannot find a suitable landing page for project {0} ", projectUid);
			return projectDrillDownInfo;
		}
		if (value.UrlType == RoutingUrlType.SiteUrl)
		{
			projectDrillDownInfo.LandingUrl = value.Url;
		}
		else
		{
			string pwaWebServerRelativeUrl = SPSiteUtility.GetPwaWebServerRelativeUrl(_context.Site);
			projectDrillDownInfo.LandingUrl = SPUrlUtility.CombineUrl(pwaWebServerRelativeUrl, value.Url);
		}
		_context.Error.SendTraceTag(6333264u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "Exiting GetProjectDrilldownInformation");
		return projectDrillDownInfo;
	}

	internal IReadOnlyDictionary<Guid, RoutingUrl> GetProjectLandingUrls(IEnumerable<Guid> projectUids, bool useProjectVisibilityMode)
	{
		return GetProjectLandingUrls(projectUids, useProjectVisibilityMode, 0);
	}

	internal IReadOnlyDictionary<Guid, RoutingUrl> GetProjectLandingUrls(IEnumerable<Guid> projectUids, bool useProjectVisibilityMode, int returnLocationId)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("DrilldownRouting.GetProjectLandingUrls");
		try
		{
			Dictionary<Guid, RoutingUrl> dictionary = projectUids.ToDictionary((Guid projUid) => projUid, (Guid projUid) => (RoutingUrl)null);
			if (dictionary.Count == 0)
			{
				return dictionary;
			}
			ProjectRoutingDataSet routingInfo = ((!ProjectResPubIndexAddDatabaseUpgrade.IsInstalled(_context.Dal) || !ProjectResDraftIndexAddDatabaseUpgrade.IsInstalled(_context.Dal) || KillSwitch.PDPRoutingNoLockKillSwitch_IsActivated) ? _context.Dal.Operational.Workflow.GetProjectRoutingInfo_Obsolete(_context.ResId, projectUids.ToSet()) : _context.Dal.Operational.Workflow.GetProjectRoutingInfo2(_context.ResId, projectUids.ToSet()));
			Dictionary<Guid, string> pDPUrls = GetPDPUrls(routingInfo);
			PopulateLandingPages(routingInfo, pDPUrls, useProjectVisibilityMode, returnLocationId, dictionary);
			return dictionary;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal void PopulateLandingPages(ProjectRoutingDataSet routingInfo, Dictionary<Guid, string> pdpUrls, bool useProjectVisibilityMode, int returnLocationId, Dictionary<Guid, RoutingUrl> landingPages)
	{
		Dictionary<Guid, Dictionary<PDPCandidateType, Guid>> dictionary = BuildCandidateDictionary(routingInfo, pdpUrls);
		foreach (ProjectRoutingDataSet.ProjectInfoRow item in from row in routingInfo.ProjectInfo.OfType<ProjectRoutingDataSet.ProjectInfoRow>()
			where Workflow.IsProjectTypeValid(row.ProjType)
			select row)
		{
			if (item.IsVisibilityProject && useProjectVisibilityMode && !item.IsSubwebNameNull())
			{
				landingPages[item.ProjUid] = RoutingUrl.NewSiteUrl(SPUrlUtility.CombineUrl("/", item.SubwebName));
				continue;
			}
			Dictionary<PDPCandidateType, Guid> value = null;
			if (!dictionary.TryGetValue(item.ProjUid, out value))
			{
				_context.Error.SendTraceTag(6624731u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Failed to build pdp candidate list for project {0}.", item.ProjUid);
				landingPages[item.ProjUid] = null;
				continue;
			}
			Guid bestCandidate = GetBestCandidate(value);
			if (bestCandidate != Guid.Empty && pdpUrls.ContainsKey(bestCandidate))
			{
				string text = string.Format(CultureInfo.InvariantCulture, "{0}?ProjUid={1}{2}", new object[3]
				{
					SPHttpUtility.UrlPathEncode(pdpUrls[bestCandidate], true),
					item.ProjUid,
					(returnLocationId >= 0) ? ("&ret=" + returnLocationId) : string.Empty
				});
				landingPages[item.ProjUid] = RoutingUrl.NewWebUrl(SPUrlUtility.CombineUrl("/", text));
			}
			else
			{
				_context.Error.SendTraceTag(6561825u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Failed to populate landing page for project {0}. Selected pdp {1}.", item.ProjUid, bestCandidate);
				landingPages[item.ProjUid] = null;
			}
		}
	}

	private static Dictionary<Guid, Dictionary<PDPCandidateType, Guid>> BuildCandidateDictionary(ProjectRoutingDataSet routingInfo, Dictionary<Guid, string> pdpUrls)
	{
		Dictionary<Guid, Guid> dictionary = routingInfo.ProjectInfo.OfType<ProjectRoutingDataSet.ProjectInfoRow>().ToDictionary((ProjectRoutingDataSet.ProjectInfoRow row) => row.ProjUid, (ProjectRoutingDataSet.ProjectInfoRow row) => (!row.IsLastVisitedPdpUidNull()) ? row.LastVisitedPdpUid : Guid.Empty);
		Dictionary<Guid, Dictionary<PDPCandidateType, Guid>> dictionary2 = new Dictionary<Guid, Dictionary<PDPCandidateType, Guid>>();
		foreach (ProjectRoutingDataSet.ProjPDPInfoRow item in routingInfo.ProjPDPInfo)
		{
			if (pdpUrls.ContainsKey(item.PdpUid))
			{
				if (!dictionary2.ContainsKey(item.ProjUid))
				{
					dictionary2[item.ProjUid] = new Dictionary<PDPCandidateType, Guid>();
				}
				if (!dictionary2[item.ProjUid].ContainsKey(PDPCandidateType.FirstVisiblePDP))
				{
					dictionary2[item.ProjUid][PDPCandidateType.FirstVisiblePDP] = item.PdpUid;
				}
				if (item.IsCurrentStatusPdp)
				{
					dictionary2[item.ProjUid][PDPCandidateType.PDPForWorkflowStageStatus] = item.PdpUid;
				}
				Guid value = Guid.Empty;
				if (dictionary.TryGetValue(item.ProjUid, out value) && item.PdpUid == value)
				{
					dictionary2[item.ProjUid][PDPCandidateType.LastPDPPageOfUser] = item.PdpUid;
				}
			}
		}
		return dictionary2;
	}

	internal Dictionary<Guid, string> GetPDPUrls(ProjectRoutingDataSet routingInfo)
	{
		return GetPDPUrlsAndDisplayNames(routingInfo).ToDictionary((WorkflowDalBase.PdpInfoUdtRecord item) => item.PdpUid, (WorkflowDalBase.PdpInfoUdtRecord item) => item.PdpUrl);
	}

	internal WorkflowDalBase.PdpInfoUdtRecord[] GetPDPUrlsAndDisplayNames(ProjectRoutingDataSet routingInfo)
	{
		WorkflowDalBase.PdpInfoUdtRecord[] array = (from row in routingInfo.PDPCachedUrls.OfType<ProjectRoutingDataSet.PDPCachedUrlsRow>()
			select new WorkflowDalBase.PdpInfoUdtRecord
			{
				PdpUid = row.PdpUid,
				PdpUrl = row.PdpUrl,
				PdpDisplayName = (row.IsPdpDisplayNameNull() ? null : row.PdpDisplayName)
			}).ToArray();
		if (routingInfo.ProjectInfo.OfType<ProjectRoutingDataSet.ProjectInfoRow>().Any((ProjectRoutingDataSet.ProjectInfoRow row) => Workflow.IsProjectTypeValid(row.ProjType)))
		{
			IEnumerable<Guid> source = from row in routingInfo.ProjPDPInfo.OfType<ProjectRoutingDataSet.ProjPDPInfoRow>()
				select row.PdpUid;
			HashSet<Guid> pdpItemUidsWithUrls = (from item in array
				where !string.IsNullOrEmpty(item.PdpUrl)
				select item.PdpUid).ToSet();
			if (array.Any((WorkflowDalBase.PdpInfoUdtRecord item) => string.IsNullOrEmpty(item.PdpDisplayName)) || source.Any((Guid pdpUid) => !pdpItemUidsWithUrls.Contains(pdpUid)))
			{
				_context.Error.SendTraceTag(6333265u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Failed to fetch needed PDP urls from project routing data set. Fetching urls from SharePoint OM.");
				array = GetPDPUrlsFromSharePoint();
				pdpItemUidsWithUrls = (from item in array
					where !string.IsNullOrEmpty(item.PdpUrl)
					select item.PdpUid).ToSet();
				if (source.Any((Guid pdpUid) => !pdpItemUidsWithUrls.Contains(pdpUid)))
				{
					_context.Error.SendTraceTag(6561826u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Failed to fetch needed PDP urls from SharePoint.");
				}
				_context.Dal.Operational.Workflow.UpdatePDPInfos(array);
			}
		}
		return array;
	}

	internal static PDPCandidateType[] GetPDPCandidateTypesInPriorityOrder()
	{
		return new PDPCandidateType[3]
		{
			PDPCandidateType.LastPDPPageOfUser,
			PDPCandidateType.PDPForWorkflowStageStatus,
			PDPCandidateType.FirstVisiblePDP
		};
	}

	private static Guid GetBestCandidate(Dictionary<PDPCandidateType, Guid> candidates)
	{
		PDPCandidateType[] pDPCandidateTypesInPriorityOrder = GetPDPCandidateTypesInPriorityOrder();
		PDPCandidateType[] array = pDPCandidateTypesInPriorityOrder;
		foreach (PDPCandidateType key in array)
		{
			if (candidates.ContainsKey(key))
			{
				return candidates[key];
			}
		}
		return Guid.Empty;
	}

	private WorkflowDalBase.PdpInfoUdtRecord[] GetPDPUrlsFromSharePoint()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("DrilldownRouting.GetPDPUrlsFromSharePoint");
		try
		{
			SPSite val2 = new SPSite(_context.Site.ID, _context.UrlZone, SPUserToken.SystemAccount);
			try
			{
				SPList pDPListObject = PDPUtility.GetPDPListObject(val2);
				if (pDPListObject != null)
				{
					return (from item in ((IEnumerable)pDPListObject.Items).OfType<SPListItem>()
						select new WorkflowDalBase.PdpInfoUdtRecord
						{
							PdpUid = item.UniqueId,
							PdpUrl = item.Url,
							PdpDisplayName = PDPSharePointItem.GetDisplayName(item)
						}).ToArray();
				}
				return new WorkflowDalBase.PdpInfoUdtRecord[0];
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal void UpdatePDPInfo(Guid pdpUid, string pdpUrl, string pdpDisplayName)
	{
		_context.Dal.Operational.Workflow.UpdatePDPInfo(pdpUid, pdpUrl, pdpDisplayName);
	}
}
