using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Upgrade;

[Guid("E041F8E5-0316-4B08-A180-2CF1529A35EA")]
[Phase(1)]
[TargetUpgradableObject(typeof(SPWeb))]
internal sealed class SPWebWssSequence2 : SPMondoSequence
{
	private SPFeatureScope[] featureScopesToUpgrade = new SPFeatureScope[1] { SPFeatureScope.Web };

	private long m_upgradeFailed;

	private long m_upgradeSucceeded;

	private SPWeb m_web;

	private SPWeb Web
	{
		get
		{
			if (m_web == null)
			{
				m_web = base.UpgradableObject as SPWeb;
			}
			return m_web;
		}
	}

	private SPSite Site => Web.Site;

	public override bool NeedsUpgrade
	{
		get
		{
			if (base.Session.V2VSiteUpgrade)
			{
				return Web.NeedsFeatureUpgradeByType(SPSiteUpgradeType.VersionUpgrade);
			}
			return Web.NeedsFeatureUpgradeByType(SPSiteUpgradeType.BuildUpgrade);
		}
	}

	public override bool ContinueOnFailure => true;

	public override void PreUpgrade()
	{
		base.Log.DebugTag(2459801u, "Begin upgrade of SPWeb scoped features.");
		base.PreUpgrade();
	}

	public override void PostUpgrade()
	{
		if (m_upgradeSucceeded > 0)
		{
			base.Log.DebugTag(2459802u, string.Format(CultureInfo.InvariantCulture, "Successfully upgraded {0} feature instances.", new object[1] { m_upgradeSucceeded }));
		}
		if (m_upgradeFailed > 0)
		{
			base.Log.DebugTag(2459803u, string.Format(CultureInfo.InvariantCulture, "Failed to upgrade {0} feature instances.", new object[1] { m_upgradeFailed }));
		}
		base.PostUpgrade();
		base.Log.DebugTag(2459804u, "End upgrade of SPWeb scoped features.");
	}

	protected override void DoUpgrade()
	{
		SPFeatureQueryResultCollection sPFeatureQueryResultCollection = null;
		SPFeatureScope[] array = featureScopesToUpgrade;
		foreach (SPFeatureScope sPFeatureScope in array)
		{
			try
			{
				sPFeatureQueryResultCollection = Web.QueryFeatures(needsUpgrade: true);
			}
			catch (Exception exception)
			{
				base.Log.ErrorTag(2459805u, string.Format(CultureInfo.InvariantCulture, "Feature upgrade failed for all '{0}' scoped features in Web '{1}'.", new object[2]
				{
					sPFeatureScope.ToString(),
					Web.Url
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
								base.Log.WarningTag(2459806u, text + text2);
							}
							else
							{
								base.Log.ErrorTag(2459807u, text + text2);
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
					base.Log.ErrorTag(2459808u, string.Format(CultureInfo.InvariantCulture, "Feature upgrade failed for {0} {1}.", new object[2]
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
			base.Log.WarningTag(2459809u, text + eventArgs.Exception.Message);
			return;
		}
		base.Log.ErrorTag(2459810u, text, eventArgs.Exception);
		m_upgradeFailed++;
	}
}
