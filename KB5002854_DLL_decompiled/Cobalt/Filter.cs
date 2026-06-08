using System;
using System.Collections.Generic;
using Cobalt.Serialization;
using Cobalt.SerializationElements.Filter;

namespace Cobalt;

[AutoRandomFromDerived(new Type[]
{
	typeof(FilterDataElementType),
	typeof(FilterDataElementIds),
	typeof(FilterIndexHierarchy)
})]
public abstract class Filter : ICloneable, ICobaltSerializable
{
	[AutoRandomEnum]
	public enum UnsupportedBehavior : uint
	{
		Fail,
		Match,
		[ExcludeFromRandom]
		DoNotMatch
	}

	public UnsupportedBehavior RequiredUnsupportedBehavior { get; set; }

	public abstract IEnumerable<Filter> Children { get; }

	protected Filter(UnsupportedBehavior unsupportedBehavior = UnsupportedBehavior.Fail)
	{
		RequiredUnsupportedBehavior = unsupportedBehavior;
	}

	public object Clone()
	{
		return this;
	}

	public static Filter Deserialize(SerializationReader reader)
	{
		RootElement rootElement = RootElement.Deserialize(reader);
		return FilterTypeFactory.CreateInstance(rootElement.TheFilterType, rootElement);
	}

	public virtual void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		RootElement rootElement = new RootElement();
		rootElement.TheFilterType = FilterTypeFactory.GetTypeId(this);
		rootElement.RequiredUnsupportedBehavior = RequiredUnsupportedBehavior;
		RootElement element = rootElement;
		writer.WriteStart(element, idOfRootElement);
		OnSerializeDerived(writer);
		writer.WriteEnd(element);
	}

	protected Filter(RootElement rootElement)
	{
		RequiredUnsupportedBehavior = rootElement.RequiredUnsupportedBehavior;
	}

	protected abstract void OnSerializeDerived(SerializationWriter writer);
}
