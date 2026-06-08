namespace Microsoft.Office.Visio.Server.Model;

internal sealed class StyleProperties : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(StyleProperties), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty LineStyleEnabledProperty = MetaProperty.Register(0, "EnableLineProps", typeof(bool), MetaTypeId);

	public static readonly MetaProperty FillStyleEnabledProperty = MetaProperty.Register(1, "EnableFillProps", typeof(bool), MetaTypeId);

	public static readonly MetaProperty TextStyleEnabledProperty = MetaProperty.Register(2, "EnableTextProps", typeof(bool), MetaTypeId);

	public static readonly MetaProperty HiddenProperty = MetaProperty.Register(3, "HideForApply", typeof(bool), MetaTypeId);

	public bool TextStyleEnabled
	{
		get
		{
			return GetBooleanValue(TextStyleEnabledProperty);
		}
		set
		{
			SetValue(TextStyleEnabledProperty, value);
		}
	}

	public bool LineStyleEnabled
	{
		get
		{
			return GetBooleanValue(LineStyleEnabledProperty);
		}
		set
		{
			SetValue(LineStyleEnabledProperty, value);
		}
	}

	public bool FillStyleEnabled
	{
		get
		{
			return GetBooleanValue(FillStyleEnabledProperty);
		}
		set
		{
			SetValue(FillStyleEnabledProperty, value);
		}
	}

	public bool Hidden
	{
		get
		{
			return GetBooleanValue(HiddenProperty);
		}
		set
		{
			SetValue(HiddenProperty, value);
		}
	}

	internal StyleProperties(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new StyleProperties(entry);
	}
}
