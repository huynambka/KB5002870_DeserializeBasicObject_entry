using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Vroom.Application.Logging;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Helpers;

namespace Microsoft.Vroom.Wrappers;

[ServiceImplementation(typeof(ISPSite))]
internal class SPSiteWrapper : SPWrapperBase<SPSite>, ISPSite, IDisposable
{
	private readonly ISelma selma;

	private readonly ITracer tracer;

	private ISPList elevationList;

	private SPSite elevatedSite;

	public Guid GroupId => Get<Guid>(null, "GroupId");

	public string HostName => Get<string>(null, "HostName");

	public Guid Id => Get((SPSite site) => site.ID, "Id");

	public string Name => Get((SPSite s) => (!string.IsNullOrEmpty(SiteSubscriptionName)) ? ("OneDrive - " + SiteSubscriptionName) : "OneDrive", "Name");

	public ISPUser Owner => GetWrapperExpensive<ISPUser, SPUser>((SPSite site) => GetWithElevation(site, (SPSite s) => s.Owner, "Owner"), null, 2, "Owner");

	public ISPResourcePath Path => GetWrapper<ISPResourcePath, SPResourcePath>(null, null, "Path");

	public SPQuota Quota => GetExpensive((SPSite site) => GetWithElevation(site, (SPSite s) => s.Quota, "Quota"), 1, "Quota");

	public ISPWeb RootWeb => GetWrapperExpensive<ISPWeb, SPWeb>(null, null, 1, "RootWeb");

	public ISPSiteSubscription SiteSubscription => GetWrapper<ISPSiteSubscription, SPSiteSubscription>(null, null, "SiteSubscription");

	public string SiteSubscriptionName => Get<string>(null, "SiteSubscriptionName");

	public string Url => Get((SPSite site) => site.Url, "Url");

	public UsageInfo Usage => GetExpensive((SPSite site) => GetWithElevation(site, (SPSite s) => s.Usage, "Usage"), 5, "Usage");

	public ISPWebApplication WebApplication => GetWrapper<ISPWebApplication, SPWebApplication>(null, null, "WebApplication");

	public SPSiteWrapper(SPSite underlying, ISelma selma, ITracer tracer)
		: base(underlying, selma)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)selma, "selma");
		ObjectExtensions.ThrowIfArgumentNull((object)tracer, "tracer");
		this.selma = selma;
		this.tracer = tracer;
	}

	public void Dispose()
	{
		base.Underlying.Dispose();
		if (elevatedSite != null)
		{
			elevatedSite.Dispose();
		}
	}

	public IList<SPCopyMigrationInfo> CreateCopyJobs(Uri[] exportObjectUris, Uri destinationUri, SPCopyMigrationOptions options)
	{
		return base.Underlying.CreateCopyJobs(exportObjectUris, destinationUri, options);
	}

	public bool DeleteMigrationJob(Guid id)
	{
		return base.Underlying.DeleteMigrationJob(id);
	}

	public SPCopyJobProgress GetCopyJobProgress(SPCopyMigrationInfo copyJobInfo)
	{
		return base.Underlying.GetCopyJobProgress(copyJobInfo, true);
	}

	public void GetRecycleBinStatistics(out int itemCount, out long size)
	{
		int innerItemCount = 0;
		long innerSize = 0L;
		EvaluateWithElevation(base.Underlying, delegate(SPSite site)
		{
			site.GetRecycleBinStatistics(ref innerItemCount, ref innerSize);
		}, "GetRecycleBinStatistics");
		itemCount = innerItemCount;
		size = innerSize;
	}

	public ISPWeb OpenWeb(string name)
	{
		tracer.Report("SPSiteWrapper:: Opening web").ID(TaggingUtilities.ReserveTag(36475527u));
		ISPWeb iSPWeb = selma.Get<ISPWeb>(name, (object)new
		{
			underlying = Selma.F<SPWeb>((Func<SPWeb>)(() => base.Underlying.OpenWeb()))
		});
		iSPWeb.Site = this;
		return iSPWeb;
	}

	public ISPWeb OpenWeb(Guid webId, string name)
	{
		tracer.Report("SPSiteWrapper:: Opening web").ID(TaggingUtilities.ReserveTag(36282565u));
		ISPWeb iSPWeb = selma.Get<ISPWeb>(name, (object)new
		{
			underlying = Selma.F<SPWeb>((Func<SPWeb>)(() => (!(webId == VroomSPConstants.RootWebId)) ? base.Underlying.OpenWeb(webId) : base.Underlying.OpenWeb()))
		});
		iSPWeb.Site = this;
		return iSPWeb;
	}

	public void SetListForElevationCheck(ISPList list)
	{
		elevationList = list;
	}

	private T GetWithElevation<T>(SPSite site, Func<SPSite, T> getter, [CallerMemberName] string caller = null)
	{
		T t = default(T);
		EvaluateWithElevation(site, delegate(SPSite s)
		{
			t = getter(s);
		}, caller);
		return t;
	}

	private void EvaluateWithElevation(SPSite site, Action<SPSite> action, [CallerMemberName] string caller = null)
	{
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected O, but got Unknown
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		CodeToRunElevated val = null;
		bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
		SPSecurity.CatchAccessDeniedException = false;
		try
		{
			action(site);
		}
		catch (UnauthorizedAccessException arg)
		{
			if (SPAppRequestContext.PeekCurrent() == null)
			{
				tracer.Error($"Drive.{caller} access from user denied: {arg}").ID(TaggingUtilities.ReserveTag(24971224u));
				return;
			}
			ISPList iSPList = elevationList ?? selma.Get<ISPList>((object)new
			{
				underlying = Selma.F<SPList>((Func<SPList>)(() => site.RootWeb.DefaultDocumentLibrary()))
			});
			if (SPAppRequestContext.Current.IsVroomScopeAppOnlyRequest() && iSPList.DoesUserHavePermissions((SPBasePermissions)1))
			{
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						EvaluateWithinElevation(site.ID, action, caller, "apponly");
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
				return;
			}
			if (selma.Get<IFeatureHelper>().IsKilled(VroomSPConstants.KillSwitches.AuthZChecksKillSwitch, "05/29/2018", "AuthZChecksKillSwitch") || iSPList.DoesUserHavePermissions((SPBasePermissions)1))
			{
				using (SPSecurity.CreateAppPrincipalSuppressionScope())
				{
					elevatedSite = (SPSite)(((object)elevatedSite) ?? ((object)new SPSite(site.ID, site.UserToken)));
					EvaluateWithinElevation(site.ID, action, caller, "app");
					return;
				}
			}
			tracer.Error($"Drive.{caller} access denied. Exception : {arg}").ID(TaggingUtilities.ReserveTag(37524891u));
		}
		finally
		{
			SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
		}
	}

	private void EvaluateWithinElevation(Guid siteId, Action<SPSite> action, string caller, string callType)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		elevatedSite = (SPSite)(((object)elevatedSite) ?? ((object)new SPSite(siteId)));
		try
		{
			action(elevatedSite);
		}
		catch (UnauthorizedAccessException arg)
		{
			tracer.Error($"Drive.{caller} access from {callType} call denied: {arg}").ID(TaggingUtilities.ReserveTag(24971225u));
		}
	}
}
