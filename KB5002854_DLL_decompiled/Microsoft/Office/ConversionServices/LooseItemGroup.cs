using System;
using System.Collections.Generic;

namespace Microsoft.Office.ConversionServices;

internal class LooseItemGroup
{
	private const int GroupOverhead = 120;

	private const int PerItemOverhead = 60;

	private LinkedList<LooseItem> m_items = new LinkedList<LooseItem>();

	private int m_itemsByteCount;

	internal int ByteCount => m_itemsByteCount + 120 + 60 * m_items.Count;

	internal int Count => m_items.Count;

	internal LinkedList<LooseItem> Items => m_items;

	internal LooseItemGroup()
	{
	}

	internal LooseItem AddItem(string inputUrl, string outputUrl)
	{
		if (string.IsNullOrEmpty(inputUrl))
		{
			throw new ArgumentNullException("inputUrl");
		}
		if (string.IsNullOrEmpty(outputUrl))
		{
			throw new ArgumentNullException("outputUrl");
		}
		LooseItem looseItem = new LooseItem(inputUrl, outputUrl);
		m_items.AddLast(looseItem);
		m_itemsByteCount += looseItem.ByteCount;
		return looseItem;
	}

	internal LinkedListNode<LooseItem> GetItemsChunk(LinkedListNode<LooseItem> firstItem, int maxSize, int maxItem, out ICollection<string> inputUrls, out ICollection<string> outputUrls)
	{
		int num = maxSize - 120;
		int num2 = maxItem;
		inputUrls = new LinkedList<string>();
		outputUrls = new LinkedList<string>();
		LinkedListNode<LooseItem> linkedListNode;
		for (linkedListNode = firstItem; linkedListNode != null; linkedListNode = linkedListNode.Next)
		{
			num -= linkedListNode.Value.ByteCount + 60;
			num2--;
			if (num < 0 || num2 < 0)
			{
				break;
			}
			inputUrls.Add(linkedListNode.Value.InputUrl);
			outputUrls.Add(linkedListNode.Value.OutputUrl);
		}
		return linkedListNode;
	}
}
