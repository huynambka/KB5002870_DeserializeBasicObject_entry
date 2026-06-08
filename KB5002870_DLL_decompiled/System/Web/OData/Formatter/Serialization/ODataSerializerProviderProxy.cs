using System.Net.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData.Edm;

namespace System.Web.OData.Formatter.Serialization;

internal class ODataSerializerProviderProxy : ODataSerializerProvider
{
	private static readonly ODataSerializerProviderProxy _instance = new ODataSerializerProviderProxy();

	private IServiceProvider _requestContainer;

	public static ODataSerializerProviderProxy Instance => _instance;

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

	public override ODataEdmTypeSerializer GetEdmTypeSerializer(IEdmTypeReference edmType)
	{
		return ServiceProviderServiceExtensions.GetRequiredService<ODataSerializerProvider>(RequestContainer).GetEdmTypeSerializer(edmType);
	}

	public override ODataSerializer GetODataPayloadSerializer(Type type, HttpRequestMessage request)
	{
		return ServiceProviderServiceExtensions.GetRequiredService<ODataSerializerProvider>(RequestContainer).GetODataPayloadSerializer(type, request);
	}
}
