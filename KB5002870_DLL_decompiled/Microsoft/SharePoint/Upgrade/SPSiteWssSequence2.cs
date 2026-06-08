using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Upgrade;

[Guid("E70707B6-B5C6-4d67-96DA-B36723406BE8")]
[Phase(1)]
[TargetUpgradableObject(typeof(SPSite))]
internal sealed class SPSiteWssSequence2 : SPMondoSequence
{
	private const string m_msgQueryFeaturesThrew = "Error determining if any '{0}' scoped features in Site '{1}' need to be upgraded.";

	private SPFeatureScope[] featureScopesToUpgrade = new SPFeatureScope[1] { SPFeatureScope.Site };

	private long m_upgradeFailed;

	private long m_upgradeSucceeded;

	private SPSite m_site;

	private SPSite Site
	{
		get
		{
			if (m_site == null)
			{
				m_site = base.UpgradableObject as SPSite;
			}
			return m_site;
		}
	}

	public override bool NeedsUpgrade => Site.NeedsFeatureUpgradeByType(base.Session.V2VSiteUpgrade ? SPSiteUpgradeType.VersionUpgrade : SPSiteUpgradeType.BuildUpgrade);

	public override bool ContinueOnFailure => true;

	public override void PreUpgrade()
	{
		base.PreUpgrade();
	}

	public override void PostUpgrade()
	{
		if (m_upgradeSucceeded > 0)
		{
			base.Log.DebugTag(2459655u, string.Format(CultureInfo.InvariantCulture, "Successfully upgraded {0} feature instances.", new object[1] { m_upgradeSucceeded }));
		}
		if (m_upgradeFailed > 0)
		{
			base.Log.DebugTag(2459656u, string.Format(CultureInfo.InvariantCulture, "Failed to upgrade {0} feature instances.", new object[1] { m_upgradeFailed }));
		}
		base.PostUpgrade();
		base.Log.DebugTag(2459657u, "End upgrade of SPSite and SPWeb scoped features.");
	}

	protected override void DoUpgrade()
	{
		SPFeatureQueryResultCollection sPFeatureQueryResultCollection = null;
		SPFeatureScope[] array = featureScopesToUpgrade;
		foreach (SPFeatureScope sPFeatureScope in array)
		{
			try
			{
				sPFeatureQueryResultCollection = Site.QueryFeatures(sPFeatureScope, needsUpgrade: true);
			}
			catch (Exception exception)
			{
				base.Log.ErrorTag(2459658u, string.Format(CultureInfo.InvariantCulture, "Feature upgrade failed for all '{0}' scoped features in Site '{1}'.", new object[2]
				{
					sPFeatureScope.ToString(),
					m_site.Url
				}), exception);
				continue;
			}
			if (sPFeatureQueryResultCollection == null)
			{
				continue;
			}
			sPFeatureQueryResultCollection.MoveNextException += MoveNextExceptionHandler;
			m_upgradeFailed = 0L;
			string text = null;
			foreach (SPFeature item in sPFeatureQueryResultCollection)
			{
				if (SPFeatureDefinitionScope.Farm != item.FeatureDefinitionScope)
				{
					continue;
				}
				try
				{
					IEnumerable<Exception> enumerable = item.Upgrade(force: false);
					if (enumerable != null)
					{
						bool flag = item.Version.Equals(item.Definition.Version);
						foreach (Exception item2 in enumerable)
						{
							if (text == null)
							{
								if (flag)
								{
									m_upgradeSucceeded++;
									text = string.Format(CultureInfo.InvariantCulture, "Feature upgrade succeeded with warnings for {0} {1}. Warning: ", new object[2]
									{
										item.Definition.NameAndIdString,
										item.ScopeAndLocationString
									});
								}
								else
								{
									m_upgradeFailed++;
									text = string.Format(CultureInfo.InvariantCulture, "Feature upgrade incomplete for {0} {1}. Exception: ", new object[2]
									{
										item.Definition.NameAndIdString,
										item.ScopeAndLocationString
									});
								}
							}
							string text2 = ((item2.InnerException == null) ? item2.Message : (item2.Message + "  (Inner Exception: " + item2.InnerException.Message + ")"));
							if (flag)
							{
								base.Log.WarningTag(2459659u, text + text2);
							}
							else
							{
								base.Log.ErrorTag(2459660u, text + text2);
							}
						}
						text = null;
					}
					else
					{
						m_upgradeSucceeded++;
					}
				}
				catch (Exception exception2)
				{
					base.Log.ErrorTag(2459661u, string.Format(CultureInfo.InvariantCulture, "Feature upgrade failed for {0} {1}.", new object[2]
					{
						item.Definition.NameAndIdString,
						item.ScopeAndLocationString
					}), exception2);
					m_upgradeFailed++;
				}
			}
		}
	}

	internal void MoveNextExceptionHandler(object sender, SPExceptionEventArgs eventArgs)
	{
		string text = "Feature could not be upgraded. Exception: ";
		if (eventArgs.Exception is SPFeatureDefinitionMissingException || eventArgs.Exception is SPFeatureIsOrphanedException)
		{
			base.Log.WarningTag(2459662u, text + eventArgs.Exception.Message);
			return;
		}
		base.Log.ErrorTag(2459663u, text, eventArgs.Exception);
		m_upgradeFailed++;
	}
}
