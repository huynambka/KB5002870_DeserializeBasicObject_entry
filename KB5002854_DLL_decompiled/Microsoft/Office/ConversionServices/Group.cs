using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Microsoft.Office.ConversionServices;

internal class Group
{
	private const int GroupOverhead = 120;

	private const int PerItemOverhead = 40;

	private LinkedList<GroupItem> m_items = new LinkedList<GroupItem>();

	private int m_itemsByteCount;

	private Uri m_inputRoot;

	private Uri m_outputRoot;

	private int m_baseUrlsByteCount;

	internal int ByteCount => m_baseUrlsByteCount + m_itemsByteCount + 120 + 40 * m_items.Count;

	internal int Count => m_items.Count;

	internal LinkedList<GroupItem> Items => m_items;

	internal Uri InputRoot => m_inputRoot;

	internal Uri OutputRoot => m_outputRoot;

	internal Group(Uri inputRoot, Uri outputRoot)
	{
		if (inputRoot == null)
		{
			throw new ArgumentNullException("inputRoot");
		}
		if (outputRoot == null)
		{
			throw new ArgumentNullException("outputRoot");
		}
		if (!inputRoot.IsAbsoluteUri)
		{
			throw new UriFormatException();
		}
		if (!outputRoot.IsAbsoluteUri)
		{
			throw new UriFormatException();
		}
		m_inputRoot = inputRoot;
		m_outputRoot = outputRoot;
		if (m_inputRoot.AbsoluteUri.Length > 256)
		{
			throw new PathTooLongException();
		}
		if (m_outputRoot.AbsoluteUri.Length > 256)
		{
			throw new PathTooLongException();
		}
		m_baseUrlsByteCount = Encoding.UTF8.GetByteCount(m_inputRoot.AbsoluteUri);
		m_baseUrlsByteCount += Encoding.UTF8.GetByteCount(m_outputRoot.AbsoluteUri);
	}

	internal GroupItem AddItem(string itemUrl)
	{
		if (string.IsNullOrEmpty(itemUrl))
		{
			throw new ArgumentNullException();
		}
		GroupItem groupItem = new GroupItem(itemUrl);
		m_items.AddLast(groupItem);
		m_itemsByteCount += groupItem.ByteCount;
		return groupItem;
	}

	internal LinkedListNode<GroupItem> GetItemsChunk(LinkedListNode<GroupItem> firstItem, int maxSize, int maxItem, out ICollection<string> itemUrls)
	{
		int num = maxSize - m_baseUrlsByteCount - 120;
		itemUrls = new LinkedList<string>();
		LinkedListNode<GroupItem> linkedListNode;
		for (linkedListNode = firstItem; linkedListNode != null; linkedListNode = linkedListNode.Next)
		{
			num -= linkedListNode.Value.ByteCount + 40;
			maxItem--;
			if (num < 0 || maxItem < 0)
			{
				break;
			}
			itemUrls.Add(linkedListNode.Value.Url);
		}
		return linkedListNode;
	}
}
