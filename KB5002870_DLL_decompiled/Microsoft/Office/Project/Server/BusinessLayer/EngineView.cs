using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class EngineView
{
	private Func<Filter.FieldBase, Property> _convertFieldToProperty;

	private CustomFieldDefinitionCollection _customFieldDefinitions;

	internal EngineView(Func<Filter.FieldBase, Property> convertFieldToProperty, CustomFieldDefinitionCollection cfDefs)
	{
		if (convertFieldToProperty == null)
		{
			throw new ArgumentNullException("convertFieldToProperty");
		}
		_convertFieldToProperty = convertFieldToProperty;
		_customFieldDefinitions = cfDefs;
	}

	internal ViewFilter ConvertToPCSFilter(Filter.IOperator filter)
	{
		if (filter == null)
		{
			return new ViewFilter();
		}
		ViewFilter viewFilter = new ViewFilter();
		viewFilter.filterOperator = ConvertOperator(filter);
		return viewFilter;
	}

	private FilterOperator ConvertOperator(Filter.IOperator filterOp)
	{
		if (filterOp == null)
		{
			throw new Filter.InvalidFilterException("Operator cannot be null");
		}
		if (filterOp is Filter.LogicalOperator logicalOp)
		{
			return ConvertLogicalOperator(logicalOp);
		}
		if (filterOp is Filter.FieldOperator fieldOp)
		{
			return ConvertFieldOperator(fieldOp);
		}
		throw new Filter.InvalidFilterException("Unknown operator type");
	}

	private FilterFieldOperator ConvertFieldOperator(Filter.FieldOperator fieldOp)
	{
		if (fieldOp.Field == null)
		{
			throw new Filter.InvalidFilterException("Field operator must have a field");
		}
		FilterFieldOperator filterFieldOperator = new FilterFieldOperator();
		ConvertFieldMatchType(fieldOp, filterFieldOperator);
		ConvertFieldOperatorType(fieldOp, filterFieldOperator);
		Property property = _convertFieldToProperty(fieldOp.Field);
		if (property == null)
		{
			throw new Filter.InvalidFilterException(string.Format(CultureInfo.InvariantCulture, "Could not convert field {0} to a property", new object[1] { fieldOp.Field }));
		}
		CustomFieldDefinition customFieldDefinition = null;
		if (fieldOp.Field is Filter.CustomField && _customFieldDefinitions != null)
		{
			Guid mdPropUid = Guid.Parse(fieldOp.Field.FieldName);
			customFieldDefinition = _customFieldDefinitions.GetEnterpriseCFDefinition(mdPropUid) ?? _customFieldDefinitions.GetLocalCFDefinitions(mdPropUid).Values.FirstOrDefault();
		}
		filterFieldOperator.PID = (uint)property.WinprojPid;
		filterFieldOperator.operands = new List<string>();
		foreach (object operand in fieldOp.Operands)
		{
			string text = operand as string;
			if (customFieldDefinition != null && customFieldDefinition.LookupTable != null)
			{
				Guid guid = Guid.Parse(text);
				text = ConvertFilterOperandObjectToString(customFieldDefinition.GetDataValueFromLookupTable(guid), customFieldDefinition.ConvType);
			}
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			if (filterFieldOperator.operatorType == FilterFieldOperatorType.Like || filterFieldOperator.operatorType == FilterFieldOperatorType.NotLike)
			{
				StringComparison comparisonType = StringComparison.OrdinalIgnoreCase;
				if (text.StartsWith("%", comparisonType) && text.EndsWith("%", comparisonType))
				{
					text = text.Trim('%');
				}
				else if (text.EndsWith("%", comparisonType))
				{
					text = "^" + text.TrimEnd('%');
				}
				else
				{
					if (!text.StartsWith("%", comparisonType))
					{
						throw new Filter.InvalidFilterException("Like operator is expected to have '%' symbols at the start and/or end of the value");
					}
					text = text.TrimStart('%') + "$";
				}
			}
			switch (property.Type)
			{
			case PropertyType.DurationEng96:
			case PropertyType.WorkEng96:
			{
				if (!int.TryParse(text, out var result2))
				{
					throw new Filter.InvalidFilterException("Failed to parse work or duration value from the filter");
				}
				result2 /= ((property.Type == PropertyType.WorkEng96) ? 1000 : 10);
				int num = result2 % 60;
				result2 /= 60;
				int num2 = result2;
				text = string.Format(CultureInfo.InvariantCulture, "PT{0}H{1}M0", new object[2] { num2, num });
				break;
			}
			case PropertyType.DateEng96:
			case PropertyType.FinishDateEng96:
			{
				if (!int.TryParse(text, out var result))
				{
					throw new Filter.InvalidFilterException("Failed to parse date value from the filter");
				}
				DateTime dateTime = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetDateTime((uint)result);
				text = string.Format(CultureInfo.InvariantCulture, "{0}-{1:D2}-{2:D2}", new object[3] { dateTime.Year, dateTime.Month, dateTime.Day });
				break;
			}
			}
			filterFieldOperator.operands.Add(text);
		}
		return filterFieldOperator;
	}

	private void ConvertFieldMatchType(Filter.FieldOperator fieldOp, FilterFieldOperator pcsOp)
	{
		switch (fieldOp.MatchType)
		{
		case Filter.MatchType.MultiValueAll:
			pcsOp.matchType = FilterMatchType.MultiValueAll;
			break;
		case Filter.MatchType.MultiValueAny:
			pcsOp.matchType = FilterMatchType.MultiValueAny;
			break;
		case Filter.MatchType.SingleValue:
			pcsOp.matchType = FilterMatchType.SingleValue;
			break;
		default:
			throw new Filter.InvalidFilterException("Unknown match type");
		}
	}

	private void ConvertFieldOperatorType(Filter.FieldOperator fieldOp, FilterFieldOperator pcsOp)
	{
		switch (fieldOp.Operation)
		{
		case Filter.FieldOperationType.Contain:
			pcsOp.operatorType = FilterFieldOperatorType.Contain;
			break;
		case Filter.FieldOperationType.Equal:
			pcsOp.operatorType = FilterFieldOperatorType.Equal;
			break;
		case Filter.FieldOperationType.GreaterThan:
			pcsOp.operatorType = FilterFieldOperatorType.GreaterThan;
			break;
		case Filter.FieldOperationType.GreaterThanEqual:
			pcsOp.operatorType = FilterFieldOperatorType.GreaterThanEqual;
			break;
		case Filter.FieldOperationType.IsNotNull:
			pcsOp.operatorType = FilterFieldOperatorType.IsNotNull;
			break;
		case Filter.FieldOperationType.IsNull:
			pcsOp.operatorType = FilterFieldOperatorType.IsNull;
			break;
		case Filter.FieldOperationType.LessThan:
			pcsOp.operatorType = FilterFieldOperatorType.LessThan;
			break;
		case Filter.FieldOperationType.LessThanEqual:
			pcsOp.operatorType = FilterFieldOperatorType.LessThanEqual;
			break;
		case Filter.FieldOperationType.Like:
			pcsOp.operatorType = FilterFieldOperatorType.Like;
			break;
		case Filter.FieldOperationType.NotContain:
			pcsOp.operatorType = FilterFieldOperatorType.NotContain;
			break;
		case Filter.FieldOperationType.NotEqual:
			pcsOp.operatorType = FilterFieldOperatorType.NotEqual;
			break;
		case Filter.FieldOperationType.NotLike:
			pcsOp.operatorType = FilterFieldOperatorType.NotLike;
			break;
		case Filter.FieldOperationType.NotWithin:
			pcsOp.operatorType = FilterFieldOperatorType.NotWithin;
			break;
		case Filter.FieldOperationType.Within:
			pcsOp.operatorType = FilterFieldOperatorType.Within;
			break;
		default:
			throw new Filter.InvalidFilterException("Unknown field operation type");
		}
	}

	private FilterLogicalOperator ConvertLogicalOperator(Filter.LogicalOperator logicalOp)
	{
		if (logicalOp.Operands == null)
		{
			throw new Filter.InvalidFilterException("Logical operator should not be null");
		}
		FilterLogicalOperator filterLogicalOperator = new FilterLogicalOperator();
		ConvertLogicalOperatorType(logicalOp, filterLogicalOperator);
		filterLogicalOperator.operands = new List<FilterOperator>();
		foreach (Filter.IOperator operand in logicalOp.Operands)
		{
			filterLogicalOperator.operands.Add(ConvertOperator(operand));
		}
		return filterLogicalOperator;
	}

	private void ConvertLogicalOperatorType(Filter.LogicalOperator logicalOp, FilterLogicalOperator pcsOp)
	{
		switch (logicalOp.Operation)
		{
		case Filter.LogicalOperationType.And:
			pcsOp.operatorType = FilterLogicalOperatorType.And;
			break;
		case Filter.LogicalOperationType.Or:
			pcsOp.operatorType = FilterLogicalOperatorType.Or;
			break;
		default:
			throw new Filter.InvalidFilterException("Unknown logical operation type");
		}
	}

	private static string ConvertFilterOperandObjectToString(object operand, ConversionType? cfType)
	{
		if (operand == null)
		{
			return string.Empty;
		}
		return cfType switch
		{
			ConversionType.String => (string)operand, 
			ConversionType.Number => System.Convert.ToString((decimal)operand, CultureInfo.InvariantCulture), 
			ConversionType.Cost => System.Convert.ToString((double)operand * 100.0, CultureInfo.InvariantCulture), 
			ConversionType.Duration => System.Convert.ToString((int)operand, CultureInfo.InvariantCulture), 
			ConversionType.Date => GeneralConvert.WinProjDateFromDateTime((DateTime)operand).ToString(CultureInfo.InvariantCulture), 
			_ => throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Unsupported lookup table type '{0}'", new object[1] { cfType })), 
		};
	}
}
