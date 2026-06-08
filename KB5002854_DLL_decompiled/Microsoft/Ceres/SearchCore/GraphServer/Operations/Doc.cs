using System;

namespace Microsoft.Ceres.SearchCore.GraphServer.Operations;

[Serializable]
public class Doc
{
	private byte[] _003Cbacking_store_003EDocBuffer;

	public byte[] DocBuffer
	{
		get
		{
			return _003Cbacking_store_003EDocBuffer;
		}
		set
		{
			_003Cbacking_store_003EDocBuffer = value;
		}
	}

	public Doc(byte[] docBuffer)
	{
		_003Cbacking_store_003EDocBuffer = docBuffer;
	}
}
