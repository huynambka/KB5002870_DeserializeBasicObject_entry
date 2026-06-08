using System.Text;

namespace Cobalt.Serialization;

public abstract class SerializationReader
{
	public int ElementId { get; protected set; }

	public abstract SerializationReader CurrentChildReader { get; }

	public abstract ItemGroupReader ReadNextItemGroup();

	public void SkipRemainingItemGroups()
	{
		ItemGroupReader itemGroupReader;
		while ((itemGroupReader = ReadNextItemGroup()) != null)
		{
			itemGroupReader.EnsureFinished();
		}
	}

	public ItemGroupReader SkipToItemGroup(int itemGroupId, bool throwIfNotFound = true)
	{
		ItemGroupReader itemGroupReader;
		while ((itemGroupReader = ReadNextItemGroup()) != null && itemGroupReader.ItemGroupId != itemGroupId)
		{
			itemGroupReader.EnsureFinished();
		}
		if (itemGroupReader == null)
		{
			throw new ErrorExceptionTag(23621724u, ErrorValue.InvalidSerialization);
		}
		return itemGroupReader;
	}

	public abstract SerializationReader ReadNextChild();

	public SerializationReader ReadAndExpectNextChild(int childId)
	{
		SerializationReader serializationReader = ReadNextChild();
		if (serializationReader == null || serializationReader.ElementId != childId)
		{
			throw new ErrorExceptionTag(23621725u, ErrorValue.InvalidSerialization);
		}
		return serializationReader;
	}

	public abstract void EnsureReadFinished();

	public SerializationReader FindChild(int elementId, bool nullIfNotFound = false)
	{
		SerializationReader serializationReader;
		while (true)
		{
			serializationReader = ReadNextChild();
			if (serializationReader == null)
			{
				if (nullIfNotFound)
				{
					return null;
				}
				throw new ErrorExceptionTag(23621726u, new Error(ErrorValue.InvalidSerialization, "Expected element not found"));
			}
			if (serializationReader.ElementId == elementId)
			{
				break;
			}
			serializationReader.EnsureReadFinished();
		}
		return serializationReader;
	}

	public string Dump()
	{
		StringBuilder stringBuilder = new StringBuilder();
		Dump(this, stringBuilder);
		return stringBuilder.ToString();
	}

	public static void Dump(SerializationReader reader, StringBuilder builder, int indent = 0)
	{
		builder.AppendFormat("{0}Element:{1}", LineWriter.Tabs.GetTabString(indent), reader.ElementId);
		builder.AppendLine();
		checked
		{
			ItemGroupReader itemGroupReader;
			while ((itemGroupReader = reader.ReadNextItemGroup()) != null)
			{
				builder.AppendFormat("{0}ItemGroup:{1}", LineWriter.Tabs.GetTabString(indent + 1), itemGroupReader.ItemGroupId);
				builder.AppendLine();
				itemGroupReader.EnsureFinished();
			}
			SerializationReader reader2;
			while ((reader2 = reader.ReadNextChild()) != null)
			{
				Dump(reader2, builder, indent + 1);
			}
		}
	}
}
