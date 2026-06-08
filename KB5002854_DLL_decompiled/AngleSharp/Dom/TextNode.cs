using System.Diagnostics;
using System.IO;
using System.Text;
using AngleSharp.Dom.Collections;
using AngleSharp.Extensions;
using AngleSharp.Html;

namespace AngleSharp.Dom;

[DebuggerStepThrough]
internal sealed class TextNode : CharacterData, IText, ICharacterData, INode, IEventTarget, IMarkupFormattable, IChildNode, INonDocumentTypeChildNode
{
	internal bool IsEmpty
	{
		get
		{
			for (int i = 0; i < base.Length; i++)
			{
				if (!base[i].IsSpaceCharacter())
				{
					return false;
				}
			}
			return true;
		}
	}

	public string Text
	{
		get
		{
			Node previousSibling = base.PreviousSibling;
			TextNode textNode = this;
			StringBuilder stringBuilder = Pool.NewStringBuilder();
			while (previousSibling is TextNode)
			{
				textNode = (TextNode)previousSibling;
				previousSibling = textNode.PreviousSibling;
			}
			do
			{
				stringBuilder.Append(textNode.Data);
				textNode = textNode.NextSibling as TextNode;
			}
			while (textNode != null);
			return stringBuilder.ToPool();
		}
	}

	public IElement AssignedSlot
	{
		get
		{
			IElement parentElement = base.ParentElement;
			if (parentElement.IsShadow())
			{
				return parentElement.ShadowRoot.GetAssignedSlot(null);
			}
			return null;
		}
	}

	internal TextNode(Document owner)
		: this(owner, string.Empty)
	{
	}

	internal TextNode(Document owner, string text)
		: base(owner, "#text", NodeType.Text, text)
	{
	}

	public override INode Clone(bool deep = true)
	{
		TextNode textNode = new TextNode(base.Owner, base.Data);
		CloneNode(textNode, deep);
		return textNode;
	}

	public IText Split(int offset)
	{
		int length = base.Length;
		if (offset > length)
		{
			throw new DomException(DomError.IndexSizeError);
		}
		int count = length - offset;
		string text = Substring(offset, count);
		TextNode newNode = new TextNode(base.Owner, text);
		Node parent = base.Parent;
		Document owner = base.Owner;
		if (parent != null)
		{
			int index = this.Index();
			parent.InsertBefore(newNode, base.NextSibling);
			owner.ForEachRange((Range m) => m.Head == this && m.Start > offset, delegate(Range m)
			{
				m.StartWith(newNode, m.Start - offset);
			});
			owner.ForEachRange((Range m) => m.Tail == this && m.End > offset, delegate(Range m)
			{
				m.EndWith(newNode, m.End - offset);
			});
			owner.ForEachRange((Range m) => m.Head == parent && m.Start == index + 1, delegate(Range m)
			{
				m.StartWith(parent, m.Start + 1);
			});
			owner.ForEachRange((Range m) => m.Tail == parent && m.End == index + 1, delegate(Range m)
			{
				m.StartWith(parent, m.End + 1);
			});
		}
		Replace(offset, count, string.Empty);
		if (parent != null)
		{
			owner.ForEachRange((Range m) => m.Head == this && m.Start > offset, delegate(Range m)
			{
				m.StartWith(this, offset);
			});
			owner.ForEachRange((Range m) => m.Tail == this && m.End > offset, delegate(Range m)
			{
				m.EndWith(this, offset);
			});
		}
		return newNode;
	}

	public override void ToHtml(TextWriter writer, IMarkupFormatter formatter)
	{
		if (base.Parent != null && base.Parent.Flags.HasFlag(NodeFlags.LiteralText))
		{
			writer.Write(base.Data);
		}
		else
		{
			base.ToHtml(writer, formatter);
		}
	}
}
