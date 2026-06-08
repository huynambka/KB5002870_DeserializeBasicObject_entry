using System;

namespace Cobalt;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public sealed class FssHttpSerializableAttribute : Attribute
{
	public string FssHttpRequestType { get; private set; }

	public string FssHttpRequestSubType { get; private set; }

	public FssHttpSerializableAttribute(string fssHttpRequestType, string fssHttpRequestSubType)
	{
		FssHttpRequestType = fssHttpRequestType;
		FssHttpRequestSubType = fssHttpRequestSubType;
	}
}
