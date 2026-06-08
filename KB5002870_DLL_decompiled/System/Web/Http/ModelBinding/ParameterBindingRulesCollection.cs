using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Web.Http.Controllers;

namespace System.Web.Http.ModelBinding;

public class ParameterBindingRulesCollection : Collection<Func<HttpParameterDescriptor, HttpParameterBinding>>
{
	private static Func<HttpParameterDescriptor, HttpParameterBinding> TypeCheck(Type type, Func<HttpParameterDescriptor, HttpParameterBinding> func)
	{
		return (HttpParameterDescriptor param) => (!(param.ParameterType == type)) ? null : func(param);
	}

	public void Add(Type typeMatch, Func<HttpParameterDescriptor, HttpParameterBinding> funcInner)
	{
		Add(TypeCheck(typeMatch, funcInner));
	}

	public void Insert(int index, Type typeMatch, Func<HttpParameterDescriptor, HttpParameterBinding> funcInner)
	{
		Insert(index, TypeCheck(typeMatch, funcInner));
	}

	public HttpParameterBinding LookupBinding(HttpParameterDescriptor parameter)
	{
		using (IEnumerator<Func<HttpParameterDescriptor, HttpParameterBinding>> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Func<HttpParameterDescriptor, HttpParameterBinding> current = enumerator.Current;
				HttpParameterBinding httpParameterBinding = current(parameter);
				if (httpParameterBinding != null)
				{
					return httpParameterBinding;
				}
			}
		}
		return null;
	}
}
