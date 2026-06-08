using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace AbsBlobStore;

public abstract class SerializationElement : SerializationElementBase
{
	protected AbsBinaryReader _reader;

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

	public AbsBinaryReader Reader => _reader;

	public long ReaderBaseStreamPosition => _reader.Position;

	protected abstract void BinaryReadElementData(AbsBinaryReader reader, out int idOfFirstChildElement);

	public abstract void BinaryWriteElementData(AbsBinaryWriter writer);

	public abstract void Read(AbsBinaryReader reader);

	public abstract void ReadAfterHeader(AbsBinaryReader reader, int elementId);

	public abstract SerializationElement GetNextChild(params SerializationElement[] preAllocSerializationElements);

	public abstract void Reset();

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
				throw new ErrorException(new Error(ErrorCodes.InvalidSerialization, "Expected element not found"));
			}
		}
		while (!(nextChild.GetType() == typeof(TElement)));
		return (TElement)nextChild;
	}

	public static void ThrowUnexpected()
	{
		throw new ErrorException(new Error(ErrorCodes.InvalidSerialization, "Unexpected element not found"));
	}

	public static void ThrowExpectedNotFound()
	{
		throw new ErrorException(new Error(ErrorCodes.InvalidSerialization, "Expected element not found"));
	}

	internal static void SkipElementData(AbsBinaryReader reader)
	{
		int num = 0;
		bool flag = false;
		checked
		{
			while (!flag)
			{
				SerializationHeaderFooters.Read(reader, out var headerFooterType, out var _, out var length);
				switch (headerFooterType)
				{
				case SerializationHeaderFooters.HeaderFooterType.ElementHeader:
					num++;
					break;
				case SerializationHeaderFooters.HeaderFooterType.ElementFooter:
					if (num == 0)
					{
						flag = true;
					}
					else
					{
						num--;
					}
					break;
				case SerializationHeaderFooters.HeaderFooterType.ItemGroupHeader:
					reader.SeekForward((long)length);
					break;
				default:
					throw new MissingCodeException();
				}
			}
		}
	}

	public void SetChildElementProperty(PropertyInfo childProperty, SerializationElement childElement)
	{
		bool flag = true;
		Type type = Utils.IsListType(childProperty.PropertyType);
		if (type == null)
		{
			flag = false;
			type = childProperty.PropertyType;
		}
		if (type.IsDerivedFrom<SerializationElement>())
		{
			if (flag)
			{
				IList list = (IList)childProperty.GetValue(this, null);
				if (list == null)
				{
					list = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(type));
					childProperty.SetValue(this, list, null);
				}
				list.Add(childElement);
			}
			else
			{
				childProperty.SetValue(this, childElement, null);
			}
			return;
		}
		throw new ArgumentException("SerializationChild must be a SerializationElement.");
	}

	public virtual Type GetChildElementType(int childElementId)
	{
		return PushIdNamespace.Current.GetElementType(childElementId, nullIfNotFound: true);
	}

	public virtual int GetChildElementId(Type childElementType)
	{
		return PushIdNamespace.Current.GetElementId(childElementType);
	}
}
