namespace Cobalt.SerializationElements;

[AutoRandomEnum]
public enum UnitOfChangeAnalyzerType : uint
{
	Root = 1u,
	FilterMax,
	FixedChunk,
	SingleChunk,
	Zip
}
