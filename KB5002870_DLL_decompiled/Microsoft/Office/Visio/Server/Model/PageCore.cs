namespace Microsoft.Office.Visio.Server.Model;

internal sealed class PageCore : VObjectCore
{
	public new static readonly int MetaTypeId = MetaType.Register(typeof(PageCore), VObjectCore.MetaTypeId, new TypeMetadata(CreateObject)).TypeId;

	public new static readonly MetaProperty EventsProperty = MetaProperty.Register(VObjectCore.EventsProperty, MetaTypeId);

	public new static readonly MetaProperty PagePropsProperty = MetaProperty.Register(VObjectCore.PagePropsProperty, MetaTypeId);

	public new static readonly MetaProperty RulerAndGridProperty = MetaProperty.Register(VObjectCore.RulerAndGridProperty, MetaTypeId);

	public new static readonly MetaProperty PageLayoutProperty = MetaProperty.Register(VObjectCore.PageLayoutProperty, MetaTypeId);

	public new static readonly MetaProperty PrintPropsProperty = MetaProperty.Register(VObjectCore.PrintPropsProperty, MetaTypeId);

	public new static readonly MetaProperty ThemePropsProperty = MetaProperty.Register(VObjectCore.ThemePropsProperty, MetaTypeId);

	private PageCore(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new PageCore(entry);
	}
}
