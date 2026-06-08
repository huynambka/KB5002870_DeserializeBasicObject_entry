using System;
using Microsoft.OData.Edm;
using Microsoft.OData.Json;
using Microsoft.OData.UriParser;

namespace Microsoft.OData;

public static class ContainerBuilderExtensions
{
	public static IContainerBuilder AddService<TService, TImplementation>(this IContainerBuilder builder, ServiceLifetime lifetime) where TService : class where TImplementation : class, TService
	{
		return builder.AddService(lifetime, typeof(TService), typeof(TImplementation));
	}

	public static IContainerBuilder AddService(this IContainerBuilder builder, ServiceLifetime lifetime, Type serviceType)
	{
		return builder.AddService(lifetime, serviceType, serviceType);
	}

	public static IContainerBuilder AddService<TService>(this IContainerBuilder builder, ServiceLifetime lifetime) where TService : class
	{
		return builder.AddService(lifetime, typeof(TService));
	}

	public static IContainerBuilder AddService<TService>(this IContainerBuilder builder, ServiceLifetime lifetime, Func<IServiceProvider, TService> implementationFactory) where TService : class
	{
		return builder.AddService(lifetime, typeof(TService), implementationFactory);
	}

	public static IContainerBuilder AddServicePrototype<TService>(this IContainerBuilder builder, TService instance)
	{
		return builder.AddService(ServiceLifetime.Singleton, (IServiceProvider sp) => new ServicePrototype<TService>(instance));
	}

	public static IContainerBuilder AddDefaultODataServices(this IContainerBuilder builder)
	{
		builder.AddService<IJsonReaderFactory, DefaultJsonReaderFactory>(ServiceLifetime.Singleton);
		builder.AddService<IJsonWriterFactory, DefaultJsonWriterFactory>(ServiceLifetime.Singleton);
		builder.AddService(ServiceLifetime.Singleton, (IServiceProvider sp) => ODataMediaTypeResolver.GetMediaTypeResolver(null));
		builder.AddService<ODataMessageInfo>(ServiceLifetime.Scoped);
		builder.AddServicePrototype(new ODataMessageReaderSettings());
		builder.AddService(ServiceLifetime.Scoped, (IServiceProvider sp) => sp.GetServicePrototype<ODataMessageReaderSettings>().Clone());
		builder.AddServicePrototype(new ODataMessageWriterSettings());
		builder.AddService(ServiceLifetime.Scoped, (IServiceProvider sp) => sp.GetServicePrototype<ODataMessageWriterSettings>().Clone());
		builder.AddService(ServiceLifetime.Singleton, (IServiceProvider sp) => ODataPayloadValueConverter.GetPayloadValueConverter(null));
		builder.AddService(ServiceLifetime.Singleton, (IServiceProvider sp) => (IEdmModel)(object)EdmCoreModel.Instance);
		builder.AddService(ServiceLifetime.Singleton, (IServiceProvider sp) => ODataUriResolver.GetUriResolver(null));
		builder.AddService<ODataUriParserSettings>(ServiceLifetime.Scoped);
		builder.AddService<UriPathParser>(ServiceLifetime.Scoped);
		builder.AddServicePrototype(new ODataSimplifiedOptions());
		builder.AddService(ServiceLifetime.Scoped, (IServiceProvider sp) => sp.GetServicePrototype<ODataSimplifiedOptions>().Clone());
		return builder;
	}
}
