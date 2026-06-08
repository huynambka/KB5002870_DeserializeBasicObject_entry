using System;
using System.ComponentModel;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class Page : PageBase
{
	public new static readonly int MetaTypeId = MetaType.Register(typeof(Page), VObject.MetaTypeId).TypeId;

	public new static readonly MetaProperty CoreProperty = MetaProperty.Register(1, "Core", PageCore.MetaTypeId, MetaTypeId);

	public new static readonly MetaProperty ScratchProperty = MetaProperty.Register(VObject.ScratchProperty, MetaTypeId);

	public new static readonly MetaProperty ActionsProperty = MetaProperty.Register(VObject.ActionsProperty, MetaTypeId);

	public new static readonly MetaProperty LayersProperty = MetaProperty.Register(VObject.LayersProperty, MetaTypeId);

	public new static readonly MetaProperty UserProperty = MetaProperty.Register(VObject.UserProperty, MetaTypeId);

	public new static readonly MetaProperty DataProperty = MetaProperty.Register(VObject.DataProperty, MetaTypeId);

	public new static readonly MetaProperty HyperlinksProperty = MetaProperty.Register(VObject.HyperlinksProperty, MetaTypeId);

	public new static readonly MetaProperty AnnotationsProperty = MetaProperty.Register(VObject.AnnotationsProperty, MetaTypeId);

	public new static readonly MetaProperty ActionTagsProperty = MetaProperty.Register(VObject.ActionTagsProperty, MetaTypeId);

	private readonly PageSettings settings;

	private bool isBackground;

	private bool isPublished;

	private Page backgroundPage;

	private Connects connects;

	public bool IsBackground
	{
		get
		{
			return isBackground;
		}
		set
		{
			isBackground = value;
		}
	}

	public bool IsPublished
	{
		get
		{
			return isPublished;
		}
		set
		{
			isPublished = value;
		}
	}

	public bool IsRenderable
	{
		get
		{
			if (isPublished && !isBackground)
			{
				return Visible;
			}
			return false;
		}
	}

	public Page BackgroundPage
	{
		get
		{
			return backgroundPage;
		}
		set
		{
			SetBackgroundPage(value);
		}
	}

	public Connects Connects => connects;

	public PageSettings Settings => settings;

	public bool Visible => !base.Properties.UIInvisibility;

	public override TreeRef TreeRef => new TreeRef(3, base.ID);

	public override MetaType MetaType => MetaType.FromTypeId(MetaTypeId);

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
	public LayerList Layers
	{
		get
		{
			return (LayerList)GetValue(LayersProperty);
		}
		set
		{
			SetValue(LayersProperty, value);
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
	public AnnotationList Annotations
	{
		get
		{
			return (AnnotationList)GetValue(AnnotationsProperty);
		}
		set
		{
			SetValue(AnnotationsProperty, value);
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

	internal override IIdContext IdContext => OwnerDocument.Pages;

	internal override INameContext NameContext => OwnerDocument.Pages;

	internal override IGuidContext GuidContext => OwnerDocument.Pages;

	internal Page(long id, Document document)
		: base(id, document)
	{
		settings = new PageSettings();
		connects = Connects.Create();
	}

	private Page(Page source, Document document)
		: base(source, document)
	{
		settings = source.settings;
		isBackground = source.isBackground;
		isPublished = source.isPublished;
		connects = source.connects;
	}

	public override TypeCode GetTypeCode()
	{
		return TypeCode.Page;
	}

	public bool IsStatic()
	{
		TreePath treePath = new TreePath(Shape.CoreProperty, VObjectCore.PagePropsProperty, PageProperties.RecalcNowProperty);
		if (HasDependencies(RetrieveDependents(treePath)))
		{
			return false;
		}
		VirtualValueTree sheet = OwnerDocument.Sheet;
		TreePath treePath2 = new TreePath(Shape.CoreProperty, VObjectCore.DocPropsProperty, DocumentProperties.DocLastEditProperty);
		if (HasDependencies(sheet.RetrieveDependents(treePath2)))
		{
			return false;
		}
		TreePath treePath3 = new TreePath(Shape.CoreProperty, VObjectCore.DocPropsProperty, DocumentProperties.DocLastSaveProperty);
		if (HasDependencies(sheet.RetrieveDependents(treePath3)))
		{
			return false;
		}
		TreePath treePath4 = new TreePath(Shape.CoreProperty, VObjectCore.DocPropsProperty, DocumentProperties.DocPathProperty);
		if (HasDependencies(sheet.RetrieveDependents(treePath4)))
		{
			return false;
		}
		TreePath treePath5 = new TreePath(Shape.CoreProperty, VObjectCore.DocPropsProperty, DocumentProperties.DocSummaryProperty);
		if (HasDependencies(sheet.RetrieveDependents(treePath5)))
		{
			return false;
		}
		return true;
	}

	private bool HasDependencies(PropertyRefCollection dependents)
	{
		if (dependents != null && dependents.GroupCount > 0)
		{
			for (int i = 0; i < dependents.GroupCount; i = checked(i + 1))
			{
				PropertyRefGroup propertyRefGroup = dependents.GetGroup(i);
				if (propertyRefGroup.TreeRef.ID1.Equals(TreeRef.ID1))
				{
					return true;
				}
				for (Page page = BackgroundPage; page != null; page = page.backgroundPage)
				{
					if (propertyRefGroup.TreeRef.ID1.Equals(page.TreeRef.ID1))
					{
						return true;
					}
				}
			}
		}
		return false;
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
		if (object.ReferenceEquals(base.Shapes, ShapeContainer.Empty))
		{
			base.Shapes = new ShapeContainer();
		}
		else if (base.Shapes.IdTable.ContainsKey(id))
		{
			return false;
		}
		newShape = Shape.Create(id, this, prototype);
		base.Shapes.Add(newShape);
		return true;
	}

	internal static Page Clone(Page source, Document document)
	{
		Page page = new Page(source, document);
		ShapeContainer.CloneShapes(source.Shapes, page);
		return page;
	}

	private void SetBackgroundPage(Page value)
	{
		if (BackgroundPage != null)
		{
			throw new InvalidOperationException();
		}
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (value == this)
		{
			throw new ArgumentException("A page cannot be its own background page.");
		}
		if (value.OwnerDocument != OwnerDocument)
		{
			throw new ArgumentException("A background page of a foreground page must be contained within the same document.");
		}
		Page page = value;
		while ((page = page.BackgroundPage) != null)
		{
			if (object.ReferenceEquals(page, this))
			{
				throw new ArgumentException("Circular background page references are not allowed.");
			}
		}
		backgroundPage = value;
	}
}
