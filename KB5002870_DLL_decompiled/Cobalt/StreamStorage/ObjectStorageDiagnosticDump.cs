using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt.StreamStorage;

public class ObjectStorageDiagnosticDump : IDiagnosticDumpable
{
	private class StreamStorageObjectDump : IDiagnosticDumpable
	{
		private readonly IStreamStorageObject _stream;

		public FormattedString DiagnosticDumpName => "Stream";

		public StreamStorageObjectDump(IStreamStorageObject stream)
		{
			_stream = stream;
		}

		public object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("Length", _stream.Length);
			Atom streamData = _stream.GetStreamData();
			Atom atom = streamData.MakeAtom(Range.CreateFromFirstAndSize(0, Math.Min(1024L, streamData.Length)));
			checked
			{
				if (TextUtils.IsText(atom, (int)atom.Length, out var encoding))
				{
					diagnosticDumpTable.AddRow("Text Encoding", encoding);
					diagnosticDumpTable.AddRow("Text", encoding.GetString(new CobaltBinaryReader(atom).ReadBytes((int)atom.Length)));
				}
				return diagnosticDumpTable;
			}
		}
	}

	private class DictionaryStorageObjectDump : IDiagnosticDumpable
	{
		private readonly IDictionaryStorageObject _dictionary;

		public FormattedString DiagnosticDumpName => "Dictionary";

		public DictionaryStorageObjectDump(IDictionaryStorageObject dictionary)
		{
			_dictionary = dictionary;
		}

		public object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("Count", _dictionary.Count);
			DiagnosticDumpTable diagnosticDumpTable2 = new DiagnosticDumpTable();
			foreach (KeyValuePair<BinaryId, IStorageObject> item in _dictionary)
			{
				diagnosticDumpTable2.AddRow(item.Key, GetForObject(item.Value));
			}
			diagnosticDumpTable.AddRow("Contents", diagnosticDumpTable2);
			return diagnosticDumpTable;
		}
	}

	private class ExpiryDictionaryStorageObjectDump : IDiagnosticDumpable
	{
		private readonly IExpiryDictionaryStorageObject _expiryDictionary;

		public FormattedString DiagnosticDumpName => "ExpiryDictionary";

		public ExpiryDictionaryStorageObjectDump(IExpiryDictionaryStorageObject expiryDictionary)
		{
			_expiryDictionary = expiryDictionary;
		}

		public object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("Count", _expiryDictionary.Count);
			DiagnosticDumpTable diagnosticDumpTable2 = new DiagnosticDumpTable();
			foreach (KeyValuePair<BinaryId, ExpiryDictionaryValue> item in _expiryDictionary)
			{
				diagnosticDumpTable2.AddRow("Key", item.Key);
				diagnosticDumpTable2.AddRow(item.Value.DiagnosticDumpName, item.Value.ToDiagnosticDump());
			}
			diagnosticDumpTable.AddRow("Contents", diagnosticDumpTable2);
			return diagnosticDumpTable;
		}
	}

	private readonly IObjectStorage _objectStorage;

	public FormattedString DiagnosticDumpName => "Object Storage";

	public ObjectStorageDiagnosticDump(IObjectStorage objectStorage)
	{
		_objectStorage = objectStorage;
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("# objects", _objectStorage.CountOfObjects);
		diagnosticDumpTable.AddRow("Objects", from x in _objectStorage.GetObjectIds()
			select GetForObject(_objectStorage.GetStorageObject(x)));
		return diagnosticDumpTable;
	}

	internal static IDiagnosticDumpable GetForObject(IStorageObject storageObject)
	{
		if (storageObject is IStreamStorageObject stream)
		{
			return new StreamStorageObjectDump(stream);
		}
		if (storageObject is IDictionaryStorageObject dictionary)
		{
			return new DictionaryStorageObjectDump(dictionary);
		}
		if (storageObject is IExpiryDictionaryStorageObject expiryDictionary)
		{
			return new ExpiryDictionaryStorageObjectDump(expiryDictionary);
		}
		throw new MissingCodeException();
	}
}
