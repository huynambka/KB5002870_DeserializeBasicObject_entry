using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace AbsBlobStore;

public class SerializationWriter
{
	private readonly AbsBinaryWriter _writer;

	private readonly Stack<SerializationElement> _writeStack = new Stack<SerializationElement>();

	public static readonly MethodInfo WriteMethod = typeof(SerializationWriter).GetMethod("Write", new Type[2]
	{
		typeof(SerializationElement),
		typeof(int)
	});

	public ulong CurrentPosition => checked((ulong)_writer.Position);

	public SerializationWriter(Stream stream)
	{
		_writer = new AbsBinaryWriter(stream);
	}

	public SerializationWriter(AbsBinaryWriter writer)
	{
		_writer = writer;
	}

	public SerializationWriter(Stream stream, uint signature)
	{
		_writer = new AbsBinaryWriter(stream);
		_writer.Write(signature);
	}

	public void WriteStart(SerializationElement element, int elementId = 0)
	{
		if (elementId == 0)
		{
			elementId = ((_writeStack.Count != 0) ? _writeStack.Peek().GetChildElementId(element.GetType()) : PushIdNamespace.Current.GetElementId(element.GetType()));
		}
		SerializationHeaderFooters.WriteElementHeader(_writer, elementId);
		element.BinaryWriteElementData(_writer);
		_writeStack.Push(element);
	}

	public void WriteEnd(SerializationElement element)
	{
		_writeStack.Pop();
		SerializationHeaderFooters.WriteElementFooter(_writer);
	}

	public void Write(SerializationElement element, int elementId = 0)
	{
		if (element != null)
		{
			WriteStart(element, elementId);
			WriteEnd(element);
		}
	}

	public void Flush()
	{
		_writer.Flush();
	}
}
