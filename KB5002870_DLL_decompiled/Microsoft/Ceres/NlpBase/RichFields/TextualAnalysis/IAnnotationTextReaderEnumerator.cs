using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Ceres.Common.Utils.SeekableTextReader;
using Microsoft.Ceres.NlpBase.AnnotationStore;

namespace Microsoft.Ceres.NlpBase.RichFields.TextualAnalysis;

public interface IAnnotationTextReaderEnumerator : IEnumerator<SeekableTextReader>, IDisposable, IEnumerator
{
	Range CurrentRange { get; }

	long CurrentBoundary { get; }

	long CurrentLength { get; }

	void ResetTextReader();
}
