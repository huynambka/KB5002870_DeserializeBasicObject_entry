using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint.Packaging;

internal sealed class SPIconDeploymentGroup : SPCopyUpgradeAppDeploymentGroup
{
	private const string IconIdKey = "IconId";

	private const string CopyIconIdKey = "CopyIconId";

	protected override ITaskData TaskState
	{
		get
		{
			return taskState;
		}
		set
		{
			SPIconDeploymentGroupTaskData sPIconDeploymentGroupTaskData = value as SPIconDeploymentGroupTaskData;
			taskState = sPIconDeploymentGroupTaskData;
		}
	}

	internal override bool RunUpgradeWhenBytesIdentical => true;

	public SPIconDeploymentGroup()
	{
	}

	internal SPIconDeploymentGroup(IEnumerable<SPAppPart> appParts)
		: base(appParts, new SPIconDeploymentGroupTaskData())
	{
		if (appParts.Count() != 1)
		{
			throw new ArgumentOutOfRangeException("appParts");
		}
	}

	public override int GetEstimatedDurationMinutes()
	{
		return 5;
	}

	private static SPIconAppPart GetIconPartFromPartCollection(IEnumerable<SPAppPart> appParts)
	{
		ULS.SendTraceTag(2109975u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPIconDeploymentGroup: GetIconPartFromPartCollection: Looking for part in collection");
		SPIconAppPart result = null;
		foreach (SPAppPart appPart in appParts)
		{
			if (appPart is SPIconAppPart sPIconAppPart)
			{
				result = sPIconAppPart;
			}
		}
		return result;
	}

	public override TaskSuccess Deploy()
	{
		using (SPAppPackage sPAppPackage = (SPAppPackage)SPPackageFactory.CreatePackage(GetAppPackageStream()))
		{
			SPIconAppPart iconPartFromPartCollection = GetIconPartFromPartCollection(sPAppPackage.AppParts);
			ULS.SendTraceTag(2109976u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPIconDeploymentGroup: Deploy: Adding Icon");
			Guid guid = Guid.NewGuid();
			SetAppInstallationProperty("IconId", guid.ToString());
			AddIcon(guid, iconPartFromPartCollection);
			SetActiveIcon(guid);
		}
		return new BooleanTaskSuccess(s: true);
	}

	private void AddIcon(Guid iconId, SPIconAppPart part)
	{
		IconFormat imageFormat = part.GetImageFormat();
		PushContentDBErrorToContext();
		using (SPSite sPSite = new SPSite(base.SiteId))
		{
			using SPWeb web = sPSite.OpenWeb(base.WebId);
			SPAppInstance appInstance = SPAppCatalog.GetAppInstance(web, base.AppInstanceId);
			SprocWrappers.AddAppRuntimeIcon(TaskContext.Current.Session, base.AppInstanceId, iconId, imageFormat, part.GetStream(), appInstance.App.GetFingerprint(), base.SiteId);
		}
		PopErrorFromContext();
	}

	private void RemoveIcon(Guid iconId)
	{
		PushContentDBErrorToContext();
		SprocWrappers.RemoveAppRuntimeIcon(TaskContext.Current.Session, base.AppInstanceId, iconId, base.SiteId);
		PopErrorFromContext();
	}

	private void SetActiveIcon(Guid iconId)
	{
		PushContentDBErrorToContext();
		SprocWrappers.SetRuntimeIconActive(TaskContext.Current.Session, base.AppInstanceId, iconId, base.SiteId);
		PopErrorFromContext();
	}

	private void ActivateIcon()
	{
		PushContentDBErrorToContext();
		SprocWrappers.ActivateRuntimeIcon(TaskContext.Current.Session, base.AppInstanceId, base.SiteId);
		PopErrorFromContext();
	}

	private void DeleteInactiveIcon()
	{
		PushContentDBErrorToContext();
		SprocWrappers.RemoveInactiveRuntimeIcons(TaskContext.Current.Session, base.AppInstanceId, base.SiteId);
		PopErrorFromContext();
	}

	public override TaskSuccess Rollback()
	{
		string appInstallationProperty = GetAppInstallationProperty("IconId");
		if (appInstallationProperty == null)
		{
			return new BooleanTaskSuccess(s: true);
		}
		Guid iconId = Guid.Parse(appInstallationProperty);
		RemoveIcon(iconId);
		ActivateIcon();
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess SetReadOnly()
	{
		ULS.SendTraceTag(2109977u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPIconDeploymentGroup: SetReadOnly: Doing nothing for SetReadOnly");
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess UnSetReadOnly()
	{
		ULS.SendTraceTag(2109978u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPIconDeploymentGroup: UnSetReadOnly: Doing nothing for UnSetReadOnly");
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess CreateCopy()
	{
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess UpgradeCopy()
	{
		using (SPAppPackage sPAppPackage = (SPAppPackage)SPPackageFactory.CreatePackage(GetAppPackageStream()))
		{
			SPIconAppPart iconPartFromPartCollection = GetIconPartFromPartCollection(sPAppPackage.AppParts);
			ULS.SendTraceTag(2109979u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPIconDeploymentGroup: Deploy: Adding Copy Icon");
			Guid iconId = Guid.NewGuid();
			SetAppInstallationProperty("CopyIconId", iconId.ToString());
			AddIcon(iconId, iconPartFromPartCollection);
		}
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess RollbackCreateOrUpgradeCopy()
	{
		string appInstallationProperty = GetAppInstallationProperty("CopyIconId");
		Guid iconId = Guid.Parse(appInstallationProperty);
		RemoveIcon(iconId);
		SetAppInstallationProperty("CopyIconId", null);
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess Swap()
	{
		string appInstallationProperty = GetAppInstallationProperty("CopyIconId");
		Guid activeIcon = Guid.Parse(appInstallationProperty);
		SetActiveIcon(activeIcon);
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess RollbackSwap()
	{
		string appInstallationProperty = GetAppInstallationProperty("IconId");
		Guid activeIcon = Guid.Parse(appInstallationProperty);
		SetActiveIcon(activeIcon);
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess DeprovisionOriginal()
	{
		string appInstallationProperty = GetAppInstallationProperty("CopyIconId");
		if (appInstallationProperty != null)
		{
			SetAppInstallationProperty("IconId", appInstallationProperty);
			SetAppInstallationProperty("CopyIconId", null);
		}
		DeleteInactiveIcon();
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess Restore()
	{
		ULS.SendTraceTag(2109981u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Restore Started {0}", TaskContext.Current.ToString());
		throw new NotImplementedException();
	}

	public override TaskSuccess RollbackRestore()
	{
		return new BooleanTaskSuccess(s: true);
	}
}
