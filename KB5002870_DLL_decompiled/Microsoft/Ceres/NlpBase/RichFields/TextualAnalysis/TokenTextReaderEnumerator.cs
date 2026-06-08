using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Microsoft.Ceres.Common.Utils.SeekableTextReader;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.NlpBase.RichFields.TextualAnalysis;

public sealed class TokenTextReaderEnumerator : IAnnotationTextReaderEnumerator, IEnumerator<SeekableTextReader>, IDisposable, IEnumerator
{
	private readonly Range window;

	private SeekableTextReader textualFieldText;

	private SeekableTextReaderWindow windowTextReader;

	private SeekableTextReader currentTextReader;

	private TokenEnumerator tokens;

	private long currentLength;

	private long currentBoundary;

	public SeekableTextReader Current => currentTextReader;

	object IEnumerator.Current => Current;

	public Range CurrentRange => tokens.Current.Range;

	public long CurrentBoundary => currentBoundary;

	public long CurrentLength => currentLength;

	public TokenTextReaderEnumerator(ITextualField field, Range window)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		this.window = window;
		textualFieldText = field.GetContentReader(((Range)(ref window)).Start, ((Range)(ref window)).End);
		windowTextReader = new SeekableTextReaderWindow(textualFieldText);
		currentTextReader = (SeekableTextReader)(object)windowTextReader;
		tokens = new TokenEnumerator(field, window);
	}

	public bool MoveNext()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		Range currentRange = CurrentRange;
		currentBoundary = ((Range)(ref currentRange)).End;
		if (!tokens.MoveNext() || tokens.Current == null)
		{
			return false;
		}
		SeekableTextReader obj = textualFieldText;
		Range currentRange2 = CurrentRange;
		long start = ((Range)(ref currentRange2)).Start;
		Range val = window;
		obj.Seek(start - ((Range)(ref val)).Start);
		Range currentRange3 = CurrentRange;
		long end = ((Range)(ref currentRange3)).End;
		Range currentRange4 = CurrentRange;
		currentLength = end - ((Range)(ref currentRange4)).Start;
		SeekableTextReaderWindow obj2 = windowTextReader;
		Range currentRange5 = CurrentRange;
		long start2 = ((Range)(ref currentRange5)).Start;
		Range val2 = window;
		obj2.ResetWindow(start2 - ((Range)(ref val2)).Start, currentLength);
		currentTextReader.Seek(0L);
		return true;
	}

	public void Reset()
	{
		tokens.Reset();
		ResetTextReader();
	}

	public void ResetTextReader()
	{
		currentTextReader.Seek(0L);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (disposing)
		{
			if (windowTextReader != null)
			{
				((TextReader)(object)windowTextReader).Dispose();
			}
			if (currentTextReader != null)
			{
				((TextReader)(object)currentTextReader).Dispose();
			}
			tokens.Dispose();
		}
	}
}
