using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Ceres.Evaluation.Operators.Graphs.Validation;

[AttributeUsage(AttributeTargets.Class)]
public sealed class GlobalValidatorAttribute : Attribute
{
	public IEnumerable<Type> Validators { get; private set; }

	public Type Validator => Validators.FirstOrDefault();

	public GlobalValidatorAttribute(Type validator)
	{
		Validators = new Type[1] { validator };
	}

	public GlobalValidatorAttribute(params Type[] validators)
	{
		Validators = validators;
	}

	internal static Type[] GetTriggedValidators(IEnumerable<Type> types)
	{
		HashSet<Type> hashSet = new HashSet<Type>();
		foreach (Type type in types)
		{
			hashSet.UnionWith(Attribute.GetCustomAttributes(type, typeof(GlobalValidatorAttribute)).OfType<GlobalValidatorAttribute>().SelectMany((GlobalValidatorAttribute gva) => gva.Validators));
		}
		return hashSet.ToArray();
	}
}
