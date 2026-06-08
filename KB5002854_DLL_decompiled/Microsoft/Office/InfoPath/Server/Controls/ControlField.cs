namespace Microsoft.Office.InfoPath.Server.Controls;

internal class ControlField<Type>
{
	private Type _value;

	internal ControlField()
	{
	}

	internal ControlField(int updatesLimit)
	{
	}

	internal void DisableUpdatesControl()
	{
	}

	internal void Initialize(Type value)
	{
		_value = value;
	}

	internal Type Get()
	{
		return _value;
	}

	internal void Set(Type value)
	{
		_value = value;
	}

	internal void Deserialize(Type value)
	{
		_value = value;
	}

	internal Type Serialize()
	{
		return _value;
	}
}
