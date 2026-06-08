using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[Guid("F09EE600-E3A5-411a-8D78-546E09842B89")]
[Phase(1)]
[TargetUpgradableObject(typeof(SPFarm))]
internal sealed class SPFarmSequence2 : SPMondoSequence
{
	private const string m_msgQueryFeaturesError = "SPFarmSequence2 failed to get an SPFeatureQueryResultCollection.  ";

	private long m_upgradeFailed;

	private long m_upgradeSucceeded;

	private SPFarm m_farm;

	private SPFarm Farm
	{
		get
		{
			if (m_farm == null)
			{
				m_farm = base.UpgradableObject as SPFarm;
			}
			return m_farm;
		}
	}

	public override bool NeedsUpgrade
	{
		get
		{
			try
			{
				SPFeatureQueryResultCollection sPFeatureQueryResultCollection = GetSPFeatureQueryResultCollection();
				if (sPFeatureQueryResultCollection != null)
				{
					using IEnumerator<SPFeature> enumerator = sPFeatureQueryResultCollection.GetEnumerator();
					if (enumerator.MoveNext())
					{
						_ = enumerator.Current;
						return true;
					}
				}
			}
			catch (Exception exception)
			{
				base.Log.ErrorTag(2459610u, "Error trying to determine if any SPFarm scoped features need to be upgraded.", exception);
			}
			return false;
		}
	}

	public override bool ContinueOnFailure => true;

	private SPFeatureQueryResultCollection GetSPFeatureQueryResultCollection()
	{
		SPFeatureQueryResultCollection sPFeatureQueryResultCollection = SPWebService.QueryFeaturesInAllWebServices(SPFeatureScope.Farm, needsUpgrade: true);
		if (sPFeatureQueryResultCollection != null)
		{
			sPFeatureQueryResultCollection.MoveNextException += MoveNextExceptionHandler;
			m_upgradeFailed = 0L;
		}
		return sPFeatureQueryResultCollection;
	}

	public override void PreUpgrade()
	{
		base.Log.DebugTag(2459611u, "Begin upgrade of SPFarm scoped features.");
		base.PreUpgrade();
	}

	public override void PostUpgrade()
	{
		if (m_upgradeSucceeded > 0)
		{
			base.Log.DebugTag(2459612u, string.Format(CultureInfo.InvariantCulture, "Successfully upgraded {0} feature instances.", new object[1] { m_upgradeSucceeded }));
		}
		if (m_upgradeFailed > 0)
		{
			base.Log.DebugTag(2459613u, string.Format(CultureInfo.InvariantCulture, "Failed to upgrade {0} feature instances.", new object[1] { m_upgradeFailed }));
		}
		base.PostUpgrade();
		base.Log.DebugTag(2459614u, "End upgrade of SPFarm scoped features.");
	}

	protected override void DoUpgrade()
	{
		List<Guid> list = SPManager.Instance.FeatureUpgradeConfiguration.DeprecateFeatureList(bContentOnly: false);
		if (list != null && list.Count > 0)
		{
			foreach (Guid item in list)
			{
				if (Farm.FeatureDefinitions[item] != null)
				{
					base.Log.DebugTag(2459615u, string.Format(CultureInfo.InvariantCulture, "Deprecating feature [Id = {0}] by removing it from SPFarm.FeatureDefinitions", new object[1] { item }));
					Farm.FeatureDefinitions.Remove(item, force: true);
				}
			}
		}
		SPFeatureQueryResultCollection sPFeatureQueryResultCollection = null;
		try
		{
			sPFeatureQueryResultCollection = GetSPFeatureQueryResultCollection();
		}
		catch (Exception exception)
		{
			base.Log.ErrorTag(2459616u, "SPFarmSequence2 failed to get an SPFeatureQueryResultCollection.  ", exception);
		}
		if (sPFeatureQueryResultCollection == null)
		{
			return;
		}
		string text = null;
		foreach (SPFeature item2 in sPFeatureQueryResultCollection)
		{
			try
			{
				IEnumerable<Exception> enumerable = item2.Upgrade(force: false);
				if (enumerable != null)
				{
					bool flag = item2.Version.Equals(item2.Definition.Version);
					foreach (Exception item3 in enumerable)
					{
						if (text == null)
						{
							if (flag)
							{
								m_upgradeSucceeded++;
								text = string.Format(CultureInfo.InvariantCulture, "Feature upgrade succeeded with warnings for {0} {1}. Warning: ", new object[2]
								{
									item2.Definition.NameAndIdString,
									item2.ScopeAndLocationString
								});
							}
							else
							{
								m_upgradeFailed++;
								text = string.Format(CultureInfo.InvariantCulture, "Feature upgrade incomplete for {0} {1}. Exception: ", new object[2]
								{
									item2.Definition.NameAndIdString,
									item2.ScopeAndLocationString
								});
							}
						}
						string text2 = ((item3.InnerException == null) ? item3.Message : (item3.Message + "  (Inner Exception: " + item3.InnerException.Message + ")"));
						if (flag)
						{
							base.Log.WarningTag(2459617u, text + text2);
						}
						else
						{
							base.Log.ErrorTag(2459618u, text + text2);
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
				base.Log.ErrorTag(2459619u, string.Format(CultureInfo.InvariantCulture, "Feature upgrade failed for {0} {1}.", new object[2]
				{
					item2.Definition.NameAndIdString,
					item2.ScopeAndLocationString
				}), exception2);
				m_upgradeFailed++;
			}
		}
	}

	internal void MoveNextExceptionHandler(object sender, SPExceptionEventArgs eventArgs)
	{
		string text = "Feature could not be upgraded. Exception: ";
		if (eventArgs.Exception is SPFeatureDefinitionMissingException || eventArgs.Exception is SPFeatureIsOrphanedException)
		{
			base.Log.WarningTag(2459648u, text + eventArgs.Exception.Message);
			return;
		}
		base.Log.ErrorTag(2459649u, text, eventArgs.Exception);
		m_upgradeFailed++;
	}
}
