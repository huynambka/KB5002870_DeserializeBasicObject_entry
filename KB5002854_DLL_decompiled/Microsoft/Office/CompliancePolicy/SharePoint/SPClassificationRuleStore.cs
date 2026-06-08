using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Office.CompliancePolicy.Classification;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public sealed class SPClassificationRuleStore : InMemoryClassificationRuleStore
{
	private const string LoggingClientId = "SPClassificationRuleStore";

	public SPClassificationRuleStore()
		: this(new SPExecutionLog(), null)
	{
	}

	public SPClassificationRuleStore(ExecutionLog logger)
		: this(logger, null)
	{
	}

	public SPClassificationRuleStore(ExecutionLog logger, object workloadContext)
	{
		//IL_01d2: Expected O, but got Unknown
		if (logger == null)
		{
			throw new ArgumentNullException("logger");
		}
		bool flag = SPClassificationUtils.IsCustomClassificationEnabled();
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "SPClassificationRuleStore[CustomClassificationEnabled:{0},NullContext:{1}]", new object[2]
		{
			flag,
			workloadContext == null
		}), TaggingUtilities.ReserveTag(18162817u), TaggingUtilities.ReserveTag(18162818u), TaggingUtilities.ReserveTag(18162819u), (SPLogType)1);
		Dictionary<Guid, IEnumerable<Stream>> dictionary = new Dictionary<Guid, IEnumerable<Stream>>();
		try
		{
			bool flag2 = false;
			Stream builtInDlpSensitiveInformationCollectionStream = ClassificationUtils.GetBuiltInDlpSensitiveInformationCollectionStream();
			if (builtInDlpSensitiveInformationCollectionStream != null)
			{
				dictionary.Add(ClassificationUtils.OobRulePackId, new List<Stream> { builtInDlpSensitiveInformationCollectionStream });
			}
			if (flag)
			{
				try
				{
					if (workloadContext == null)
					{
						logger.LogError("SPClassificationRuleStore", null, null, null, "workloadContext is null.");
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18162820u), "workloadContext is null.");
						flag2 = true;
					}
					else
					{
						SPSite val = (SPSite)((workloadContext is SPSite) ? workloadContext : null);
						if (val == null)
						{
							logger.LogError("SPClassificationRuleStore", null, null, null, "Workload context object is not SPSite.", new KeyValuePair<string, object>("Type", workloadContext.GetType().FullName));
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18162821u), "Workload context object is not SPSite.", new Dictionary<string, object> { 
							{
								"Type",
								workloadContext.GetType().FullName
							} });
							flag2 = true;
						}
						else
						{
							Guid? msoTenantId = SPComplianceUtility.GetMsoTenantId(val);
							if (!msoTenantId.HasValue || msoTenantId.Value == Guid.Empty)
							{
								sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19923608u), "Failed to get tenant id");
								flag2 = true;
							}
							else
							{
								Stream customSensitiveTypeStream = SPClassificationUtils.GetCustomSensitiveTypeStream(val);
								if (customSensitiveTypeStream != null)
								{
									dictionary.Add(msoTenantId.Value, new List<Stream> { customSensitiveTypeStream });
								}
							}
						}
					}
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					string contextData = string.Format(CultureInfo.InvariantCulture, "Getting custom sensitive type definition thrown exception.");
					logger.LogOneEntry(TaggingUtilities.ReserveTag(19257291u), "SPClassificationRuleStore", null, null, ExecutionLog.EventType.Error, null, contextData, (Exception)(object)ex2, null);
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18162822u), (Exception)(object)ex2);
					flag2 = true;
				}
			}
			Initialize(dictionary);
			if (!flag2)
			{
				sPReliabilityMonitor.Success();
			}
		}
		finally
		{
			foreach (KeyValuePair<Guid, IEnumerable<Stream>> item in dictionary)
			{
				IEnumerable<Stream> value = item.Value;
				if (value == null)
				{
					continue;
				}
				foreach (Stream item2 in value)
				{
					item2?.Dispose();
				}
			}
		}
	}
}
