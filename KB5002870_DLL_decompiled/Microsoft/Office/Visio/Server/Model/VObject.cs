using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.Office.Visio.Server.Model;

[TypeConverter(typeof(ExpandableObjectConverter))]
internal abstract class VObject : VirtualValueTree, IMetaObject, FormulaToken, IEquatable<FormulaToken>
{
	public enum TypeCode
	{
		Document = 1,
		Master,
		Page,
		Style,
		Shape
	}

	public static readonly int MetaTypeId = MetaType.Register(typeof(VObject), -1).TypeId;

	public static readonly MetaProperty CoreProperty = MetaProperty.Register(1, "Core", VObjectCore.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty CharactersProperty = MetaProperty.Register(3, "Char", CharacterFormatList.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty ParagraphsProperty = MetaProperty.Register(4, "Para", ParagraphFormatList.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty TabsProperty = MetaProperty.Register(5, "Tabs", TabFormatList.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty ScratchProperty = MetaProperty.Register(6, "Scratch", ScratchItemList.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty ConnectionPointsProperty = MetaProperty.Register(7, "Connections", ConnectionPointList.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty TextFieldsProperty = MetaProperty.Register(8, "Fields", TextFieldList.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty ControlPointsProperty = MetaProperty.Register(9, "Controls", ControlPointList.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty GeometryProperty = MetaProperty.RegisterIndexer(10, 230, "Geometry", Geometry.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty ActionsProperty = MetaProperty.Register(240, "Actions", ActionList.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty LayersProperty = MetaProperty.Register(241, "Layers", LayerList.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty UserProperty = MetaProperty.Register(242, "User", UserItemList.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty DataProperty = MetaProperty.Register(243, "Prop", DataItemList.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty HyperlinksProperty = MetaProperty.Register(244, "Hyperlink", HyperlinkList.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty ReviewersProperty = MetaProperty.Register(245, "Reviewer", ReviewerList.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty AnnotationsProperty = MetaProperty.Register(246, "Annotation", AnnotationList.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty ActionTagsProperty = MetaProperty.Register(247, "SmartTags", ActionTagList.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty LineGradientStopsProperty = MetaProperty.Register(248, "LineGradientStops", LineGradientStopList.MetaTypeId, MetaTypeId);

	public static readonly MetaProperty FillGradientStopsProperty = MetaProperty.Register(249, "FillGradientStops", FillGradientStopList.MetaTypeId, MetaTypeId);

	private static readonly MetaValueTree metaTree = new MetaValueTree(MetaTypeId);

	private readonly VObject parent;

	private readonly long id;

	private VObject prototype;

	private string name;

	private string displayName;

	private object guid;

	private Style lineStyle;

	private Style fillStyle;

	private Style textStyle;

	private HashSet<TreeRef> instanceRefCollection;

	[Category("Hierarchy")]
	public VObject Parent => parent;

	[Category("Identity")]
	public long ID => id;

	[Category("Identity")]
	public virtual string Name
	{
		get
		{
			return name;
		}
		set
		{
			SetName(value);
		}
	}

	[Category("Identity")]
	public virtual string DisplayName
	{
		get
		{
			return displayName;
		}
		set
		{
			displayName = value;
		}
	}

	[Category("Identity")]
	public object Guid
	{
		get
		{
			return guid;
		}
		set
		{
			SetGuid((Guid)value);
		}
	}

	[Category("Inheritance")]
	public Style LineStyle
	{
		get
		{
			return lineStyle;
		}
		set
		{
			SetLineStyle(value);
		}
	}

	[Category("Inheritance")]
	public Style FillStyle
	{
		get
		{
			return fillStyle;
		}
		set
		{
			SetFillStyle(value);
		}
	}

	[Category("Inheritance")]
	public Style TextStyle
	{
		get
		{
			return textStyle;
		}
		set
		{
			SetTextStyle(value);
		}
	}

	[Category("Hierarchy")]
	public abstract Document OwnerDocument { get; }

	[Browsable(false)]
	public VirtualValueTree Sheet => this;

	[Browsable(false)]
	public virtual Entry ValueEntry => new VirtualEntry(this, PositionTreePath.Empty);

	[Category("Inheritance")]
	public VObject Prototype
	{
		get
		{
			return prototype;
		}
		protected set
		{
			prototype = value;
		}
	}

	TokenType FormulaToken.TokenType => TokenType.Sheet;

	Unit FormulaToken.Unit => Unit.None;

	internal string InternalName => name;

	internal string InternalDisplayName => displayName;

	internal abstract IIdContext IdContext { get; }

	internal abstract INameContext NameContext { get; }

	internal abstract IGuidContext GuidContext { get; }

	internal VObject(long id, VObject prototype, VObject parent)
	{
		this.id = id;
		this.prototype = prototype;
		this.parent = parent;
		if (this.prototype != null)
		{
			this.prototype.AddInstanceRef(this);
		}
	}

	internal VObject(VObject source, VObject parent)
	{
		if (source.instanceRefCollection != null)
		{
			throw new ArgumentException(null, "source");
		}
		this.parent = parent;
		prototype = source.prototype;
		id = source.id;
		name = source.name;
		displayName = source.displayName;
		guid = source.guid;
		lineStyle = source.lineStyle;
		fillStyle = source.fillStyle;
		textStyle = source.textStyle;
		if (source.HasFlags(ValueTreeFlags.DataGraphic))
		{
			SetFlags(ValueTreeFlags.DataGraphic);
		}
		if (source.RootEntry != null)
		{
			base.RootEntry = (CompositeEntry)source.RootEntry.Clone();
		}
	}

	public abstract TypeCode GetTypeCode();

	public object GetValue(MetaProperty property)
	{
		return MetaObject.GetValue(this, property);
	}

	public void SetValue(MetaProperty property, object value)
	{
		MetaObject.SetValue(this, property, value);
	}

	public object GetCoreValue(MetaProperty property)
	{
		Entry entryAtPosition = ValueEntry.GetEntryAtPosition(CoreProperty.Position);
		entryAtPosition = entryAtPosition.GetEntryAtPosition(property.Position);
		if (property.IsComposite)
		{
			return MetaType.FromTypeId(property.MetaTypeId).CreateObject(entryAtPosition);
		}
		return entryAtPosition.Value;
	}

	public void SetCoreValue(MetaProperty property, object value)
	{
		TreePath treePath = new TreePath(1, property);
		Sheet.SetValue(treePath, value);
	}

	public override VirtualValueTree GetPrototypeTree(ITreePath path)
	{
		if (path.Length == 0)
		{
			return prototype;
		}
		MetaType coreMetaType = MetadataRegistry.GetCoreMetaType(MetaTypeId);
		MetaProperty metaProperty = coreMetaType.TryGetProperty(path[0]);
		if (metaProperty == null)
		{
			return null;
		}
		switch (metaProperty.Index)
		{
		case 1:
			if (path.Length == 1)
			{
				return prototype;
			}
			coreMetaType = MetadataRegistry.GetCoreMetaType(VObjectCore.MetaTypeId);
			metaProperty = coreMetaType.TryGetProperty(path[1]);
			if (metaProperty == null)
			{
				return null;
			}
			switch (metaProperty.Index)
			{
			case 3:
			case 5:
			case 8:
			case 10:
			case 15:
			case 17:
			case 21:
			case 22:
			case 23:
			case 26:
			case 27:
			case 28:
			case 29:
			case 30:
			case 31:
				if (fillStyle == null)
				{
					return prototype;
				}
				return fillStyle;
			case 2:
				if (lineStyle == null)
				{
					return prototype;
				}
				return lineStyle;
			case 11:
				if (textStyle == null)
				{
					return prototype;
				}
				return textStyle;
			default:
				return prototype;
			}
		case 3:
		case 4:
		case 5:
			if (textStyle == null)
			{
				return prototype;
			}
			return textStyle;
		case 248:
		case 249:
			if (fillStyle == null)
			{
				return prototype;
			}
			return fillStyle;
		default:
			return prototype;
		}
	}

	public override ValueTree GetMetaTree()
	{
		return metaTree;
	}

	public override ValueToken ComputeThemedValue(ITreePath path)
	{
		return SchemeManager.ComputeThemedValue(this, path);
	}

	public override VirtualValueTree GetVirtualTree(TreeRef treeRef)
	{
		if (treeRef.IsEmpty)
		{
			return this;
		}
		return OwnerDocument.GetVObject(treeRef);
	}

	public override void NotifyValueChanged(VirtualEntry source, PropertyRefCollection dependents)
	{
		OwnerDocument.OnValueChanged(source, dependents);
	}

	internal void IterateInstanceRefs(Action<TreeRef> action)
	{
		if (instanceRefCollection == null)
		{
			return;
		}
		foreach (TreeRef item in instanceRefCollection)
		{
			action(item);
		}
	}

	bool IEquatable<FormulaToken>.Equals(FormulaToken other)
	{
		return object.ReferenceEquals(this, other);
	}

	string FormulaToken.ToString(EntryContext context)
	{
		throw new NotImplementedException();
	}

	private void SetName(string value)
	{
		if (name != null)
		{
			throw new InvalidOperationException();
		}
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		INameContext nameContext = NameContext;
		if (nameContext != null)
		{
			ILookupTable lookupTable = nameContext.EnsureLookupTable();
			if (lookupTable.ContainsKey(value))
			{
				throw new ArgumentException(null, "value");
			}
			lookupTable.Add(value, this);
		}
		name = value;
	}

	private void SetGuid(Guid value)
	{
		if (guid != null)
		{
			throw new InvalidOperationException();
		}
		IGuidContext guidContext = GuidContext;
		if (guidContext != null)
		{
			ILookupTable lookupTable = guidContext.EnsureLookupTable();
			if (lookupTable.ContainsKey(value))
			{
				if (GetTypeCode() == TypeCode.Shape || GetTypeCode() == TypeCode.Master)
				{
					return;
				}
				throw new ArgumentException(null, "value");
			}
			lookupTable.Add(value, this);
		}
		guid = value;
	}

	private void SetLineStyle(Style value)
	{
		if (object.ReferenceEquals(this, value))
		{
			return;
		}
		if (value == null)
		{
			lineStyle = null;
			return;
		}
		for (Style style = value.lineStyle; style != null; style = style.lineStyle)
		{
			if (object.ReferenceEquals(style, this))
			{
				throw new ArgumentException(null, "value");
			}
		}
		lineStyle = value;
	}

	private void SetFillStyle(Style value)
	{
		if (object.ReferenceEquals(this, value))
		{
			return;
		}
		if (value == null)
		{
			fillStyle = null;
			return;
		}
		for (Style style = value.fillStyle; style != null; style = style.fillStyle)
		{
			if (object.ReferenceEquals(style, this))
			{
				throw new ArgumentException(null, "value");
			}
		}
		fillStyle = value;
	}

	private void SetTextStyle(Style value)
	{
		if (object.ReferenceEquals(this, value))
		{
			return;
		}
		if (value == null)
		{
			textStyle = null;
			return;
		}
		for (Style style = value.textStyle; style != null; style = style.textStyle)
		{
			if (object.ReferenceEquals(style, this))
			{
				throw new ArgumentException(null, "value");
			}
		}
		textStyle = value;
	}

	private void AddInstanceRef(VObject instance)
	{
		if (instance.Prototype != this)
		{
			throw new ArgumentException(null, "instance");
		}
		if (instanceRefCollection == null)
		{
			instanceRefCollection = new HashSet<TreeRef>();
		}
		instanceRefCollection.Add(instance.TreeRef);
	}
}
