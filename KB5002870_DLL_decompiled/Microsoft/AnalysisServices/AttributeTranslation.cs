using System.ComponentModel;
using System.Data.OleDb;
using System.Drawing.Design;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("D896905A-32A1-4bb9-96DA-4B8941A15EF0")]
[XmlType("Attribute/Translation")]
public sealed class AttributeTranslation : Translation
{
	private DataItem captionColumn;

	private string membersWithDataCaption;

	private string sourceDescription;

	[Browsable(false)]
	[XmlIgnore]
	public DimensionAttribute Parent => (DimensionAttribute)(object)((ModelComponent)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public Dimension ParentDimension
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				return null;
			}
			return (Dimension)(object)parent.Parent;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Database ParentDatabase
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				return null;
			}
			parent = parent.Parent;
			if (parent == null)
			{
				return null;
			}
			return (Database)(object)parent.Parent;
		}
	}

	[DefaultValue(null)]
	[Editor("Microsoft.AnalysisServices.Design.DataItemPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedDescription("PropertyDescription_AttributeTranslation_CaptionColumn")]
	[MergableProperty(false)]
	[TypeConverter("Microsoft.AnalysisServices.Design.DataItemTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public DataItem CaptionColumn
	{
		get
		{
			return captionColumn;
		}
		set
		{
			captionColumn = DataItem.ChangeValue((ModelComponent)(object)this, captionColumn, value);
		}
	}

	[LocalizedCategory("PropertyCategory_ParentChildRelated")]
	[LocalizedDescription("PropertyDescription_AttributeTranslation_MembersWithDataCaption")]
	[XmlElement(IsNullable = false)]
	public string MembersWithDataCaption
	{
		get
		{
			return membersWithDataCaption;
		}
		set
		{
			membersWithDataCaption = value;
		}
	}

	[XmlElement(IsNullable = false, Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300")]
	public string SourceDescription
	{
		get
		{
			return sourceDescription;
		}
		set
		{
			sourceDescription = value;
		}
	}

	public AttributeTranslation()
	{
	}

	public AttributeTranslation(int language)
		: base(language)
	{
	}

	public AttributeTranslation(int language, string caption)
		: base(language, caption)
	{
	}

	public AttributeTranslation CopyTo(AttributeTranslation obj)
	{
		((Translation)this).CopyTo((Translation)(object)obj);
		obj.CaptionColumn = DataItem.CopyTo(CaptionColumn, obj.CaptionColumn);
		obj.MembersWithDataCaption = MembersWithDataCaption;
		obj.SourceDescription = SourceDescription;
		return obj;
	}

	public override Translation Clone()
	{
		return (Translation)(object)CopyTo(new AttributeTranslation());
	}

	protected internal override void AddToContainer(IContainer container)
	{
		CaptionColumn?.AddToContainer(container);
		((ModelComponent)this).AddToContainer(container);
	}

	protected internal override void RemoveFromContainer(IContainer container)
	{
		((ModelComponent)this).RemoveFromContainer(container);
		CaptionColumn?.RemoveFromContainer(container);
	}

	protected internal override void AfterInsert(int index)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Dimension parentDimension = ParentDimension;
		if (parentDimension != null && (int)((MajorObject)parentDimension).InternalState == 0)
		{
			IContainer container = ((Component)this).Container;
			if (container != null)
			{
				((ModelComponent)this).AddToContainer(container);
			}
		}
	}

	protected internal override void BeforeRemove(bool cleanUp)
	{
		IContainer container = ((Component)this).Container;
		if (container != null)
		{
			((ModelComponent)this).RemoveFromContainer(container);
		}
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (!((ModelComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		if (captionColumn != null && captionColumn.DataType != OleDbType.WChar)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.DataItem_DataType_IsUnexpected(AllowedBindingsHelper.AttributeTranslationCaptionColumn, captionColumn.DataType.ToString(), OleDbType.WChar.ToString()));
		}
		return count == errors.Count;
	}
}
