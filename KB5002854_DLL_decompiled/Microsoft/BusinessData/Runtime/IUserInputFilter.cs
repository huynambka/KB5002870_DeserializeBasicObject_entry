using System;

namespace Microsoft.BusinessData.Runtime;

public interface IUserInputFilter : IFilter
{
	int ValueCount { get; }

	object this[int valueIndex] { get; set; }

	Type GetValueType();
}
