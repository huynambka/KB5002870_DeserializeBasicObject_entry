using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class BcsShimsAreEnabled : SPHealthAnalysisRule
{
	public override string Summary => SPResource.GetString(CultureInfo.CurrentCulture, "HealthRule_Summary_BcsShimsAreEnabled", new object[0]);

	public override string Explanation => SPResource.GetString(CultureInfo.CurrentCulture, "HealthRule_Explanation_BcsShimsAreEnabled", new object[0]);

	public override string Remedy => SPResource.GetString(CultureInfo.CurrentCulture, "HealthRule_Remedy_BcsShimsAreEnabled", new object[0]);

	public override long KnowledgeBaseArticleId => 983546L;

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

	public override SPHealthCategory Category => (SPHealthCategory)1;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)1;
			val.Scope = (SPHealthCheckScope)0;
			val.ServiceType = typeof(SPTimerService);
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
		{
			ULS.SendTraceTag(402004u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)50, "Checking if BCS connectors are enabled for partitioned BDC");
			foreach (SPServiceProxy item in (SPPersistedObjectCollection<SPServiceProxy>)(object)local.ServiceProxies)
			{
				BdcServiceProxy val = (BdcServiceProxy)(object)((item is BdcServiceProxy) ? item : null);
				if (!((SPPersistedObject)(object)val != (SPPersistedObject)null))
				{
					continue;
				}
				foreach (SPServiceApplicationProxy item2 in (SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)item.ApplicationProxies)
				{
					BdcServiceApplicationProxy val2 = (BdcServiceApplicationProxy)(object)((item2 is BdcServiceApplicationProxy) ? item2 : null);
					if (!((SPPersistedObject)(object)val2 != (SPPersistedObject)null))
					{
						continue;
					}
					try
					{
						if (IsConnectorEnabledOnPartitionedBdc(val2))
						{
							return (SPHealthCheckStatus)1;
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(402005u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)50, "Unable to check if the BCS connector is enabled for BdcServiceApplicationProxy '{0}', Exception : {1}", new object[2]
						{
							((SPPersistedObject)val2).Name,
							ex
						});
						throw;
					}
				}
			}
			ULS.SendTraceTag(402006u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)50, "No BCS connector is enabled for partitioned BDC");
		}
		return (SPHealthCheckStatus)0;
	}

	private bool IsConnectorEnabledOnPartitionedBdc(BdcServiceApplicationProxy proxy)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		SPPartitionOptions partitionOptions = SPServiceApplicationProxyUtilities.GetPartitionOptions((SPServiceApplicationProxy)(object)proxy);
		if ((int)partitionOptions == 1)
		{
			foreach (SystemType value in Enum.GetValues(typeof(SystemType)))
			{
				if ((int)value != 9 && proxy.IsSystemTypeEnabled(value))
				{
					ULS.SendTraceTag(402008u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)20, "BCS connector of SystemType '{0}' is enabled for BdcServiceApplicationProxy '{1}'", new object[2]
					{
						(object)value,
						((SPPersistedObject)proxy).Name
					});
					result = true;
					break;
				}
			}
		}
		return result;
	}
}
