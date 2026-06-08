using System.Collections.ObjectModel;
using System.Reflection;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Ceres.Evaluation.Operators;

public struct PropertyWrapper
{
	public ReadOnlyCollection<ParameterInfo> Info { get; private set; }

	public PropertyAttribute Attribute { get; set; }

	public PropertyWrapper(ReadOnlyCollection<ParameterInfo> parameterInformation)
	{
		this = default(PropertyWrapper);
		Info = parameterInformation;
	}

	public override bool Equals(object obj)
	{
		PropertyWrapper other = (PropertyWrapper)obj;
		return Equals(other);
	}

	public override int GetHashCode()
	{
		int num = Attribute.GetHashCode();
		foreach (ParameterInfo item in Info)
		{
			num ^= item.GetHashCode();
		}
		return num;
	}

	public bool Equals(PropertyWrapper other)
	{
		if (!other.Attribute.Equals(Attribute))
		{
			return false;
		}
		int num = 0;
		foreach (ParameterInfo item in Info)
		{
			if (!item.Equals(other.Info[num]))
			{
				return false;
			}
			num++;
		}
		return true;
	}

	public static bool operator ==(PropertyWrapper wrapper1, PropertyWrapper wrapper2)
	{
		return wrapper1.Equals(wrapper2);
	}

	public static bool operator !=(PropertyWrapper wrapper1, PropertyWrapper wrapper2)
	{
		return !wrapper1.Equals(wrapper2);
	}
}
