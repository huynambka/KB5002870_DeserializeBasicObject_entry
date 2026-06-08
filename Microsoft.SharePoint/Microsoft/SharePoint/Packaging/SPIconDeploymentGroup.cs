using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D9B RID: 7579
	internal sealed class SPIconDeploymentGroup : SPCopyUpgradeAppDeploymentGroup
	{
		// Token: 0x06012B92 RID: 76690 RVA: 0x0072B6EE File Offset: 0x007298EE
		public SPIconDeploymentGroup()
		{
		}

		// Token: 0x06012B93 RID: 76691 RVA: 0x0072B6F6 File Offset: 0x007298F6
		internal SPIconDeploymentGroup(IEnumerable<SPAppPart> appParts)
			: base(appParts, new SPIconDeploymentGroupTaskData())
		{
			if (appParts.Count<SPAppPart>() != 1)
			{
				throw new ArgumentOutOfRangeException("appParts");
			}
		}

		// Token: 0x06012B94 RID: 76692 RVA: 0x0072B718 File Offset: 0x00729918
		public override int GetEstimatedDurationMinutes()
		{
			return 5;
		}

		// Token: 0x06012B95 RID: 76693 RVA: 0x0072B71C File Offset: 0x0072991C
		private static SPIconAppPart GetIconPartFromPartCollection(IEnumerable<SPAppPart> appParts)
		{
			ULS.SendTraceTag(2109975U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPIconDeploymentGroup: GetIconPartFromPartCollection: Looking for part in collection");
			SPIconAppPart spiconAppPart = null;
			foreach (SPAppPart spappPart in appParts)
			{
				SPIconAppPart spiconAppPart2 = spappPart as SPIconAppPart;
				if (spiconAppPart2 != null)
				{
					spiconAppPart = spiconAppPart2;
				}
			}
			return spiconAppPart;
		}

		// Token: 0x06012B96 RID: 76694 RVA: 0x0072B784 File Offset: 0x00729984
		public override TaskSuccess Deploy()
		{
			using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(base.GetAppPackageStream()))
			{
				SPIconAppPart iconPartFromPartCollection = SPIconDeploymentGroup.GetIconPartFromPartCollection(spappPackage.AppParts);
				ULS.SendTraceTag(2109976U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPIconDeploymentGroup: Deploy: Adding Icon");
				Guid guid = Guid.NewGuid();
				base.SetAppInstallationProperty("IconId", guid.ToString());
				this.AddIcon(guid, iconPartFromPartCollection);
				this.SetActiveIcon(guid);
			}
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012B97 RID: 76695 RVA: 0x0072B814 File Offset: 0x00729A14
		private void AddIcon(Guid iconId, SPIconAppPart part)
		{
			IconFormat imageFormat = part.GetImageFormat();
			base.PushContentDBErrorToContext();
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				using (SPWeb spweb = spsite.OpenWeb(base.WebId))
				{
					SPAppInstance appInstance = SPAppCatalog.GetAppInstance(spweb, base.AppInstanceId);
					SprocWrappers.AddAppRuntimeIcon(TaskContext.Current.Session, base.AppInstanceId, iconId, imageFormat, part.GetStream(), appInstance.App.GetFingerprint(), base.SiteId);
				}
			}
			base.PopErrorFromContext();
		}

		// Token: 0x06012B98 RID: 76696 RVA: 0x0072B8BC File Offset: 0x00729ABC
		private void RemoveIcon(Guid iconId)
		{
			base.PushContentDBErrorToContext();
			SprocWrappers.RemoveAppRuntimeIcon(TaskContext.Current.Session, base.AppInstanceId, iconId, base.SiteId);
			base.PopErrorFromContext();
		}

		// Token: 0x06012B99 RID: 76697 RVA: 0x0072B8E6 File Offset: 0x00729AE6
		private void SetActiveIcon(Guid iconId)
		{
			base.PushContentDBErrorToContext();
			SprocWrappers.SetRuntimeIconActive(TaskContext.Current.Session, base.AppInstanceId, iconId, base.SiteId);
			base.PopErrorFromContext();
		}

		// Token: 0x06012B9A RID: 76698 RVA: 0x0072B910 File Offset: 0x00729B10
		private void ActivateIcon()
		{
			base.PushContentDBErrorToContext();
			SprocWrappers.ActivateRuntimeIcon(TaskContext.Current.Session, base.AppInstanceId, base.SiteId);
			base.PopErrorFromContext();
		}

		// Token: 0x06012B9B RID: 76699 RVA: 0x0072B939 File Offset: 0x00729B39
		private void DeleteInactiveIcon()
		{
			base.PushContentDBErrorToContext();
			SprocWrappers.RemoveInactiveRuntimeIcons(TaskContext.Current.Session, base.AppInstanceId, base.SiteId);
			base.PopErrorFromContext();
		}

		// Token: 0x06012B9C RID: 76700 RVA: 0x0072B964 File Offset: 0x00729B64
		public override TaskSuccess Rollback()
		{
			string appInstallationProperty = base.GetAppInstallationProperty("IconId");
			if (appInstallationProperty == null)
			{
				return new BooleanTaskSuccess(true);
			}
			Guid guid = Guid.Parse(appInstallationProperty);
			this.RemoveIcon(guid);
			this.ActivateIcon();
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012B9D RID: 76701 RVA: 0x0072B9A1 File Offset: 0x00729BA1
		public override TaskSuccess SetReadOnly()
		{
			ULS.SendTraceTag(2109977U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPIconDeploymentGroup: SetReadOnly: Doing nothing for SetReadOnly");
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012B9E RID: 76702 RVA: 0x0072B9BF File Offset: 0x00729BBF
		public override TaskSuccess UnSetReadOnly()
		{
			ULS.SendTraceTag(2109978U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPIconDeploymentGroup: UnSetReadOnly: Doing nothing for UnSetReadOnly");
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012B9F RID: 76703 RVA: 0x0072B9DD File Offset: 0x00729BDD
		public override TaskSuccess CreateCopy()
		{
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012BA0 RID: 76704 RVA: 0x0072B9E8 File Offset: 0x00729BE8
		public override TaskSuccess UpgradeCopy()
		{
			using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(base.GetAppPackageStream()))
			{
				SPIconAppPart iconPartFromPartCollection = SPIconDeploymentGroup.GetIconPartFromPartCollection(spappPackage.AppParts);
				ULS.SendTraceTag(2109979U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPIconDeploymentGroup: Deploy: Adding Copy Icon");
				Guid guid = Guid.NewGuid();
				base.SetAppInstallationProperty("CopyIconId", guid.ToString());
				this.AddIcon(guid, iconPartFromPartCollection);
			}
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012BA1 RID: 76705 RVA: 0x0072BA70 File Offset: 0x00729C70
		public override TaskSuccess RollbackCreateOrUpgradeCopy()
		{
			string appInstallationProperty = base.GetAppInstallationProperty("CopyIconId");
			Guid guid = Guid.Parse(appInstallationProperty);
			this.RemoveIcon(guid);
			base.SetAppInstallationProperty("CopyIconId", null);
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012BA2 RID: 76706 RVA: 0x0072BAAC File Offset: 0x00729CAC
		public override TaskSuccess Swap()
		{
			string appInstallationProperty = base.GetAppInstallationProperty("CopyIconId");
			Guid guid = Guid.Parse(appInstallationProperty);
			this.SetActiveIcon(guid);
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012BA3 RID: 76707 RVA: 0x0072BADC File Offset: 0x00729CDC
		public override TaskSuccess RollbackSwap()
		{
			string appInstallationProperty = base.GetAppInstallationProperty("IconId");
			Guid guid = Guid.Parse(appInstallationProperty);
			this.SetActiveIcon(guid);
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012BA4 RID: 76708 RVA: 0x0072BB0C File Offset: 0x00729D0C
		public override TaskSuccess DeprovisionOriginal()
		{
			string appInstallationProperty = base.GetAppInstallationProperty("CopyIconId");
			if (appInstallationProperty != null)
			{
				base.SetAppInstallationProperty("IconId", appInstallationProperty);
				base.SetAppInstallationProperty("CopyIconId", null);
			}
			this.DeleteInactiveIcon();
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x17005ABE RID: 23230
		// (get) Token: 0x06012BA5 RID: 76709 RVA: 0x0072BB4C File Offset: 0x00729D4C
		// (set) Token: 0x06012BA6 RID: 76710 RVA: 0x0072BB54 File Offset: 0x00729D54
		protected override ITaskData TaskState
		{
			get
			{
				return this.taskState;
			}
			set
			{
				SPIconDeploymentGroupTaskData spiconDeploymentGroupTaskData = value as SPIconDeploymentGroupTaskData;
				this.taskState = spiconDeploymentGroupTaskData;
			}
		}

		// Token: 0x06012BA7 RID: 76711 RVA: 0x0072BB70 File Offset: 0x00729D70
		public override TaskSuccess Restore()
		{
			ULS.SendTraceTag(2109981U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Restore Started {0}", new object[] { TaskContext.Current.ToString() });
			throw new NotImplementedException();
		}

		// Token: 0x06012BA8 RID: 76712 RVA: 0x0072BBAD File Offset: 0x00729DAD
		public override TaskSuccess RollbackRestore()
		{
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x17005ABF RID: 23231
		// (get) Token: 0x06012BA9 RID: 76713 RVA: 0x0072BBB5 File Offset: 0x00729DB5
		internal override bool RunUpgradeWhenBytesIdentical
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0400C558 RID: 50520
		private const string IconIdKey = "IconId";

		// Token: 0x0400C559 RID: 50521
		private const string CopyIconIdKey = "CopyIconId";
	}
}
