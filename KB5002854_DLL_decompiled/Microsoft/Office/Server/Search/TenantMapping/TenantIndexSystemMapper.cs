using System;
using System.Globalization;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.SearchCore.TenantMapping.Location;
using Microsoft.Ceres.SearchCore.Utils.Topology;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.TenantMapping;

internal sealed class TenantIndexSystemMapper
{
	internal sealed class IndexSystemNotFoundException : Exception
	{
		public IndexSystemNotFoundException(Guid tenantId)
			: base(string.Concat("Unable to map tenant ", tenantId, " to an index system. No index systems configured?"))
		{
		}
	}

	private readonly ITenantLocationLookup lookup;

	private readonly int tenantIdFieldPos;

	private readonly int indexSystemFieldPos;

	private readonly int scratchIndexSystemFieldPos = -1;

	private readonly int inputFieldCount;

	private readonly bool allowForwardingWithNoIndexSystems;

	internal IUpdateableRecord PrimaryRecord { get; private set; }

	public TenantIndexSystemMapper(ITenantLocationLookup lookup, IRecordSetTypeDescriptor inputType, IRecordSetTypeDescriptor outputType, string tenantIdFieldName, string indexSystemFieldName, string scratchIndexSystemFieldName, int inputFieldCount, bool allowForwardingWithNoSystems = false)
	{
		allowForwardingWithNoIndexSystems = allowForwardingWithNoSystems;
		this.lookup = lookup;
		tenantIdFieldPos = inputType.RecordType.Position(tenantIdFieldName);
		indexSystemFieldPos = outputType.RecordType.Position(indexSystemFieldName);
		if (scratchIndexSystemFieldName != null)
		{
			scratchIndexSystemFieldPos = outputType.RecordType.Position(scratchIndexSystemFieldName);
		}
		this.inputFieldCount = inputFieldCount;
		IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(outputType.RecordType);
		PrimaryRecord = val.CreateUpdatableRecord();
	}

	private Guid? GetTenantId(IRecord record)
	{
		IField obj = ((IFieldTuple)record)[tenantIdFieldPos];
		IGuidField val = (IGuidField)(object)((obj is IGuidField) ? obj : null);
		if (val != null)
		{
			return val.GuidValue;
		}
		return null;
	}

	private void SetIndexSystem(IRecord record, SearchIndexSystemInfo indexSystem, int fieldPos)
	{
		IField obj = ((IFieldTuple)record)[fieldPos];
		IUpdateableStringField val = (IUpdateableStringField)(object)((obj is IUpdateableStringField) ? obj : null);
		if (val != null)
		{
			val.StringValue = ((indexSystem != null) ? indexSystem.IndexSystemName : null);
		}
	}

	public IRecord ProcessRecord(IRecord source)
	{
		try
		{
			Guid? tenantId = GetTenantId(source);
			if (!tenantId.HasValue)
			{
				return ForwardWithNoIndexSystem(source);
			}
			TenantLocation tenantLocation = lookup.GetTenantLocation(tenantId.Value);
			if (tenantLocation == null || tenantLocation.IndexSystem == null)
			{
				if (allowForwardingWithNoIndexSystems)
				{
					ULS.SendTraceTag(19714893u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "No tenant location/index system found for local constellations. Allow forwarding with no index systems is enabled.");
					return ForwardWithNoIndexSystem(source);
				}
				throw new IndexSystemNotFoundException(tenantId.Value);
			}
			return ForwardWithIndexSystem(source, tenantLocation.IndexSystem, tenantLocation.ScratchIndexSystem);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4468827u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Exception in Tenant Mapping operator: {0}: {1}.", new object[2]
			{
				ex.GetType(),
				ex.StackTrace
			}));
			throw;
		}
	}

	private string ToString(SearchIndexSystemInfo indexSystem)
	{
		if (indexSystem == null)
		{
			return "(null)";
		}
		return ((object)indexSystem).ToString();
	}

	private IRecord ForwardWithIndexSystem(IRecord source, SearchIndexSystemInfo indexSystem, SearchIndexSystemInfo scratchIndexSystem)
	{
		PrimaryRecord.UpdateFrom(source, inputFieldCount);
		SetIndexSystem((IRecord)(object)PrimaryRecord, indexSystem, indexSystemFieldPos);
		if (scratchIndexSystemFieldPos != -1)
		{
			SetIndexSystem((IRecord)(object)PrimaryRecord, scratchIndexSystem, scratchIndexSystemFieldPos);
		}
		ULS.SendTraceTag(4468828u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Mapping operator selected index systems: {0},{1} for tenant {2}", new object[3]
		{
			ToString(indexSystem),
			ToString(scratchIndexSystem),
			GetTenantId(source)
		}));
		return (IRecord)(object)PrimaryRecord;
	}

	private IRecord ForwardWithNoIndexSystem(IRecord source)
	{
		return ForwardWithIndexSystem(source, null, null);
	}
}
