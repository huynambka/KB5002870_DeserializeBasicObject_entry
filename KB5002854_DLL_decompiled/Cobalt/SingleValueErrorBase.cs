using System.Globalization;
using System.Text;
using Cobalt.Serialization;
using Cobalt.SerializationElements.SingleValueErrorBase;

namespace Cobalt;

public abstract class SingleValueErrorBase : ErrorBase, ICobaltSerializable
{
	public uint ErrorValue { get; private set; }

	protected SingleValueErrorBase(uint errorValue, string message)
		: base(message)
	{
		ErrorValue = errorValue;
	}

	public override string ToNumericalString()
	{
		return ErrorValue.ToString(CultureInfo.InvariantCulture);
	}

	public override string ToVerboseString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Value=");
		stringBuilder.Append(ErrorValue);
		if (!string.IsNullOrWhiteSpace(base.Message))
		{
			stringBuilder.Append(", Message=");
			stringBuilder.Append(base.Message);
		}
		return stringBuilder.ToString();
	}

	public static SingleValueErrorBase Deserialize(SerializationReader reader)
	{
		RootElement rootElement = RootElement.Deserialize(reader);
		return SingleValueErrorBaseErrorTypeFactory.CreateInstance(rootElement.TheErrorType, checked((uint)rootElement.TheErrorValue), rootElement.Message);
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new RootElement
		{
			TheErrorType = SingleValueErrorBaseErrorTypeFactory.GetTypeId(this),
			TheErrorValue = ErrorValue,
			Message = base.Message
		}, idOfRootElement);
	}
}
