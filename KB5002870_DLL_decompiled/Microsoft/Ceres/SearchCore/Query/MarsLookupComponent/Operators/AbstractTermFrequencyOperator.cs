using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;

[Serializable]
public abstract class AbstractTermFrequencyOperator<T> : TypedOperatorBase<T> where T : AbstractTermFrequencyOperator<T>
{
	private string frequencyFieldName = "Frequency";

	private string termFieldName = "Term";

	[Property(Name = "tenantIdFieldName")]
	public string TenantIdFieldName { get; set; }

	[Property(Name = "indexSystemNameFieldName")]
	public string IndexSystemNameFieldName { get; set; }

	[Property(Name = "frequencyFieldName", DefaultValue = "Frequency")]
	public string FrequencyFieldName
	{
		get
		{
			return frequencyFieldName;
		}
		set
		{
			frequencyFieldName = value;
		}
	}

	[Property(Name = "termFieldName")]
	public string TermFieldName
	{
		get
		{
			return termFieldName;
		}
		set
		{
			termFieldName = value;
		}
	}

	[Property(Name = "fullTextIndexName")]
	public string FullTextIndexName { get; set; }

	[Property(Name = "returnOccurrences")]
	public bool ReturnOccurrences { get; set; }

	internal int[] SourcesPositions
	{
		get
		{
			IList<int> list = new List<int>(2);
			IRecordTypeDescriptor recordType = base.SingleInput.RecordSetType.RecordType;
			if (!string.IsNullOrWhiteSpace(TenantIdFieldName))
			{
				int num = recordType.Position(TenantIdFieldName);
				if (num > -1)
				{
					list.Add(num);
				}
			}
			if (!string.IsNullOrWhiteSpace(IndexSystemNameFieldName))
			{
				int num2 = recordType.Position(IndexSystemNameFieldName);
				if (num2 > -1)
				{
					list.Add(num2);
				}
			}
			return list.ToArray();
		}
	}

	protected abstract TransformationSpecification BuildResultType(OperatorStatus status, IList<Edge> inputEdges);

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (inputEdges == null || inputEdges.Count != 1)
		{
			status.AddError("The term frequency operator requires exactly one input.");
			return;
		}
		IRecordTypeDescriptor recordType = base.SingleInput.RecordSetType.RecordType;
		if (!string.IsNullOrWhiteSpace(TenantIdFieldName))
		{
			int num = recordType.Position(TenantIdFieldName);
			if (num > -1)
			{
				FieldOccurrence val = recordType[num];
				if (val.Type != MarsLookupUtils.TenantIdFieldType)
				{
					status.AddError(string.Format(CultureInfo.InvariantCulture, "Tenant id field is of the wrong type {0}. Should be {1}", new object[2]
					{
						val.Type,
						MarsLookupUtils.TenantIdFieldType
					}));
				}
			}
			else
			{
				status.AddError(string.Format(CultureInfo.InvariantCulture, "Tenant id field with name {0} does not exist in input.", new object[1] { TenantIdFieldName }));
			}
		}
		if (string.IsNullOrWhiteSpace(IndexSystemNameFieldName))
		{
			status.AddError("Index system field name not specified.");
		}
		else
		{
			int num2 = recordType.Position(IndexSystemNameFieldName);
			if (num2 > -1)
			{
				FieldOccurrence val2 = recordType[num2];
				if (val2.Type != MarsLookupUtils.IndexSystemNameFieldType)
				{
					status.AddError(string.Format(CultureInfo.InvariantCulture, "Index system name field is of the wrong type {0}. Should be {1}", new object[2]
					{
						val2.Type,
						MarsLookupUtils.IndexSystemNameFieldType
					}));
				}
			}
			else
			{
				status.AddError(string.Format(CultureInfo.InvariantCulture, "Index system name field with name {0} does not exist in input.", new object[1] { IndexSystemNameFieldName }));
			}
		}
		status.SetSingleOutput(BuildResultType(status, inputEdges).MakeOutputType());
	}
}
