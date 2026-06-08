using System;
using System.ComponentModel;
using System.Globalization;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class Master : PageBase
{
	private const string UseTypeCellName = "visUSEType";

	public new static readonly int MetaTypeId = MetaType.Register(typeof(Master), VObject.MetaTypeId).TypeId;

	public new static readonly MetaProperty CoreProperty = MetaProperty.Register(1, "Core", PageCore.MetaTypeId, MetaTypeId);

	public new static readonly MetaProperty ScratchProperty = MetaProperty.Register(VObject.ScratchProperty, MetaTypeId);

	public new static readonly MetaProperty ActionsProperty = MetaProperty.Register(VObject.ActionsProperty, MetaTypeId);

	public new static readonly MetaProperty LayersProperty = MetaProperty.Register(VObject.LayersProperty, MetaTypeId);

	public new static readonly MetaProperty UserProperty = MetaProperty.Register(VObject.UserProperty, MetaTypeId);

	public new static readonly MetaProperty DataProperty = MetaProperty.Register(VObject.DataProperty, MetaTypeId);

	public new static readonly MetaProperty HyperlinksProperty = MetaProperty.Register(VObject.HyperlinksProperty, MetaTypeId);

	public new static readonly MetaProperty ActionTagsProperty = MetaProperty.Register(VObject.ActionTagsProperty, MetaTypeId);

	private static readonly MetaValueTree metaTree = new MetaValueTree(MetaTypeId);

	private int customPatternFlags;

	public override TreeRef TreeRef => new TreeRef(2, base.ID);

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

	public int CustomPatternFlags
	{
		get
		{
			return customPatternFlags;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentException(null, "value");
			}
			customPatternFlags = value;
		}
	}

	public bool IsCustomPattern => customPatternFlags != 0;

	public MasterUseTypes UseReferenceType
	{
		get
		{
			if (IsCustomPattern)
			{
				return MasterUseTypes.Name;
			}
			try
			{
				TreePath treePath = new TreePath(VisSectionIndices.visSectionUser, "visUSEType", VisCellIndices.visXFormPinX);
				if (TryResolvePath(treePath, out var resolvedTreePath))
				{
					object value = RetrieveValue(resolvedTreePath);
					if (!Entry.IsEmptyValue(value))
					{
						byte b = Convert.ToByte(value, CultureInfo.InvariantCulture);
						if (b < Enum.GetValues(typeof(MasterUseTypes)).Length)
						{
							return (MasterUseTypes)b;
						}
					}
				}
			}
			catch (ArgumentException)
			{
			}
			catch (OverflowException)
			{
			}
			catch (OutOfMemoryException)
			{
			}
			return MasterUseTypes.None;
		}
	}

	public bool IsUseFunctionReferenceType
	{
		get
		{
			switch (UseReferenceType)
			{
			case MasterUseTypes.ThemeEffect:
			case MasterUseTypes.ThemeColor:
			case MasterUseTypes.Name:
				return true;
			default:
				return false;
			}
		}
	}

	internal override IIdContext IdContext => OwnerDocument.Masters;

	internal override INameContext NameContext => OwnerDocument.Masters;

	internal override IGuidContext GuidContext => OwnerDocument.Masters;

	internal Master(long id, Document document)
		: base(id, document)
	{
	}

	public override TypeCode GetTypeCode()
	{
		return TypeCode.Master;
	}

	public override ValueTree GetMetaTree()
	{
		return metaTree;
	}

	public Shape AddShape(long id)
	{
		Shape newShape = null;
		if (!TryAddShape(id, out newShape))
		{
			throw new ArgumentException(null, "id");
		}
		return newShape;
	}

	internal bool TryAddShape(long id, out Shape newShape)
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
		newShape = Shape.Create(id, this, null);
		base.Shapes.Add(newShape);
		return true;
	}
}
