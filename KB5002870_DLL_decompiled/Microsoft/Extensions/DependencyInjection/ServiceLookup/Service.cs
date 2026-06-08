using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Microsoft.Extensions.DependencyInjection.ServiceLookup;

internal class Service : IService
{
	private readonly ServiceDescriptor _descriptor;

	public IService Next { get; set; }

	public ServiceLifetime Lifetime => _descriptor.Lifetime;

	public Service(ServiceDescriptor descriptor)
	{
		_descriptor = descriptor;
	}

	public IServiceCallSite CreateCallSite(ServiceProvider provider, ISet<Type> callSiteChain)
	{
		ConstructorInfo[] array = _descriptor.ImplementationType.GetTypeInfo().DeclaredConstructors.Where((ConstructorInfo constructor) => constructor.IsPublic).ToArray();
		IServiceCallSite[] array2 = null;
		if (array.Length == 0)
		{
			throw new InvalidOperationException(Resources.FormatNoConstructorMatch(_descriptor.ImplementationType));
		}
		if (array.Length == 1)
		{
			ConstructorInfo constructorInfo = array[0];
			ParameterInfo[] parameters = constructorInfo.GetParameters();
			if (parameters.Length == 0)
			{
				return new CreateInstanceCallSite(_descriptor);
			}
			array2 = PopulateCallSites(provider, callSiteChain, parameters, throwIfCallSiteNotFound: true);
			return new ConstructorCallSite(constructorInfo, array2);
		}
		Array.Sort(array, (ConstructorInfo a, ConstructorInfo b) => b.GetParameters().Length.CompareTo(a.GetParameters().Length));
		ConstructorInfo constructorInfo2 = null;
		HashSet<Type> hashSet = null;
		for (int num = 0; num < array.Length; num++)
		{
			ParameterInfo[] parameters2 = array[num].GetParameters();
			IServiceCallSite[] array3 = PopulateCallSites(provider, callSiteChain, parameters2, throwIfCallSiteNotFound: false);
			if (array3 == null)
			{
				continue;
			}
			if ((object)constructorInfo2 == null)
			{
				constructorInfo2 = array[num];
				array2 = array3;
				continue;
			}
			if (hashSet == null)
			{
				hashSet = new HashSet<Type>(from p in constructorInfo2.GetParameters()
					select p.ParameterType);
			}
			if (!hashSet.IsSupersetOf(parameters2.Select((ParameterInfo p) => p.ParameterType)))
			{
				throw new InvalidOperationException(string.Join(Environment.NewLine, Resources.FormatAmbigiousConstructorException(_descriptor.ImplementationType), constructorInfo2, array[num]));
			}
		}
		if ((object)constructorInfo2 == null)
		{
			throw new InvalidOperationException(Resources.FormatUnableToActivateTypeException(_descriptor.ImplementationType));
		}
		if (array2.Length != 0)
		{
			return new ConstructorCallSite(constructorInfo2, array2);
		}
		return new CreateInstanceCallSite(_descriptor);
	}

	private bool IsSuperset(IEnumerable<Type> left, IEnumerable<Type> right)
	{
		return new HashSet<Type>(left).IsSupersetOf(right);
	}

	private IServiceCallSite[] PopulateCallSites(ServiceProvider provider, ISet<Type> callSiteChain, ParameterInfo[] parameters, bool throwIfCallSiteNotFound)
	{
		IServiceCallSite[] array = new IServiceCallSite[parameters.Length];
		for (int i = 0; i < parameters.Length; i++)
		{
			IServiceCallSite serviceCallSite = provider.GetServiceCallSite(parameters[i].ParameterType, callSiteChain);
			if (serviceCallSite == null && parameters[i].HasDefaultValue)
			{
				serviceCallSite = new ConstantCallSite(parameters[i].DefaultValue);
			}
			if (serviceCallSite == null)
			{
				if (throwIfCallSiteNotFound)
				{
					throw new InvalidOperationException(Resources.FormatCannotResolveService(parameters[i].ParameterType, _descriptor.ImplementationType));
				}
				return null;
			}
			array[i] = serviceCallSite;
		}
		return array;
	}
}
