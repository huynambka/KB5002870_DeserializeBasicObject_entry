using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Workflow;

internal sealed class UpdateProjectStageStatusFieldDropDown : StringConverter
{
	private Dictionary<string, UpdateProjectStageStatusFieldValue> m_map;

	public UpdateProjectStageStatusFieldDropDown()
	{
		m_map = new Dictionary<string, UpdateProjectStageStatusFieldValue>(3);
		m_map.Add(WorkflowHelper.GetString(CultureInfo.CurrentUICulture, "UPDATE_STAGE_STATUS_NONE"), UpdateProjectStageStatusFieldValue.None);
		m_map.Add(WorkflowHelper.GetString(CultureInfo.CurrentUICulture, "UPDATE_STAGE_STATUS_WAITING_FOR_INPUT"), UpdateProjectStageStatusFieldValue.WaitingForInput);
		m_map.Add(WorkflowHelper.GetString(CultureInfo.CurrentUICulture, "UPDATE_STAGE_STATUS_WAITING_FOR_APPROVAL"), UpdateProjectStageStatusFieldValue.WaitingForApproval);
		m_map.Add(WorkflowHelper.GetString(CultureInfo.CurrentUICulture, "UPDATE_STAGE_STATUS_WORKFLOW_PROCESSING"), UpdateProjectStageStatusFieldValue.WorkflowProcessing);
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
			UpdateProjectStageStatusFieldValue updateProjectStageStatusFieldValue = (UpdateProjectStageStatusFieldValue)value;
			foreach (KeyValuePair<string, UpdateProjectStageStatusFieldValue> item in m_map)
			{
				if (item.Value == updateProjectStageStatusFieldValue)
				{
					return item.Key;
				}
			}
			return m_map.Keys.GetEnumerator().Current;
		}
		return base.ConvertTo(context, culture, value, destinationType);
	}
}
