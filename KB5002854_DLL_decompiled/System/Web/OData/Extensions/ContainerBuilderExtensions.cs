using System.Web.Http;
using System.Web.Http.Dispatcher;
using System.Web.OData.Formatter.Deserialization;
using System.Web.OData.Formatter.Serialization;
using System.Web.OData.Query;
using System.Web.OData.Query.Expressions;
using System.Web.OData.Query.Validators;
using System.Web.OData.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData;

namespace System.Web.OData.Extensions;

internal static class ContainerBuilderExtensions
{
	public static IContainerBuilder AddDefaultWebApiServices(this IContainerBuilder builder)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		if (builder == null)
		{
			throw Error.ArgumentNull("builder");
		}
		ContainerBuilderExtensions.AddService<IODataPathHandler, DefaultODataPathHandler>(builder, (ServiceLifetime)0);
		ODataMessageReaderSettings val = new ODataMessageReaderSettings();
		val.EnableMessageStreamDisposal = false;
		ODataMessageQuotas val2 = new ODataMessageQuotas();
		val2.MaxReceivedMessageSize = long.MaxValue;
		val.MessageQuotas = val2;
		ContainerBuilderExtensions.AddServicePrototype<ODataMessageReaderSettings>(builder, val);
		ODataMessageWriterSettings val3 = new ODataMessageWriterSettings();
		val3.EnableMessageStreamDisposal = false;
		ODataMessageQuotas val4 = new ODataMessageQuotas();
		val4.MaxReceivedMessageSize = long.MaxValue;
		val3.MessageQuotas = val4;
		ContainerBuilderExtensions.AddServicePrototype<ODataMessageWriterSettings>(builder, val3);
		ContainerBuilderExtensions.AddService<CountQueryValidator>(builder, (ServiceLifetime)0);
		ContainerBuilderExtensions.AddService<FilterQueryValidator>(builder, (ServiceLifetime)0);
		ContainerBuilderExtensions.AddService<ODataQueryValidator>(builder, (ServiceLifetime)0);
		ContainerBuilderExtensions.AddService<OrderByQueryValidator>(builder, (ServiceLifetime)0);
		ContainerBuilderExtensions.AddService<SelectExpandQueryValidator>(builder, (ServiceLifetime)0);
		ContainerBuilderExtensions.AddService<SkipQueryValidator>(builder, (ServiceLifetime)0);
		ContainerBuilderExtensions.AddService<TopQueryValidator>(builder, (ServiceLifetime)0);
		ContainerBuilderExtensions.AddService<ODataSerializerProvider, DefaultODataSerializerProvider>(builder, (ServiceLifetime)0);
		ContainerBuilderExtensions.AddService<ODataDeserializerProvider, DefaultODataDeserializerProvider>(builder, (ServiceLifetime)0);
		ContainerBuilderExtensions.AddService<ODataResourceDeserializer>(builder, (ServiceLifetime)0);
		ContainerBuilderExtensions.AddService<ODataEnumDeserializer>(builder, (ServiceLifetime)0);
		ContainerBuilderExtensions.AddService<ODataPrimitiveDeserializer>(builder, (ServiceLifetime)0);
		ContainerBuilderExtensions.AddService<ODataResourceSetDeserializer>(builder, (ServiceLifetime)0);
		ContainerBuilderExtensions.AddService<ODataCollectionDeserializer>(builder, (ServiceLifetime)0);
		ContainerBuilderExtensions.AddService<ODataEntityReferenceLinkDeserializer>(builder, (ServiceLifetime)0);
		ContainerBuilderExtensions.AddService<ODataActionPayloadDeserializer>(builder, (ServiceLifetime)0);
		ContainerBuilderExtensions.AddService<ODataEnumSerializer>(builder, (ServiceLifetime)0);
		ContainerBuilderExtensions.AddService<ODataPrimitiveSerializer>(builder, (ServiceLifetime)0);
		ContainerBuilderExtensions.AddService<ODataDeltaFeedSerializer>(builder, (ServiceLifetime)0);
		ContainerBuilderExtensions.AddService<ODataResourceSetSerializer>(builder, (ServiceLifetime)0);
		ContainerBuilderExtensions.AddService<ODataCollectionSerializer>(builder, (ServiceLifetime)0);
		ContainerBuilderExtensions.AddService<ODataResourceSerializer>(builder, (ServiceLifetime)0);
		ContainerBuilderExtensions.AddService<ODataServiceDocumentSerializer>(builder, (ServiceLifetime)0);
		ContainerBuilderExtensions.AddService<ODataEntityReferenceLinkSerializer>(builder, (ServiceLifetime)0);
		ContainerBuilderExtensions.AddService<ODataEntityReferenceLinksSerializer>(builder, (ServiceLifetime)0);
		ContainerBuilderExtensions.AddService<ODataErrorSerializer>(builder, (ServiceLifetime)0);
		ContainerBuilderExtensions.AddService<ODataMetadataSerializer>(builder, (ServiceLifetime)0);
		ContainerBuilderExtensions.AddService<ODataRawValueSerializer>(builder, (ServiceLifetime)0);
		ContainerBuilderExtensions.AddService<IAssembliesResolver>(builder, (ServiceLifetime)0, (Func<IServiceProvider, IAssembliesResolver>)GetAssembliesResolver);
		ContainerBuilderExtensions.AddService<ODataQuerySettings>(builder, (ServiceLifetime)1);
		ContainerBuilderExtensions.AddService<FilterBinder>(builder, (ServiceLifetime)2);
		return builder;
	}

	private static IAssembliesResolver GetAssembliesResolver(IServiceProvider rootContainer)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		HttpConfiguration requiredService = ServiceProviderServiceExtensions.GetRequiredService<HttpConfiguration>(rootContainer);
		return (IAssembliesResolver)(((object)ServicesExtensions.GetAssembliesResolver(requiredService.Services)) ?? ((object)new DefaultAssembliesResolver()));
	}
}
