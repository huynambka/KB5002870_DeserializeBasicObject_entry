using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Microsoft.Ceres.Common.Utils.SeekableTextReader;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.NlpBase.RichFields.TextualAnalysis;

public sealed class AnnotationTextReaderEnumerator : IAnnotationTextReaderEnumerator, IEnumerator<SeekableTextReader>, IDisposable, IEnumerator
{
	private readonly SeekableTextReader textualFieldText;

	private readonly SeekableTextReaderWindow windowTextReader;

	private SeekableTextReader currentTextReader;

	private IEnumerator<IAnnotation> annotations;

	private IEnumerator<IAnnotation> tokenAnnotations;

	private readonly IAnnotationStoreReader annotationstoreReader;

	private readonly Func<IAnnotation, bool> queryPredicate;

	private readonly Action moveNextFunction;

	private readonly string annotationAttribute;

	private readonly Range window;

	private readonly bool alignWithTokens;

	private long currentBoundary;

	private int currentLength;

	private long lastTokenBoundary;

	public SeekableTextReader Current => currentTextReader;

	object IEnumerator.Current => Current;

	public Range CurrentRange => annotations.Current.Range;

	public long CurrentBoundary => currentBoundary;

	public long CurrentLength => currentLength;

	public AnnotationTextReaderEnumerator(ITextualField field, string annotationName, bool alignWithTokens = false)
		: this(field, annotationName, Range.TotalRange, alignWithTokens)
	{
	}//IL_0003: Unknown result type (might be due to invalid IL or missing references)


	public AnnotationTextReaderEnumerator(ITextualField field, string annotationName, Range window, bool alignWithTokens = false)
		: this(field, annotationName, string.Empty, window, alignWithTokens)
	{
	}//IL_0008: Unknown result type (might be due to invalid IL or missing references)


	public AnnotationTextReaderEnumerator(ITextualField field, string annotationName, string annotationAttribute, bool alignWithTokens = false)
		: this(field, annotationName, annotationAttribute, Range.TotalRange, alignWithTokens)
	{
	}//IL_0004: Unknown result type (might be due to invalid IL or missing references)


	public AnnotationTextReaderEnumerator(ITextualField field, string annotationName, string annotationAttribute, Range window, bool alignWithTokens = false)
		: this(field, (IAnnotation x) => x.Name == annotationName, annotationAttribute, window, alignWithTokens)
	{
	}//IL_0023: Unknown result type (might be due to invalid IL or missing references)


	public AnnotationTextReaderEnumerator(ITextualField field, Func<IAnnotation, bool> predicate, string annotationAttribute, Range window, bool alignWithTokens = false)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		annotationstoreReader = ((IAnnotatableField)field).AnnotationStore.OpenReader();
		queryPredicate = predicate;
		this.annotationAttribute = annotationAttribute;
		this.window = window;
		this.alignWithTokens = alignWithTokens;
		textualFieldText = field.GetContentReader(((Range)(ref window)).Start, ((Range)(ref window)).End);
		if (string.IsNullOrEmpty(annotationAttribute))
		{
			windowTextReader = new SeekableTextReaderWindow(textualFieldText);
			currentTextReader = (SeekableTextReader)(object)windowTextReader;
			moveNextFunction = MoveNextOnText;
		}
		else
		{
			moveNextFunction = MoveNextOnAttribute;
		}
		Reset();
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
			((TextReader)(object)textualFieldText).Dispose();
			annotations.Dispose();
			if (alignWithTokens)
			{
				tokenAnnotations.Dispose();
			}
			if (annotationstoreReader != null)
			{
				((IDisposable)annotationstoreReader).Dispose();
			}
		}
	}

	public bool MoveNext()
	{
		if (!annotations.MoveNext() || annotations.Current == null)
		{
			return false;
		}
		GetTokenBoundary();
		moveNextFunction();
		return true;
	}

	private void MoveNextOnText()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		SeekableTextReader obj = textualFieldText;
		Range currentRange = CurrentRange;
		long start = ((Range)(ref currentRange)).Start;
		Range val = window;
		obj.Seek(start - ((Range)(ref val)).Start);
		Range currentRange2 = CurrentRange;
		long end = ((Range)(ref currentRange2)).End;
		Range currentRange3 = CurrentRange;
		currentLength = (int)(end - ((Range)(ref currentRange3)).Start);
		SeekableTextReaderWindow obj2 = windowTextReader;
		Range currentRange4 = CurrentRange;
		long start2 = ((Range)(ref currentRange4)).Start;
		Range val2 = window;
		obj2.ResetWindow(start2 - ((Range)(ref val2)).Start, (long)currentLength);
		currentTextReader.Seek(0L);
	}

	private void MoveNextOnAttribute()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		string attribute = ((IAnnotationAttributes)annotations.Current).GetAttribute(annotationAttribute);
		if (attribute != null)
		{
			currentTextReader = (SeekableTextReader)new SeekableStringReader(attribute);
			currentLength = attribute.Length;
		}
		else
		{
			currentTextReader = SeekableTextReader.Null;
			currentLength = 0;
		}
	}

	public void ResetTextReader()
	{
		currentTextReader.Seek(0L);
	}

	private void GetTokenBoundary()
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		if (alignWithTokens && tokenAnnotations.Current != null)
		{
			do
			{
				Range currentRange = CurrentRange;
				long start = ((Range)(ref currentRange)).Start;
				Range range = tokenAnnotations.Current.Range;
				if (start <= ((Range)(ref range)).End)
				{
					break;
				}
				Range range2 = tokenAnnotations.Current.Range;
				lastTokenBoundary = ((Range)(ref range2)).End;
			}
			while (tokenAnnotations.MoveNext());
			Range range3 = tokenAnnotations.Current.Range;
			long start2 = ((Range)(ref range3)).Start;
			Range currentRange2 = CurrentRange;
			long num;
			if (start2 >= ((Range)(ref currentRange2)).Start)
			{
				long val = lastTokenBoundary;
				Range currentRange3 = CurrentRange;
				num = Math.Min(val, ((Range)(ref currentRange3)).Start);
			}
			else
			{
				Range currentRange4 = CurrentRange;
				num = ((Range)(ref currentRange4)).Start;
			}
			currentBoundary = num;
		}
		else
		{
			Range currentRange5 = CurrentRange;
			currentBoundary = ((Range)(ref currentRange5)).Start;
		}
	}

	public void Reset()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		textualFieldText.Seek(0L);
		if (annotations != null)
		{
			annotations.Dispose();
		}
		IAnnotationStoreReader obj = annotationstoreReader;
		Func<IAnnotation, bool> func = queryPredicate;
		Range val = window;
		long start = ((Range)(ref val)).Start;
		Range val2 = window;
		annotations = AnnotationStoreReaderConvenience.Query(obj, func, start, ((Range)(ref val2)).End).GetEnumerator();
		if (alignWithTokens)
		{
			if (tokenAnnotations != null)
			{
				tokenAnnotations.Dispose();
			}
			IAnnotationStoreReader obj2 = annotationstoreReader;
			Func<IAnnotation, bool> obj3 = (IAnnotation x) => x.Name == "token";
			Range val3 = window;
			long start2 = ((Range)(ref val3)).Start;
			Range val4 = window;
			tokenAnnotations = AnnotationStoreReaderConvenience.Query(obj2, obj3, start2, ((Range)(ref val4)).End).GetEnumerator();
			tokenAnnotations.MoveNext();
			lastTokenBoundary = 0L;
		}
	}
}
