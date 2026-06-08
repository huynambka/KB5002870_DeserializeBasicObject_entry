using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003365 RID: 13157
	[TargetUpgradableObject(typeof(SPWebApplication))]
	[Phase(1)]
	[Guid("EADAD07A-A3E7-4483-B688-37DF3EC35A08")]
	internal class SPWssWebApplicationSequence2 : SPMondoSequence
	{
		// Token: 0x17009F83 RID: 40835
		// (get) Token: 0x0601EDA0 RID: 126368 RVA: 0x00AA075C File Offset: 0x00A9E95C
		private SPWebApplication WebApplication
		{
			get
			{
				if (this.m_webApp == null)
				{
					this.m_webApp = base.UpgradableObject as SPWebApplication;
				}
				return this.m_webApp;
			}
		}

		// Token: 0x0601EDA1 RID: 126369 RVA: 0x00AA0784 File Offset: 0x00A9E984
		private SPFeatureQueryResultCollection GetSPFeatureQueryResultCollection()
		{
			SPFeatureQueryResultCollection spfeatureQueryResultCollection = this.WebApplication.QueryFeatures(SPFeatureScope.WebApplication, true);
			if (spfeatureQueryResultCollection != null)
			{
				spfeatureQueryResultCollection.MoveNextException += this.MoveNextExceptionHandler;
				this.m_upgradeFailed = 0L;
			}
			return spfeatureQueryResultCollection;
		}

		// Token: 0x17009F84 RID: 40836
		// (get) Token: 0x0601EDA2 RID: 126370 RVA: 0x00AA07C0 File Offset: 0x00A9E9C0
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
					base.Log.ErrorTag(2459840U, "Error trying to determine if any SPWebApplication scoped features need to be upgraded.", ex);
				}
				return false;
			}
		}

		// Token: 0x17009F85 RID: 40837
		// (get) Token: 0x0601EDA3 RID: 126371 RVA: 0x00AA083C File Offset: 0x00A9EA3C
		public override bool ContinueOnFailure
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0601EDA4 RID: 126372 RVA: 0x00AA083F File Offset: 0x00A9EA3F
		public override void PreUpgrade()
		{
			base.Log.DebugTag(2459841U, "Begin upgrade of SPWebApplication scoped features.");
			base.PreUpgrade();
		}

		// Token: 0x0601EDA5 RID: 126373 RVA: 0x00AA085C File Offset: 0x00A9EA5C
		public override void PostUpgrade()
		{
			if (this.m_upgradeSucceeded > 0L)
			{
				base.Log.DebugTag(2459842U, string.Format(CultureInfo.InvariantCulture, "Successfully upgraded {0} feature instances.", new object[] { this.m_upgradeSucceeded }));
			}
			if (this.m_upgradeFailed > 0L)
			{
				base.Log.DebugTag(2459843U, string.Format(CultureInfo.InvariantCulture, "Failed to upgrade {0} feature instances.", new object[] { this.m_upgradeFailed }));
			}
			base.PostUpgrade();
			base.Log.DebugTag(2459844U, "End upgrade of SPWebApplication scoped features.");
		}

		// Token: 0x0601EDA6 RID: 126374 RVA: 0x00AA0904 File Offset: 0x00A9EB04
		protected override void DoUpgrade()
		{
			SPFeatureQueryResultCollection spfeatureQueryResultCollection = null;
			try
			{
				spfeatureQueryResultCollection = this.GetSPFeatureQueryResultCollection();
			}
			catch (Exception ex)
			{
				base.Log.ErrorTag(2459845U, "SPWssWebApplicationSequence2 failed to get an SPFeatureQueryResultCollection.", ex);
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
									base.Log.WarningTag(2459846U, text + text2);
								}
								else
								{
									base.Log.ErrorTag(2459847U, text + text2);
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
						base.Log.ErrorTag(2459848U, string.Format(CultureInfo.InvariantCulture, "Feature upgrade failed for {0} {1}.", new object[]
						{
							spfeature.Definition.NameAndIdString,
							spfeature.ScopeAndLocationString
						}), ex3);
						this.m_upgradeFailed += 1L;
					}
				}
			}
		}

		// Token: 0x0601EDA7 RID: 126375 RVA: 0x00AA0B94 File Offset: 0x00A9ED94
		internal void MoveNextExceptionHandler(object sender, SPExceptionEventArgs eventArgs)
		{
			string text = "Feature could not be upgraded. Exception: ";
			if (eventArgs.Exception is SPFeatureDefinitionMissingException || eventArgs.Exception is SPFeatureIsOrphanedException)
			{
				base.Log.WarningTag(2459849U, text + eventArgs.Exception.Message);
				return;
			}
			base.Log.ErrorTag(2459850U, text, eventArgs.Exception);
			this.m_upgradeFailed += 1L;
		}

		// Token: 0x040195F2 RID: 103922
		private long m_upgradeFailed;

		// Token: 0x040195F3 RID: 103923
		private long m_upgradeSucceeded;

		// Token: 0x040195F4 RID: 103924
		private SPWebApplication m_webApp;
	}
}
