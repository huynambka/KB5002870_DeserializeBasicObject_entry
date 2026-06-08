using System;
using System.Collections.Generic;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Cobalt.ProgressReporting;

namespace Cobalt;

public static class RdcUnitOfChangeAnalyzer
{
	public static IList<UnitOfChange> RdcAnalyze(Bytes input, Progress progress = null)
	{
		using (ComponentTracer.Create(ComponentId.FilterMaxUnitOfChangeAnalysis, Log.Level.Verbose, "RdcAnalyze", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\Fda\\RdcUnitOfChange.cs", 48))
		{
			using (progress = Progress.Ensure(progress, "FilterMax Analysis"))
			{
				List<UnitOfChange> list = new List<UnitOfChange>();
				if (input.Length == 0)
				{
					return list;
				}
				FilterMaxAnalyzer filterMaxAnalyzer = new FilterMaxAnalyzer();
				CobaltRandomAccessBinaryReader cobaltRandomAccessBinaryReader = new CobaltRandomAccessBinaryReader(input, 0L);
				while (true)
				{
					FindNextChunkResult findNextChunkResult = filterMaxAnalyzer.FindNextChunk(cobaltRandomAccessBinaryReader, endOfReaderIsEndOfStream: true);
					progress.WorkDone = new CustomWorkValue(input.Length, cobaltRandomAccessBinaryReader.LogicalPosition);
					if (findNextChunkResult is NoMoreChunksResult)
					{
						break;
					}
					if (findNextChunkResult is NeedMoreDataResult)
					{
						throw new CatastrophicBugException("FindNextChunk wants more data, but we've given it everything");
					}
					if (findNextChunkResult is FoundChunkResult)
					{
						FoundChunkResult foundChunkResult = (FoundChunkResult)findNextChunkResult;
						list.Add(new UnitOfChange(foundChunkResult.Location, foundChunkResult.Signature, foundChunkResult.DiagnosticId));
						continue;
					}
					throw new NotSupportedException();
				}
				return list;
			}
		}
	}
}
