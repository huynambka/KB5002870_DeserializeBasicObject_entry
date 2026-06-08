using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Microsoft.Ceres.NlpBase.Automata;
using Microsoft.Ceres.NlpBase.Automata.Util;
using Microsoft.Ceres.NlpBase.DictionaryInterface;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

public sealed class CodePointStringDictionaryStateTraverser : IDictionaryStateTraverser<int, string>, IEnumerator<int>, IDisposable, IEnumerator
{
	private const int BitsPerChar = 16;

	private readonly AutomatonDictionaryStateTraverser wrappedStatetraverser;

	private int historyTop;

	internal readonly List<int> History;

	private Stack<int> traversedPath;

	private int currentCodepoint;

	private readonly ReverseUtf8Converter converter = new ReverseUtf8Converter();

	public int Current => currentCodepoint;

	object IEnumerator.Current => Current;

	public int Depth { get; private set; }

	public int FastTraversableInfo => wrappedStatetraverser.FastTraversableInfo;

	public string Value => Utf8Utils.ConvertUtf8BytesToString(wrappedStatetraverser.Value);

	public int UniqueStateIdentifier => wrappedStatetraverser.UniqueStateIdentifier;

	public bool IsFastTraversable => wrappedStatetraverser.IsFastTraversable;

	public string TraversedPath
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			int[] array = traversedPath.ToArray();
			for (int num = array.Length - 1; num > -1; num--)
			{
				stringBuilder.Append(char.ConvertFromUtf32(array[num]));
			}
			return stringBuilder.ToString();
		}
	}

	public bool IsPreviousFinal { get; private set; }

	public CodePointStringDictionaryStateTraverser(AutomatonDictionaryStateTraverser stateTraverser)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		wrappedStatetraverser = stateTraverser;
		History = new List<int>();
		traversedPath = new Stack<int>();
	}

	public CodePointStringDictionaryStateTraverser(AutomatonDictionaryStateTraverser stateTraverser, int[] prefix)
		: this(stateTraverser)
	{
		for (int i = 0; i < prefix.Length; i++)
		{
			traversedPath.Push(prefix[i]);
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
	}

	public bool MoveNext()
	{
		IsPreviousFinal = IsFinal();
		PushNewCharacter();
		currentCodepoint = ExtractTopCodepoint();
		if (currentCodepoint != -1)
		{
			traversedPath.Push(currentCodepoint);
			return true;
		}
		Depth = -1;
		return false;
	}

	private void PushNewCharacter()
	{
		int num = 0;
		do
		{
			if (wrappedStatetraverser.MoveNext())
			{
				byte current = wrappedStatetraverser.Current;
				PruneHistory(wrappedStatetraverser.Depth - 1);
				if (historyTop == 0 || GetRemainingBytes(History[historyTop - 1]) == 0)
				{
					num = Utf8Utils.GetCharLength(current) - 1;
					Depth++;
				}
				else
				{
					num = GetRemainingBytes(History[historyTop - 1]) - 1;
				}
				int item = NewHistoryEntry(current, num);
				History.Add(item);
				historyTop++;
			}
			else if (wrappedStatetraverser.Depth == -1)
			{
				PruneHistory(0);
			}
		}
		while (num > 0);
	}

	private int ExtractTopCodepoint()
	{
		int num = historyTop - 1;
		if (num >= 0)
		{
			while (converter.NeedsMoreData)
			{
				converter.PushByte(GetSymbol(History[num]));
				num--;
			}
			int codePoint = converter.CodePoint;
			converter.Reset();
			return codePoint;
		}
		return -1;
	}

	private void PruneHistory(int newHistoryTop)
	{
		while (historyTop > newHistoryTop)
		{
			historyTop--;
			int historyEntry = History[historyTop];
			History.RemoveAt(historyTop);
			if (Utf8Utils.IsLeadByte(GetSymbol(historyEntry)))
			{
				Depth--;
				traversedPath.Pop();
			}
		}
	}

	internal static byte GetSymbol(int historyEntry)
	{
		return (byte)(historyEntry >> 16);
	}

	internal static short GetRemainingBytes(int historyEntry)
	{
		return (short)historyEntry;
	}

	private static int NewHistoryEntry(byte symbol, int remainingBytes)
	{
		return (symbol << 16) | remainingBytes;
	}

	public void Reset()
	{
		throw new NotImplementedException();
	}

	public void Prune()
	{
		wrappedStatetraverser.Prune();
		PruneHistory(wrappedStatetraverser.Depth);
	}

	public bool IsFinal()
	{
		return wrappedStatetraverser.IsFinal();
	}

	public bool HasTransitions()
	{
		return wrappedStatetraverser.HasTransitions();
	}
}
