using System;

namespace Microsoft.Office.Web.Common.IoC;

public interface IContainer
{
	IContainerRegistration<TService> Register<TService>() where TService : class;

	IContainerRegistration<TService> RegisterUsingResolveCallback<TService>(ResolveCallback<TService> resolveCallback) where TService : class;

	IContainerRegistration<TService> RegisterUsingTypeResolver<TService>(ITypeResolver<TService> typeResolver) where TService : class;

	T Resolve<T>() where T : class;

	Lazy<T> ResolveLazy<T>() where T : class;

	T TryResolve<T>() where T : class;

	bool TestCouldResolve<T>() where T : class;

	bool TestCouldResolveType(Type type);
}
