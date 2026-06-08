namespace Microsoft.Office.Visio.Server.Model;

internal abstract class VObjectCore : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(VObjectCore), -1).TypeId;

	public static readonly MetaProperty XFormProperty = MetaProperty.Register(1, "XForm", XForm.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty LineFormatProperty = MetaProperty.Register(2, "LineFormat", LineFormat.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty FillFormatProperty = MetaProperty.Register(3, "FillFormat", FillFormat.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty XForm1DProperty = MetaProperty.Register(4, "XForm1D", XForm1D.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty EventsProperty = MetaProperty.Register(5, "Events", Events.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty LayerMembershipProperty = MetaProperty.Register(6, "LayerMembership", LayerMembership.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty StylePropsProperty = MetaProperty.Register(8, "StyleProps", StyleProperties.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty ForeignPropertiesProperty = MetaProperty.Register(9, "Foreign", ForeignProperties.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty PagePropsProperty = MetaProperty.Register(10, "PageProps", PageProperties.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty TextBlockFormatProperty = MetaProperty.Register(11, "TextBlockFormat", TextBlockFormat.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty TextBlockXFormProperty = MetaProperty.Register(12, "TextBlockXForm", TextBlockXForm.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty AlignmentSettingsProperty = MetaProperty.Register(14, "Align", AlignmentSettings.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty LockSettingsProperty = MetaProperty.Register(15, "Protection", LockSettings.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty HelpCopyrightProperty = MetaProperty.Register(16, "Help", HelpCopyright.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty MiscelaneousProperty = MetaProperty.Register(17, "Miscelaneous", Miscelaneous.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty RulerAndGridProperty = MetaProperty.Register(18, "RulerAndGrid", RulerAndGrid.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty DocPropsProperty = MetaProperty.Register(20, "DocProps", DocumentProperties.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty ImagePropsProperty = MetaProperty.Register(21, "Image", ImageProperties.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty GroupPropsProperty = MetaProperty.Register(22, "Group", GroupProperties.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty ShapeLayoutProperty = MetaProperty.Register(23, "Layout", ShapeLayout.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty PageLayoutProperty = MetaProperty.Register(24, "PageLayout", PageLayout.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty PrintPropsProperty = MetaProperty.Register(25, "PrintProps", PrintProperties.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty GradientProperty = MetaProperty.Register(26, "Gradient", Gradient.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty QuickStyleProperty = MetaProperty.Register(27, "QuickStyle", QuickStyle.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty EffectsProperty = MetaProperty.Register(28, "Effects", Effects.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty BevelProperty = MetaProperty.Register(29, "Bevel", Bevel.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty Rotation3DProperty = MetaProperty.Register(30, "ThreeDimensionalRotation", Rotation3D.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty ThemePropsProperty = MetaProperty.Register(31, "ThemeProps", ThemeProperties.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty ReplacePropsProperty = MetaProperty.Register(32, "ReplaceProp", ReplaceProperties.MetaTypeId, MetaTypeId);

	internal VObjectCore(Entry entry)
		: base(entry)
	{
	}
}
