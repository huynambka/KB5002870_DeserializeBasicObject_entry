using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Office.Server.Search.Query.SS14ImsLookup;

[Operator("AlternateAccessMapper", MinInputCount = 1, MaxInputCount = 1, MinOutputCount = 1, MaxOutputCount = 1)]
[Serializable]
public class AlternateAccessMapperOperator : ScopeIteratorOperatorBase<AlternateAccessMapperOperator>
{
	[Property(Name = "urlZoneFieldName")]
	public string UrlZoneFieldName { get; set; }

	[Property(Name = "mappingFieldName")]
	public string MappingFieldName { get; set; }

	[Property(Name = "bucketFieldName")]
	public string BucketFieldName { get; set; }

	[Property(Name = "unEscapeScopeList")]
	public IList<string> UnEscapeScopeList { get; set; }

	public IAlternateUriLookup AlternateUriLookup { get; set; }

	protected override void ValidateProperties(OperatorStatus status, IList<Edge> inputEdges)
	{
		base.ScopeNodeProcessMode = "ScopeNode";
		if (UnEscapeScopeList == null)
		{
			UnEscapeScopeList = new List<string>();
		}
		if (AlternateUriLookup == null)
		{
			AlternateUriLookup = new AlternateUriLookup();
		}
		if (ValidationUtils.ValidatePropertySet(status, UrlZoneFieldName, "urlZoneFieldName"))
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, UrlZoneFieldName, (ITypeDescriptor)(object)BuiltInTypes.Int32Type, inputEdges);
		}
		if (ValidationUtils.ValidatePropertySet(status, BucketFieldName, "bucketFieldName"))
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, BucketFieldName, (ITypeDescriptor)(object)BuiltInTypes.BucketType, inputEdges);
		}
		if (base.OperatorMode.Equals("ScopeIteration", StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		if ((MappingFieldName == null && base.QueryTreeFieldName == null) || (MappingFieldName != null && base.QueryTreeFieldName != null))
		{
			status.AddError(string.Format(CultureInfo.InvariantCulture, "In standalone mode, QueryTreeFieldName and MappingFieldName cannot both be null, or both be set. One and only one of them should be set."));
		}
		else if (MappingFieldName != null && ValidationUtils.ValidatePropertySet(status, MappingFieldName, "mappingFieldName") && ValidationUtils.ValidateInputFieldExists(status, MappingFieldName, inputEdges))
		{
			ITypeDescriptor type = inputEdges[0].RecordSetType.RecordType[MappingFieldName].Type;
			if (!((object)type).Equals((object)BuiltInTypes.StringType) && !((object)type).Equals((object)TextualType.Singleton))
			{
				status.AddError($"Unsupported mapping field type: {type.TypeName}. Supported types are: String and Textual");
			}
		}
	}

	protected override void OnDuplicate(NamedPlugIn copy)
	{
		base.OnDuplicate(copy);
		AlternateAccessMapperOperator alternateAccessMapperOperator = (AlternateAccessMapperOperator)copy;
		alternateAccessMapperOperator.AlternateUriLookup = AlternateUriLookup;
		alternateAccessMapperOperator.OperatorMode = base.OperatorMode;
	}
}
