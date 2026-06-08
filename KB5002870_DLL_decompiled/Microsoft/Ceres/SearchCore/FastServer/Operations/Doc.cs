using System;
using System.Collections.Generic;

namespace Microsoft.Ceres.SearchCore.FastServer.Operations;

[Serializable]
public class Doc
{
	private List<byte[]> _docBuffer;

	public List<byte[]> DocBuffer
	{
		get
		{
			return _docBuffer;
		}
		private set
		{
			_docBuffer = value;
		}
	}

	public Doc(List<byte[]> docBuffer)
	{
		_docBuffer = docBuffer;
	}
}
