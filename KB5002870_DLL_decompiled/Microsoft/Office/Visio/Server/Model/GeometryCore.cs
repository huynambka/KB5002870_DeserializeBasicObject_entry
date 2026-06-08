namespace Microsoft.Office.Visio.Server.Model;

internal sealed class GeometryCore : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(GeometryCore), -1).TypeId;

	public static readonly MetaProperty NoFillProperty = MetaProperty.Register(0, "NoFill", typeof(bool), MetaTypeId);

	public static readonly MetaProperty NoLineProperty = MetaProperty.Register(1, "NoLine", typeof(bool), MetaTypeId);

	public static readonly MetaProperty NoShowProperty = MetaProperty.Register(2, "NoShow", typeof(bool), MetaTypeId);

	public static readonly MetaProperty NoSnapProperty = MetaProperty.Register(3, "NoSnap", typeof(bool), MetaTypeId);

	public static readonly MetaProperty PathTriggerProperty = MetaProperty.Register(4, "Path", typeof(bool), MetaTypeId);

	public static readonly MetaProperty NoQuickDragProperty = MetaProperty.Register(5, "NoQuickDrag", typeof(bool), MetaTypeId);

	internal GeometryCore(Entry entry)
		: base(entry)
	{
	}
}
