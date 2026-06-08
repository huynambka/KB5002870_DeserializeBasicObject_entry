using System;
using System.Collections;
using System.Runtime.Serialization;
using Microsoft.PerformancePoint.Common.Calculation;

namespace Microsoft.PerformancePoint.Scorecards.Common.Calculation;

[Serializable]
public class SimpleVariableResolverNV : Hashtable, IVariableResolver
{
	public SimpleVariableResolverNV()
		: base(StringComparer.OrdinalIgnoreCase)
	{
	}

	protected SimpleVariableResolverNV(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public void Register(string variableName)
	{
	}

	public object Resolve(string variableName)
	{
		try
		{
			return this[variableName];
		}
		catch
		{
			return null;
		}
	}

	public void CopyTo(string[] array, int index)
	{
		((ICollection)this).CopyTo((Array)array, index);
	}

	public void Assign(string variableName, object newValue)
	{
		if (newValue == null)
		{
			throw new ArgumentNullException("newValue");
		}
		this[variableName] = newValue.ToString();
	}
}
