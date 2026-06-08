using System;

namespace Cobalt.BranchStorage;

public static class EndpointSignatureTypeFactory
{
	public static EndpointSignature CreateInstance(EndpointSignatureType value, EndpointSignatureElement arg0)
	{
		return value switch
		{
			EndpointSignatureType.Empty => new EndpointSignature.EmptyEndpointSignature(arg0), 
			EndpointSignatureType.Any => new EndpointSignature.AnyEndpointSignature(arg0), 
			EndpointSignatureType.Cell => new CellEndpointSignature(arg0), 
			_ => throw new ArgumentException(), 
		};
	}

	public static EndpointSignatureType GetTypeId(Type type)
	{
		if (type == typeof(EndpointSignature.EmptyEndpointSignature))
		{
			return EndpointSignatureType.Empty;
		}
		if (type == typeof(EndpointSignature.AnyEndpointSignature))
		{
			return EndpointSignatureType.Any;
		}
		if (type == typeof(CellEndpointSignature))
		{
			return EndpointSignatureType.Cell;
		}
		throw new ArgumentException();
	}

	public static EndpointSignatureType GetTypeId(EndpointSignature obj)
	{
		if (obj is EndpointSignature.EmptyEndpointSignature)
		{
			return EndpointSignatureType.Empty;
		}
		if (obj is EndpointSignature.AnyEndpointSignature)
		{
			return EndpointSignatureType.Any;
		}
		if (obj is CellEndpointSignature)
		{
			return EndpointSignatureType.Cell;
		}
		throw new ArgumentException();
	}

	public static Type EnumToType(EndpointSignatureType value)
	{
		return value switch
		{
			EndpointSignatureType.Empty => typeof(EndpointSignature.EmptyEndpointSignature), 
			EndpointSignatureType.Any => typeof(EndpointSignature.AnyEndpointSignature), 
			EndpointSignatureType.Cell => typeof(CellEndpointSignature), 
			_ => throw new ArgumentException(), 
		};
	}
}
