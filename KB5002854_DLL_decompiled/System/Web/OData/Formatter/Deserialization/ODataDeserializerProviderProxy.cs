using System.Net.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData.Edm;

namespace System.Web.OData.Formatter.Deserialization;

internal class ODataDeserializerProviderProxy : ODataDeserializerProvider
{
	private static readonly ODataDeserializerProviderProxy _instance = new ODataDeserializerProviderProxy();

	private IServiceProvider _requestContainer;

	public static ODataDeserializerProviderProxy Instance => _instance;

	public IServiceProvider RequestContainer
	{
		get
		{
			return _requestContainer;
		}
		set
		{
			_requestContainer = value;
		}
	}

	public override ODataEdmTypeDeserializer GetEdmTypeDeserializer(IEdmTypeReference edmType)
	{
		return ServiceProviderServiceExtensions.GetRequiredService<ODataDeserializerProvider>(RequestContainer).GetEdmTypeDeserializer(edmType);
	}

	public override ODataDeserializer GetODataDeserializer(Type type, HttpRequestMessage request)
	{
		return ServiceProviderServiceExtensions.GetRequiredService<ODataDeserializerProvider>(RequestContainer).GetODataDeserializer(type, request);
	}
}
