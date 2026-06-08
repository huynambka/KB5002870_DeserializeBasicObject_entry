using System;
using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.Classification;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPClassificationRuleStoreFactory : IClassificationRuleStoreFactory
{
	public ExecutionLog Logger { get; set; }

	public SPClassificationRuleStoreFactory()
		: this(new SPExecutionLog())
	{
	}

	public SPClassificationRuleStoreFactory(ExecutionLog logger)
	{
		Logger = logger;
	}

	public IClassificationRuleStore GetClassificationRuleStore(object workloadContext)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		if (workloadContext == null)
		{
			ULS.SendTraceTag(18748630u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "SPClassificationRuleStoreFactory.GetClassificationRuleStore :: workloadContext is null.");
			return new SPClassificationRuleStore(Logger, null);
		}
		if (!(workloadContext is IDictionary<string, object> dictionary))
		{
			ULS.SendTraceTag(18748631u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "SPClassificationRuleStoreFactory.GetClassificationRuleStore :: workloadContext is not a dictionary.");
			return new SPClassificationRuleStore(Logger, null);
		}
		string text = null;
		SPSite val = null;
		try
		{
			dictionary.TryGetValue("PolicyCenterSiteUrl", out var value);
			text = value as string;
			if (string.IsNullOrWhiteSpace(text))
			{
				ULS.SendTraceTag(18748632u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "SPClassificationRuleStoreFactory.GetClassificationRuleStore :: compliance policy site url from workload properties is empty or null which is unexpected.");
			}
			else
			{
				ULS.SendTraceTag(18748633u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "SPClassificationRuleStoreFactory.GetClassificationRuleStore :: attempt to open compliance policy center site {0}.", text);
				val = new SPSite(text, SPUserToken.SystemAccount);
			}
			return new SPClassificationRuleStore(Logger, val);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(18748634u, ULSCat.msoulscat_DLC_Policy, ex, "SPClassificationRuleStoreFactory.GetClassificationRuleStore :: exception was thrown. [PolicySiteUrl:{0}]", text);
			throw;
		}
		finally
		{
			if (val != null)
			{
				val.Dispose();
				val = null;
			}
		}
	}
}
