using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class Shape : VObject
{
	internal class RenderingEqualityComparerImpl : IEqualityComparer<Shape>, IEqualityComparer<ValueToken>
	{
		public bool Equals(Shape shape1, Shape shape2)
		{
			if (shape1 == null)
			{
				throw new ArgumentNullException("shape1");
			}
			if (shape2 == null)
			{
				throw new ArgumentNullException("shape2");
			}
			if (!object.ReferenceEquals(shape1.Prototype, shape2.Prototype) || !object.ReferenceEquals(shape1.LineStyle, shape2.LineStyle) || !object.ReferenceEquals(shape1.FillStyle, shape2.FillStyle) || !object.ReferenceEquals(shape1.TextStyle, shape2.TextStyle))
			{
				return false;
			}
			return Equals(shape1.RootEntry.ValueNode, shape2.RootEntry.ValueNode);
		}

		public int GetHashCode(Shape shape)
		{
			if (shape == null)
			{
				throw new ArgumentNullException("shape");
			}
			return shape.GetHashCode();
		}

		public bool Equals(ValueToken token1, ValueToken token2)
		{
			if (!(token1 is GenericValueNode genericValueNode))
			{
				return object.ReferenceEquals(token1, token2);
			}
			if (!(token2 is GenericValueNode genericValueNode2))
			{
				return false;
			}
			token1 = genericValueNode.PrimitiveGetValueToken(CoreProperty.Position);
			token2 = genericValueNode2.PrimitiveGetValueToken(CoreProperty.Position);
			if (!ShapeCore.RenderingEqualityComparer.Equals(token1, token2))
			{
				return false;
			}
			int num = GeometryProperty.Position.Group;
			int num2 = genericValueNode.PrimitiveGetEntryCount(num);
			if (num2 != genericValueNode2.PrimitiveGetEntryCount(num))
			{
				return false;
			}
			for (int i = 0; i < num2; i = checked(i + 1))
			{
				Position position = new Position(num, i);
				token1 = genericValueNode.PrimitiveGetValueToken(position);
				token2 = genericValueNode2.PrimitiveGetValueToken(position);
				if (!GenericValueNode.RenderingEqualityComparer.Equals(token1, token2))
				{
					return false;
				}
			}
			token1 = genericValueNode.PrimitiveGetValueToken(FillGradientStopsProperty.Position);
			token2 = genericValueNode2.PrimitiveGetValueToken(FillGradientStopsProperty.Position);
			if (!GenericValueNode.RenderingEqualityComparer.Equals(token1, token2))
			{
				return false;
			}
			token1 = genericValueNode.PrimitiveGetValueToken(LineGradientStopsProperty.Position);
			token2 = genericValueNode2.PrimitiveGetValueToken(LineGradientStopsProperty.Position);
			if (!GenericValueNode.RenderingEqualityComparer.Equals(token1, token2))
			{
				return false;
			}
			return true;
		}

		public int GetHashCode(ValueToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			return token.GetHashCode();
		}
	}

	internal const string NameIdSeparator = ".";

	private const string NamePrefix = "Sheet.";

	public new static readonly int MetaTypeId = MetaType.Register(typeof(Shape), VObject.MetaTypeId).TypeId;

	public new static readonly MetaProperty CoreProperty = MetaProperty.Register(1, "Core", ShapeCore.MetaTypeId, MetaTypeId);

	public new static readonly MetaProperty CharactersProperty = MetaProperty.Register(VObject.CharactersProperty, MetaTypeId);

	public new static readonly MetaProperty ParagraphsProperty = MetaProperty.Register(VObject.ParagraphsProperty, MetaTypeId);

	public new static readonly MetaProperty TabsProperty = MetaProperty.Register(VObject.TabsProperty, MetaTypeId);

	public new static readonly MetaProperty ScratchProperty = MetaProperty.Register(VObject.ScratchProperty, MetaTypeId);

	public new static readonly MetaProperty ConnectionPointsProperty = MetaProperty.Register(VObject.ConnectionPointsProperty, MetaTypeId);

	public new static readonly MetaProperty TextFieldsProperty = MetaProperty.Register(VObject.TextFieldsProperty, MetaTypeId);

	public new static readonly MetaProperty ControlPointsProperty = MetaProperty.Register(VObject.ControlPointsProperty, MetaTypeId);

	public new static readonly MetaProperty GeometryProperty = MetaProperty.Register(VObject.GeometryProperty, MetaTypeId);

	public new static readonly MetaProperty ActionsProperty = MetaProperty.Register(VObject.ActionsProperty, MetaTypeId);

	public new static readonly MetaProperty UserProperty = MetaProperty.Register(VObject.UserProperty, MetaTypeId);

	public new static readonly MetaProperty DataProperty = MetaProperty.Register(VObject.DataProperty, MetaTypeId);

	public new static readonly MetaProperty HyperlinksProperty = MetaProperty.Register(VObject.HyperlinksProperty, MetaTypeId);

	public new static readonly MetaProperty ActionTagsProperty = MetaProperty.Register(VObject.ActionTagsProperty, MetaTypeId);

	public new static readonly MetaProperty LineGradientStopsProperty = MetaProperty.Register(VObject.LineGradientStopsProperty, MetaTypeId);

	public new static readonly MetaProperty FillGradientStopsProperty = MetaProperty.Register(VObject.FillGradientStopsProperty, MetaTypeId);

	internal static readonly IEqualityComparer<Shape> RenderingEqualityComparer = new RenderingEqualityComparerImpl();

	[ThreadStatic]
	private static bool cachingEnabled;

	private ShapeType shapeType;

	private RichTextStream richText;

	private ForeignData foreignData;

	private InnerShapeContainer shapes;

	private Dictionary<long, long> prototypeIdTable;

	private CachedEntry cachedEntry;

	internal static bool CachingEnabled
	{
		get
		{
			return cachingEnabled;
		}
		set
		{
			cachingEnabled = value;
		}
	}

	public override Document OwnerDocument => Page.OwnerDocument;

	[Category("Hierarchy")]
	public PageBase Page => GetPage();

	public ShapeType ShapeType
	{
		get
		{
			return shapeType;
		}
		set
		{
			shapeType = value;
		}
	}

	public bool HasLocalValue { get; set; }

	[Category("Identity")]
	public override string Name
	{
		get
		{
			if (!string.IsNullOrEmpty(base.InternalName))
			{
				return base.InternalName;
			}
			if (base.Prototype != null)
			{
				switch (base.Prototype.GetTypeCode())
				{
				case TypeCode.Shape:
					if (base.Prototype.Parent is Master master && master.Shapes.Count == 1)
					{
						return MakeName(master, isShape: false);
					}
					return MakeName(base.Prototype, isShape: true);
				case TypeCode.Master:
					return MakeName(base.Prototype, isShape: false);
				default:
					throw new InvalidOperationException();
				}
			}
			return "Sheet." + base.ID;
		}
		set
		{
			base.Name = value;
		}
	}

	[Category("Identity")]
	public override string DisplayName
	{
		get
		{
			if (!string.IsNullOrEmpty(base.InternalDisplayName))
			{
				return base.InternalDisplayName;
			}
			if (!string.IsNullOrEmpty(base.InternalName))
			{
				return base.InternalName;
			}
			if (base.Prototype != null)
			{
				switch (base.Prototype.GetTypeCode())
				{
				case TypeCode.Shape:
					if (base.Prototype.Parent is Master master && master.Shapes.Count == 1)
					{
						return MakeDisplayName(master, isShape: false);
					}
					return MakeDisplayName(base.Prototype, isShape: true);
				case TypeCode.Master:
					return MakeDisplayName(base.Prototype, isShape: false);
				default:
					throw new InvalidOperationException();
				}
			}
			return "Sheet." + base.ID;
		}
		set
		{
			base.DisplayName = value;
		}
	}

	public RichTextStream RichText
	{
		get
		{
			return richText;
		}
		set
		{
			richText = value;
		}
	}

	public ForeignData ForeignData
	{
		get
		{
			return foreignData;
		}
		set
		{
			foreignData = value;
		}
	}

	public bool IgnoredByServer
	{
		get
		{
			if (shapeType == ShapeType.Foreign)
			{
				if (ForeignData != null)
				{
					return ForeignData.DataStream == null;
				}
				return true;
			}
			return false;
		}
	}

	public bool ShouldHideText => Miscelaneous.ShouldHideText;

	public override TreeRef TreeRef
	{
		get
		{
			PageBase page = Page;
			return new TreeRef((int)page.GetTypeCode(), page.ID, base.ID);
		}
	}

	public override MetaType MetaType => MetaType.FromTypeId(MetaTypeId);

	[Browsable(false)]
	public XForm XForm
	{
		get
		{
			return (XForm)GetCoreValue(ShapeCore.XFormProperty);
		}
		set
		{
			SetCoreValue(ShapeCore.XFormProperty, value);
		}
	}

	[Browsable(false)]
	public LayerMembership LayerMembership
	{
		get
		{
			return (LayerMembership)GetCoreValue(ShapeCore.LayerMembershipProperty);
		}
		set
		{
			SetCoreValue(ShapeCore.LayerMembershipProperty, value);
		}
	}

	[Browsable(false)]
	public ForeignProperties ForeignProperties
	{
		get
		{
			return (ForeignProperties)GetCoreValue(ShapeCore.ForeignPropertiesProperty);
		}
		set
		{
			SetCoreValue(ShapeCore.ForeignPropertiesProperty, value);
		}
	}

	[Browsable(false)]
	public LineFormat LineFormat
	{
		get
		{
			return (LineFormat)GetCoreValue(ShapeCore.LineFormatProperty);
		}
		set
		{
			SetCoreValue(ShapeCore.LineFormatProperty, value);
		}
	}

	[Browsable(false)]
	public FillFormat FillFormat
	{
		get
		{
			return (FillFormat)GetCoreValue(ShapeCore.FillFormatProperty);
		}
		set
		{
			SetCoreValue(ShapeCore.FillFormatProperty, value);
		}
	}

	[Browsable(false)]
	public XForm1D XForm1D
	{
		get
		{
			return (XForm1D)GetCoreValue(ShapeCore.XForm1DProperty);
		}
		set
		{
			SetCoreValue(ShapeCore.XForm1DProperty, value);
		}
	}

	[Browsable(false)]
	public TextBlockFormat TextBlockFormat
	{
		get
		{
			return (TextBlockFormat)GetCoreValue(ShapeCore.TextBlockFormatProperty);
		}
		set
		{
			SetCoreValue(ShapeCore.TextBlockFormatProperty, value);
		}
	}

	[Browsable(false)]
	public TextBlockXForm TextBlockXForm
	{
		get
		{
			return (TextBlockXForm)GetCoreValue(ShapeCore.TextBlockXFormProperty);
		}
		set
		{
			SetCoreValue(ShapeCore.TextBlockXFormProperty, value);
		}
	}

	[Browsable(false)]
	public AlignmentSettings AlignmentSettings
	{
		get
		{
			return (AlignmentSettings)GetCoreValue(ShapeCore.AlignmentSettingsProperty);
		}
		set
		{
			SetCoreValue(ShapeCore.AlignmentSettingsProperty, value);
		}
	}

	[Browsable(false)]
	public LockSettings LockSettings
	{
		get
		{
			return (LockSettings)GetCoreValue(ShapeCore.LockSettingsProperty);
		}
		set
		{
			SetCoreValue(ShapeCore.LockSettingsProperty, value);
		}
	}

	[Browsable(false)]
	public HelpCopyright HelpCopyright
	{
		get
		{
			return (HelpCopyright)GetCoreValue(ShapeCore.HelpCopyrightProperty);
		}
		set
		{
			SetCoreValue(ShapeCore.HelpCopyrightProperty, value);
		}
	}

	[Browsable(false)]
	public Miscelaneous Miscelaneous
	{
		get
		{
			return (Miscelaneous)GetCoreValue(ShapeCore.MiscelaneousProperty);
		}
		set
		{
			SetCoreValue(ShapeCore.MiscelaneousProperty, value);
		}
	}

	[Browsable(false)]
	public ImageProperties ImageProperties
	{
		get
		{
			return (ImageProperties)GetCoreValue(ShapeCore.ImagePropsProperty);
		}
		set
		{
			SetCoreValue(ShapeCore.ImagePropsProperty, value);
		}
	}

	[Browsable(false)]
	public GroupProperties GroupProperties
	{
		get
		{
			return (GroupProperties)GetCoreValue(ShapeCore.GroupPropsProperty);
		}
		set
		{
			SetCoreValue(ShapeCore.GroupPropsProperty, value);
		}
	}

	[Browsable(false)]
	public ShapeLayout Layout
	{
		get
		{
			return (ShapeLayout)GetCoreValue(ShapeCore.ShapeLayoutProperty);
		}
		set
		{
			SetCoreValue(ShapeCore.ShapeLayoutProperty, value);
		}
	}

	[Browsable(false)]
	public Effects Effects
	{
		get
		{
			return (Effects)GetCoreValue(ShapeCore.EffectsProperty);
		}
		set
		{
			SetCoreValue(ShapeCore.EffectsProperty, value);
		}
	}

	[Browsable(false)]
	public Bevel Bevel
	{
		get
		{
			return (Bevel)GetCoreValue(ShapeCore.BevelProperty);
		}
		set
		{
			SetCoreValue(ShapeCore.BevelProperty, value);
		}
	}

	[Browsable(false)]
	public Gradient Gradient
	{
		get
		{
			return (Gradient)GetCoreValue(ShapeCore.GradientProperty);
		}
		set
		{
			SetCoreValue(ShapeCore.GradientProperty, value);
		}
	}

	[Browsable(false)]
	public Rotation3D Rotation3D
	{
		get
		{
			return (Rotation3D)GetCoreValue(ShapeCore.Rotation3DProperty);
		}
		set
		{
			SetCoreValue(ShapeCore.Rotation3DProperty, value);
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
	public ScratchItemList Scratch
	{
		get
		{
			return (ScratchItemList)GetValue(ScratchProperty);
		}
		set
		{
			SetValue(ScratchProperty, value);
		}
	}

	[Browsable(false)]
	public ConnectionPointList ConnectionPoints
	{
		get
		{
			return (ConnectionPointList)GetValue(ConnectionPointsProperty);
		}
		set
		{
			SetValue(ConnectionPointsProperty, value);
		}
	}

	[Browsable(false)]
	public TextFieldList TextFields
	{
		get
		{
			return (TextFieldList)GetValue(TextFieldsProperty);
		}
		set
		{
			SetValue(TextFieldsProperty, value);
		}
	}

	[Browsable(false)]
	public ControlPointList ControlPoints
	{
		get
		{
			return (ControlPointList)GetValue(ControlPointsProperty);
		}
		set
		{
			SetValue(ControlPointsProperty, value);
		}
	}

	[Browsable(false)]
	public GeometryList Geometries => new GeometryList(ValueEntry);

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
	public ActionList Actions
	{
		get
		{
			return (ActionList)GetValue(ActionsProperty);
		}
		set
		{
			SetValue(ActionsProperty, value);
		}
	}

	[Browsable(false)]
	public DataItemList Data
	{
		get
		{
			return (DataItemList)GetValue(DataProperty);
		}
		set
		{
			SetValue(DataProperty, value);
		}
	}

	[Browsable(false)]
	public HyperlinkList Hyperlinks
	{
		get
		{
			return (HyperlinkList)GetValue(HyperlinksProperty);
		}
		set
		{
			SetValue(HyperlinksProperty, value);
		}
	}

	[Browsable(false)]
	public ActionTagList ActionTags
	{
		get
		{
			return (ActionTagList)GetValue(ActionTagsProperty);
		}
		set
		{
			SetValue(ActionTagsProperty, value);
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

	[Browsable(false)]
	public InnerShapeContainer Shapes => shapes;

	internal override IIdContext IdContext => Page.Shapes;

	internal override INameContext NameContext
	{
		get
		{
			VObject vObject = base.Parent;
			return vObject.GetTypeCode() switch
			{
				TypeCode.Master => ((Master)vObject).Shapes, 
				TypeCode.Page => ((Page)vObject).Shapes, 
				TypeCode.Shape => ((Shape)vObject).Shapes, 
				_ => throw new InvalidOperationException(), 
			};
		}
	}

	internal override IGuidContext GuidContext => Page.Shapes;

	public override Entry ValueEntry
	{
		get
		{
			if (cachingEnabled)
			{
				if (cachedEntry == null)
				{
					MetaType metaType = MetaType.FromTypeId(MetaTypeId);
					VirtualEntry virtualEntry = new VirtualEntry(this, PositionTreePath.Empty);
					ValueNode valueNode = metaType.CreateNode(null);
					cachedEntry = new CachedEntry(valueNode, virtualEntry);
				}
				return cachedEntry;
			}
			return new VirtualEntry(this, PositionTreePath.Empty);
		}
	}

	private Shape(long id, VObject parent, VObject prototype)
		: base(id, prototype, parent)
	{
		shapeType = ShapeType.Shape;
	}

	private Shape(Shape source, VObject parent)
		: base(source, parent)
	{
		shapeType = source.shapeType;
		richText = source.richText;
		foreignData = source.foreignData;
		prototypeIdTable = source.prototypeIdTable;
		if (source.shapes != null)
		{
			shapes = new InnerShapeContainer(source.shapes);
		}
	}

	public override TypeCode GetTypeCode()
	{
		return TypeCode.Shape;
	}

	public override bool ResolveTreeRef(ref TreeRef treeRef)
	{
		if (treeRef.TypeCode == 2 && treeRef.ID2 > 0)
		{
			long identifier = treeRef.ID2;
			if (TryResolvePrototypeID(ref identifier))
			{
				treeRef = new TreeRef(3, Page.ID, identifier);
				return true;
			}
		}
		return false;
	}

	public override void ResolveTreeRefs(PropertyRefCollection dependents)
	{
		for (int i = 0; i < dependents.GroupCount; i = checked(i + 1))
		{
			TreeRef treeRef = dependents.GetGroup(i).TreeRef;
			if (ResolveTreeRef(ref treeRef))
			{
				dependents.UpdateTreeRef(i, treeRef);
			}
		}
	}

	public Shape AddShape(long id, VObject prototype = null)
	{
		Shape newShape = null;
		if (!TryAddShape(id, prototype, out newShape))
		{
			throw new ArgumentException(null, "id");
		}
		return newShape;
	}

	internal bool TryAddShape(long id, VObject prototype, out Shape newShape)
	{
		newShape = null;
		if (Page.Shapes.IdTable.ContainsKey(id))
		{
			return false;
		}
		if (shapes == null)
		{
			shapes = new InnerShapeContainer();
		}
		newShape = Create(id, this, prototype);
		((ILookupTable)Page.Shapes.IdTable).Add((object)id, (object)newShape);
		shapes.Add(newShape);
		return true;
	}

	internal static Shape Create(long id, VObject parent, VObject prototype)
	{
		Shape shape = new Shape(id, parent, null);
		if (prototype != null)
		{
			shape.SetPrototype(prototype);
		}
		return shape;
	}

	internal static Shape Clone(Shape source, VObject parent)
	{
		Shape result = new Shape(source, parent);
		InnerShapeContainer.CloneShapes(source.shapes, result);
		return result;
	}

	internal bool TryResolvePrototypeID(ref long identifier)
	{
		Dictionary<long, long> dictionary = GetPrototypeIdTable();
		if (dictionary != null && dictionary.TryGetValue(identifier, out identifier))
		{
			return true;
		}
		return false;
	}

	internal void ClearCache()
	{
		cachedEntry = null;
	}

	internal static void ClearCache(Shape shape)
	{
		shape.ClearCache();
		InnerShapeContainer innerShapeContainer = shape.Shapes;
		if (innerShapeContainer != null)
		{
			for (int i = 0; i < innerShapeContainer.Count; i = checked(i + 1))
			{
				ClearCache(innerShapeContainer[i]);
			}
		}
	}

	private void SetPrototype(VObject prototype)
	{
		switch (prototype.GetTypeCode())
		{
		case TypeCode.Master:
		{
			Master master = (Master)prototype;
			prototypeIdTable = new Dictionary<long, long>(master.Shapes.IdTable.Count);
			if (master.Shapes.Count == 1)
			{
				Shape shape2 = (Shape)(base.Prototype = master.Shapes[0]);
				prototypeIdTable.Add(shape2.ID, base.ID);
				richText = shape2.richText;
				foreignData = shape2.foreignData;
			}
			else
			{
				base.Prototype = master;
			}
			if (base.Prototype.HasFlags(ValueTreeFlags.DataGraphic))
			{
				SetFlags(ValueTreeFlags.DataGraphic);
			}
			return;
		}
		case TypeCode.Shape:
		{
			Shape shape = (Shape)prototype;
			if (!(shape.Page is Master))
			{
				break;
			}
			Dictionary<long, long> dictionary = GetPrototypeIdTable();
			if (dictionary != null)
			{
				base.Prototype = shape;
				dictionary.Add(shape.ID, base.ID);
				richText = shape.richText;
				foreignData = shape.foreignData;
				if (base.Prototype.HasFlags(ValueTreeFlags.DataGraphic))
				{
					SetFlags(ValueTreeFlags.DataGraphic);
				}
				return;
			}
			break;
		}
		}
		throw new ArgumentException(null, "prototype");
	}

	private PageBase GetPage()
	{
		VObject vObject = base.Parent;
		while (vObject.GetTypeCode() == TypeCode.Shape)
		{
			vObject = vObject.Parent;
		}
		return (PageBase)vObject;
	}

	private Dictionary<long, long> GetPrototypeIdTable()
	{
		Shape shape = this;
		do
		{
			if (shape.prototypeIdTable != null)
			{
				return shape.prototypeIdTable;
			}
			shape = shape.Parent as Shape;
		}
		while (shape != null);
		return null;
	}

	private string MakeName(string prototypeName, bool isShape)
	{
		if (string.IsNullOrEmpty(prototypeName))
		{
			return "Sheet." + base.ID;
		}
		if (isShape || base.ID == 1)
		{
			return prototypeName;
		}
		return prototypeName + "." + base.ID;
	}

	private string MakeName(VObject prototype, bool isShape)
	{
		return MakeName(prototype.InternalName, isShape);
	}

	private string MakeDisplayName(VObject prototype, bool isShape)
	{
		string text = prototype.InternalDisplayName;
		if (string.IsNullOrEmpty(text))
		{
			text = prototype.InternalName;
		}
		return MakeName(text, isShape);
	}
}
