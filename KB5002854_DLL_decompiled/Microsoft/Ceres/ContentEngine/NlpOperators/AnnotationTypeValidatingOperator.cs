using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.ContentEngine.Bundles;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[Serializable]
public abstract class AnnotationTypeValidatingOperator<TOperator> : AbstractExtractingOperator<TOperator> where TOperator : OperatorBase
{
	internal enum DependencyType
	{
		Hard,
		Soft
	}

	protected abstract IEnumerable<string> HardDependencies { get; }

	protected abstract IEnumerable<string> SoftDependencies { get; }

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		//IL_011a: Expected O, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		base.ValidateAndType(status, inputEdges);
		List<DependencyType> list = new List<DependencyType>();
		list.Add(DependencyType.Hard);
		list.Add(DependencyType.Soft);
		List<DependencyType> list2 = list;
		TextualType val = null;
		if (inputEdges.Count > 0)
		{
			IRecordSetTypeDescriptor recordSetType = inputEdges[0].RecordSetType;
			if (recordSetType != null)
			{
				IRecordTypeDescriptor recordType = recordSetType.RecordType;
				if (recordType.Contains(base.InputField) && ((object)recordType[base.InputField].Type).Equals((object)TextualType.Singleton))
				{
					val = (TextualType)recordType[base.InputField].Type;
				}
			}
			else
			{
				status.AddError("The operator " + base.Label + " lacks an input record set descriptor.");
				status.Status = ValidationStatus.Error;
			}
		}
		foreach (DependencyType item in list2)
		{
			try
			{
				foreach (string item2 in GetDependenciesByType(item))
				{
					if (val == null)
					{
						if (item == DependencyType.Hard)
						{
							status.AddWarning(HardDependencyWarning(item2));
						}
						else
						{
							status.AddWarning(SoftDependencyWarning(item2));
						}
					}
				}
			}
			catch (PackageLoadException ex)
			{
				PackageLoadException ex2 = ex;
				status.AddError(string.Format(CultureInfo.InvariantCulture, "Failed to load dependencies. Error loading available languages from configuration bundles ({0}).", new object[1] { ((Exception)(object)ex2).Message }));
			}
		}
	}

	private IEnumerable<string> GetDependenciesByType(DependencyType type)
	{
		return type switch
		{
			DependencyType.Hard => HardDependencies, 
			DependencyType.Soft => SoftDependencies, 
			_ => new List<string>(), 
		};
	}

	public abstract string SoftDependencyWarning(string dependency);

	public abstract string HardDependencyWarning(string dependency);
}
