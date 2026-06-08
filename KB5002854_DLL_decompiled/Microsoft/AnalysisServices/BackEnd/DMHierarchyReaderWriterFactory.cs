using System;
using System.Collections.Generic;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public static class DMHierarchyReaderWriterFactory
{
	public static IReader<DataModelingHierarchyCollection, DataModelingHierarchy> GetHierarchyCollectionReader(DataModelingSandbox sandbox, CompatibilityType compatType)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		if (sandbox.IsTabularMetadata)
		{
			return new DMHierarchyReaderTabular();
		}
		int clientCompatLevel = sandbox.ClientCompatLevel;
		if (((int)compatType == 0 && clientCompatLevel <= 200) || ((int)compatType == 1 && clientCompatLevel <= 1100))
		{
			return new DMHierarchyReaderDenali();
		}
		if (((int)compatType == 0 && clientCompatLevel >= 300) || ((int)compatType == 1 && clientCompatLevel >= 1103))
		{
			return new DMHierarchyReaderO15();
		}
		throw new ArgumentException();
	}

	public static IWriter<ICollection<DataModelingHierarchy>, DataModelingHierarchy> GetHierarchyCollectionWriter(DataModelingTable table, int compatLevel, CompatibilityType compatType)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		if (table.Sandbox.IsTabularMetadata)
		{
			return new DMHierarchyWriterTabular(table);
		}
		if (((int)compatType == 0 && compatLevel == 200) || ((int)compatType == 1 && compatLevel == 1100))
		{
			return new DMHierarchyWriterDenali((DataModelingTableAmo)table);
		}
		if (((int)compatType == 0 && compatLevel >= 300) || ((int)compatType == 1 && compatLevel >= 1103))
		{
			return new DMHierarchyWriterO15((DataModelingTableAmo)table);
		}
		throw new ArgumentException();
	}

	public static ICleaner<DataModelingHierarchyCollection, DataModelingHierarchy> GetHierarchyCollectionCleaner(int compatLevel, CompatibilityType compatType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		if (((int)compatType == 0 && compatLevel >= 100) || ((int)compatType == 1 && compatLevel >= 1050))
		{
			return new DMHierarchyCleanerDenali();
		}
		throw new ArgumentException();
	}
}
