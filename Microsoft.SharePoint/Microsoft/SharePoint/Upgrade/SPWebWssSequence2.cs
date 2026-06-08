using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003367 RID: 13159
	[Phase(1)]
	[TargetUpgradableObject(typeof(SPWeb))]
	[Guid("E041F8E5-0316-4B08-A180-2CF1529A35EA")]
	internal sealed class SPWebWssSequence2 : SPMondoSequence
	{
		// Token: 0x17009F89 RID: 40841
		// (get) Token: 0x0601EDB0 RID: 126384 RVA: 0x00AA0C51 File Offset: 0x00A9EE51
		private SPWeb Web
		{
			get
			{
				if (this.m_web == null)
				{
					this.m_web = base.UpgradableObject as SPWeb;
				}
				return this.m_web;
			}
		}

		// Token: 0x17009F8A RID: 40842
		// (get) Token: 0x0601EDB1 RID: 126385 RVA: 0x00AA0C72 File Offset: 0x00A9EE72
		private SPSite Site
		{
			get
			{
				return this.Web.Site;
			}
		}

		// Token: 0x17009F8B RID: 40843
		// (get) Token: 0x0601EDB2 RID: 126386 RVA: 0x00AA0C7F File Offset: 0x00A9EE7F
		public override bool NeedsUpgrade
		{
			get
			{
				if (base.Session.V2VSiteUpgrade)
				{
					return this.Web.NeedsFeatureUpgradeByType(SPSiteUpgradeType.VersionUpgrade);
				}
				return this.Web.NeedsFeatureUpgradeByType(SPSiteUpgradeType.BuildUpgrade);
			}
		}

		// Token: 0x17009F8C RID: 40844
		// (get) Token: 0x0601EDB3 RID: 126387 RVA: 0x00AA0CA7 File Offset: 0x00A9EEA7
		public override bool ContinueOnFailure
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0601EDB4 RID: 126388 RVA: 0x00AA0CAA File Offset: 0x00A9EEAA
		public override void PreUpgrade()
		{
			base.Log.DebugTag(2459801U, "Begin upgrade of SPWeb scoped features.");
			base.PreUpgrade();
		}

		// Token: 0x0601EDB5 RID: 126389 RVA: 0x00AA0CC8 File Offset: 0x00A9EEC8
		public override void PostUpgrade()
		{
			if (this.m_upgradeSucceeded > 0L)
			{
				base.Log.DebugTag(2459802U, string.Format(CultureInfo.InvariantCulture, "Successfully upgraded {0} feature instances.", new object[] { this.m_upgradeSucceeded }));
			}
			if (this.m_upgradeFailed > 0L)
			{
				base.Log.DebugTag(2459803U, string.Format(CultureInfo.InvariantCulture, "Failed to upgrade {0} feature instances.", new object[] { this.m_upgradeFailed }));
			}
			base.PostUpgrade();
			base.Log.DebugTag(2459804U, "End upgrade of SPWeb scoped features.");
		}

		// Token: 0x0601EDB6 RID: 126390 RVA: 0x00AA0D70 File Offset: 0x00A9EF70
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
					spfeatureQueryResultCollection = this.Web.QueryFeatures(true);
				}
				catch (Exception ex)
				{
					base.Log.ErrorTag(2459805U, string.Format(CultureInfo.InvariantCulture, "Feature upgrade failed for all '{0}' scoped features in Web '{1}'.", new object[]
					{
						spfeatureScope.ToString(),
						this.Web.Url
					}), ex);
					goto IL_029E;
				}
				goto IL_0075;
				IL_029E:
				i++;
				continue;
				IL_0075:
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
											base.Log.WarningTag(2459806U, text + text2);
										}
										else
										{
											base.Log.ErrorTag(2459807U, text + text2);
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
								base.Log.ErrorTag(2459808U, string.Format(CultureInfo.InvariantCulture, "Feature upgrade failed for {0} {1}.", new object[]
								{
									spfeature.Definition.NameAndIdString,
									spfeature.ScopeAndLocationString
								}), ex3);
								this.m_upgradeFailed += 1L;
							}
						}
					}
					goto IL_029E;
				}
				goto IL_029E;
			}
		}

		// Token: 0x0601EDB7 RID: 126391 RVA: 0x00AA1090 File Offset: 0x00A9F290
		internal void MoveNextExceptionHandler(object sender, SPExceptionEventArgs eventArgs)
		{
			string text = "Feature could not be upgraded. Exception: ";
			if (eventArgs.Exception is SPFeatureDefinitionMissingException || eventArgs.Exception is SPFeatureIsOrphanedException)
			{
				base.Log.WarningTag(2459809U, text + eventArgs.Exception.Message);
				return;
			}
			base.Log.ErrorTag(2459810U, text, eventArgs.Exception);
			this.m_upgradeFailed += 1L;
		}

		// Token: 0x040195F5 RID: 103925
		private SPFeatureScope[] featureScopesToUpgrade = new SPFeatureScope[] { SPFeatureScope.Web };

		// Token: 0x040195F6 RID: 103926
		private long m_upgradeFailed;

		// Token: 0x040195F7 RID: 103927
		private long m_upgradeSucceeded;

		// Token: 0x040195F8 RID: 103928
		private SPWeb m_web;
	}
}
