using System;
using Cobalt.Serialization;

namespace Cobalt.BranchStorage;

public abstract class EndpointSignature : IEquatable<EndpointSignature>, ICobaltSerializable
{
	internal class EmptyEndpointSignature : EndpointSignature
	{
		public override bool IsEmptySignature => true;

		public EmptyEndpointSignature()
		{
		}

		public EmptyEndpointSignature(EndpointSignatureElement element)
			: base(element)
		{
		}

		public override bool Equals(EndpointSignature other)
		{
			if (other == null)
			{
				return false;
			}
			EmptyEndpointSignature emptyEndpointSignature = other as EmptyEndpointSignature;
			return emptyEndpointSignature != null;
		}

		protected override void OnSerializeDerived(SerializationWriter writer)
		{
			writer.Write(new EmptyEndpointSignatureElement());
		}
	}

	internal class AnyEndpointSignature : EndpointSignature
	{
		public override bool IsAnySignature => true;

		public AnyEndpointSignature()
		{
		}

		public AnyEndpointSignature(EndpointSignatureElement element)
			: base(element)
		{
		}

		public override bool Equals(EndpointSignature other)
		{
			if (other == null)
			{
				return false;
			}
			AnyEndpointSignature anyEndpointSignature = other as AnyEndpointSignature;
			return anyEndpointSignature != null;
		}

		protected override void OnSerializeDerived(SerializationWriter writer)
		{
			writer.Write(new AnyEndpointSignatureElement());
		}
	}

	public static readonly EndpointSignature Empty = new EmptyEndpointSignature();

	public static readonly EndpointSignature Any = new AnyEndpointSignature();

	public virtual bool IsEmptySignature => false;

	public virtual bool IsAnySignature => false;

	public abstract bool Equals(EndpointSignature other);

	public static EndpointSignature Deserialize(SerializationReader reader)
	{
		EndpointSignatureElement endpointSignatureElement = EndpointSignatureElement.Deserialize(reader);
		return EndpointSignatureTypeFactory.CreateInstance(endpointSignatureElement.TheEndpointSignatureType, endpointSignatureElement);
	}

	protected EndpointSignature(EndpointSignatureElement element)
	{
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		EndpointSignatureElement endpointSignatureElement = new EndpointSignatureElement();
		endpointSignatureElement.TheEndpointSignatureType = EndpointSignatureTypeFactory.GetTypeId(this);
		EndpointSignatureElement element = endpointSignatureElement;
		writer.WriteStart(element, idOfRootElement);
		OnSerializeDerived(writer);
		writer.WriteEnd(element);
	}

	protected abstract void OnSerializeDerived(SerializationWriter writer);

	protected EndpointSignature()
	{
	}
}
