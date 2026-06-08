using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net.Mail;
using System.Text;
using Microsoft.Ceres.Common.Utils.SeekableTextReader;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;

namespace Microsoft.Ceres.NlpBase.RichFields.TextualAnalysis;

public sealed class UriNormalizingEnumerator : IEnumerator<IAnnotation>, IDisposable, IEnumerator
{
	public const string UriAnnotationName = "normalizedUri";

	private const long EmailSubDomainExtractionLimit = 100L;

	private readonly Queue<IAnnotation> queuedAnnotations = new Queue<IAnnotation>(2);

	private readonly SeekableTextReader textualFieldText;

	private IEnumerator<IAnnotation> wrappedEnumerator;

	private IAnnotation current;

	private StringBuilder outputBuilder;

	public IAnnotation Current => current;

	object IEnumerator.Current => Current;

	public UriNormalizingEnumerator(IEnumerator<IAnnotation> inputAnnotations, SeekableTextReader inputText)
	{
		wrappedEnumerator = inputAnnotations;
		textualFieldText = inputText;
	}

	public bool MoveNext()
	{
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		if (queuedAnnotations.Count > 0)
		{
			current = queuedAnnotations.Dequeue();
			return true;
		}
		if (!wrappedEnumerator.MoveNext())
		{
			current = null;
			return false;
		}
		current = wrappedEnumerator.Current;
		if (IsUrlAndPhrase(current))
		{
			Range range = current.Range;
			long start = ((Range)(ref range)).Start;
			Range range2 = current.Range;
			if (Uri.TryCreate(GetTokenAsString(start, ((Range)(ref range2)).End), UriKind.Absolute, out var result) && result.IsFile)
			{
				try
				{
					string fileName = Path.GetFileName(result.LocalPath);
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(result.LocalPath);
					if (!string.IsNullOrWhiteSpace(fileName) && !string.IsNullOrWhiteSpace(fileNameWithoutExtension))
					{
						queuedAnnotations.Enqueue((IAnnotation)(object)CreateAnnotation(fileName));
						queuedAnnotations.Enqueue((IAnnotation)(object)CreateAnnotation(fileNameWithoutExtension));
					}
				}
				catch (ArgumentException)
				{
				}
			}
		}
		if (IsEmailAndPhrase(current))
		{
			Range range3 = current.Range;
			if (((Range)(ref range3)).Length <= 100)
			{
				Range range4 = current.Range;
				long start2 = ((Range)(ref range4)).Start;
				Range range5 = current.Range;
				if (MailAdressTryParse(GetTokenAsString(start2, ((Range)(ref range5)).End), out var mailAddress))
				{
					string host = mailAddress.Host;
					queuedAnnotations.Enqueue((IAnnotation)(object)CreateAnnotation(host));
					int startIndex = 0;
					int num = host.IndexOf('.', startIndex);
					while (num > 0)
					{
						startIndex = num + 1;
						num = host.IndexOf('.', startIndex);
						if (num == -1)
						{
							break;
						}
						queuedAnnotations.Enqueue((IAnnotation)(object)CreateAnnotation(host.Substring(startIndex)));
					}
				}
			}
		}
		return true;
	}

	private IUpdatableAnnotation CreateAnnotation(string normalization)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		IUpdatableAnnotation val = AnnotationFactory.Create("normalizedUri", current.Range);
		((IUpdatableAnnotationAttributes)val).SetAttribute("normalization", normalization);
		return val;
	}

	private string GetTokenAsString(long start, long end)
	{
		if (outputBuilder == null)
		{
			outputBuilder = new StringBuilder(10);
		}
		outputBuilder.Clear();
		if (start > textualFieldText.Length)
		{
			return string.Empty;
		}
		textualFieldText.Seek(start);
		int num = ((TextReader)(object)textualFieldText).Read();
		while (num != -1 && textualFieldText.Position <= end)
		{
			outputBuilder.Append((char)num);
			num = ((TextReader)(object)textualFieldText).Read();
		}
		return outputBuilder.ToString();
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (disposing && wrappedEnumerator != null)
		{
			wrappedEnumerator.Dispose();
			((TextReader)(object)textualFieldText).Dispose();
			wrappedEnumerator = null;
		}
	}

	public void Reset()
	{
		throw new NotSupportedException("Annotationstore does not support Reset().");
	}

	private bool IsUrlAndPhrase(IAnnotation annotation)
	{
		string attribute = ((IAnnotationAttributes)annotation).GetAttribute("type");
		if (attribute != null && attribute.Length == 3 && attribute[0] == 'P')
		{
			return attribute[2] == 'U';
		}
		return false;
	}

	private static bool IsEmailAndPhrase(IAnnotation annotation)
	{
		string attribute = ((IAnnotationAttributes)annotation).GetAttribute("type");
		if (attribute != null && attribute.Length == 3 && attribute[0] == 'P')
		{
			return attribute[2] == 'E';
		}
		return false;
	}

	private static bool MailAdressTryParse(string address, out MailAddress mailAddress)
	{
		try
		{
			mailAddress = new MailAddress(address);
			return true;
		}
		catch (FormatException)
		{
			mailAddress = null;
			return false;
		}
	}
}
