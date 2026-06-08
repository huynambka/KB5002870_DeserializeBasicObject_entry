using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.OData.Routing;
using Microsoft.OData.Edm;

namespace System.Web.OData.Formatter.Deserialization;

public class ODataDeserializerContext
{
	private bool? _isDeltaOfT;

	private bool? _isUntyped;

	public Type ResourceType { get; set; }

	public IEdmTypeReference ResourceEdmType { get; set; }

	public ODataPath Path { get; set; }

	public IEdmModel Model { get; set; }

	public HttpRequestMessage Request { get; set; }

	public HttpRequestContext RequestContext { get; set; }

	internal bool IsDeltaOfT
	{
		get
		{
			if (!_isDeltaOfT.HasValue)
			{
				_isDeltaOfT = ResourceType != null && ResourceType.IsGenericType && ResourceType.GetGenericTypeDefinition() == typeof(Delta<>);
			}
			return _isDeltaOfT.Value;
		}
	}

	internal bool IsUntyped
	{
		get
		{
			if (!_isUntyped.HasValue)
			{
				_isUntyped = typeof(IEdmObject).IsAssignableFrom(ResourceType) || typeof(ODataUntypedActionParameters) == ResourceType;
			}
			return _isUntyped.Value;
		}
	}

	internal IEdmTypeReference GetEdmType(Type type)
	{
		if (ResourceEdmType != null)
		{
			return ResourceEdmType;
		}
		return ODataMediaTypeFormatter.GetExpectedPayloadType(type, Path, Model);
	}
}
