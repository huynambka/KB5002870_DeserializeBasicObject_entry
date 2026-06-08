using System;
using System.IO;
using Microsoft.Ceres.Common.Utils.SeekableTextReader;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Office.Server.Search.Query.Pipeline.RuleEvaluation;

internal sealed class ClassifierInput
{
	private long _QueryTextEnd = -1L;

	public Guid CurrentSiteId { get; set; }

	public Guid CurrentWebId { get; set; }

	public Guid CurrentSourceId { get; set; }

	public string Language { get; set; }

	public ITextualField QueryTextField { get; set; }

	public string TokenAnnotationName { get; set; }

	public string EntityAnnotationName { get; set; }

	public long QueryTextEnd
	{
		get
		{
			if (_QueryTextEnd < 0)
			{
				SeekableTextReader contentReader = ((IContentReaderCursorField)QueryTextField).ContentReader;
				try
				{
					string text = ((TextReader)(object)contentReader).ReadToEnd();
					_QueryTextEnd = text.Length;
				}
				finally
				{
					((IDisposable)contentReader)?.Dispose();
				}
			}
			return _QueryTextEnd;
		}
	}

	public long QueryTextStart => 0L;

	public string QueryTextString()
	{
		return QueryTextString(QueryTextStart, QueryTextEnd);
	}

	public string QueryTextString(long start, long end)
	{
		return ((IAnnotatableField)QueryTextField).Read(start, end);
	}
}
