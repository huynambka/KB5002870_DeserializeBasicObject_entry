using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.HealthRules.Database;

internal abstract class DatabaseHealthRule
{
	protected readonly IDatabaseHealthRuleContext _context;

	public abstract bool RuleApplies { get; }

	protected DatabaseHealthRule(IDatabaseHealthRuleContext context)
	{
		_context = context;
	}

	public SPContentDatabaseTestResult Check()
	{
		return PerformCheck();
	}

	protected abstract SPContentDatabaseTestResult PerformCheck();

	private static IEnumerable<DatabaseHealthRule> GetAllRules(IDatabaseHealthRuleContext context, IProjectDataStorage storage)
	{
		HealthRulesGetter<DatabaseHealthRule, IDatabaseHealthRuleContext> instance;
		try
		{
			instance = HealthRulesGetter<DatabaseHealthRule, IDatabaseHealthRuleContext>.GetInstance(context);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5629461u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Exception encountered when instantiating the rules getter for database '{0}' on '{1}' SQL server: {2}", storage.Name, storage.SPDatabase.NormalizedDataSource, ex);
			throw;
		}
		return instance.GetRules();
	}

	private static IEnumerable<DatabaseHealthRule> FilterOutRulesThatDoNotApply(IEnumerable<DatabaseHealthRule> allRules, IProjectDataStorage storage)
	{
		foreach (DatabaseHealthRule rule in allRules)
		{
			bool ruleApplies;
			try
			{
				ruleApplies = rule.RuleApplies;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5629462u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Medium, "Failed to check if rule '{0}' can be applied to database '{1}' on '{2}' SQL server. The rule will be skipped! Exception: {2}", rule.GetType().Name, storage.Name, storage.SPDatabase.NormalizedDataSource, ex);
				continue;
			}
			if (ruleApplies)
			{
				yield return rule;
				continue;
			}
			ULS.SendTraceTag(5629463u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "Rule '{0}' declared that is not applicable to database '{1}' on '{2}' SQL server so it was skipped", rule.GetType().Name, storage.Name, storage.SPDatabase.NormalizedDataSource);
		}
	}

	internal static IEnumerable<DatabaseHealthRule> GetApplicableRules(IDatabaseHealthRuleContext context, IProjectDataStorage storage)
	{
		IEnumerable<DatabaseHealthRule> allRules = GetAllRules(context, storage);
		return FilterOutRulesThatDoNotApply(allRules, storage);
	}
}
