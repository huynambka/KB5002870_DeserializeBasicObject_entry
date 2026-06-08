using System;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.SearchCore.TenantMapping.Location;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.TenantMapping.CTS;

public class TenantIndexSystemMappingFeedProducer : SingleOutputProducer<TenantIndexSystemMappingFeedOperator>
{
	private TenantIndexSystemMapper mapper;

	private readonly TenantIndexSystemMappingFeedOperator op;

	private readonly IRecordSetTypeDescriptor typeDescriptor;

	private readonly ITenantLocationLookup tenantLocationLookup;

	private readonly SearchServiceApplication ssa;

	private static DateTime scsEnabledLastCheckTime = DateTime.MinValue;

	private static volatile bool scsEnabledInitialized;

	private static volatile bool scsEnabled = true;

	private int isTestRunFieldIndex;

	internal TenantIndexSystemMappingFeedProducer(TenantIndexSystemMappingFeedOperator op, IRecordSetTypeDescriptor typeDescriptor, ITenantLocationLookup tenantLocationLookup, SearchServiceApplication ssa)
	{
		if (op.AbortFeedOnScsEnabled)
		{
			if ((SPPersistedObject)(object)ssa != (SPPersistedObject)null)
			{
				ULS.SendTraceTag(17942110u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, "Flow configured to abort if SCS enabled on SSA " + ((SPPersistedObject)ssa).Name);
			}
			else
			{
				ULS.SendTraceTag(17942111u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, "Flow configured to abort on SSA, but no SSA provided.");
			}
			this.ssa = ssa;
		}
		this.op = op;
		this.typeDescriptor = typeDescriptor;
		this.tenantLocationLookup = tenantLocationLookup;
	}

	protected override void Initialize()
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		((RecordProducerBase<TenantIndexSystemMappingFeedOperator>)(object)this).Initialize();
		mapper = new TenantIndexSystemMapper(tenantLocationLookup, typeDescriptor, ((RecordProducerBase<TenantIndexSystemMappingFeedOperator>)(object)this).OutputType, op.TenantIdField, op.IndexSystemField, op.ScratchIndexSystemField, ((RecordProducerBase<TenantIndexSystemMappingFeedOperator>)(object)this).InputProperties.RecordSetType.RecordType.Count);
		isTestRunFieldIndex = typeDescriptor.RecordType.Position(op.IsTestRunField);
		((RecordProducerBase<TenantIndexSystemMappingFeedOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<TenantIndexSystemMappingFeedOperator>)(object)this).OutputType, (IRecord)(object)mapper.PrimaryRecord);
	}

	public override void ProcessRecord(IRecord record)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (op.AbortFeedOnScsEnabled)
		{
			bool? nullableBooleanValue = ((IBooleanField)((IFieldTuple)record)[isTestRunFieldIndex]).NullableBooleanValue;
			if (!nullableBooleanValue.HasValue || !nullableBooleanValue.Value)
			{
				ThrowOnScsEnabled();
			}
		}
		base.SetNextRecord(mapper.ProcessRecord(record));
	}

	private void ThrowOnScsEnabled()
	{
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		DateTime utcNow = DateTime.UtcNow;
		if (utcNow - scsEnabledLastCheckTime > TimeSpan.FromMinutes(15.0))
		{
			if (scsEnabledInitialized)
			{
				scsEnabledLastCheckTime = utcNow;
			}
			bool flag = false;
			try
			{
				if ((SPPersistedObject)(object)ssa != (SPPersistedObject)null)
				{
					ULS.SendTraceTag(17942112u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Checking for SCS in " + ((SPPersistedObject)ssa).Name);
					if (SearchAdminUtils.IsAzurePluginConfigured(ssa))
					{
						flag = (scsEnabled = true);
					}
				}
				if (!flag)
				{
					ULS.SendTraceTag(17942113u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "No configuration for SCS found in SSA");
					scsEnabled = false;
				}
				scsEnabledInitialized = true;
				scsEnabledLastCheckTime = utcNow;
				Thread.MemoryBarrier();
				ULS.SendTraceTag(17942114u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Check for SCS completed (current state: {0}, last check {1:u})", new object[2] { scsEnabled, scsEnabledLastCheckTime });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17942115u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, "Failed to determine SCS state: message {0}", new object[1] { ex.Message });
				throw Extensions.PreserveStackTrace(ex);
			}
		}
		if (scsEnabled)
		{
			throw new EvaluationException("Flow is not to be used with SCS.");
		}
	}
}
