using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt.Serialization;

public abstract class SerializationElement : IIdNamespace
{
	public int ElementId { get; protected set; }

	protected SerializationReader Reader { get; set; }

	public SerializationElement CurrentChild { get; protected set; }

	public IEnumerable<SerializationElement> Children
	{
		get
		{
			while (true)
			{
				SerializationElement child = GetNextChild();
				if (child != null)
				{
					yield return child;
					continue;
				}
				break;
			}
		}
	}

	protected static BinarySerializationReader ReadHelper(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(atom);
		uint num = cobaltBinaryReader.ReadUInt32();
		if (num != signature)
		{
			if (nullIfSignatureError)
			{
				return null;
			}
			throw new ErrorExceptionTag(23621712u, ErrorValue.InvalidSerialization, "Invalid signature");
		}
		return new BinarySerializationReader(cobaltBinaryReader);
	}

	protected static BinarySerializationReader ReadHelper(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(atom);
		Guid guid = new Guid(cobaltBinaryReader.ReadBytes(16));
		if (guid != signature)
		{
			if (nullIfSignatureError)
			{
				return null;
			}
			throw new ErrorExceptionTag(23621713u, ErrorValue.InvalidSerialization, "Invalid signature");
		}
		return new BinarySerializationReader(cobaltBinaryReader);
	}

	protected static BinarySerializationReader ReadHelper(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		CobaltBinaryReader reader = new CobaltBinaryReader(atom);
		if (!header.Read(reader, nullIfSignatureError))
		{
			return null;
		}
		return new BinarySerializationReader(reader);
	}

	public static SerializationElement Read(Atom data)
	{
		Type elementType = PushIdNamespace.Current.GetElementType(SerializationHeaderFooters.ReadElementId(new CobaltBinaryReader(data)), throwIfNotFound: true);
		CobaltBinaryReader reader = new CobaltBinaryReader((ByteData)data, 0);
		LoadedSerializationElement loadedSerializationElement = (LoadedSerializationElement)Activator.CreateInstance(elementType);
		loadedSerializationElement.ReadFromReader(new BinarySerializationReader(reader));
		return loadedSerializationElement;
	}

	public abstract void ReadFromReader(SerializationReader reader);

	public abstract void EnsureReadFinished();

	public void WriteStart(SerializationWriter writer, int elementId = 0)
	{
		if (elementId == 0)
		{
			elementId = ((writer.CurrentIdNamespace != null) ? writer.CurrentIdNamespace.GetElementId(GetType(), throwIfNotFound: true) : PushIdNamespace.Current.GetElementId(GetType(), throwIfNotFound: true));
		}
		writer.WriteBeginElement(elementId);
		BinaryWriteElementData(writer, (IBinarySerializationWriter)writer);
		writer.PushIdNamespace(this);
	}

	public void WriteEnd(SerializationWriter writer)
	{
		writer.PopIdNamespace(this);
		writer.WriteEndElement();
	}

	public abstract void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter);

	public abstract T Cast<T>() where T : SerializationElement, new();

	public SerializationElement GetNextChild(params SerializationElement[] preAllocSerializationElements)
	{
		if (CurrentChild != null)
		{
			CurrentChild.EnsureReadFinished();
			CurrentChild = null;
		}
		SerializationReader serializationReader = Reader.ReadNextChild();
		if (serializationReader == null)
		{
			return null;
		}
		if (serializationReader.ElementId == 0)
		{
			throw new ErrorExceptionTag(23621714u, ErrorValue.InvalidSerialization);
		}
		Type typeOfNext = GetElementType(serializationReader.ElementId, throwIfNotFound: false) ?? typeof(DelayLoadedSerializationElement);
		SerializationElement serializationElement = preAllocSerializationElements.FirstOrDefault((SerializationElement x) => x.GetType() == typeOfNext);
		if (serializationElement == null)
		{
			serializationElement = (SerializationElement)Activator.CreateInstance(typeOfNext);
		}
		serializationElement.ReadFromReader(serializationReader);
		CurrentChild = serializationElement;
		return serializationElement;
	}

	public void SetNextChild(SerializationReader nextChildReader)
	{
		if (nextChildReader == null)
		{
			throw new ArgumentNullException();
		}
		if (CurrentChild != null)
		{
			throw new InvalidOperationException();
		}
		if (nextChildReader.ElementId == 0)
		{
			throw new ErrorExceptionTag(23621715u, ErrorValue.InvalidSerialization);
		}
		Type type = GetElementType(nextChildReader.ElementId, throwIfNotFound: false) ?? typeof(DelayLoadedSerializationElement);
		SerializationElement serializationElement = (SerializationElement)Activator.CreateInstance(type);
		serializationElement.ReadFromReader(nextChildReader);
		CurrentChild = serializationElement;
	}

	public IEnumerable<SerializationElement> GetChildren(params SerializationElement[] preAllocSerializationElements)
	{
		while (true)
		{
			SerializationElement child = GetNextChild(preAllocSerializationElements);
			if (child != null)
			{
				yield return child;
				continue;
			}
			break;
		}
	}

	public IEnumerable<TElement> GetChildrenOfType<TElement>() where TElement : SerializationElement
	{
		while (true)
		{
			SerializationElement child = GetNextChild();
			if (child != null)
			{
				if (!(child.GetType() != typeof(TElement)))
				{
					yield return (TElement)child;
				}
				continue;
			}
			break;
		}
	}

	public TElement FindChild<TElement>(bool nullIfNotFound = false) where TElement : SerializationElement
	{
		SerializationElement nextChild;
		do
		{
			nextChild = GetNextChild();
			if (nextChild == null)
			{
				if (nullIfNotFound)
				{
					return null;
				}
				throw new ErrorExceptionTag(23621716u, ErrorValue.InvalidSerialization, "Expected element not found");
			}
		}
		while (!(nextChild.GetType() == typeof(TElement)));
		return (TElement)nextChild;
	}

	public SerializationElement FindChild(int elementId, bool fromCurrent = true, bool nullIfNotFound = false)
	{
		bool flag = fromCurrent;
		SerializationElement serializationElement;
		do
		{
			serializationElement = (flag ? CurrentChild : GetNextChild());
			flag = false;
			if (serializationElement == null)
			{
				if (nullIfNotFound)
				{
					return null;
				}
				throw new ErrorExceptionTag(23621717u, new Error(ErrorValue.InvalidSerialization, "Expected element not found"));
			}
		}
		while (serializationElement.ElementId != elementId);
		return serializationElement;
	}

	public bool IsChildType<T>(int childElementId)
	{
		Type elementType = GetElementType(childElementId, throwIfNotFound: false);
		return elementType == typeof(T);
	}

	public virtual Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		return PushIdNamespace.CurrentNullIfNone?.GetElementType(childElementId, throwIfNotFound);
	}

	public virtual int GetElementId(Type elementType, bool throwIfNotFound)
	{
		return PushIdNamespace.Current.GetElementId(elementType, throwIfNotFound);
	}

	public static void ThrowUnexpected()
	{
		throw new ErrorExceptionTag(23621718u, ErrorValue.InvalidSerialization, "Unexpected element not found");
	}

	public static void ThrowExpectedNotFound()
	{
		throw new ErrorExceptionTag(23621719u, ErrorValue.InvalidSerialization, "Expected element not found");
	}
}
