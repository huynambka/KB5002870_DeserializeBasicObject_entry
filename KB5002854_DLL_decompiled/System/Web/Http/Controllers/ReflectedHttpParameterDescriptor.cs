using System.Collections.ObjectModel;
using System.Reflection;
using System.Web.Http.Internal;

namespace System.Web.Http.Controllers;

public class ReflectedHttpParameterDescriptor : HttpParameterDescriptor
{
	private ParameterInfo _parameterInfo;

	public override object DefaultValue
	{
		get
		{
			if (ParameterInfo.TryGetDefaultValue(out var value))
			{
				return value;
			}
			return base.DefaultValue;
		}
	}

	public ParameterInfo ParameterInfo
	{
		get
		{
			return _parameterInfo;
		}
		set
		{
			if (value == null)
			{
				throw Error.PropertyNull();
			}
			_parameterInfo = value;
		}
	}

	public override bool IsOptional => ParameterInfo.IsOptional;

	public override string ParameterName => ParameterInfo.Name;

	public override Type ParameterType => ParameterInfo.ParameterType;

	public ReflectedHttpParameterDescriptor(HttpActionDescriptor actionDescriptor, ParameterInfo parameterInfo)
		: base(actionDescriptor)
	{
		if (parameterInfo == null)
		{
			throw Error.ArgumentNull("parameterInfo");
		}
		ParameterInfo = parameterInfo;
	}

	public ReflectedHttpParameterDescriptor()
	{
	}

	public override Collection<TAttribute> GetCustomAttributes<TAttribute>()
	{
		return new Collection<TAttribute>((TAttribute[])ParameterInfo.GetCustomAttributes(typeof(TAttribute), inherit: false));
	}
}
