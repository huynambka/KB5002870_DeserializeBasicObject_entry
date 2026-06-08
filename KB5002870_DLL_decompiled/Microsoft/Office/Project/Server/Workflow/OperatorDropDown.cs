using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Workflow;

internal sealed class OperatorDropDown : StringConverter
{
	private Dictionary<string, ProjectPropertyCompareOperator> m_map;

	public OperatorDropDown()
	{
		m_map = new Dictionary<string, ProjectPropertyCompareOperator>(8);
		m_map.Add(WorkflowHelper.GetString(CultureInfo.CurrentUICulture, "COMPARISON_EQUALS"), ProjectPropertyCompareOperator.Equal);
		m_map.Add(WorkflowHelper.GetString(CultureInfo.CurrentUICulture, "COMPARISON_NOT_EQUALS"), ProjectPropertyCompareOperator.NotEqual);
		m_map.Add(WorkflowHelper.GetString(CultureInfo.CurrentUICulture, "COMPARISON_LESS_THAN"), ProjectPropertyCompareOperator.LessThan);
		m_map.Add(WorkflowHelper.GetString(CultureInfo.CurrentUICulture, "COMPARISON_LESS_THAN_OR_EQUAL"), ProjectPropertyCompareOperator.LessOrEqualThan);
		m_map.Add(WorkflowHelper.GetString(CultureInfo.CurrentUICulture, "COMPARISON_GREATER_THAN"), ProjectPropertyCompareOperator.GreaterThan);
		m_map.Add(WorkflowHelper.GetString(CultureInfo.CurrentUICulture, "COMPARISON_GREATER_THAN_OR_EQUAL"), ProjectPropertyCompareOperator.GreaterOrEqualThan);
		m_map.Add(WorkflowHelper.GetString(CultureInfo.CurrentUICulture, "COMPARISON_CONTAINS"), ProjectPropertyCompareOperator.Contains);
		m_map.Add(WorkflowHelper.GetString(CultureInfo.CurrentUICulture, "COMPARISON_NOT_CONTAINS"), ProjectPropertyCompareOperator.DoesNotContain);
	}

	public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
	{
		return true;
	}

	public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
	{
		return new StandardValuesCollection(m_map.Values);
	}

	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		if (sourceType == typeof(string))
		{
			return true;
		}
		return base.CanConvertFrom(context, sourceType);
	}

	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
	{
		if (destinationType == typeof(string))
		{
			return true;
		}
		return base.CanConvertTo(context, destinationType);
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		if (value is string key)
		{
			m_map.TryGetValue(key, out var value2);
			return value2;
		}
		return base.ConvertFrom(context, culture, value);
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		if (destinationType == typeof(string))
		{
			ProjectPropertyCompareOperator projectPropertyCompareOperator = (ProjectPropertyCompareOperator)value;
			foreach (KeyValuePair<string, ProjectPropertyCompareOperator> item in m_map)
			{
				if (item.Value == projectPropertyCompareOperator)
				{
					return item.Key;
				}
			}
			return m_map.Keys.GetEnumerator().Current;
		}
		return base.ConvertTo(context, culture, value, destinationType);
	}
}
