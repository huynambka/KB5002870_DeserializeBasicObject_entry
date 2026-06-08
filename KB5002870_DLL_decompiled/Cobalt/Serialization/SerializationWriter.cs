using System.Collections.Generic;

namespace Cobalt.Serialization;

public abstract class SerializationWriter : ISerializationWriter
{
	private readonly Stack<IIdNamespace> _idNamespaceStack = new Stack<IIdNamespace>();

	public IIdNamespace CurrentIdNamespace
	{
		get
		{
			if (_idNamespaceStack.Count != 0)
			{
				return _idNamespaceStack.Peek();
			}
			return null;
		}
	}

	public abstract void WriteBeginElement(int elementId);

	public abstract void WriteEndElement();

	public abstract void Flush();

	public void WriteStart(SerializationElement element, int elementId = 0)
	{
		element.WriteStart(this, elementId);
	}

	public void WriteEnd(SerializationElement element)
	{
		element.WriteEnd(this);
	}

	public void Write(SerializationElement element, int elementId = 0)
	{
		if (element != null)
		{
			WriteStart(element, elementId);
			WriteEnd(element);
		}
	}

	public void PushIdNamespace(IIdNamespace idNamespace)
	{
		_idNamespaceStack.Push(idNamespace);
	}

	public void PopIdNamespace(IIdNamespace idNamespace)
	{
		_idNamespaceStack.Pop();
	}
}
