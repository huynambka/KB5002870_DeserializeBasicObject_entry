using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Web.Http.Properties;
using System.Web.Http.Routing.Constraints;

namespace System.Web.Http.Routing;

public class DefaultInlineConstraintResolver : IInlineConstraintResolver
{
	private readonly IDictionary<string, Type> _inlineConstraintMap = GetDefaultConstraintMap();

	public IDictionary<string, Type> ConstraintMap => _inlineConstraintMap;

	private static IDictionary<string, Type> GetDefaultConstraintMap()
	{
		Dictionary<string, Type> dictionary = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase);
		dictionary.Add("bool", typeof(BoolRouteConstraint));
		dictionary.Add("datetime", typeof(DateTimeRouteConstraint));
		dictionary.Add("decimal", typeof(DecimalRouteConstraint));
		dictionary.Add("double", typeof(DoubleRouteConstraint));
		dictionary.Add("float", typeof(FloatRouteConstraint));
		dictionary.Add("guid", typeof(GuidRouteConstraint));
		dictionary.Add("int", typeof(IntRouteConstraint));
		dictionary.Add("long", typeof(LongRouteConstraint));
		dictionary.Add("minlength", typeof(MinLengthRouteConstraint));
		dictionary.Add("maxlength", typeof(MaxLengthRouteConstraint));
		dictionary.Add("length", typeof(LengthRouteConstraint));
		dictionary.Add("min", typeof(MinRouteConstraint));
		dictionary.Add("max", typeof(MaxRouteConstraint));
		dictionary.Add("range", typeof(RangeRouteConstraint));
		dictionary.Add("alpha", typeof(AlphaRouteConstraint));
		dictionary.Add("regex", typeof(RegexRouteConstraint));
		return dictionary;
	}

	public virtual IHttpRouteConstraint ResolveConstraint(string inlineConstraint)
	{
		if (inlineConstraint == null)
		{
			throw Error.ArgumentNull("inlineConstraint");
		}
		int num = inlineConstraint.IndexOf('(');
		string text;
		string argumentString;
		if (num >= 0 && inlineConstraint.EndsWith(")", StringComparison.Ordinal))
		{
			text = inlineConstraint.Substring(0, num);
			argumentString = inlineConstraint.Substring(num + 1, inlineConstraint.Length - num - 2);
		}
		else
		{
			text = inlineConstraint;
			argumentString = null;
		}
		if (!_inlineConstraintMap.TryGetValue(text, out var value))
		{
			return null;
		}
		if (!typeof(IHttpRouteConstraint).IsAssignableFrom(value))
		{
			throw Error.InvalidOperation(SRResources.DefaultInlineConstraintResolver_TypeNotConstraint, value.Name, text);
		}
		return (IHttpRouteConstraint)CreateConstraint(value, argumentString);
	}

	private static object CreateConstraint(Type constraintType, string argumentString)
	{
		if (argumentString == null)
		{
			return Activator.CreateInstance(constraintType);
		}
		ConstructorInfo constructorInfo = null;
		object[] array = null;
		ConstructorInfo[] constructors = constraintType.GetConstructors();
		if (constructors.Length == 1 && constructors[0].GetParameters().Length == 1)
		{
			constructorInfo = constructors[0];
			array = ConvertArguments(constructorInfo.GetParameters(), new string[1] { argumentString });
		}
		else
		{
			string[] arguments = (from argument in argumentString.Split(',')
				select argument.Trim()).ToArray();
			ConstructorInfo[] array2 = constructors.Where((ConstructorInfo ci) => ci.GetParameters().Length == arguments.Length).ToArray();
			switch (array2.Length)
			{
			case 0:
				throw Error.InvalidOperation(SRResources.DefaultInlineConstraintResolver_CouldNotFindCtor, constraintType.Name, argumentString.Length);
			case 1:
				break;
			default:
				throw Error.InvalidOperation(SRResources.DefaultInlineConstraintResolver_AmbiguousCtors, constraintType.Name, argumentString.Length);
			}
			constructorInfo = array2[0];
			array = ConvertArguments(constructorInfo.GetParameters(), arguments);
		}
		return constructorInfo.Invoke(array);
	}

	private static object[] ConvertArguments(ParameterInfo[] parameterInfos, string[] arguments)
	{
		object[] array = new object[parameterInfos.Length];
		for (int i = 0; i < parameterInfos.Length; i++)
		{
			ParameterInfo parameterInfo = parameterInfos[i];
			Type parameterType = parameterInfo.ParameterType;
			array[i] = Convert.ChangeType(arguments[i], parameterType, CultureInfo.InvariantCulture);
		}
		return array;
	}
}
