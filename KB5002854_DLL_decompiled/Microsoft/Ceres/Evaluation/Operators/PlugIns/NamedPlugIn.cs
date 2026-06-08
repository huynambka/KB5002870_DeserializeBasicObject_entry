using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Ceres.Evaluation.DataModel.Types;

namespace Microsoft.Ceres.Evaluation.Operators.PlugIns;

[Serializable]
public abstract class NamedPlugIn
{
	private static readonly IDictionary<Type, Func<NamedPlugIn, NamedPlugIn>> duplicateFunctionMap = new Dictionary<Type, Func<NamedPlugIn, NamedPlugIn>>();

	private static readonly IDictionary<Type, Func<NamedPlugIn, string>> toParamStringFunctionMap = new Dictionary<Type, Func<NamedPlugIn, string>>();

	private static readonly IDictionary<Type, IDictionary<string, Func<NamedPlugIn, string>>> propertyToStringFunctionMap = new Dictionary<Type, IDictionary<string, Func<NamedPlugIn, string>>>();

	private static readonly IDictionary<Type, IDictionary<string, Func<NamedPlugIn, string>>> propertyValueToStringFunctionMap = new Dictionary<Type, IDictionary<string, Func<NamedPlugIn, string>>>();

	private string name;

	private string namespaceValue;

	private PlugInStatus plugInStatus;

	public string Name
	{
		get
		{
			if (name == null)
			{
				GenerateNameAndNamespace();
			}
			return name;
		}
	}

	public string Namespace
	{
		get
		{
			if (namespaceValue == null)
			{
				GenerateNameAndNamespace();
			}
			return namespaceValue;
		}
	}

	protected NamedPlugIn()
	{
		plugInStatus = new PlugInStatus(this);
	}

	private void GenerateNameAndNamespace()
	{
		if (GetType().GetCustomAttributes(typeof(NamedPlugInAttribute), inherit: true) is NamedPlugInAttribute[] array && array.Length > 0)
		{
			name = array[0].Name;
			namespaceValue = array[0].Namespace;
		}
		else
		{
			name = string.Empty;
		}
		if (string.IsNullOrEmpty(namespaceValue))
		{
			namespaceValue = GetType().Namespace;
		}
	}

	public override string ToString()
	{
		toParamStringFunctionMap.TryGetValue(GetType(), out var value);
		if (value == null)
		{
			value = OperatorMethodGenerator.CreateToParameterString(GetType());
			toParamStringFunctionMap[GetType()] = value;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (!string.IsNullOrEmpty(Namespace))
		{
			stringBuilder.Append(Namespace).Append('.');
		}
		stringBuilder.Append(Name).Append('(');
		stringBuilder.Append(value(this));
		stringBuilder.Append(')');
		return stringBuilder.ToString();
	}

	public sealed override bool Equals(object obj)
	{
		if (obj != null)
		{
			return obj == this;
		}
		return false;
	}

	public sealed override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public virtual NamedPlugIn Duplicate()
	{
		duplicateFunctionMap.TryGetValue(GetType(), out var value);
		if (value == null)
		{
			value = OperatorMethodGenerator.CreateMakeDuplicate<NamedPlugIn>(GetType());
			duplicateFunctionMap[GetType()] = value;
		}
		NamedPlugIn namedPlugIn = value(this);
		OnDuplicate(namedPlugIn);
		return namedPlugIn;
	}

	public ValidationStatus GetStatus()
	{
		return plugInStatus.Status;
	}

	public IEnumerable<PlugInStatusMessage> GetStatusMessages()
	{
		return plugInStatus.StatusMessages;
	}

	public string PropertyValueToString(string propertyName)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		Type type = GetType();
		if (!propertyValueToStringFunctionMap.TryGetValue(type, out var value))
		{
			value = OperatorMethodGenerator.CreateParameterValueToStringDictionary(type);
			propertyValueToStringFunctionMap[type] = value;
		}
		if (value.TryGetValue(propertyName, out var value2))
		{
			return value2(this);
		}
		throw new SchemaException("Property: " + propertyName + " does not exist in type: " + type);
	}

	public string PropertyToString(string propertyName)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		Type type = GetType();
		propertyToStringFunctionMap.TryGetValue(type, out var value);
		if (value == null)
		{
			value = OperatorMethodGenerator.CreateParameterToStringDictionary(type);
			propertyToStringFunctionMap[type] = value;
		}
		value.TryGetValue(propertyName, out var value2);
		if (value2 != null)
		{
			return value2(this);
		}
		throw new SchemaException("Property: " + propertyName + " does not exist in type: " + type);
	}

	public bool PropertyEquals(NamedPlugIn other)
	{
		if (other.GetType().Equals(GetType()))
		{
			return other.ToString().Equals(ToString());
		}
		return false;
	}

	public void Validate()
	{
		Validate(plugInStatus);
		if (GetStatus() != ValidationStatus.Error)
		{
			plugInStatus.Status = ValidationStatus.Ok;
		}
	}

	protected abstract void Validate(PlugInStatus status);

	protected void SetStatusObject(PlugInStatus newStatusObject)
	{
		plugInStatus = newStatusObject;
	}

	protected void ClearStatusObject()
	{
		plugInStatus.Clear();
	}

	protected virtual void OnDuplicate(NamedPlugIn copy)
	{
	}
}
