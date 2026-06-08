namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ThemeProperties : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(ThemeProperties), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty ColorSchemeIndexProperty = MetaProperty.Register(0, "ColorSchemeIndex", typeof(ushort), MetaTypeId);

	public static readonly MetaProperty EffectSchemeIndexProperty = MetaProperty.Register(1, "EffectSchemeIndex", typeof(ushort), MetaTypeId);

	public static readonly MetaProperty ConnectorSchemeIndexProperty = MetaProperty.Register(2, "ConnectorSchemeIndex", typeof(ushort), MetaTypeId);

	public static readonly MetaProperty FontSchemeIndexProperty = MetaProperty.Register(3, "FontSchemeIndex", typeof(ushort), MetaTypeId);

	public static readonly MetaProperty ThemeIndexProperty = MetaProperty.Register(4, "ThemeIndex", typeof(ushort), MetaTypeId);

	public static readonly MetaProperty VariationColorIndexProperty = MetaProperty.Register(5, "VariationColorIndex", typeof(ushort), MetaTypeId);

	public static readonly MetaProperty VariationStyleIndexProperty = MetaProperty.Register(6, "VariationStyleIndex", typeof(ushort), MetaTypeId);

	public static readonly MetaProperty EmbellishmentIndexProperty = MetaProperty.Register(7, "EmbellishmentIndex", typeof(ushort), MetaTypeId);

	public ushort ColorSchemeIndex
	{
		get
		{
			return GetUInt16Value(ColorSchemeIndexProperty);
		}
		set
		{
			SetValue(ColorSchemeIndexProperty, value);
		}
	}

	public ushort EffectSchemeIndex
	{
		get
		{
			return GetUInt16Value(EffectSchemeIndexProperty);
		}
		set
		{
			SetValue(EffectSchemeIndexProperty, value);
		}
	}

	public ushort ConnectorSchemeIndex
	{
		get
		{
			return GetUInt16Value(ConnectorSchemeIndexProperty);
		}
		set
		{
			SetValue(ConnectorSchemeIndexProperty, value);
		}
	}

	public ushort FontSchemeIndex
	{
		get
		{
			return GetUInt16Value(FontSchemeIndexProperty);
		}
		set
		{
			SetValue(FontSchemeIndexProperty, value);
		}
	}

	public ushort ThemeIndex
	{
		get
		{
			return GetUInt16Value(ThemeIndexProperty);
		}
		set
		{
			SetValue(ThemeIndexProperty, value);
		}
	}

	public ushort VariationColorIndex
	{
		get
		{
			return GetUInt16Value(VariationColorIndexProperty);
		}
		set
		{
			SetValue(VariationColorIndexProperty, value);
		}
	}

	public ushort VariationStyleIndex
	{
		get
		{
			return GetUInt16Value(VariationStyleIndexProperty);
		}
		set
		{
			SetValue(VariationStyleIndexProperty, value);
		}
	}

	public ushort EmbellishmentIndex
	{
		get
		{
			return GetUInt16Value(EmbellishmentIndexProperty);
		}
		set
		{
			SetValue(EmbellishmentIndexProperty, value);
		}
	}

	private ThemeProperties(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new ThemeProperties(entry);
	}
}
