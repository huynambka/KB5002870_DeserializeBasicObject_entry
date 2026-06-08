using System;
using Microsoft.OData.Edm;

namespace Microsoft.OData.Json;

[CLSCompliant(false)]
public interface IJsonWriter
{
	void StartPaddingFunctionScope();

	void EndPaddingFunctionScope();

	void StartObjectScope();

	void EndObjectScope();

	void StartArrayScope();

	void EndArrayScope();

	void WriteName(string name);

	void WritePaddingFunctionName(string functionName);

	void WriteValue(bool value);

	void WriteValue(int value);

	void WriteValue(float value);

	void WriteValue(short value);

	void WriteValue(long value);

	void WriteValue(double value);

	void WriteValue(Guid value);

	void WriteValue(decimal value);

	void WriteValue(DateTimeOffset value);

	void WriteValue(TimeSpan value);

	void WriteValue(byte value);

	void WriteValue(sbyte value);

	void WriteValue(string value);

	void WriteValue(byte[] value);

	void WriteValue(Date value);

	void WriteValue(TimeOfDay value);

	void WriteRawValue(string rawValue);

	void Flush();
}
