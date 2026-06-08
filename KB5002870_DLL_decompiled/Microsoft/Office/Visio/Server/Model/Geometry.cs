namespace Microsoft.Office.Visio.Server.Model;

internal sealed class Geometry : MetaObject
{
	public const string CoreRowName = "Core";

	public static readonly int MetaTypeId = MetaType.Register(typeof(Geometry), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty CoreProperty = MetaProperty.Register(0, "Core", GeometryCore.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty CommandProperty = MetaProperty.RegisterIndexer(1, "Command", DrawCmd.MetaTypeId, MetaTypeId);

	public bool NoFill
	{
		get
		{
			return (bool)GetCoreValue(GeometryCore.NoFillProperty);
		}
		set
		{
			SetCoreValue(GeometryCore.NoFillProperty, value);
		}
	}

	public bool NoLine
	{
		get
		{
			return (bool)GetCoreValue(GeometryCore.NoLineProperty);
		}
		set
		{
			SetCoreValue(GeometryCore.NoLineProperty, value);
		}
	}

	public bool NoShow
	{
		get
		{
			return (bool)GetCoreValue(GeometryCore.NoShowProperty);
		}
		set
		{
			SetCoreValue(GeometryCore.NoShowProperty, value);
		}
	}

	public bool NoQuickDrag
	{
		get
		{
			return (bool)GetCoreValue(GeometryCore.NoQuickDragProperty);
		}
		set
		{
			SetCoreValue(GeometryCore.NoQuickDragProperty, value);
		}
	}

	public bool NoSnap
	{
		get
		{
			return (bool)GetCoreValue(GeometryCore.NoSnapProperty);
		}
		set
		{
			SetCoreValue(GeometryCore.NoSnapProperty, value);
		}
	}

	public DrawCmdList Commands => new DrawCmdList(base.ValueEntry);

	internal Geometry(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new Geometry(entry);
	}

	private object GetCoreValue(MetaProperty property)
	{
		Entry entryAtPosition = base.ValueEntry.GetEntryAtPosition(CoreProperty.Position);
		return entryAtPosition.GetValueAtPosition(property.Position);
	}

	private void SetCoreValue(MetaProperty property, object value)
	{
		IVirtualEntry virtualEntry = (IVirtualEntry)base.ValueEntry;
		TreePath treePath = new TreePath(virtualEntry.TreePath[0], CoreProperty, property);
		virtualEntry.ValueTree.SetValue(treePath, value);
	}
}
