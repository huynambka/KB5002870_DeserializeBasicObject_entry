using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[Guid("EADAD07A-A3E7-4483-B688-37DF3EC35A08")]
[Phase(1)]
[TargetUpgradableObject(typeof(SPWebApplication))]
internal class SPWssWebApplicationSequence2 : SPMondoSequence
{
	private long m_upgradeFailed;

	private long m_upgradeSucceeded;

	private SPWebApplication m_webApp;

	private SPWebApplication WebApplication
	{
		get
		{
			if (m_webApp == null)
			{
				m_webApp = base.UpgradableObject as SPWebApplication;
			}
			return m_webApp;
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
				base.Log.ErrorTag(2459840u, "Error trying to determine if any SPWebApplication scoped features need to be upgraded.", exception);
			}
			return false;
		}
	}

	public override bool ContinueOnFailure => true;

	private SPFeatureQueryResultCollection GetSPFeatureQueryResultCollection()
	{
		SPFeatureQueryResultCollection sPFeatureQueryResultCollection = WebApplication.QueryFeatures(SPFeatureScope.WebApplication, needsUpgrade: true);
		if (sPFeatureQueryResultCollection != null)
		{
			sPFeatureQueryResultCollection.MoveNextException += MoveNextExceptionHandler;
			m_upgradeFailed = 0L;
		}
		return sPFeatureQueryResultCollection;
	}

	public override void PreUpgrade()
	{
		base.Log.DebugTag(2459841u, "Begin upgrade of SPWebApplication scoped features.");
		base.PreUpgrade();
	}

	public override void PostUpgrade()
	{
		if (m_upgradeSucceeded > 0)
		{
			base.Log.DebugTag(2459842u, string.Format(CultureInfo.InvariantCulture, "Successfully upgraded {0} feature instances.", new object[1] { m_upgradeSucceeded }));
		}
		if (m_upgradeFailed > 0)
		{
			base.Log.DebugTag(2459843u, string.Format(CultureInfo.InvariantCulture, "Failed to upgrade {0} feature instances.", new object[1] { m_upgradeFailed }));
		}
		base.PostUpgrade();
		base.Log.DebugTag(2459844u, "End upgrade of SPWebApplication scoped features.");
	}

	protected override void DoUpgrade()
	{
		SPFeatureQueryResultCollection sPFeatureQueryResultCollection = null;
		try
		{
			sPFeatureQueryResultCollection = GetSPFeatureQueryResultCollection();
		}
		catch (Exception exception)
		{
			base.Log.ErrorTag(2459845u, "SPWssWebApplicationSequence2 failed to get an SPFeatureQueryResultCollection.", exception);
		}
		if (sPFeatureQueryResultCollection == null)
		{
			return;
		}
		string text = null;
		foreach (SPFeature item in sPFeatureQueryResultCollection)
		{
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
							base.Log.WarningTag(2459846u, text + text2);
						}
						else
						{
							base.Log.ErrorTag(2459847u, text + text2);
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
				base.Log.ErrorTag(2459848u, string.Format(CultureInfo.InvariantCulture, "Feature upgrade failed for {0} {1}.", new object[2]
				{
					item.Definition.NameAndIdString,
					item.ScopeAndLocationString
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
			base.Log.WarningTag(2459849u, text + eventArgs.Exception.Message);
			return;
		}
		base.Log.ErrorTag(2459850u, text, eventArgs.Exception);
		m_upgradeFailed++;
	}
}
