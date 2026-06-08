namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ReplaceProperties : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(ReplaceProperties), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty LockShapeDataProperty = MetaProperty.Register(0, "ReplaceLockShapeData", typeof(byte), MetaTypeId);

	public static readonly MetaProperty LockTextProperty = MetaProperty.Register(1, "ReplaceLockText", typeof(byte), MetaTypeId);

	public static readonly MetaProperty LockFormatProperty = MetaProperty.Register(2, "ReplaceLockFormat", typeof(byte), MetaTypeId);

	public static readonly MetaProperty ReplaceCopyCellsProperty = MetaProperty.Register(3, "ReplaceCopyCells", typeof(bool), MetaTypeId);

	public byte LockShapeData
	{
		get
		{
			return GetByteValue(LockShapeDataProperty);
		}
		set
		{
			SetValue(LockShapeDataProperty, value);
		}
	}

	public byte LockText
	{
		get
		{
			return GetByteValue(LockTextProperty);
		}
		set
		{
			SetValue(LockTextProperty, value);
		}
	}

	public byte LockFormat
	{
		get
		{
			return GetByteValue(LockFormatProperty);
		}
		set
		{
			SetValue(LockFormatProperty, value);
		}
	}

	public bool ReplaceCopyCells
	{
		get
		{
			return GetBooleanValue(ReplaceCopyCellsProperty);
		}
		set
		{
			SetValue(ReplaceCopyCellsProperty, value);
		}
	}

	internal ReplaceProperties(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new ReplaceProperties(entry);
	}
}
