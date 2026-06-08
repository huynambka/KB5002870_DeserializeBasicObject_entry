using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003346 RID: 13126
	[Phase(1)]
	[Guid("F09EE600-E3A5-411a-8D78-546E09842B89")]
	[TargetUpgradableObject(typeof(SPFarm))]
	internal sealed class SPFarmSequence2 : SPMondoSequence
	{
		// Token: 0x17009F15 RID: 40725
		// (get) Token: 0x0601ECD5 RID: 126165 RVA: 0x00A9B27C File Offset: 0x00A9947C
		private SPFarm Farm
		{
			get
			{
				if (this.m_farm == null)
				{
					this.m_farm = base.UpgradableObject as SPFarm;
				}
				return this.m_farm;
			}
		}

		// Token: 0x0601ECD6 RID: 126166 RVA: 0x00A9B2A4 File Offset: 0x00A994A4
		private SPFeatureQueryResultCollection GetSPFeatureQueryResultCollection()
		{
			SPFeatureQueryResultCollection spfeatureQueryResultCollection = SPWebService.QueryFeaturesInAllWebServices(SPFeatureScope.Farm, true);
			if (spfeatureQueryResultCollection != null)
			{
				spfeatureQueryResultCollection.MoveNextException += this.MoveNextExceptionHandler;
				this.m_upgradeFailed = 0L;
			}
			return spfeatureQueryResultCollection;
		}

		// Token: 0x17009F16 RID: 40726
		// (get) Token: 0x0601ECD7 RID: 126167 RVA: 0x00A9B2D8 File Offset: 0x00A994D8
		public override bool NeedsUpgrade
		{
			get
			{
				try
				{
					SPFeatureQueryResultCollection spfeatureQueryResultCollection = this.GetSPFeatureQueryResultCollection();
					if (spfeatureQueryResultCollection != null)
					{
						using (IEnumerator<SPFeature> enumerator = spfeatureQueryResultCollection.GetEnumerator())
						{
							if (enumerator.MoveNext())
							{
								SPFeature spfeature = enumerator.Current;
								return true;
							}
						}
					}
				}
				catch (Exception ex)
				{
					base.Log.ErrorTag(2459610U, "Error trying to determine if any SPFarm scoped features need to be upgraded.", ex);
				}
				return false;
			}
		}

		// Token: 0x17009F17 RID: 40727
		// (get) Token: 0x0601ECD8 RID: 126168 RVA: 0x00A9B354 File Offset: 0x00A99554
		public override bool ContinueOnFailure
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0601ECD9 RID: 126169 RVA: 0x00A9B357 File Offset: 0x00A99557
		public override void PreUpgrade()
		{
			base.Log.DebugTag(2459611U, "Begin upgrade of SPFarm scoped features.");
			base.PreUpgrade();
		}

		// Token: 0x0601ECDA RID: 126170 RVA: 0x00A9B374 File Offset: 0x00A99574
		public override void PostUpgrade()
		{
			if (this.m_upgradeSucceeded > 0L)
			{
				base.Log.DebugTag(2459612U, string.Format(CultureInfo.InvariantCulture, "Successfully upgraded {0} feature instances.", new object[] { this.m_upgradeSucceeded }));
			}
			if (this.m_upgradeFailed > 0L)
			{
				base.Log.DebugTag(2459613U, string.Format(CultureInfo.InvariantCulture, "Failed to upgrade {0} feature instances.", new object[] { this.m_upgradeFailed }));
			}
			base.PostUpgrade();
			base.Log.DebugTag(2459614U, "End upgrade of SPFarm scoped features.");
		}

		// Token: 0x0601ECDB RID: 126171 RVA: 0x00A9B41C File Offset: 0x00A9961C
		protected override void DoUpgrade()
		{
			List<Guid> list = SPManager.Instance.FeatureUpgradeConfiguration.DeprecateFeatureList(false);
			if (list != null && list.Count > 0)
			{
				foreach (Guid guid in list)
				{
					if (this.Farm.FeatureDefinitions[guid] != null)
					{
						base.Log.DebugTag(2459615U, string.Format(CultureInfo.InvariantCulture, "Deprecating feature [Id = {0}] by removing it from SPFarm.FeatureDefinitions", new object[] { guid }));
						this.Farm.FeatureDefinitions.Remove(guid, true);
					}
				}
			}
			SPFeatureQueryResultCollection spfeatureQueryResultCollection = null;
			try
			{
				spfeatureQueryResultCollection = this.GetSPFeatureQueryResultCollection();
			}
			catch (Exception ex)
			{
				base.Log.ErrorTag(2459616U, "SPFarmSequence2 failed to get an SPFeatureQueryResultCollection.  ", ex);
			}
			if (spfeatureQueryResultCollection != null)
			{
				string text = null;
				foreach (SPFeature spfeature in spfeatureQueryResultCollection)
				{
					try
					{
						IEnumerable<Exception> enumerable = spfeature.Upgrade(false);
						if (enumerable != null)
						{
							bool flag = spfeature.Version.Equals(spfeature.Definition.Version);
							foreach (Exception ex2 in enumerable)
							{
								if (text == null)
								{
									if (flag)
									{
										this.m_upgradeSucceeded += 1L;
										text = string.Format(CultureInfo.InvariantCulture, "Feature upgrade succeeded with warnings for {0} {1}. Warning: ", new object[]
										{
											spfeature.Definition.NameAndIdString,
											spfeature.ScopeAndLocationString
										});
									}
									else
									{
										this.m_upgradeFailed += 1L;
										text = string.Format(CultureInfo.InvariantCulture, "Feature upgrade incomplete for {0} {1}. Exception: ", new object[]
										{
											spfeature.Definition.NameAndIdString,
											spfeature.ScopeAndLocationString
										});
									}
								}
								string text2 = ((ex2.InnerException == null) ? ex2.Message : (ex2.Message + "  (Inner Exception: " + ex2.InnerException.Message + ")"));
								if (flag)
								{
									base.Log.WarningTag(2459617U, text + text2);
								}
								else
								{
									base.Log.ErrorTag(2459618U, text + text2);
								}
							}
							text = null;
						}
						else
						{
							this.m_upgradeSucceeded += 1L;
						}
					}
					catch (Exception ex3)
					{
						base.Log.ErrorTag(2459619U, string.Format(CultureInfo.InvariantCulture, "Feature upgrade failed for {0} {1}.", new object[]
						{
							spfeature.Definition.NameAndIdString,
							spfeature.ScopeAndLocationString
						}), ex3);
						this.m_upgradeFailed += 1L;
					}
				}
			}
		}

		// Token: 0x0601ECDC RID: 126172 RVA: 0x00A9B780 File Offset: 0x00A99980
		internal void MoveNextExceptionHandler(object sender, SPExceptionEventArgs eventArgs)
		{
			string text = "Feature could not be upgraded. Exception: ";
			if (eventArgs.Exception is SPFeatureDefinitionMissingException || eventArgs.Exception is SPFeatureIsOrphanedException)
			{
				base.Log.WarningTag(2459648U, text + eventArgs.Exception.Message);
				return;
			}
			base.Log.ErrorTag(2459649U, text, eventArgs.Exception);
			this.m_upgradeFailed += 1L;
		}

		// Token: 0x040195BA RID: 103866
		private const string m_msgQueryFeaturesError = "SPFarmSequence2 failed to get an SPFeatureQueryResultCollection.  ";

		// Token: 0x040195BB RID: 103867
		private long m_upgradeFailed;

		// Token: 0x040195BC RID: 103868
		private long m_upgradeSucceeded;

		// Token: 0x040195BD RID: 103869
		private SPFarm m_farm;
	}
}
