using System;

namespace Microsoft.BusinessData.Offlining;

[Serializable]
public struct ConflictData
{
	public string fieldName;

	public string fieldFullName;

	public string currentValue;

	public string authoritativeValue;
}
