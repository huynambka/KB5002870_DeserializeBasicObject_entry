using System;

namespace Microsoft.Ceres.SearchCore.Seeding.Io;

internal static class ProgressStream
{
	private sealed class ProgressReporter
	{
		private readonly Action<long> tracker;

		private long currentProgress;

		internal ProgressReporter(Action<long> progress)
		{
			tracker = progress;
		}

		internal void Report(DataChunk chunk, int processedBytes)
		{
			tracker(currentProgress += Math.Min(chunk.WantedLength, processedBytes));
		}
	}

	private sealed class StreamProgressTracker : IStream, IDisposable
	{
		private readonly IStream backingStream;

		private readonly ProgressReporter reporter;

		public int PreferredChunkSize => backingStream.PreferredChunkSize;

		public int RequiredAlignmentSize => backingStream.RequiredAlignmentSize;

		public StreamProgressTracker(IStream backingStream, ProgressReporter reporter)
		{
			this.backingStream = backingStream;
			this.reporter = reporter;
		}

		public void Dispose()
		{
			backingStream.Dispose();
		}

		public int Read(DataChunk chunk)
		{
			int num = backingStream.Read(chunk);
			reporter.Report(chunk, num);
			return num;
		}

		public void Write(DataChunk chunk)
		{
			backingStream.Write(chunk);
			reporter.Report(chunk, chunk.WantedLength);
		}

		public override string ToString()
		{
			return string.Concat("Progress(", backingStream, ")");
		}
	}

	private sealed class PositionalStreamProgressTracker : IPositionalStream, IStream, IDisposable
	{
		private readonly IPositionalStream backingStream;

		private readonly ProgressReporter reporter;

		public int PreferredChunkSize => backingStream.PreferredChunkSize;

		public int RequiredAlignmentSize => backingStream.RequiredAlignmentSize;

		public long Size
		{
			get
			{
				return backingStream.Size;
			}
			set
			{
				backingStream.Size = value;
			}
		}

		public long Position
		{
			get
			{
				return backingStream.Position;
			}
			set
			{
				backingStream.Position = value;
			}
		}

		public PositionalStreamProgressTracker(IPositionalStream backingStream, ProgressReporter reporter)
		{
			this.backingStream = backingStream;
			this.reporter = reporter;
		}

		public void Dispose()
		{
			backingStream.Dispose();
		}

		public int Read(DataChunk chunk)
		{
			int num = backingStream.Read(chunk);
			reporter.Report(chunk, num);
			return num;
		}

		public void Write(DataChunk chunk)
		{
			backingStream.Write(chunk);
			reporter.Report(chunk, chunk.WantedLength);
		}

		public int Read(long position, DataChunk chunk)
		{
			int num = backingStream.Read(position, chunk);
			reporter.Report(chunk, num);
			return num;
		}

		public void Write(long position, DataChunk chunk)
		{
			backingStream.Write(position, chunk);
			reporter.Report(chunk, chunk.WantedLength);
		}

		public override string ToString()
		{
			return string.Concat("Progress(", backingStream, ")");
		}
	}

	internal static IStream TrackProgress(this IStream stream, Action<long> progress)
	{
		if (progress == null)
		{
			return stream;
		}
		if (!(stream is IPositionalStream backingStream))
		{
			return new StreamProgressTracker(stream, new ProgressReporter(progress));
		}
		return new PositionalStreamProgressTracker(backingStream, new ProgressReporter(progress));
	}
}
