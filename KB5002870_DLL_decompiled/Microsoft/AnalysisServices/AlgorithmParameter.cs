using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("43F3DB34-4346-4848-BB4B-5C329A656E19")]
public sealed class AlgorithmParameter : ICloneable
{
	internal AlgorithmParameterCollection owningCollection;

	private string name;

	private object theValue;

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			if (name != value)
			{
				if (owningCollection != null)
				{
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("Name", typeof(AlgorithmParameter).Name));
				}
				name = Utils.Trim(value);
			}
		}
	}

	public object Value
	{
		get
		{
			return theValue;
		}
		set
		{
			theValue = value;
		}
	}

	object ICloneable.Clone()
	{
		return CopyTo(new AlgorithmParameter());
	}

	public AlgorithmParameter()
	{
	}

	public AlgorithmParameter(string name, object value)
	{
		this.name = name;
		theValue = value;
	}

	public AlgorithmParameter CopyTo(AlgorithmParameter obj)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		if (obj == this)
		{
			throw new InvalidOperationException(SR.Copy_DestinationIsSelf);
		}
		obj.Name = Name;
		obj.Value = Value;
		return obj;
	}

	public AlgorithmParameter Clone()
	{
		return CopyTo(new AlgorithmParameter());
	}
}
