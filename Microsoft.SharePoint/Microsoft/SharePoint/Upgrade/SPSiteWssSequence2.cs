using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003353 RID: 13139
	[Phase(1)]
	[TargetUpgradableObject(typeof(SPSite))]
	[Guid("E70707B6-B5C6-4d67-96DA-B36723406BE8")]
	internal sealed class SPSiteWssSequence2 : SPMondoSequence
	{
		// Token: 0x17009F42 RID: 40770
		// (get) Token: 0x0601ED25 RID: 126245 RVA: 0x00A9CB7C File Offset: 0x00A9AD7C
		private SPSite Site
		{
			get
			{
				if (this.m_site == null)
				{
					this.m_site = base.UpgradableObject as SPSite;
				}
				return this.m_site;
			}
		}

		// Token: 0x17009F43 RID: 40771
		// (get) Token: 0x0601ED26 RID: 126246 RVA: 0x00A9CB9D File Offset: 0x00A9AD9D
		public override bool NeedsUpgrade
		{
			get
			{
				return this.Site.NeedsFeatureUpgradeByType(base.Session.V2VSiteUpgrade ? SPSiteUpgradeType.VersionUpgrade : SPSiteUpgradeType.BuildUpgrade);
			}
		}

		// Token: 0x17009F44 RID: 40772
		// (get) Token: 0x0601ED27 RID: 126247 RVA: 0x00A9CBBB File Offset: 0x00A9ADBB
		public override bool ContinueOnFailure
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0601ED28 RID: 126248 RVA: 0x00A9CBBE File Offset: 0x00A9ADBE
		public override void PreUpgrade()
		{
			base.PreUpgrade();
		}

		// Token: 0x0601ED29 RID: 126249 RVA: 0x00A9CBC8 File Offset: 0x00A9ADC8
		public override void PostUpgrade()
		{
			if (this.m_upgradeSucceeded > 0L)
			{
				base.Log.DebugTag(2459655U, string.Format(CultureInfo.InvariantCulture, "Successfully upgraded {0} feature instances.", new object[] { this.m_upgradeSucceeded }));
			}
			if (this.m_upgradeFailed > 0L)
			{
				base.Log.DebugTag(2459656U, string.Format(CultureInfo.InvariantCulture, "Failed to upgrade {0} feature instances.", new object[] { this.m_upgradeFailed }));
			}
			base.PostUpgrade();
			base.Log.DebugTag(2459657U, "End upgrade of SPSite and SPWeb scoped features.");
		}

		// Token: 0x0601ED2A RID: 126250 RVA: 0x00A9CC70 File Offset: 0x00A9AE70
		protected override void DoUpgrade()
		{
			SPFeatureQueryResultCollection spfeatureQueryResultCollection = null;
			SPFeatureScope[] array = this.featureScopesToUpgrade;
			int i = 0;
			while (i < array.Length)
			{
				SPFeatureScope spfeatureScope = array[i];
				try
				{
					spfeatureQueryResultCollection = this.Site.QueryFeatures(spfeatureScope, true);
				}
				catch (Exception ex)
				{
					base.Log.ErrorTag(2459658U, string.Format(CultureInfo.InvariantCulture, "Feature upgrade failed for all '{0}' scoped features in Site '{1}'.", new object[]
					{
						spfeatureScope.ToString(),
						this.m_site.Url
					}), ex);
					goto IL_029F;
				}
				goto IL_0076;
				IL_029F:
				i++;
				continue;
				IL_0076:
				if (spfeatureQueryResultCollection != null)
				{
					spfeatureQueryResultCollection.MoveNextException += this.MoveNextExceptionHandler;
					this.m_upgradeFailed = 0L;
					string text = null;
					foreach (SPFeature spfeature in spfeatureQueryResultCollection)
					{
						if (SPFeatureDefinitionScope.Farm == spfeature.FeatureDefinitionScope)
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
											base.Log.WarningTag(2459659U, text + text2);
										}
										else
										{
											base.Log.ErrorTag(2459660U, text + text2);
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
								base.Log.ErrorTag(2459661U, string.Format(CultureInfo.InvariantCulture, "Feature upgrade failed for {0} {1}.", new object[]
								{
									spfeature.Definition.NameAndIdString,
									spfeature.ScopeAndLocationString
								}), ex3);
								this.m_upgradeFailed += 1L;
							}
						}
					}
					goto IL_029F;
				}
				goto IL_029F;
			}
		}

		// Token: 0x0601ED2B RID: 126251 RVA: 0x00A9CF94 File Offset: 0x00A9B194
		internal void MoveNextExceptionHandler(object sender, SPExceptionEventArgs eventArgs)
		{
			string text = "Feature could not be upgraded. Exception: ";
			if (eventArgs.Exception is SPFeatureDefinitionMissingException || eventArgs.Exception is SPFeatureIsOrphanedException)
			{
				base.Log.WarningTag(2459662U, text + eventArgs.Exception.Message);
				return;
			}
			base.Log.ErrorTag(2459663U, text, eventArgs.Exception);
			this.m_upgradeFailed += 1L;
		}

		// Token: 0x040195D4 RID: 103892
		private const string m_msgQueryFeaturesThrew = "Error determining if any '{0}' scoped features in Site '{1}' need to be upgraded.";

		// Token: 0x040195D5 RID: 103893
		private SPFeatureScope[] featureScopesToUpgrade = new SPFeatureScope[] { SPFeatureScope.Site };

		// Token: 0x040195D6 RID: 103894
		private long m_upgradeFailed;

		// Token: 0x040195D7 RID: 103895
		private long m_upgradeSucceeded;

		// Token: 0x040195D8 RID: 103896
		private SPSite m_site;
	}
}
