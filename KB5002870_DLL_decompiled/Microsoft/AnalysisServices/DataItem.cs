using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data.OleDb;
using System.Drawing.Design;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Designer("Microsoft.AnalysisServices.Design.DataItemDesigner, Microsoft.AnalysisServices.Design", typeof(IDesigner))]
[Guid("DC06C2CC-28F4-41d0-AB97-7C78561AC9DC")]
[TypeConverter("Microsoft.AnalysisServices.Design.DataItemTypeConverter, Microsoft.AnalysisServices.Design")]
public sealed class DataItem : Component, ICloneable, IDataItem
{
	internal static string NullProcessingPropertyName = typeof(DataItem).GetProperty("NullProcessing").Name;

	private object parent;

	private OleDbType dataType = OleDbType.WChar;

	private int dataSize;

	private string mimeType;

	private NullProcessing nullProcessing = NullProcessing.Automatic;

	private Trimming trimming = Trimming.Right;

	private InvalidXmlCharacters invalidXmlCharacters;

	private string collation;

	private string format;

	private Binding source;

	private AnnotationCollection annotations = new AnnotationCollection();

	private static OleDbType[] allowedDataTypes = new OleDbType[17]
	{
		OleDbType.BigInt,
		OleDbType.Binary,
		OleDbType.Boolean,
		OleDbType.Currency,
		OleDbType.Date,
		OleDbType.Double,
		OleDbType.Empty,
		OleDbType.Integer,
		OleDbType.Single,
		OleDbType.SmallInt,
		OleDbType.TinyInt,
		OleDbType.UnsignedBigInt,
		OleDbType.UnsignedInt,
		OleDbType.UnsignedSmallInt,
		OleDbType.UnsignedTinyInt,
		OleDbType.Variant,
		OleDbType.WChar
	};

	[Browsable(false)]
	[XmlIgnore]
	IBinding IDataItem.Source
	{
		get
		{
			return (IBinding)(object)Source;
		}
		set
		{
			Source = value as Binding;
		}
	}

	public static OleDbType[] AllowedDataTypes => (OleDbType[])allowedDataTypes.Clone();

	[Browsable(false)]
	[XmlIgnore]
	public IModelComponent Parent
	{
		get
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Expected O, but got Unknown
			if (parent is DataItemCollection)
			{
				return (IModelComponent)(object)((DataItemCollection)parent).parent;
			}
			return (IModelComponent)parent;
		}
	}

	[XmlIgnore]
	internal DataItemCollection OwningCollection => parent as DataItemCollection;

	[Editor("Microsoft.AnalysisServices.Design.DataItemDataTypePropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedDescription("PropertyDescription_DataItem_DataType")]
	[TypeConverter("Microsoft.AnalysisServices.Design.DataItemDataTypePropertyTypeConverter, Microsoft.AnalysisServices.Design")]
	public OleDbType DataType
	{
		get
		{
			return dataType;
		}
		set
		{
			if (dataType == value)
			{
				return;
			}
			int i = 0;
			for (int num = allowedDataTypes.Length; i < num; i++)
			{
				if (allowedDataTypes[i] == value)
				{
					dataType = value;
					ChangeDataTypeForDependents();
					return;
				}
			}
			throw new ArgumentOutOfRangeException("value", value, SR.DataItem_UnsupportedDataType(value.ToString()));
		}
	}

	[DefaultValue(0)]
	[LocalizedDescription("PropertyDescription_DataItem_DataSize")]
	public int DataSize
	{
		get
		{
			return dataSize;
		}
		set
		{
			dataSize = value;
		}
	}

	[LocalizedDescription("PropertyDescription_DataItem_MimeType")]
	[TypeConverter("Microsoft.AnalysisServices.Design.MimeTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public string MimeType
	{
		get
		{
			return mimeType;
		}
		set
		{
			mimeType = value;
		}
	}

	[DefaultValue(NullProcessing.Automatic)]
	[Editor("Microsoft.AnalysisServices.Design.DataItemNullProcessingPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedDescription("PropertyDescription_DataItem_NullProcessing")]
	[TypeConverter("Microsoft.AnalysisServices.Design.DataItemNullProcessingPropertyTypeConverter, Microsoft.AnalysisServices.Design")]
	public NullProcessing NullProcessing
	{
		get
		{
			return nullProcessing;
		}
		set
		{
			nullProcessing = value;
		}
	}

	[DefaultValue(Trimming.Right)]
	[LocalizedDescription("PropertyDescription_DataItem_Trimming")]
	public Trimming Trimming
	{
		get
		{
			return trimming;
		}
		set
		{
			trimming = value;
		}
	}

	[DefaultValue(InvalidXmlCharacters.Preserve)]
	[LocalizedDescription("PropertyDescription_DataItem_InvalidXmlCharacters")]
	public InvalidXmlCharacters InvalidXmlCharacters
	{
		get
		{
			return invalidXmlCharacters;
		}
		set
		{
			invalidXmlCharacters = value;
		}
	}

	[Editor("Microsoft.AnalysisServices.Design.CollationPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedDescription("PropertyDescription_DataItem_Collation")]
	[TypeConverter("Microsoft.AnalysisServices.Design.CollationTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public string Collation
	{
		get
		{
			return collation;
		}
		set
		{
			collation = Utils.Trim(value);
		}
	}

	[LocalizedDescription("PropertyDescription_DataItem_Format")]
	[TypeConverter("Microsoft.AnalysisServices.Design.FormatConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public string Format
	{
		get
		{
			return format;
		}
		set
		{
			format = Utils.Trim(value);
		}
	}

	[LocalizedDescription("PropertyDescription_DataItem_Source")]
	[ReadOnly(true)]
	[TypeConverter("Microsoft.AnalysisServices.Design.BindingTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false)]
	public Binding Source
	{
		get
		{
			return source;
		}
		set
		{
			source = Binding.ChangeValue(this, source, value);
		}
	}

	[Browsable(false)]
	[XmlArrayItem(typeof(Annotation))]
	[XmlArray]
	public AnnotationCollection Annotations => annotations;

	internal bool HasIntegerDataType => dataType switch
	{
		OleDbType.BigInt => true, 
		OleDbType.Integer => true, 
		OleDbType.SmallInt => true, 
		OleDbType.TinyInt => true, 
		OleDbType.UnsignedBigInt => true, 
		OleDbType.UnsignedInt => true, 
		OleDbType.UnsignedSmallInt => true, 
		OleDbType.UnsignedTinyInt => true, 
		_ => false, 
	};

	object ICloneable.Clone()
	{
		return CopyTo(new DataItem());
	}

	internal static DataItem CopyTo(DataItem source, DataItem dest)
	{
		if (source == null)
		{
			return null;
		}
		if (dest == null)
		{
			dest = new DataItem();
		}
		source.CopyTo(dest);
		return dest;
	}

	private void MoveTo(object newParent, IContainer newContainer)
	{
		IContainer container = base.Container;
		if (container != newContainer)
		{
			if (container != null)
			{
				RemoveFromContainer(container);
			}
			if (newContainer != null)
			{
				AddToContainer(newContainer);
			}
		}
		parent = newParent;
	}

	internal void AddToContainer(IContainer container)
	{
		container.Add(this);
		if (source != null)
		{
			container.Add(source);
		}
	}

	internal void RemoveFromContainer(IContainer container)
	{
		container.Remove(this);
		if (source != null)
		{
			container.Remove(source);
		}
	}

	internal static DataItem ChangeValue(ModelComponent obj, DataItem oldValue, DataItem newValue)
	{
		if (oldValue != newValue)
		{
			if (newValue != null && newValue.parent != null)
			{
				throw new InvalidOperationException(SR.DataItem_IsAlreadyUsedForAnotherObject);
			}
			oldValue?.MoveTo(null, null);
			newValue?.MoveTo(obj, ((Component)(object)obj).Container);
		}
		return newValue;
	}

	internal static void ChangeValue(DataItemCollection col, DataItem oldValue, DataItem newValue)
	{
		if (oldValue != newValue)
		{
			if (newValue != null && newValue.parent != null)
			{
				throw new InvalidOperationException(SR.DataItem_IsAlreadyUsedForAnotherObject);
			}
			oldValue?.MoveTo(null, null);
			newValue?.MoveTo(col, ((Component)(object)col.parent).Container);
		}
	}

	public DataItem()
	{
	}//IL_001a: Unknown result type (might be due to invalid IL or missing references)
	//IL_0024: Expected O, but got Unknown


	public DataItem(Binding source)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		Source = source;
	}

	public DataItem(Binding source, OleDbType dataType)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		Source = source;
		DataType = dataType;
	}

	public DataItem(Binding source, OleDbType dataType, int dataSize)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		Source = source;
		DataType = dataType;
		DataSize = dataSize;
	}

	public DataItem(string tableName, string columnName)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		Source = new ColumnBinding(tableName, columnName);
	}

	public DataItem(string tableName, string columnName, OleDbType dataType)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		Source = new ColumnBinding(tableName, columnName);
		DataType = dataType;
	}

	public DataItem(string tableName, string columnName, OleDbType dataType, int dataSize)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		Source = new ColumnBinding(tableName, columnName);
		DataType = dataType;
		DataSize = dataSize;
	}

	public override string ToString()
	{
		Binding binding = Source;
		if (binding != null)
		{
			return binding.ToString();
		}
		return "[ ? ]";
	}

	public DataItem CopyTo(DataItem obj)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		if (obj == this)
		{
			throw new InvalidOperationException(SR.Copy_DestinationIsSelf);
		}
		obj.DataType = DataType;
		obj.DataSize = DataSize;
		obj.MimeType = MimeType;
		obj.NullProcessing = NullProcessing;
		obj.Trimming = Trimming;
		obj.InvalidXmlCharacters = InvalidXmlCharacters;
		obj.Collation = Collation;
		obj.Format = Format;
		obj.Source = ((Source == null) ? null : Source.Clone());
		Annotations.CopyTo(obj.Annotations);
		return obj;
	}

	public DataItem Clone()
	{
		return CopyTo(new DataItem());
	}

	internal static bool IsNumericType(OleDbType restrictedType)
	{
		switch (restrictedType)
		{
		case OleDbType.SmallInt:
		case OleDbType.Integer:
		case OleDbType.Single:
		case OleDbType.Double:
		case OleDbType.Currency:
		case OleDbType.TinyInt:
		case OleDbType.UnsignedTinyInt:
		case OleDbType.UnsignedSmallInt:
		case OleDbType.UnsignedInt:
		case OleDbType.BigInt:
		case OleDbType.UnsignedBigInt:
			return true;
		default:
			return false;
		}
	}

	private void ChangeDataTypeForDependents()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (!(Parent is DimensionAttribute dimensionAttribute) || dimensionAttribute.KeyColumns != OwningCollection)
		{
			return;
		}
		Dimension dimension = dimensionAttribute.Parent;
		if (dimension == null || (int)((MajorObject)dimension).InternalState != 0)
		{
			return;
		}
		Database database = dimension.Parent;
		if (database == null)
		{
			return;
		}
		int num = OwningCollection.IndexOf(this);
		string iD = ((NamedComponent)dimension).ID;
		string iD2 = ((NamedComponent)dimensionAttribute).ID;
		foreach (Cube item in (ModelComponentCollection)database.Cubes)
		{
			foreach (CubeDimension item2 in (ModelComponentCollection)item.Dimensions)
			{
				if (!Utils.AreIDsEqual(item2.DimensionID, iD))
				{
					continue;
				}
				foreach (MeasureGroup item3 in (ModelComponentCollection)item.MeasureGroups)
				{
					if (item3.Dimensions.Find(((NamedComponent)item2).ID) is RegularMeasureGroupDimension regularMeasureGroupDimension)
					{
						MeasureGroupAttribute measureGroupAttribute = regularMeasureGroupDimension.Attributes.Find(iD2);
						if (measureGroupAttribute != null && measureGroupAttribute.KeyColumns.Count > num)
						{
							measureGroupAttribute.KeyColumns[num].DataType = dataType;
						}
					}
				}
			}
		}
	}
}
