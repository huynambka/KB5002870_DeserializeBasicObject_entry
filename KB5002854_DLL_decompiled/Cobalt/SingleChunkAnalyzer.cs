using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements;

namespace Cobalt;

public class SingleChunkAnalyzer : UnitOfChangeAnalyzer
{
	private static readonly IdNamespace IdNamespace = new IdNamespace { 
	{
		typeof(SingleChunkAnalyzerElement),
		1
	} };

	private long _cursor;

	public SingleChunkAnalyzer()
	{
	}

	public SingleChunkAnalyzer(UnitOfChangeAnalyzerElement element)
		: base(element)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			SingleChunkAnalyzerElement singleChunkAnalyzerElement = element.FindChild<SingleChunkAnalyzerElement>();
			_cursor = checked((long)singleChunkAnalyzerElement.Cursor);
		}
	}

	public override FindNextChunkResult FindNextChunk(CobaltRandomAccessBinaryReader reader, bool endOfReaderIsEndOfStream)
	{
		long num = reader.SeekForward(long.MaxValue);
		checked
		{
			_cursor += num;
			if (!endOfReaderIsEndOfStream)
			{
				return new NeedMoreDataResult();
			}
			FoundChunkResult foundChunkResult = new FoundChunkResult();
			foundChunkResult.Location = Range.CreateFromFirstAndSize(0, (ulong)_cursor);
			foundChunkResult.Signature = Utils.CryptoRandom(8);
			foundChunkResult.IsLastChunk = true;
			return foundChunkResult;
		}
	}

	public override FindNextChunkResult FindNextChunk(CobaltStream cobaltStream, bool noMoreDataExpected)
	{
		long num = cobaltStream.SeekForward(long.MaxValue);
		checked
		{
			_cursor += num;
			if (!noMoreDataExpected)
			{
				return new NeedMoreDataResult();
			}
			FoundChunkResult foundChunkResult = new FoundChunkResult();
			foundChunkResult.Location = Range.CreateFromFirstAndSize(0, (ulong)_cursor);
			foundChunkResult.Signature = Utils.CryptoRandom(8);
			foundChunkResult.IsLastChunk = true;
			return foundChunkResult;
		}
	}

	protected override void OnSerializeDerived(SerializationWriter writer)
	{
		writer.Write(new SingleChunkAnalyzerElement
		{
			Cursor = checked((ulong)_cursor)
		}, 1);
	}
}
