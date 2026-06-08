using System;

namespace Microsoft.SharePoint.WebPartPages;

[Serializable]
internal class DeltaCompilationResult
{
	public byte[] _customXslBinary;

	public string _hashKey;

	public DeltaCompilationResult(byte[] customXslBinary, string hashKey)
	{
		_customXslBinary = customXslBinary;
		_hashKey = hashKey;
	}
}
