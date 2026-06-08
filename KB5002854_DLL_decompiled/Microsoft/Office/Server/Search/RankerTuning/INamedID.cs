namespace Microsoft.Office.Server.Search.RankerTuning;

public interface INamedID<T>
{
	string Name { get; set; }

	T ID { get; set; }
}
