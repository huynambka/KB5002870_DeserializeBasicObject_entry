namespace Microsoft.Office.Visio.Server.Model;

internal sealed class StyleCore : VObjectCore
{
	public new static readonly int MetaTypeId = MetaType.Register(typeof(StyleCore), VObjectCore.MetaTypeId, new TypeMetadata(CreateObject)).TypeId;

	public new static readonly MetaProperty LineFormatProperty = MetaProperty.Register(VObjectCore.LineFormatProperty, MetaTypeId);

	public new static readonly MetaProperty FillFormatProperty = MetaProperty.Register(VObjectCore.FillFormatProperty, MetaTypeId);

	public new static readonly MetaProperty StylePropsProperty = MetaProperty.Register(VObjectCore.StylePropsProperty, MetaTypeId);

	public new static readonly MetaProperty PagePropsProperty = MetaProperty.Register(VObjectCore.PagePropsProperty, MetaTypeId);

	public new static readonly MetaProperty TextBlockFormatProperty = MetaProperty.Register(VObjectCore.TextBlockFormatProperty, MetaTypeId);

	public new static readonly MetaProperty MiscelaneousProperty = MetaProperty.Register(VObjectCore.MiscelaneousProperty, MetaTypeId);

	public new static readonly MetaProperty ImagePropsProperty = MetaProperty.Register(VObjectCore.ImagePropsProperty, MetaTypeId);

	public new static readonly MetaProperty GroupPropsProperty = MetaProperty.Register(VObjectCore.GroupPropsProperty, MetaTypeId);

	public new static readonly MetaProperty ShapeLayoutProperty = MetaProperty.Register(VObjectCore.ShapeLayoutProperty, MetaTypeId);

	public new static readonly MetaProperty GradientProperty = MetaProperty.Register(VObjectCore.GradientProperty, MetaTypeId);

	public new static readonly MetaProperty QuickStyleProperty = MetaProperty.Register(VObjectCore.QuickStyleProperty, MetaTypeId);

	public new static readonly MetaProperty EffectsProperty = MetaProperty.Register(VObjectCore.EffectsProperty, MetaTypeId);

	public new static readonly MetaProperty BevelProperty = MetaProperty.Register(VObjectCore.BevelProperty, MetaTypeId);

	public new static readonly MetaProperty Rotation3DProperty = MetaProperty.Register(VObjectCore.Rotation3DProperty, MetaTypeId);

	public new static readonly MetaProperty ThemePropsProperty = MetaProperty.Register(VObjectCore.ThemePropsProperty, MetaTypeId);

	private StyleCore(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new StyleCore(entry);
	}
}
