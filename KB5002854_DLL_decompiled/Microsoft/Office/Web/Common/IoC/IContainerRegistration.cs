using System;

namespace Microsoft.Office.Web.Common.IoC;

public interface IContainerRegistration<TService> where TService : class
{
	IContainerRegistration<TService> SingleInstance();

	IContainerRegistration<TService> UsingFactory(Func<TService> factory);

	IContainerRegistration<TService> UsingTypeResolver(ITypeResolver<TService> resolver);

	IContainerRegistration<TService> UsingResolveCallback(ResolveCallback<TService> callback);

	IContainerRegistration<TService> As<T>() where T : class;

	IContainerRegistration<TService> AsExtern<T>() where T : class;
}
