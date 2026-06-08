using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class SolutionFile : IBinarySerializable
{
	internal enum CompressType
	{
		None,
		ProvideCompressedVersion
	}

	private sealed class StreamHolder
	{
		private BlockedReadOnlyMemoryStream _stream;

		internal int Length => (int)_stream.Length;

		internal StreamHolder(BlockedReadOnlyMemoryStream stream)
		{
			_stream = stream;
		}

		internal Stream GetStream()
		{
			return new BlockedReadOnlyMemoryStream(_stream);
		}
	}

	private Dictionary<string, FileProperty> _properties;

	private string _name;

	private Solution _solution;

	private bool _partOfSolution;

	private bool _compressedVersionAvailable;

	private StreamHolder _uncompressedData;

	private StreamHolder _compressedData;

	internal string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	internal string Extension => new FileInfo(Name).Extension;

	internal Dictionary<string, FileProperty> Properties => _properties;

	private SolutionFile(Solution solution, bool partOfSolution)
	{
		_properties = new Dictionary<string, FileProperty>(StringComparer.Ordinal);
		_name = string.Empty;
		_solution = solution;
		_partOfSolution = partOfSolution;
	}

	internal SolutionFile(Solution solution, XPathNavigator fileElement, XmlNamespaceManager solutionNamespaceManager)
		: this(solution, partOfSolution: true)
	{
		Parse(fileElement, solutionNamespaceManager);
		ULS.SendTraceTag(1831953255u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "SolutionFile ({0}) created with compressed bytes:{1} uncompressed bytes:{2}", Name, (_compressedData != null) ? _compressedData.Length : (-1), (_uncompressedData != null) ? _uncompressedData.Length : (-1));
	}

	internal SolutionFile(Solution solution, EnhancedBinaryReader reader)
		: this(solution, partOfSolution: true)
	{
		Deserialize(reader);
	}

	internal SolutionFile(Solution solution, string name, byte[] uncompressedData, CompressType compressType)
		: this(solution, partOfSolution: false)
	{
		_name = name;
		SetUncompressedData(uncompressedData, compressType);
	}

	private void Parse(XPathNavigator fileElement, XmlNamespaceManager solutionNamespaceManager)
	{
		_name = fileElement.GetAttribute("name", string.Empty);
		XPathNodeIterator xPathNodeIterator = fileElement.Select("xsf:fileProperties/xsf:property", solutionNamespaceManager);
		while (xPathNodeIterator.MoveNext())
		{
			XPathNavigator current = xPathNodeIterator.Current;
			string attribute = current.GetAttribute("name", string.Empty);
			string attribute2 = current.GetAttribute("value", string.Empty);
			string attribute3 = current.GetAttribute("type", string.Empty);
			FileProperty value = new FileProperty(attribute, attribute2, attribute3);
			if (_properties.ContainsKey(attribute))
			{
				_solution.ConverterLog.Add(ConverterLogId.XsfFilesDuplicatePropertyName, ConverterLogLocation.Manifest(fileElement), attribute, Name);
			}
			else
			{
				_properties.Add(attribute, value);
			}
		}
		Stream file = _solution.Information.SolutionCabinet.GetFile(Name);
		byte[] array = new byte[file.Length];
		file.Read(array, 0, (int)file.Length);
		_uncompressedData = new StreamHolder(new BlockedReadOnlyMemoryStream(array));
	}

	internal string FindStringProperty(string name)
	{
		if (Properties.TryGetValue(name, out var value) && value.Type == "string")
		{
			return value.Value;
		}
		return null;
	}

	internal Stream ReadFile()
	{
		EnsureStream();
		if (_compressedVersionAvailable)
		{
			return new GZipStream(_compressedData.GetStream(), CompressionMode.Decompress, leaveOpen: false);
		}
		if (_uncompressedData == null)
		{
			throw new InvalidOperationException();
		}
		return _uncompressedData.GetStream();
	}

	internal void WriteCompressedFileTo(Stream outputStream)
	{
		EnsureStream();
		if (!_compressedVersionAvailable || _compressedData == null)
		{
			return;
		}
		using Stream input = _compressedData.GetStream();
		StreamUtils.CopyBinaryStream(input, outputStream);
	}

	internal void WriteFileTo(Stream outputStream)
	{
		EnsureStream();
		if (_compressedVersionAvailable)
		{
			using (Stream input = ReadFile())
			{
				StreamUtils.CopyBinaryStream(input, outputStream);
				return;
			}
		}
		if (_uncompressedData != null)
		{
			using (Stream input2 = _uncompressedData.GetStream())
			{
				StreamUtils.CopyBinaryStream(input2, outputStream);
			}
		}
	}

	private void GenerateCompressedVersion(byte[] uncompressedData)
	{
		if (_partOfSolution)
		{
			return;
		}
		using MemoryStream memoryStream = new MemoryStream();
		using (GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Compress))
		{
			gZipStream.Write(uncompressedData, 0, uncompressedData.Length);
		}
		_compressedVersionAvailable = true;
		_compressedData = new StreamHolder(new BlockedReadOnlyMemoryStream(memoryStream.ToArray()));
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		SolutionStreams.WritableSolutionStreams streams = (SolutionStreams.WritableSolutionStreams)_solution.SolutionStreams;
		writer.WriteObjectMap(_properties);
		writer.Write(_name);
		writer.Write(_partOfSolution);
		writer.Write(_compressedVersionAvailable);
		SerializeStream(streams);
	}

	internal void SerializeStream(SolutionStreams.WritableSolutionStreams streams)
	{
		MemoryStream memoryStream;
		if (_compressedVersionAvailable)
		{
			memoryStream = new MemoryStream(_compressedData.Length);
			using Stream input = _compressedData.GetStream();
			StreamUtils.CopyBinaryStream(input, memoryStream);
		}
		else
		{
			memoryStream = new MemoryStream(_uncompressedData.Length);
			using Stream input2 = _uncompressedData.GetStream();
			StreamUtils.CopyBinaryStream(input2, memoryStream);
		}
		memoryStream.Flush();
		streams.SetStreamData(Name, memoryStream.ToArray(), _compressedVersionAvailable);
		memoryStream.Dispose();
	}

	internal void DeserializeStream(SolutionStreams streams)
	{
		int bytesToRead = streams.OriginalStreamSize(Name);
		using EnhancedBinaryReader original = streams.ReaderForStream(Name);
		if (_compressedVersionAvailable)
		{
			_compressedData = new StreamHolder(new BlockedReadOnlyMemoryStream(original, bytesToRead));
		}
		else
		{
			_uncompressedData = new StreamHolder(new BlockedReadOnlyMemoryStream(original, bytesToRead));
		}
	}

	private void Deserialize(EnhancedBinaryReader reader)
	{
		reader.ReadObjectMap(_properties, delegate(EnhancedBinaryReader innerReader, out FileProperty newObject)
		{
			newObject = new FileProperty(reader);
		});
		_name = reader.ReadString();
		_partOfSolution = reader.ReadBoolean();
		_compressedVersionAvailable = reader.ReadBoolean();
		_uncompressedData = null;
		_compressedData = null;
	}

	internal void ReleaseStream()
	{
		_uncompressedData = null;
		_compressedData = null;
	}

	private void EnsureStream()
	{
		if (!HasStreams())
		{
			_solution.EnsureFileData(this);
		}
	}

	internal bool HasStreams()
	{
		if (!_compressedVersionAvailable || _compressedData != null)
		{
			if (!_compressedVersionAvailable)
			{
				return _uncompressedData != null;
			}
			return true;
		}
		return false;
	}

	private void SetUncompressedData(byte[] uncompressedData, CompressType compressType)
	{
		if (compressType == CompressType.ProvideCompressedVersion)
		{
			GenerateCompressedVersion(uncompressedData);
			_uncompressedData = null;
		}
		else
		{
			_compressedVersionAvailable = false;
			_compressedData = null;
			_uncompressedData = new StreamHolder(new BlockedReadOnlyMemoryStream(uncompressedData));
		}
		ULS.SendTraceTag(1831953264u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "SolutionFile ({0}) populated with compressed bytes:{1} uncompressed bytes:{2} (uncompressed data size:{3})", Name, (_compressedData != null) ? _compressedData.Length : (-1), (_uncompressedData != null) ? _uncompressedData.Length : (-1), uncompressedData.Length);
	}
}
