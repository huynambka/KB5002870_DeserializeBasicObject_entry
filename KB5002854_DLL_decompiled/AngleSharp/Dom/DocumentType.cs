using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using AngleSharp.Extensions;

namespace AngleSharp.Dom;

[DebuggerStepThrough]
internal sealed class DocumentType : Node, IDocumentType, INode, IEventTarget, IMarkupFormattable, IChildNode
{
	public IElement PreviousElementSibling
	{
		get
		{
			Node parent = base.Parent;
			if (parent != null)
			{
				bool flag = false;
				for (int num = parent.ChildNodes.Length - 1; num >= 0; num--)
				{
					if (parent.ChildNodes[num] == this)
					{
						flag = true;
					}
					else if (flag && parent.ChildNodes[num] is IElement)
					{
						return (IElement)parent.ChildNodes[num];
					}
				}
			}
			return null;
		}
	}

	public IElement NextElementSibling
	{
		get
		{
			Node parent = base.Parent;
			if (parent != null)
			{
				int length = parent.ChildNodes.Length;
				bool flag = false;
				for (int i = 0; i < length; i++)
				{
					if (parent.ChildNodes[i] == this)
					{
						flag = true;
					}
					else if (flag && parent.ChildNodes[i] is IElement)
					{
						return (IElement)parent.ChildNodes[i];
					}
				}
			}
			return null;
		}
	}

	public IEnumerable<Entity> Entities => Enumerable.Empty<Entity>();

	public IEnumerable<Notation> Notations => Enumerable.Empty<Notation>();

	public string Name => base.NodeName;

	public string PublicIdentifier { get; set; }

	public string SystemIdentifier { get; set; }

	public string InternalSubset { get; set; }

	internal DocumentType(Document owner, string name)
		: base(owner, name, NodeType.DocumentType)
	{
		PublicIdentifier = string.Empty;
		SystemIdentifier = string.Empty;
	}

	public override INode Clone(bool deep = true)
	{
		DocumentType documentType = new DocumentType(base.Owner, Name)
		{
			PublicIdentifier = PublicIdentifier,
			SystemIdentifier = SystemIdentifier,
			InternalSubset = InternalSubset
		};
		CloneNode(documentType, deep);
		return documentType;
	}

	public void Before(params INode[] nodes)
	{
		this.InsertBefore(nodes);
	}

	public void After(params INode[] nodes)
	{
		this.InsertAfter(nodes);
	}

	public void Replace(params INode[] nodes)
	{
		this.ReplaceWith(nodes);
	}

	public void Remove()
	{
		this.RemoveFromParent();
	}

	public override void ToHtml(TextWriter writer, IMarkupFormatter formatter)
	{
		writer.Write(formatter.Doctype(this));
	}

	protected override string LocateNamespace(string prefix)
	{
		return null;
	}

	protected override string LocatePrefix(string namespaceUri)
	{
		return null;
	}
}
