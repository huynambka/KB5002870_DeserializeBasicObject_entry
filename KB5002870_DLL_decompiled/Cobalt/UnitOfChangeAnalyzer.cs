using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements;

namespace Cobalt;

public abstract class UnitOfChangeAnalyzer : ICobaltSerializable
{
	public abstract FindNextChunkResult FindNextChunk(CobaltRandomAccessBinaryReader reader, bool endOfReaderIsEndOfStream);

	public abstract FindNextChunkResult FindNextChunk(CobaltStream cobaltStream, bool noMoreDataExpected);

	protected UnitOfChangeAnalyzer()
	{
	}

	public static UnitOfChangeAnalyzer Deserialize(SerializationReader reader)
	{
		UnitOfChangeAnalyzerElement unitOfChangeAnalyzerElement = UnitOfChangeAnalyzerElement.Deserialize(reader);
		return UnitOfChangeAnalyzerTypeFactory.CreateInstance(unitOfChangeAnalyzerElement.TheUnitOfChangeAnalyzerType, unitOfChangeAnalyzerElement);
	}

	public static UnitOfChangeAnalyzer Deserialize(UnitOfChangeAnalyzerElement element)
	{
		return UnitOfChangeAnalyzerTypeFactory.CreateInstance(element.TheUnitOfChangeAnalyzerType, element);
	}

	public virtual void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		UnitOfChangeAnalyzerElement unitOfChangeAnalyzerElement = new UnitOfChangeAnalyzerElement();
		unitOfChangeAnalyzerElement.TheUnitOfChangeAnalyzerType = UnitOfChangeAnalyzerTypeFactory.GetTypeId(this);
		UnitOfChangeAnalyzerElement element = unitOfChangeAnalyzerElement;
		writer.WriteStart(element, idOfRootElement);
		OnSerializeDerived(writer);
		writer.WriteEnd(element);
	}

	protected UnitOfChangeAnalyzer(UnitOfChangeAnalyzerElement element)
	{
	}

	protected abstract void OnSerializeDerived(SerializationWriter writer);
}
