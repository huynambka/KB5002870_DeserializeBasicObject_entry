using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal abstract class SolutionStreams : IDisposable
{
	private class Header
	{
		private const uint ExpectedSignature = 1129206616u;

		private const int ExpectedVersion = 1;

		private const int MaxNumberOfStreams = 10000;

		private int _streamCount;

		public int StreamCount
		{
			get
			{
				return _streamCount;
			}
			set
			{
				_streamCount = value;
			}
		}

		internal void Read(Stream stream)
		{
			byte[] array = new byte[4];
			stream.Read(array, 0, 4);
			uint num = BitConverter.ToUInt32(array, 0);
			if (num != 1129206616)
			{
				throw new InfoPathConvertedDataMismatchException();
			}
			stream.Read(array, 0, 4);
			int num2 = BitConverter.ToInt32(array, 0);
			if (num2 != 1)
			{
				throw new InfoPathConvertedDataMismatchException();
			}
			stream.Read(array, 0, 4);
			_streamCount = BitConverter.ToInt32(array, 0);
			if (_streamCount > 10000)
			{
				ULS.SendTraceTag(1831956849u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Converted data contains too many streams: {0}. Forcing reconversion.", _streamCount);
				throw new InfoPathConvertedDataMismatchException();
			}
		}

		internal void Write(Stream stream)
		{
			byte[] bytes = BitConverter.GetBytes(1129206616u);
			stream.Write(bytes, 0, 4);
			bytes = BitConverter.GetBytes(1);
			stream.Write(bytes, 0, 4);
			bytes = BitConverter.GetBytes(_streamCount);
			stream.Write(bytes, 0, 4);
		}
	}

	private class StreamHeader
	{
		private string _name;

		private int _size;

		private int _originalSize;

		private bool _compressed;

		private int _offset;

		private byte[] _data;

		internal byte[] Data => _data;

		internal int Offset
		{
			get
			{
				return _offset;
			}
			set
			{
				_offset = value;
			}
		}

		internal bool Compressed => _compressed;

		internal int Size => _size;

		internal int OriginalSize => _originalSize;

		internal string Name => _name;

		internal StreamHeader(string name, byte[] data, bool isCompressed)
		{
			_name = name;
			_compressed = isCompressed;
			if (_compressed)
			{
				_data = data;
			}
			else
			{
				_data = GetCompressedData(data);
			}
			_originalSize = data.Length;
			_size = _data.Length;
		}

		internal StreamHeader()
		{
			_name = string.Empty;
			_compressed = true;
		}

		internal void Read(Stream stream, int maxStreamSize)
		{
			byte[] array = new byte[4];
			stream.Read(array, 0, 4);
			int num = BitConverter.ToInt32(array, 0);
			if (num != 0)
			{
				byte[] array2 = new byte[num];
				stream.Read(array2, 0, num);
				_name = Encoding.UTF8.GetString(array2);
			}
			else
			{
				_name = string.Empty;
			}
			stream.Read(array, 0, 4);
			_size = BitConverter.ToInt32(array, 0);
			stream.Read(array, 0, 4);
			_originalSize = BitConverter.ToInt32(array, 0);
			if (_size < 0 || _size > maxStreamSize || _originalSize < 0)
			{
				ULS.SendTraceTag(1831956850u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Converted data potentially corrupted. Stream size is not supported: size={0}, originalSize={1}. (Expected size to be below {2}). Forcing reconversion.", _size, _originalSize, maxStreamSize);
				throw new InfoPathConvertedDataMismatchException();
			}
			stream.Read(array, 0, 1);
			_compressed = BitConverter.ToBoolean(array, 0);
			_offset = 0;
			_data = null;
		}

		internal void Write(Stream stream)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(_name);
			byte[] bytes2 = BitConverter.GetBytes(bytes.Length);
			stream.Write(bytes2, 0, 4);
			stream.Write(bytes, 0, bytes.Length);
			bytes2 = BitConverter.GetBytes(_size);
			stream.Write(bytes2, 0, 4);
			bytes2 = BitConverter.GetBytes(_originalSize);
			stream.Write(bytes2, 0, 4);
			bytes2 = BitConverter.GetBytes(_compressed);
			stream.Write(bytes2, 0, 1);
		}

		private static byte[] GetCompressedData(byte[] uncompressedData)
		{
			using MemoryStream memoryStream = new MemoryStream();
			using (GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Compress))
			{
				gZipStream.Write(uncompressedData, 0, uncompressedData.Length);
			}
			memoryStream.Flush();
			return memoryStream.ToArray();
		}
	}

	internal sealed class WritableSolutionStreams : SolutionStreams
	{
		internal WritableSolutionStreams()
		{
			_streamHeaders = new SortedList<string, StreamHeader>(StringComparer.OrdinalIgnoreCase);
		}

		internal override byte[] GetBytes()
		{
			using SPChunkedStream sPChunkedStream = new SPChunkedStream();
			Header header = new Header();
			header.StreamCount = _streamHeaders.Count;
			header.Write(sPChunkedStream);
			foreach (StreamHeader value in _streamHeaders.Values)
			{
				value.Write(sPChunkedStream);
			}
			foreach (StreamHeader value2 in _streamHeaders.Values)
			{
				sPChunkedStream.Write(value2.Data, 0, value2.Data.Length);
			}
			sPChunkedStream.Flush();
			return sPChunkedStream.ToArray();
		}

		internal override EnhancedBinaryReader ReaderForStream(string name)
		{
			throw new InvalidOperationException();
		}

		internal void SetStreamData(string name, byte[] data, bool isCompressed)
		{
			StreamHeader streamHeader = new StreamHeader(name, data, isCompressed);
			_streamHeaders.Add(streamHeader.Name, streamHeader);
		}
	}

	internal sealed class ReadableSolutionStreams : SolutionStreams
	{
		private Stream _stream;

		internal ReadableSolutionStreams(byte[] data)
		{
			_data = data;
			using MemoryStream stream = new MemoryStream(_data, writable: false);
			InitFromStream(stream);
		}

		internal ReadableSolutionStreams(Stream stream)
		{
			_data = null;
			_stream = stream;
			InitFromStream(_stream);
		}

		internal override byte[] GetBytes()
		{
			if (_stream != null)
			{
				byte[] array = new byte[_stream.Length];
				_stream.Write(array, 0, array.Length);
				return array;
			}
			return _data;
		}

		internal override EnhancedBinaryReader ReaderForStream(string name)
		{
			Stream stream = GetStream(name);
			return new EnhancedBinaryReader(stream);
		}

		private Stream GetStream(string streamName)
		{
			StreamHeader streamHeader = _streamHeaders[streamName];
			Stream stream = ((_data == null) ? ((Stream)new StreamWithOffset(_stream, streamHeader.Offset, streamHeader.Size)) : ((Stream)new MemoryStream(_data, streamHeader.Offset, streamHeader.Size, writable: false, publiclyVisible: false)));
			if (streamHeader.Compressed)
			{
				return stream;
			}
			return new GZipStream(stream, CompressionMode.Decompress, leaveOpen: false);
		}

		private void InitFromStream(Stream stream)
		{
			Header header = new Header();
			header.Read(stream);
			if (stream.Length > int.MaxValue)
			{
				ULS.SendTraceTag(1831956852u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Converted data potentially corrupted. Data size is not supported: size={0}, expected size to be below {1}. Forcing reconversion.", _stream.Length, int.MaxValue);
				throw new InfoPathConvertedDataMismatchException();
			}
			int maxStreamSize = (int)stream.Length;
			_streamHeaders = new SortedList<string, StreamHeader>(header.StreamCount, StringComparer.OrdinalIgnoreCase);
			for (int i = 0; i < header.StreamCount; i++)
			{
				StreamHeader streamHeader = new StreamHeader();
				streamHeader.Read(stream, maxStreamSize);
				_streamHeaders.Add(streamHeader.Name, streamHeader);
			}
			int startingOffset = (int)stream.Position;
			ComputeOffsets(startingOffset);
		}

		private void ComputeOffsets(int startingOffset)
		{
			foreach (StreamHeader value in _streamHeaders.Values)
			{
				value.Offset = startingOffset;
				startingOffset += value.Size;
			}
			if (_data != null)
			{
				if (startingOffset != _data.Length)
				{
					ULS.SendTraceTag(1831956853u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Converted data contains invalid sizes for streams: total size={0}, expected={1}. Forcing reconversion.", startingOffset, _data.Length);
					throw new InfoPathConvertedDataMismatchException();
				}
			}
			else if (_stream != null && startingOffset != _stream.Length)
			{
				ULS.SendTraceTag(1831956854u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Converted data contains invalid sizes for streams: total size={0}, expected={1}. Forcing reconversion.", startingOffset, _stream.Length);
				throw new InfoPathConvertedDataMismatchException();
			}
		}

		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (_stream != null)
			{
				_stream.Dispose();
			}
			_data = null;
		}
	}

	internal const string MainStreamName = "";

	private byte[] _data;

	private SortedList<string, StreamHeader> _streamHeaders;

	private SolutionStreams()
	{
	}

	internal abstract byte[] GetBytes();

	internal abstract EnhancedBinaryReader ReaderForStream(string name);

	internal int OriginalStreamSize(string name)
	{
		if (!_streamHeaders.TryGetValue(name, out var value))
		{
			throw new InvalidOperationException();
		}
		return value.OriginalSize;
	}

	void IDisposable.Dispose()
	{
		Dispose(disposing: true);
	}

	protected virtual void Dispose(bool disposing)
	{
	}
}
