using System;
using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.ProgressReporting;
using Cobalt.StreamStorage;

namespace Cobalt;

public class StreamDump : Dump
{
	public class EntropyAnalyzer : Bytes
	{
		private readonly Bytes _baseBytes;

		private readonly ulong[] _byteHistogram = new ulong[256];

		private long _readPosition;

		private static readonly byte[] InternalBuffer = new byte[8192];

		public override bool CanRead => _baseBytes.CanRead;

		public override bool CanWrite => _baseBytes.CanWrite;

		public override long Length => _baseBytes.Length;

		public EntropyAnalyzer(Bytes bytes)
		{
			_baseBytes = bytes;
		}

		public double CalculateEntropy()
		{
			EnsureReadAll();
			double num = 0.0;
			for (int i = 0; i < _byteHistogram.Length; i = checked(i + 1))
			{
				if (_byteHistogram[i] != 0)
				{
					double num2 = (double)_byteHistogram[i] / (double)Length;
					num -= num2 * (Math.Log(num2) / Math.Log(2.0));
				}
			}
			return num;
		}

		public override void Flush()
		{
			_baseBytes.Flush();
		}

		public override void SetLength(long value)
		{
			_baseBytes.SetLength(value);
		}

		public override int Read(Range rangeToRead, byte[] buffer, int offset)
		{
			checked
			{
				while ((long)rangeToRead.Min > _readPosition)
				{
					int num = _baseBytes.Read(Range.CreateFromFirstAndSize((ulong)_readPosition, (ulong)Math.Min(InternalBuffer.Length, (long)rangeToRead.Min - _readPosition)), InternalBuffer, 0);
					for (int i = 0; i < num; i++)
					{
						_byteHistogram[InternalBuffer[i]]++;
					}
					_readPosition += num;
				}
				int num2 = _baseBytes.Read(rangeToRead, buffer, offset);
				long num3 = (long)rangeToRead.Min;
				long num4 = num3 + num2;
				if (_readPosition >= num3 && _readPosition < num4)
				{
					for (int j = offset + (int)(_readPosition - num3); j < offset + num2; j++)
					{
						_byteHistogram[buffer[j]]++;
					}
					_readPosition = num4;
				}
				return num2;
			}
		}

		public override void Write(Range rangeToWrite, byte[] buffer, int offset)
		{
			_baseBytes.Write(rangeToWrite, buffer, offset);
		}

		private void EnsureReadAll()
		{
			if (_readPosition < Length)
			{
				new StreamFromBytes(this, _readPosition).CopyTo(new NullStream());
			}
		}
	}

	private readonly Dictionary<string, EntropyAnalyzer> _streams;

	private readonly DumpAnalysisConfig _dumpAnalysisConfig;

	public Bytes Content { get; private set; }

	public StreamDump(GenericFdaNew genericFda, DumpAnalysisConfig dumpAnalysisConfig)
	{
		_streams = new Dictionary<string, EntropyAnalyzer>();
		_dumpAnalysisConfig = dumpAnalysisConfig;
		foreach (ExtendedGuid streamId in genericFda.StreamIds)
		{
			GenericFdaStreamNew stream = genericFda.GetStream(streamId);
			bool flag = streamId == GenericFdaNew.ContentStreamId;
			if (flag)
			{
				Content = stream;
			}
			_streams.Add(flag ? "Content Stream" : streamId.ToString(), new EntropyAnalyzer(stream));
		}
	}

	public StreamDump(IObjectStorage objectStorage, DumpAnalysisConfig dumpAnalysisConfig)
	{
		_streams = new Dictionary<string, EntropyAnalyzer>();
		_dumpAnalysisConfig = dumpAnalysisConfig;
		foreach (Tuple<BinaryId, IStreamStorageObject> stream in objectStorage.GetStreams())
		{
			BinaryId item = stream.Item1;
			IStreamStorageObject item2 = stream.Item2;
			bool isNil = item.IsNil;
			if (isNil)
			{
				Content = item2.GetStreamData();
			}
			_streams.Add(isNil ? "Content Stream" : item.ToString(), new EntropyAnalyzer(item2.GetStreamData()));
		}
	}

	public override DumpReport GetReport(Progress progress)
	{
		DumpReport dumpReport = new DumpReport("Streams");
		dumpReport.MarkChecked();
		using (progress = Progress.Ensure(progress, "Analyzing streams"))
		{
			foreach (KeyValuePair<string, EntropyAnalyzer> stream in _streams)
			{
				using Progress progress2 = progress.CreateChildProgress(new CustomWorkValue(_streams.Count, 1L));
				string key = stream.Key;
				EntropyAnalyzer value = stream.Value;
				DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
				if (_dumpAnalysisConfig.HasFlag(DumpAnalysisConfig.AnalyzeZip))
				{
					ZipCheckResults zipCheckResults = ZipCheck.Analyze(value, progress2);
					if (zipCheckResults.ZipFileDetected)
					{
						diagnosticDumpTable.AddRow("Zip Analysis", zipCheckResults);
						if (zipCheckResults.IsCorrupt)
						{
							dumpReport.AddIssue("Zip analysis indicates a corrupt zip file");
						}
					}
				}
				double num = value.CalculateEntropy();
				diagnosticDumpTable.AddRow("Entropy", num);
				if (num < 0.5)
				{
					dumpReport.AddIssue(DumpReport.IssueSeverity.Warning, "Stream entropy is supicious: {0}", num);
				}
				dumpReport.AddDiagnosticObject(key, diagnosticDumpTable);
			}
			return dumpReport;
		}
	}
}
