using System;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements;

namespace Cobalt;

public class RootAnalyzer : UnitOfChangeAnalyzer
{
	private static readonly IdNamespace IdNamespace = new IdNamespace { 
	{
		typeof(RootAnalyzerElement),
		1
	} };

	private readonly UnitOfChangeAnalyzer _selectedAnalyzer;

	public RootAnalyzer()
	{
		_selectedAnalyzer = new FilterMaxAnalyzer();
	}

	public RootAnalyzer(UnitOfChangeAnalyzerElement element)
		: base(element)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			RootAnalyzerElement rootAnalyzerElement = element.FindChild<RootAnalyzerElement>();
			_selectedAnalyzer = rootAnalyzerElement.SelectedAnalyzer;
		}
	}

	public override FindNextChunkResult FindNextChunk(CobaltRandomAccessBinaryReader reader, bool endOfReaderIsEndOfStream)
	{
		return _selectedAnalyzer.FindNextChunk(reader, endOfReaderIsEndOfStream);
	}

	public override FindNextChunkResult FindNextChunk(CobaltStream cobaltStream, bool noMoreDataExpected)
	{
		throw new NotImplementedException();
	}

	protected override void OnSerializeDerived(SerializationWriter writer)
	{
		writer.Write(new RootAnalyzerElement
		{
			SelectedAnalyzer = _selectedAnalyzer
		}, 1);
	}
}
