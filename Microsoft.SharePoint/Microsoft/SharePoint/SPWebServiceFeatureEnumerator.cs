using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint
{
	// Token: 0x020013D3 RID: 5075
	internal class SPWebServiceFeatureEnumerator : SPFeatureEnumeratorBase, IEnumerator<SPFeature>, IDisposable, IEnumerator
	{
		// Token: 0x0600CAE8 RID: 51944 RVA: 0x00514894 File Offset: 0x00512A94
		internal SPWebServiceFeatureEnumerator(GetFeaturesState state, SPFarm farm)
		{
			if (null == farm)
			{
				throw new ArgumentNullException("farm");
			}
			this.m_farm = farm;
			this.ConstructorCore(state);
		}

		// Token: 0x0600CAE9 RID: 51945 RVA: 0x005148BE File Offset: 0x00512ABE
		internal SPWebServiceFeatureEnumerator(GetFeaturesState state, SPWebService webService)
		{
			if (null == webService)
			{
				throw new ArgumentNullException("webService");
			}
			this.m_webService = webService;
			this.ConstructorCore(state);
		}

		// Token: 0x0600CAEA RID: 51946 RVA: 0x005148E8 File Offset: 0x00512AE8
		private void ConstructorCore(GetFeaturesState state)
		{
			if (state == null)
			{
				throw new ArgumentNullException("state");
			}
			this.m_state = state;
			((IEnumerator)this).Reset();
		}

		// Token: 0x0600CAEB RID: 51947 RVA: 0x00514914 File Offset: 0x00512B14
		bool IEnumerator.MoveNext()
		{
			this.m_feature = null;
			while (this.m_feature == null)
			{
				if (null == this.m_webService)
				{
					this.m_features = null;
					this.m_webApp = null;
					this.m_webAppsEnumerator = null;
					if (this.m_servicesEnumerator != null)
					{
						while (this.m_servicesEnumerator.MoveNext())
						{
							SPService spservice = (SPService)this.m_servicesEnumerator.Current;
							this.m_webService = spservice as SPWebService;
							if (null != this.m_webService)
							{
								break;
							}
						}
					}
					if (null == this.m_webService)
					{
						return false;
					}
				}
				if (this.m_state.FeatureScope != SPFeatureScope.Farm)
				{
					if (null == this.m_webApp)
					{
						this.m_features = null;
						this.m_featuresEnumerator = null;
						this.m_webAppFeatureEnumerator = null;
						if (this.m_webAppsEnumerator == null && this.m_webService.WebApplications != null)
						{
							this.m_webAppsEnumerator = this.m_webService.WebApplications.GetEnumerator();
						}
						if (this.m_webAppsEnumerator != null && this.m_webAppsEnumerator.MoveNext())
						{
							this.m_webApp = (SPWebApplication)this.m_webAppsEnumerator.Current;
						}
					}
					if (null == this.m_webApp)
					{
						this.m_webService = null;
						continue;
					}
				}
				if (this.m_state.FeatureScope == SPFeatureScope.Farm || SPFeatureScope.WebApplication == this.m_state.FeatureScope)
				{
					if (this.m_features == null)
					{
						if (this.m_state.FeatureScope == SPFeatureScope.Farm)
						{
							this.m_features = base.ReorderForUpgrade(this.m_webService.Features);
						}
						else if (null != this.m_webApp)
						{
							this.m_features = base.ReorderForUpgrade(this.m_webApp.Features);
						}
					}
					if (this.m_features != null && this.m_features.Count > 0)
					{
						if (this.m_state.FilterOnId)
						{
							this.m_feature = base.FindFeatureById(this.m_features, this.m_state.FeatureId);
							this.m_feature = base.FilterFeature(this.m_feature, this.m_state);
							this.m_features = null;
							if (this.m_state.FeatureScope == SPFeatureScope.Farm)
							{
								this.m_webService = null;
							}
							else
							{
								this.m_webApp = null;
							}
						}
						else
						{
							if (this.m_featuresEnumerator == null)
							{
								this.m_featuresEnumerator = this.m_features.GetEnumerator();
							}
							if (this.m_featuresEnumerator != null)
							{
								while (this.m_featuresEnumerator.MoveNext())
								{
									this.m_feature = (SPFeature)this.m_featuresEnumerator.Current;
									this.m_feature = base.FilterFeature(this.m_feature, this.m_state);
									if (this.m_feature != null)
									{
										goto IL_02E5;
									}
								}
								this.m_features = null;
								this.m_featuresEnumerator = null;
							}
						}
					}
				}
				else
				{
					if (this.m_webAppFeatureEnumerator == null)
					{
						this.m_webAppFeatureEnumerator = new SPWebApplicationFeatureEnumerator(this.m_state, this.m_webApp);
					}
					if (this.m_webAppFeatureEnumerator != null && this.m_webAppFeatureEnumerator.MoveNext())
					{
						this.m_feature = (SPFeature)this.m_webAppFeatureEnumerator.Current;
					}
				}
				IL_02E5:
				if (this.m_feature == null)
				{
					if (this.m_state.FeatureScope == SPFeatureScope.Farm)
					{
						this.m_webService = null;
					}
					else
					{
						this.m_webApp = null;
					}
				}
			}
			return true;
		}

		// Token: 0x17003D58 RID: 15704
		// (get) Token: 0x0600CAEC RID: 51948 RVA: 0x00514C37 File Offset: 0x00512E37
		SPFeature IEnumerator<SPFeature>.Current
		{
			get
			{
				return this.m_feature;
			}
		}

		// Token: 0x17003D59 RID: 15705
		// (get) Token: 0x0600CAED RID: 51949 RVA: 0x00514C3F File Offset: 0x00512E3F
		object IEnumerator.Current
		{
			get
			{
				return this.m_feature;
			}
		}

		// Token: 0x0600CAEE RID: 51950 RVA: 0x00514C48 File Offset: 0x00512E48
		void IEnumerator.Reset()
		{
			this.m_feature = null;
			this.m_features = null;
			this.m_featuresEnumerator = null;
			this.m_webApp = null;
			this.m_webAppsEnumerator = null;
			this.m_webAppFeatureEnumerator = null;
			this.m_servicesEnumerator = null;
			if (null != this.m_farm)
			{
				this.m_webService = null;
				if (this.m_servicesEnumerator == null)
				{
					SPServiceCollection services = this.m_farm.Services;
					if (services != null)
					{
						this.m_servicesEnumerator = services.GetEnumerator();
					}
				}
				if (this.m_servicesEnumerator != null)
				{
					this.m_servicesEnumerator.Reset();
				}
			}
		}

		// Token: 0x040082D4 RID: 33492
		private SPFarm m_farm;

		// Token: 0x040082D5 RID: 33493
		private SPWebService m_webService;

		// Token: 0x040082D6 RID: 33494
		private IList<SPFeature> m_features;

		// Token: 0x040082D7 RID: 33495
		private IEnumerator m_servicesEnumerator;

		// Token: 0x040082D8 RID: 33496
		private IEnumerator m_webAppsEnumerator;

		// Token: 0x040082D9 RID: 33497
		private IEnumerator m_webAppFeatureEnumerator;

		// Token: 0x040082DA RID: 33498
		private IEnumerator m_featuresEnumerator;
	}
}
