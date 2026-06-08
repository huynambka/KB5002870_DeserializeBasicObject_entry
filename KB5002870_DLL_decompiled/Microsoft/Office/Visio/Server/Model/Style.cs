using System.ComponentModel;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class Style : VObject
{
	public new static readonly int MetaTypeId = MetaType.Register(typeof(Style), VObject.MetaTypeId).TypeId;

	public new static readonly MetaProperty CoreProperty = MetaProperty.Register(1, "Core", StyleCore.MetaTypeId, MetaTypeId);

	public new static readonly MetaProperty CharactersProperty = MetaProperty.Register(VObject.CharactersProperty, MetaTypeId);

	public new static readonly MetaProperty ParagraphsProperty = MetaProperty.Register(VObject.ParagraphsProperty, MetaTypeId);

	public new static readonly MetaProperty TabsProperty = MetaProperty.Register(VObject.TabsProperty, MetaTypeId);

	public new static readonly MetaProperty UserProperty = MetaProperty.Register(VObject.UserProperty, MetaTypeId);

	public new static readonly MetaProperty LineGradientStopsProperty = MetaProperty.Register(VObject.LineGradientStopsProperty, MetaTypeId);

	public new static readonly MetaProperty FillGradientStopsProperty = MetaProperty.Register(VObject.FillGradientStopsProperty, MetaTypeId);

	[Category("Hierarchy")]
	public override Document OwnerDocument => (Document)base.Parent;

	public override TreeRef TreeRef => new TreeRef(4, base.ID);

	public override MetaType MetaType => MetaType.FromTypeId(MetaTypeId);

	[Browsable(false)]
	public LineFormat LineFormat
	{
		get
		{
			return (LineFormat)GetCoreValue(StyleCore.LineFormatProperty);
		}
		set
		{
			SetCoreValue(StyleCore.LineFormatProperty, value);
		}
	}

	[Browsable(false)]
	public FillFormat FillFormat
	{
		get
		{
			return (FillFormat)GetCoreValue(StyleCore.FillFormatProperty);
		}
		set
		{
			SetCoreValue(StyleCore.FillFormatProperty, value);
		}
	}

	[Browsable(false)]
	public StyleProperties Properties
	{
		get
		{
			return (StyleProperties)GetCoreValue(StyleCore.StylePropsProperty);
		}
		set
		{
			SetCoreValue(StyleCore.StylePropsProperty, value);
		}
	}

	[Browsable(false)]
	public TextBlockFormat TextBlockFormat
	{
		get
		{
			return (TextBlockFormat)GetCoreValue(StyleCore.TextBlockFormatProperty);
		}
		set
		{
			SetCoreValue(StyleCore.TextBlockFormatProperty, value);
		}
	}

	[Browsable(false)]
	public Miscelaneous Miscelaneous
	{
		get
		{
			return (Miscelaneous)GetCoreValue(StyleCore.MiscelaneousProperty);
		}
		set
		{
			SetCoreValue(StyleCore.MiscelaneousProperty, value);
		}
	}

	[Browsable(false)]
	public ImageProperties ImageProperties
	{
		get
		{
			return (ImageProperties)GetCoreValue(StyleCore.ImagePropsProperty);
		}
		set
		{
			SetCoreValue(StyleCore.ImagePropsProperty, value);
		}
	}

	[Browsable(false)]
	public GroupProperties GroupProperties
	{
		get
		{
			return (GroupProperties)GetCoreValue(StyleCore.GroupPropsProperty);
		}
		set
		{
			SetCoreValue(StyleCore.GroupPropsProperty, value);
		}
	}

	[Browsable(false)]
	public ShapeLayout ShapeLayout
	{
		get
		{
			return (ShapeLayout)GetCoreValue(StyleCore.ShapeLayoutProperty);
		}
		set
		{
			SetCoreValue(StyleCore.ShapeLayoutProperty, value);
		}
	}

	[Browsable(false)]
	public Effects Effects
	{
		get
		{
			return (Effects)GetCoreValue(StyleCore.EffectsProperty);
		}
		set
		{
			SetCoreValue(StyleCore.EffectsProperty, value);
		}
	}

	[Browsable(false)]
	public Bevel Bevel
	{
		get
		{
			return (Bevel)GetCoreValue(StyleCore.BevelProperty);
		}
		set
		{
			SetCoreValue(StyleCore.BevelProperty, value);
		}
	}

	[Browsable(false)]
	public Gradient Gradient
	{
		get
		{
			return (Gradient)GetCoreValue(StyleCore.GradientProperty);
		}
		set
		{
			SetCoreValue(StyleCore.GradientProperty, value);
		}
	}

	[Browsable(false)]
	public Rotation3D Rotation3D
	{
		get
		{
			return (Rotation3D)GetCoreValue(StyleCore.Rotation3DProperty);
		}
		set
		{
			SetCoreValue(StyleCore.Rotation3DProperty, value);
		}
	}

	[Browsable(false)]
	public QuickStyle QuickStyle
	{
		get
		{
			return (QuickStyle)GetCoreValue(StyleCore.QuickStyleProperty);
		}
		set
		{
			SetCoreValue(StyleCore.QuickStyleProperty, value);
		}
	}

	[Browsable(false)]
	public ThemeProperties ThemeProperties
	{
		get
		{
			return (ThemeProperties)GetCoreValue(ShapeCore.ThemePropsProperty);
		}
		set
		{
			SetCoreValue(ShapeCore.ThemePropsProperty, value);
		}
	}

	[Browsable(false)]
	public ParagraphFormatList Paragraphs
	{
		get
		{
			return (ParagraphFormatList)GetValue(ParagraphsProperty);
		}
		set
		{
			SetValue(ParagraphsProperty, value);
		}
	}

	[Browsable(false)]
	public CharacterFormatList Characters
	{
		get
		{
			return (CharacterFormatList)GetValue(CharactersProperty);
		}
		set
		{
			SetValue(CharactersProperty, value);
		}
	}

	[Browsable(false)]
	public TabFormatList Tabs
	{
		get
		{
			return (TabFormatList)GetValue(TabsProperty);
		}
		set
		{
			SetValue(TabsProperty, value);
		}
	}

	[Browsable(false)]
	public UserItemList User
	{
		get
		{
			return (UserItemList)GetValue(UserProperty);
		}
		set
		{
			SetValue(UserProperty, value);
		}
	}

	[Browsable(false)]
	public LineGradientStopList LineGradientStops
	{
		get
		{
			return (LineGradientStopList)GetValue(LineGradientStopsProperty);
		}
		set
		{
			SetValue(LineGradientStopsProperty, value);
		}
	}

	[Browsable(false)]
	public FillGradientStopList FillGradientStops
	{
		get
		{
			return (FillGradientStopList)GetValue(FillGradientStopsProperty);
		}
		set
		{
			SetValue(FillGradientStopsProperty, value);
		}
	}

	internal override IIdContext IdContext => OwnerDocument.Styles;

	internal override INameContext NameContext => OwnerDocument.Styles;

	internal override IGuidContext GuidContext => OwnerDocument.Styles;

	internal Style(long id, Document document)
		: base(id, null, document)
	{
	}

	public override TypeCode GetTypeCode()
	{
		return TypeCode.Style;
	}
}
