using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Operators;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Ceres.ContentEngine.NlpOperators.Dictionary.Deployment;

[Operator("DictionaryRepositoryWriter", MinOutputCount = 0, MaxOutputCount = 0, Description = "Write dictionary assemblies to the package manager.")]
[Serializable]
public sealed class DictionaryRepositoryWriterOperator : AbstractWriterOperator<DictionaryRepositoryWriterOperator>
{
	[Property(Name = "assemblyName", DisplayName = "Dictionary assembly simple name", Description = "The simple name used when creating the Dictionary assemblies")]
	[PropertySuggestedValue(Value = "somedictionaryname")]
	public string AssemblyName { get; set; }

	[Property(Name = "assemblyMajorVersion", DisplayName = "Dictionary assembly major version", Description = "The major version number used when creating the Dictionary assemblies")]
	[PropertySuggestedValue(Value = "1")]
	public int AssemblyMajorVersion { get; set; }

	[Property(Name = "assemblyMinorVersion", DisplayName = "Dictionary assembly minor version", Description = "The minor version number used when creating the Dictionary assemblies")]
	[PropertySuggestedValue(Value = "0")]
	public int AssemblyMinorVersion { get; set; }

	[Property(Name = "correlationId", DisplayName = "Correlation ID")]
	public string CorrelationId { get; set; }

	[Property(Name = "performanceCounterDictionarySize", DisplayName = "Performance Counter Dictionary Size")]
	public string PerformanceCounterDictionarySize { get; set; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		ValidateAssemblyNameProperty(status);
		ValidateInputSchema(status, inputEdges);
		if (CorrelationId == null)
		{
			CorrelationId = string.Empty;
		}
		status.SetSingleOutput((inputEdges != null && inputEdges.Count == 1) ? inputEdges[0].RecordSetType : null);
	}

	private static void ValidateInputSchema(OperatorStatus status, IEnumerable<Edge> edges)
	{
		if (!InputHasBlobFields(edges))
		{
			status.AddError("No blob fields in input schema");
		}
	}

	internal static bool InputHasBlobFields(IEnumerable<Edge> inputEdges)
	{
		if (inputEdges == null)
		{
			return false;
		}
		foreach (Edge inputEdge in inputEdges)
		{
			if (inputEdge == null || inputEdge.RecordSetType == null || inputEdge.RecordSetType.RecordType == null)
			{
				continue;
			}
			foreach (FieldOccurrence item in (IEnumerable<FieldOccurrence>)inputEdge.RecordSetType.RecordType)
			{
				if (item != null && item.Type is BlobType)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void ValidateAssemblyNameProperty(OperatorStatus status)
	{
		if (string.IsNullOrEmpty(AssemblyName))
		{
			status.AddError("AssemblyName property cannot be null or empty");
		}
	}
}
