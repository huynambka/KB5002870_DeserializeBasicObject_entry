using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

[Serializable]
public abstract class ScopeIteratorOperatorBase<T> : TypedOperatorBase<T> where T : ScopeIteratorOperatorBase<T>
{
	protected const string OperatorModePropertyName = "operatorMode";

	protected const string QueryTreeFieldNamePropertyName = "queryTreeFieldName";

	protected const string ScopesProviderPropertyName = "scopesProvider";

	protected const string SchemaProviderArgumentsPropertyName = "schemaProviderArguments";

	protected const string ScopeInputFieldNamePropertyName = "scopeInputFieldName";

	protected const string ScopesPropertyName = "scopes";

	protected const string ScopeNodeProcessModePropertyName = "scopeNodeProcessMode";

	protected const string DefaultOperatorMode = "ScopeIteration";

	protected const string DefaultScopesProvider = "None";

	protected const string DefaultScopeNodeProcessMode = "ChildNode";

	private Dictionary<string, string> schemaProviderArguments;

	private readonly HashSet<string> supportedSchemaProviderArguments = new HashSet<string> { "ScopeFilter", "TenantIdFieldName", "SiteCollectionIdFieldName", "IndexSystemFieldName", "ProcessAllButSpecifiedScopes" };

	[Property(Name = "operatorMode")]
	public string OperatorMode { get; set; }

	[Property(Name = "queryTreeFieldName", Role = "InputField")]
	public string QueryTreeFieldName { get; set; }

	[Property(Name = "scopesProvider")]
	public string ScopesProvider { get; set; }

	[Property(Name = "schemaProviderArguments")]
	public IDictionary<string, string> SchemaProviderArguments
	{
		get
		{
			return schemaProviderArguments ?? new Dictionary<string, string>();
		}
		set
		{
			if (value != null && value.Count > 0)
			{
				schemaProviderArguments = new Dictionary<string, string>(value);
			}
		}
	}

	[Property(Name = "scopeInputFieldName", Role = "InputField")]
	public string ScopeInputFieldName { get; set; }

	[Property(Name = "scopes")]
	public IList<string> Scopes { get; set; }

	[Property(Name = "scopeNodeProcessMode")]
	public string ScopeNodeProcessMode { get; set; }

	protected sealed override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			ValidateBaseProperties(status, inputEdges);
			ValidateProperties(status, inputEdges);
			GenerateOutputSchema(status, inputEdges);
		}
	}

	protected abstract void ValidateProperties(OperatorStatus status, IList<Edge> inputEdges);

	private void ValidateBaseProperties(OperatorStatus status, IList<Edge> inputEdges)
	{
		ValidateOperatorMode(status);
		ValidateQueryTreeField(status, inputEdges);
		ValidateScopesProviderAndRelatedProperties(status, inputEdges);
		ValidateScopeNodeProcessMode(status);
	}

	private void ValidateOperatorMode(OperatorStatus status)
	{
		if (OperatorMode == null)
		{
			OperatorMode = "ScopeIteration";
		}
		if (!OperatorMode.Equals("Standalone", StringComparison.OrdinalIgnoreCase) && !OperatorMode.Equals("ScopeIteration", StringComparison.OrdinalIgnoreCase))
		{
			status.AddError(string.Format(CultureInfo.InvariantCulture, "The '{0}' property contains unsupported value '{1}'.", new object[2] { "operatorMode", OperatorMode }));
		}
	}

	private void ValidateQueryTreeField(OperatorStatus status, IList<Edge> inputEdges)
	{
		if ((!OperatorMode.Equals("Standalone", StringComparison.OrdinalIgnoreCase) || QueryTreeFieldName != null) && ValidationUtils.ValidatePropertySet(status, QueryTreeFieldName, "queryTreeFieldName"))
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, QueryTreeFieldName, (ITypeDescriptor)(object)TreeNodeType.Instance, inputEdges);
		}
	}

	private void ValidateScopesProviderAndRelatedProperties(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (ScopesProvider == null)
		{
			ScopesProvider = "None";
		}
		if (ScopesProvider.Equals("Schema", StringComparison.OrdinalIgnoreCase))
		{
			if (!ValidationUtils.ValidatePropertySet(status, SchemaProviderArguments, "schemaProviderArguments"))
			{
				return;
			}
			bool flag = false;
			string text = string.Empty;
			foreach (KeyValuePair<string, string> schemaProviderArgument in SchemaProviderArguments)
			{
				if (!supportedSchemaProviderArguments.Contains(schemaProviderArgument.Key))
				{
					flag = true;
					text = schemaProviderArgument.Key;
					break;
				}
			}
			if (flag)
			{
				status.AddError(string.Format(CultureInfo.InvariantCulture, "The '{0}' property contains unsupported schema provider argument '{1}'.", new object[2] { "schemaProviderArguments", text }));
			}
		}
		else if (ScopesProvider.Equals("InputField", StringComparison.OrdinalIgnoreCase))
		{
			if (ValidationUtils.ValidatePropertySet(status, ScopeInputFieldName, "scopeInputFieldName"))
			{
				ValidationUtils.ValidateTypedInputFieldExistence(status, ScopeInputFieldName, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType), inputEdges);
			}
		}
		else if (ScopesProvider.Equals("Property", StringComparison.OrdinalIgnoreCase))
		{
			ValidationUtils.ValidatePropertySet(status, Scopes, "scopes");
		}
		else if (!ScopesProvider.Equals("None", StringComparison.OrdinalIgnoreCase))
		{
			status.AddError(string.Format(CultureInfo.InvariantCulture, "The '{0}' property contains unsupported value '{1}'.", new object[2] { "scopesProvider", ScopesProvider }));
		}
	}

	private void ValidateScopeNodeProcessMode(OperatorStatus status)
	{
		if (ScopeNodeProcessMode == null)
		{
			ScopeNodeProcessMode = "ChildNode";
		}
		if (!ScopeNodeProcessMode.Equals("ScopeNode", StringComparison.OrdinalIgnoreCase) && !ScopeNodeProcessMode.Equals("ChildNode", StringComparison.OrdinalIgnoreCase))
		{
			status.AddError(string.Format(CultureInfo.InvariantCulture, "The '{0}' property contains unsupported value '{1}'.", new object[2] { "scopeNodeProcessMode", ScopeNodeProcessMode }));
		}
	}

	private void GenerateOutputSchema(OperatorStatus status, IList<Edge> inputEdges)
	{
		IRecordTypeDescriptor val = null;
		val = inputEdges[0].RecordSetType.RecordType;
		IRecordSetTypeDescriptor singleOutput = RecordSetTypeDescriptors.Create(val, inputEdges[0].RecordSetType.SortedPrefix);
		status.SetSingleOutput(singleOutput);
	}
}
