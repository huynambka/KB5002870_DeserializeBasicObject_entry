using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020013E2 RID: 5090
	[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty, ExcludeInterface = typeof(IEnumerator))]
	[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty, ExcludeInterface = typeof(IEnumerator<SPFeature>))]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class SPFeatureQueryResultCollection : IEnumerator<SPFeature>, IDisposable, IEnumerator, IEnumerable<SPFeature>, IEnumerable
	{
		// Token: 0x0600CB5C RID: 52060 RVA: 0x0051790C File Offset: 0x00515B0C
		internal SPFeatureQueryResultCollection(IEnumerator<SPFeature> enumerator)
		{
			if (enumerator == null)
			{
				throw new ArgumentNullException("enumerator");
			}
			this.m_enumerator = enumerator;
		}

		// Token: 0x0600CB5D RID: 52061 RVA: 0x00517929 File Offset: 0x00515B29
		public IEnumerator<SPFeature> GetEnumerator()
		{
			return this;
		}

		// Token: 0x0600CB5E RID: 52062 RVA: 0x0051792C File Offset: 0x00515B2C
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this;
		}

		// Token: 0x17003D68 RID: 15720
		// (get) Token: 0x0600CB5F RID: 52063 RVA: 0x00517930 File Offset: 0x00515B30
		SPFeature IEnumerator<SPFeature>.Current
		{
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty)]
			get
			{
				SPFeature spfeature = (SPFeature)this.m_enumerator.Current;
				if (spfeature != null)
				{
					spfeature.ParentQueryResultCollection = this;
					this.UpdateVersionIfAlreadyUpgraded(spfeature);
				}
				return spfeature;
			}
		}

		// Token: 0x17003D69 RID: 15721
		// (get) Token: 0x0600CB60 RID: 52064 RVA: 0x00517960 File Offset: 0x00515B60
		object IEnumerator.Current
		{
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty)]
			get
			{
				SPFeature spfeature = (SPFeature)this.m_enumerator.Current;
				if (spfeature != null)
				{
					try
					{
						spfeature.ParentQueryResultCollection = this;
						this.UpdateVersionIfAlreadyUpgraded(spfeature);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(963014264U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "Error flagging already upgraded {0} {1} as upgraded, exception thrown: {2}", new object[]
						{
							spfeature.Definition.NameAndIdString,
							spfeature.ScopeAndLocationString,
							ex.ToString()
						});
					}
				}
				return spfeature;
			}
		}

		// Token: 0x0600CB61 RID: 52065 RVA: 0x005179E4 File Offset: 0x00515BE4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty)]
		bool IEnumerator.MoveNext()
		{
			bool flag = false;
			for (int i = 0; i < 1000; i++)
			{
				try
				{
					flag = this.m_enumerator.MoveNext();
					break;
				}
				catch (Exception ex)
				{
					if (this.MoveNextException == null)
					{
						throw;
					}
					this.OnMoveNextException(new SPExceptionEventArgs(ex));
				}
			}
			return flag;
		}

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x0600CB62 RID: 52066 RVA: 0x00517A40 File Offset: 0x00515C40
		// (remove) Token: 0x0600CB63 RID: 52067 RVA: 0x00517A78 File Offset: 0x00515C78
		internal event EventHandler<SPExceptionEventArgs> MoveNextException;

		// Token: 0x0600CB64 RID: 52068 RVA: 0x00517AB0 File Offset: 0x00515CB0
		internal void OnMoveNextException(SPExceptionEventArgs eventArgs)
		{
			EventHandler<SPExceptionEventArgs> moveNextException = this.MoveNextException;
			if (moveNextException != null)
			{
				moveNextException(this, eventArgs);
			}
		}

		// Token: 0x0600CB65 RID: 52069 RVA: 0x00517AD0 File Offset: 0x00515CD0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IEnumerator.Reset()
		{
			IEnumerator enumerator = this.m_enumerator;
			if (enumerator != null)
			{
				enumerator.Reset();
			}
		}

		// Token: 0x0600CB66 RID: 52070 RVA: 0x00517AF0 File Offset: 0x00515CF0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IDisposable.Dispose()
		{
			IEnumerator<SPFeature> enumerator = this.m_enumerator as IEnumerator<SPFeature>;
			if (enumerator != null)
			{
				enumerator.Dispose();
			}
		}

		// Token: 0x0600CB67 RID: 52071 RVA: 0x00517B14 File Offset: 0x00515D14
		internal void AddUpgradedDependency(SPFeature feature, SPWebApplication webApp, SPSite site, SPWeb web)
		{
			if (this.m_upgradedDependencies == null || (this.m_webApp != webApp && (!(null != this.m_webApp) || !(null != webApp) || !(this.m_webApp.Id == webApp.Id))) || (this.m_site != site && (this.m_site == null || site == null || !(this.m_site.ID == site.ID))) || (this.m_web != web && (this.m_web == null || web == null || !(this.m_web.ID == web.ID))))
			{
				this.m_webApp = webApp;
				this.m_site = site;
				this.m_web = web;
				this.m_upgradedDependencies = new Dictionary<Guid, Version>();
			}
			if (feature != null)
			{
				this.m_upgradedDependencies[feature.Definition.Id] = feature.Version;
			}
		}

		// Token: 0x0600CB68 RID: 52072 RVA: 0x00517C04 File Offset: 0x00515E04
		internal void UpdateVersionIfAlreadyUpgraded(SPFeature feature)
		{
			Version version;
			if (this.m_upgradedDependencies != null && this.m_upgradedDependencies.TryGetValue(feature.Definition.Id, out version))
			{
				SPWebApplication currentWebApplication = ((SPFeatureEnumeratorBase)this.m_enumerator).CurrentWebApplication;
				SPSite currentSite = ((SPFeatureEnumeratorBase)this.m_enumerator).CurrentSite;
				SPWeb currentWeb = ((SPFeatureEnumeratorBase)this.m_enumerator).CurrentWeb;
				if ((this.m_webApp == currentWebApplication || (null != this.m_webApp && null != currentWebApplication && this.m_webApp.Id == currentWebApplication.Id)) && (this.m_site == currentSite || (this.m_site != null && currentSite != null && this.m_site.ID == currentSite.ID)) && (this.m_web == currentWeb || (this.m_web != null && currentWeb != null && this.m_web.ID == currentWeb.ID)))
				{
					feature.Version = version;
				}
			}
		}

		// Token: 0x040082F3 RID: 33523
		private IEnumerator m_enumerator;

		// Token: 0x040082F5 RID: 33525
		private SPWebApplication m_webApp;

		// Token: 0x040082F6 RID: 33526
		private SPSite m_site;

		// Token: 0x040082F7 RID: 33527
		private SPWeb m_web;

		// Token: 0x040082F8 RID: 33528
		private Dictionary<Guid, Version> m_upgradedDependencies;
	}
}
