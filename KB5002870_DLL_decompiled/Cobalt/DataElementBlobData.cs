using Cobalt.Base.IO;

namespace Cobalt;

public class DataElementBlobData
{
	public uint Id { get; private set; }

	public Atom Data { get; private set; }

	public DataElementBlobData(uint id, Atom data)
	{
		Id = id;
		Data = data;
	}
}
