using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Office.Project.Server.Library.FilterSchema;

namespace Microsoft.Office.Project.Server.Library;

[Serializable]
public class Filter : ICloneable
{
	[Serializable]
	internal class InvalidFilterException : ArgumentException
	{
		public InvalidFilterException()
		{
		}

		public InvalidFilterException(string errorMsg)
			: base(errorMsg)
		{
		}

		public InvalidFilterException(string errorMsg, Exception innerException)
			: base(errorMsg, innerException)
		{
		}

		protected InvalidFilterException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}

	[DebuggerDisplay("{FormattedFieldName}")]
	[Serializable]
	public abstract class FieldBase : ICloneable
	{
		private string _tableName;

		private string _fieldName;

		private SortOrderTypeEnum _sortOrder;

		private bool _filterField;

		public string TableName
		{
			get
			{
				return _tableName;
			}
			set
			{
				_tableName = value;
			}
		}

		public string FieldName
		{
			get
			{
				return _fieldName;
			}
			set
			{
				_fieldName = value;
			}
		}

		public SortOrderTypeEnum SortOrder
		{
			get
			{
				return _sortOrder;
			}
			set
			{
				_sortOrder = value;
			}
		}

		protected internal bool FilterField
		{
			get
			{
				return _filterField;
			}
			set
			{
				_filterField = value;
			}
		}

		public string FormattedFieldName => FormatFieldName(TableName, FieldName);

		protected abstract FieldBase CloneThis();

		public FieldBase Clone()
		{
			return CloneThis();
		}

		object ICloneable.Clone()
		{
			return Clone();
		}

		protected FieldBase(string tableName, string fieldName)
		{
			_tableName = tableName;
			_fieldName = fieldName;
			_sortOrder = SortOrderTypeEnum.None;
			_filterField = false;
		}

		protected FieldBase(string fieldName)
		{
			_fieldName = fieldName;
			_tableName = string.Empty;
			_filterField = true;
		}

		protected FieldBase(string tableName, string fieldName, SortOrderTypeEnum sortOrder)
		{
			_tableName = tableName;
			_fieldName = fieldName;
			_sortOrder = sortOrder;
		}

		public static string FormatFieldName(string tableName, string fieldName)
		{
			return string.Format(CultureInfo.InvariantCulture, "[{0}].[{1}]", new object[2] { tableName, fieldName });
		}

		public static string FormatFieldName(string fieldName)
		{
			return string.Format(CultureInfo.InvariantCulture, "[{0}]", new object[1] { fieldName });
		}

		public string FormatFieldName()
		{
			if (!_filterField)
			{
				return FormatFieldName(_fieldName);
			}
			return FormatFieldName(_tableName, _fieldName);
		}
	}

	[DebuggerDisplay("{FormattedFieldName}")]
	[Serializable]
	public class Field : FieldBase
	{
		public Field(string tableName, string fieldName)
			: base(tableName, fieldName, SortOrderTypeEnum.None)
		{
		}

		public Field(string tableName, string fieldName, SortOrderTypeEnum sortOrder)
			: base(tableName, fieldName, sortOrder)
		{
		}

		public Field(string fieldName)
			: base(fieldName)
		{
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (!(obj is Field field))
			{
				return false;
			}
			if (!(field.FieldName == base.FieldName) || !(field.TableName == base.TableName))
			{
				return obj.Equals(FieldBase.FormatFieldName(base.TableName, base.FieldName));
			}
			return true;
		}

		protected override FieldBase CloneThis()
		{
			Field field = new Field(base.TableName, base.FieldName, base.SortOrder);
			field.FilterField = base.FilterField;
			return field;
		}

		public override int GetHashCode()
		{
			return FieldBase.FormatFieldName(base.TableName, base.FieldName).GetHashCode();
		}
	}

	[DebuggerDisplay("{FormattedFieldName}")]
	[Serializable]
	public class CustomField : FieldBase
	{
		private PropertyTypeEnum _propertyType;

		public PropertyTypeEnum PropertyType
		{
			get
			{
				return _propertyType;
			}
			set
			{
				_propertyType = value;
			}
		}

		public string PropertyColumnName => _propertyType switch
		{
			PropertyTypeEnum.FlagValue => "FLAG_VALUE", 
			PropertyTypeEnum.TextValue => "TEXT_VALUE", 
			PropertyTypeEnum.DateValue => "DATE_VALUE", 
			PropertyTypeEnum.CodeValue => "CODE_VALUE", 
			PropertyTypeEnum.DurValue => "DUR_VALUE", 
			PropertyTypeEnum.NumValue => "NUM_VALUE", 
			PropertyTypeEnum.DurFmt => "DUR_FMT", 
			_ => string.Empty, 
		};

		public CustomField(string tableName, Guid customFieldUid, PropertyTypeEnum propertyType)
			: base(tableName, customFieldUid.ToString("D"))
		{
			_propertyType = propertyType;
		}

		protected override FieldBase CloneThis()
		{
			CustomField customField = new CustomField(base.TableName, new Guid(base.FieldName), PropertyType, base.SortOrder);
			customField.FilterField = base.FilterField;
			return customField;
		}

		public CustomField(string tableName, Guid customFieldUid, PropertyTypeEnum propertyType, SortOrderTypeEnum sortOrder)
			: base(tableName, customFieldUid.ToString("D"), sortOrder)
		{
			_propertyType = propertyType;
		}

		public CustomField(Guid customFieldUid, PropertyTypeEnum propertyType)
			: base(customFieldUid.ToString("D"))
		{
			_propertyType = propertyType;
		}
	}

	[Serializable]
	public enum PropertyTypeEnum
	{
		FlagValue,
		TextValue,
		DateValue,
		DurValue,
		NumValue,
		CodeValue,
		DurFmt
	}

	[Serializable]
	public enum SortOrderTypeEnum
	{
		None,
		Asc,
		Desc
	}

	public interface IOperator
	{
	}

	[CLSCompliant(false)]
	[Serializable]
	public class LogicalOperator : IOperator
	{
		private List<IOperator> _operands;

		private LogicalOperationType _operation;

		public List<IOperator> Operands => _operands;

		public LogicalOperationType Operation
		{
			get
			{
				return _operation;
			}
			set
			{
				_operation = value;
			}
		}

		public LogicalOperator(LogicalOperationType operation, params IOperator[] operands)
		{
			_operation = operation;
			_operands = new List<IOperator>(operands);
		}
	}

	[Serializable]
	public enum LogicalOperationType
	{
		And,
		Or,
		Not
	}

	[CLSCompliant(false)]
	[Serializable]
	public class FieldOperator : IOperator
	{
		private FieldBase _field;

		private List<object> _operands;

		private FieldOperationType _operation;

		private MatchType _matchType;

		public FieldBase Field => _field;

		public List<object> Operands => _operands;

		public FieldOperationType Operation
		{
			get
			{
				return _operation;
			}
			set
			{
				_operation = value;
			}
		}

		public MatchType MatchType => _matchType;

		internal FieldOperator(FieldOperationType operation, MatchType matchType, FieldBase field, params object[] operands)
		{
			_field = field;
			_operation = operation;
			_operands = new List<object>(operands);
			_matchType = matchType;
		}

		public FieldOperator(FieldOperationType operation, MatchType matchType, Guid customFieldGuid, PropertyTypeEnum propertyType, params object[] operands)
			: this(operation, matchType, new CustomField(customFieldGuid, propertyType), operands)
		{
		}

		public FieldOperator(FieldOperationType operation, string fieldName, params object[] operands)
			: this(operation, MatchType.SingleValue, new Field(fieldName), operands)
		{
		}
	}

	[Serializable]
	public enum FieldOperationType
	{
		Equal,
		NotEqual,
		GreaterThan,
		LessThan,
		GreaterThanEqual,
		LessThanEqual,
		Within,
		NotWithin,
		Like,
		NotLike,
		Contain,
		NotContain,
		IsNull,
		IsNotNull
	}

	[Serializable]
	public enum MatchType
	{
		SingleValue,
		MultiValueAny,
		MultiValueAll
	}

	[CLSCompliant(false)]
	[Serializable]
	public class FieldCollection : List<FieldBase>
	{
	}

	[Serializable]
	public sealed class QueryOptions
	{
		public long Top { get; private set; }

		public long Skip { get; private set; }

		public QueryOptions(Options options)
		{
			long result = long.MaxValue;
			long result2 = 0L;
			if ((options.Top != null && !long.TryParse(options.Top, NumberStyles.Integer, CultureInfo.InvariantCulture, out result)) || result < 0)
			{
				throw new ArgumentException("Options.Top must be a non-negative number smaller than or equal to than Int64.Max", "options");
			}
			if ((options.Skip != null && !long.TryParse(options.Skip, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2)) || result2 < 0)
			{
				throw new ArgumentException("Options.Skip must be a non-negative number smaller than or equal to than Int64.Max", "options");
			}
			checked
			{
				try
				{
					if (result == long.MaxValue)
					{
						result -= result2;
					}
					_ = result + result2;
					_ = 0;
				}
				catch (OverflowException)
				{
					throw new ArgumentException("Sum of Skip and Top options must be smaller than or equal to Int64.Max.", "options");
				}
				Top = result;
				Skip = result2;
			}
		}

		public QueryOptions()
		{
			Top = long.MaxValue;
			Skip = 0L;
		}

		public bool HasDefaultValues()
		{
			if (Top == long.MaxValue)
			{
				return Skip == 0;
			}
			return false;
		}
	}

	private FieldCollection _fields;

	private IOperator _criteria;

	private string _filterTableName;

	private Guid? _filterViewUID;

	private Field _defaultOrderField;

	private static XmlSerializer serializer = new XmlSerializer(typeof(Microsoft.Office.Project.Server.Library.FilterSchema.Filter), new Type[3]
	{
		typeof(Microsoft.Office.Project.Server.Library.FilterSchema.LogicalOperator),
		typeof(Microsoft.Office.Project.Server.Library.FilterSchema.FieldOperator),
		typeof(Microsoft.Office.Project.Server.Library.FilterSchema.Field)
	});

	public string FilterTableName
	{
		get
		{
			return _filterTableName;
		}
		set
		{
			_filterTableName = value;
		}
	}

	public Guid? FilterViewUID
	{
		get
		{
			return _filterViewUID;
		}
		set
		{
			_filterViewUID = value;
		}
	}

	public QueryOptions Options { get; set; }

	public Field DefaultOrderField
	{
		get
		{
			return _defaultOrderField;
		}
		set
		{
			if (value.SortOrder == SortOrderTypeEnum.None)
			{
				throw new InvalidFilterException("DefaultOrderField has to have a SortOrderTypeEnum value of Asc or Desc.");
			}
			_defaultOrderField = value;
		}
	}

	[CLSCompliant(false)]
	public FieldCollection Fields
	{
		get
		{
			return _fields;
		}
		set
		{
			_fields = value;
		}
	}

	[CLSCompliant(false)]
	public IOperator Criteria
	{
		get
		{
			return _criteria;
		}
		set
		{
			_criteria = value;
		}
	}

	[CLSCompliant(false)]
	public FieldCollection OrderBy
	{
		get
		{
			FieldCollection fieldCollection = new FieldCollection();
			fieldCollection.AddRange(_fields.Where((FieldBase fld) => fld.SortOrder != SortOrderTypeEnum.None));
			return fieldCollection;
		}
	}

	public Filter()
	{
		_fields = new FieldCollection();
	}

	private void CopyFrom(Filter filter, Func<FieldBase, bool> fieldSelector = null)
	{
		foreach (FieldBase field in filter.Fields)
		{
			if (fieldSelector == null || fieldSelector(field))
			{
				_fields.Add(field.Clone());
			}
		}
		_criteria = filter.Criteria;
		_filterTableName = filter.FilterTableName;
		_filterViewUID = filter.FilterViewUID;
		Options = filter.Options;
		_defaultOrderField = filter.DefaultOrderField;
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	public Filter Clone()
	{
		Filter filter = new Filter();
		filter.CopyFrom(this);
		return filter;
	}

	public Filter Clone(Func<FieldBase, bool> fieldSelector)
	{
		Filter filter = new Filter();
		filter.CopyFrom(this, fieldSelector);
		return filter;
	}

	public bool Eval(ICustomTypeDescriptor row)
	{
		PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(row);
		if (_criteria is LogicalOperator)
		{
			List<IOperator>.Enumerator enumerator = ((LogicalOperator)_criteria).Operands.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (!(enumerator.Current is FieldOperator fieldOperator))
				{
					continue;
				}
				PropertyDescriptor propertyDescriptor = properties.Find(fieldOperator.Field.FieldName, ignoreCase: false);
				if (propertyDescriptor != null)
				{
					object value = propertyDescriptor.GetValue(row);
					object y = fieldOperator.Operands[0];
					if (!Compare(fieldOperator.Operation, value, y))
					{
						return false;
					}
				}
			}
		}
		else if (_criteria is FieldOperator)
		{
			FieldOperator fieldOperator2 = (FieldOperator)_criteria;
			if (fieldOperator2 == null || fieldOperator2.Field == null)
			{
				return false;
			}
			PropertyDescriptor propertyDescriptor2 = properties.Find(fieldOperator2.Field.FieldName, ignoreCase: false);
			if (propertyDescriptor2 == null)
			{
				return false;
			}
			object value2 = propertyDescriptor2.GetValue(row);
			object y2 = fieldOperator2.Operands[0];
			if (!Compare(fieldOperator2.Operation, value2, y2))
			{
				return false;
			}
		}
		return true;
	}

	private static bool Compare(FieldOperationType op, object x, object y)
	{
		switch (op)
		{
		case FieldOperationType.Equal:
			return x.Equals(y);
		case FieldOperationType.NotEqual:
			return !x.Equals(y);
		case FieldOperationType.GreaterThan:
			if (x is DateTime)
			{
				return Convert.ToDateTime(x, CultureInfo.InvariantCulture) > Convert.ToDateTime(y, CultureInfo.InvariantCulture);
			}
			if (x is string)
			{
				return x.ToString().CompareTo(y) > 0;
			}
			return Convert.ToDouble(x, CultureInfo.InvariantCulture) > Convert.ToDouble(y, CultureInfo.InvariantCulture);
		case FieldOperationType.GreaterThanEqual:
			if (x is DateTime)
			{
				return Convert.ToDateTime(x, CultureInfo.InvariantCulture) >= Convert.ToDateTime(y, CultureInfo.InvariantCulture);
			}
			if (x is string)
			{
				return x.ToString().CompareTo(y) >= 0;
			}
			return Convert.ToDouble(x, CultureInfo.InvariantCulture) >= Convert.ToDouble(y, CultureInfo.InvariantCulture);
		case FieldOperationType.LessThan:
			if (x is DateTime)
			{
				return Convert.ToDateTime(x, CultureInfo.InvariantCulture) < Convert.ToDateTime(y, CultureInfo.InvariantCulture);
			}
			if (x is string)
			{
				return x.ToString().CompareTo(y) < 0;
			}
			return Convert.ToDouble(x, CultureInfo.InvariantCulture) < Convert.ToDouble(y, CultureInfo.InvariantCulture);
		case FieldOperationType.LessThanEqual:
			if (x is DateTime)
			{
				return Convert.ToDateTime(x, CultureInfo.InvariantCulture) <= Convert.ToDateTime(y, CultureInfo.InvariantCulture);
			}
			if (x is string)
			{
				return x.ToString().CompareTo(y) <= 0;
			}
			return Convert.ToDouble(x, CultureInfo.InvariantCulture) < Convert.ToDouble(y, CultureInfo.InvariantCulture);
		case FieldOperationType.Contain:
			return x.ToString().Contains(y.ToString());
		case FieldOperationType.NotContain:
			return !x.ToString().Contains(y.ToString());
		case FieldOperationType.Within:
			return y.ToString().Contains(x.ToString());
		case FieldOperationType.NotWithin:
			return !y.ToString().Contains(x.ToString());
		default:
			return false;
		}
	}

	public void ReadXml(XmlReader xmlReader)
	{
		Microsoft.Office.Project.Server.Library.FilterSchema.Filter filter = (Microsoft.Office.Project.Server.Library.FilterSchema.Filter)serializer.Deserialize(xmlReader);
		_filterTableName = filter.filterTableName;
		if (filter.filterViewUID != null && filter.filterViewUID.Length > 0)
		{
			_filterViewUID = new Guid(filter.filterViewUID);
		}
		int num = 0;
		if (filter.Fields != null && filter.Fields.Items != null)
		{
			for (num = 0; num < filter.Fields.Items.Length; num++)
			{
				object item = filter.Fields.Items[num];
				FieldBase item2 = ReadXmlGetField(item, keepOrder: true);
				_fields.Add(item2);
			}
		}
		if (filter.Criteria != null && filter.Criteria.Item != null)
		{
			_criteria = ReadXmlGetFilter(filter.Criteria);
		}
		if (filter.Options != null)
		{
			Options = new QueryOptions(filter.Options);
		}
		if (filter.DefaultOrderField != null)
		{
			DefaultOrderField = ReadXmlGetField(filter.DefaultOrderField, keepOrder: true) as Field;
		}
	}

	private FieldBase ReadXmlGetField(object item, bool keepOrder)
	{
		FieldBase result = null;
		if (item is Microsoft.Office.Project.Server.Library.FilterSchema.Field)
		{
			Microsoft.Office.Project.Server.Library.FilterSchema.Field field = (Microsoft.Office.Project.Server.Library.FilterSchema.Field)item;
			result = new Field(sortOrder: (keepOrder && field.sortOrderSpecified) ? ((SortOrderTypeEnum)Enum.Parse(typeof(SortOrderTypeEnum), field.sortOrder.ToString())) : SortOrderTypeEnum.None, tableName: field.tableName, fieldName: field.fieldName);
		}
		else if (item is Microsoft.Office.Project.Server.Library.FilterSchema.CustomField)
		{
			Microsoft.Office.Project.Server.Library.FilterSchema.CustomField customField = (Microsoft.Office.Project.Server.Library.FilterSchema.CustomField)item;
			PropertyTypeEnum customFieldType = (PropertyTypeEnum)customField.customFieldType;
			result = new CustomField(customField.tableName, new Guid(customField.fieldName), customFieldType);
		}
		return result;
	}

	private IOperator ReadXmlGetFilter(Criteria schemaCriteria)
	{
		return ReadXmlGetFilter(schemaCriteria.Item);
	}

	private IOperator ReadXmlGetFilter(object schemaOperator)
	{
		if (schemaOperator is Microsoft.Office.Project.Server.Library.FilterSchema.LogicalOperator)
		{
			return ReadXmlGetFilter((Microsoft.Office.Project.Server.Library.FilterSchema.LogicalOperator)schemaOperator);
		}
		if (schemaOperator is Microsoft.Office.Project.Server.Library.FilterSchema.FieldOperator)
		{
			return ReadXmlGetFilter((Microsoft.Office.Project.Server.Library.FilterSchema.FieldOperator)schemaOperator);
		}
		return null;
	}

	private IOperator ReadXmlGetFilter(Microsoft.Office.Project.Server.Library.FilterSchema.LogicalOperator schemaLogicalOperator)
	{
		IOperator[] array = new IOperator[schemaLogicalOperator.Items.Length];
		if (schemaLogicalOperator.logicalOperationType == Microsoft.Office.Project.Server.Library.FilterSchema.LogicalOperationType.Nop)
		{
			if (array.Length == 1)
			{
				return ReadXmlGetFilter(schemaLogicalOperator.Items[0]);
			}
			if (array.Length == 0)
			{
				return null;
			}
			throw new InvalidOperationException("Nop operator can have at most one operands.");
		}
		LogicalOperationType logicalOperationType = (LogicalOperationType)schemaLogicalOperator.logicalOperationType;
		for (int i = 0; i < schemaLogicalOperator.Items.Length; i++)
		{
			object obj = schemaLogicalOperator.Items[i];
			if (obj is Microsoft.Office.Project.Server.Library.FilterSchema.LogicalOperator)
			{
				array[i] = ReadXmlGetFilter((Microsoft.Office.Project.Server.Library.FilterSchema.LogicalOperator)obj);
			}
			else if (obj is Microsoft.Office.Project.Server.Library.FilterSchema.FieldOperator)
			{
				array[i] = ReadXmlGetFilter((Microsoft.Office.Project.Server.Library.FilterSchema.FieldOperator)obj);
			}
		}
		return new LogicalOperator(logicalOperationType, array);
	}

	private IOperator ReadXmlGetFilter(Microsoft.Office.Project.Server.Library.FilterSchema.FieldOperator schemaFieldOperator)
	{
		FieldBase fieldBase = ReadXmlGetField(schemaFieldOperator.Item, keepOrder: false);
		FieldOperationType operation = (FieldOperationType)Enum.Parse(typeof(FieldOperationType), schemaFieldOperator.fieldOperationType.ToString());
		object[] array = null;
		if (schemaFieldOperator.Operand == null)
		{
			array = new object[0];
		}
		else
		{
			array = new object[schemaFieldOperator.Operand.Length];
			for (int i = 0; i < schemaFieldOperator.Operand.Length; i++)
			{
				if (schemaFieldOperator.Operand[i] is XmlNode[])
				{
					XmlNode[] array2 = schemaFieldOperator.Operand[i] as XmlNode[];
					if (array2.Length == 0)
					{
						array[i] = string.Empty;
						continue;
					}
					XmlNode xmlNode = array2[array2.Length - 1];
					if (array2.Length == 1 && xmlNode.Name == "LTUID")
					{
						array[i] = string.Empty;
					}
					else
					{
						array[i] = xmlNode.Value;
					}
				}
				else if (schemaFieldOperator.Operand[i].GetType() == typeof(object))
				{
					array[i] = string.Empty;
				}
				else
				{
					array[i] = schemaFieldOperator.Operand[i];
				}
			}
		}
		if (schemaFieldOperator.matchTypeSpecified && fieldBase is CustomField)
		{
			MatchType matchType = (MatchType)schemaFieldOperator.matchType;
			return new FieldOperator(operation, matchType, fieldBase, array);
		}
		return new FieldOperator(operation, MatchType.SingleValue, fieldBase, array);
	}

	public string GetXml()
	{
		Microsoft.Office.Project.Server.Library.FilterSchema.Filter filter = new Microsoft.Office.Project.Server.Library.FilterSchema.Filter();
		List<object> list = new List<object>();
		StringBuilder stringBuilder = null;
		filter.filterTableName = _filterTableName;
		if (_filterViewUID.HasValue)
		{
			filter.filterViewUID = _filterViewUID.Value.ToString("D");
		}
		if (Options != null)
		{
			filter.Options = new Options();
			filter.Options.Skip = Options.Skip.ToString("D");
			filter.Options.Top = Options.Top.ToString("D");
		}
		for (int i = 0; i < _fields.Count; i++)
		{
			list.Add(GetXmlGetFilterField(_fields[i]));
		}
		filter.Criteria = new Criteria();
		filter.Criteria.Item = GetXmlGetFilter(_criteria);
		filter.Fields = new Fields();
		filter.Fields.Items = list.ToArray();
		if (DefaultOrderField != null)
		{
			filter.DefaultOrderField = GetXmlGetFilterField(DefaultOrderField) as Microsoft.Office.Project.Server.Library.FilterSchema.Field;
		}
		stringBuilder = new StringBuilder();
		StringWriter stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
		try
		{
			serializer.Serialize(stringWriter, filter);
			stringWriter.Flush();
		}
		finally
		{
			stringWriter.Close();
		}
		return stringBuilder.ToString();
	}

	private object GetXmlGetFilterField(FieldBase field)
	{
		if (field is Field)
		{
			Microsoft.Office.Project.Server.Library.FilterSchema.Field field2 = new Microsoft.Office.Project.Server.Library.FilterSchema.Field();
			field2.fieldName = field.FieldName;
			field2.tableName = field.TableName;
			if (field.SortOrder != SortOrderTypeEnum.None)
			{
				field2.sortOrderSpecified = true;
				field2.sortOrder = (SortOrderType)Enum.Parse(typeof(SortOrderType), field.SortOrder.ToString());
			}
			else
			{
				field2.sortOrderSpecified = false;
			}
			return field2;
		}
		if (field is CustomField)
		{
			Microsoft.Office.Project.Server.Library.FilterSchema.CustomField customField = new Microsoft.Office.Project.Server.Library.FilterSchema.CustomField();
			CustomField customField2 = (CustomField)field;
			customField.fieldName = customField2.FieldName;
			customField.tableName = customField2.TableName;
			customField.customFieldType = (CustomFieldType)Enum.Parse(typeof(CustomFieldType), Enum.Format(typeof(PropertyTypeEnum), customField2.PropertyType, "G"));
			customField.sortOrderSpecified = false;
			return customField;
		}
		return null;
	}

	private object GetXmlGetFilter(IOperator currentOperator)
	{
		if (currentOperator is LogicalOperator)
		{
			LogicalOperator currentOperator2 = (LogicalOperator)currentOperator;
			return GetXmlGetFilter(currentOperator2);
		}
		if (currentOperator is FieldOperator)
		{
			FieldOperator currentOperator3 = (FieldOperator)currentOperator;
			return GetXmlGetFilter(currentOperator3);
		}
		return null;
	}

	private Microsoft.Office.Project.Server.Library.FilterSchema.LogicalOperator GetXmlGetFilter(LogicalOperator currentOperator)
	{
		Microsoft.Office.Project.Server.Library.FilterSchema.LogicalOperator logicalOperator = new Microsoft.Office.Project.Server.Library.FilterSchema.LogicalOperator();
		logicalOperator.logicalOperationType = (Microsoft.Office.Project.Server.Library.FilterSchema.LogicalOperationType)currentOperator.Operation;
		logicalOperator.Items = new object[currentOperator.Operands.Count];
		for (int i = 0; i < currentOperator.Operands.Count; i++)
		{
			logicalOperator.Items[i] = GetXmlGetFilter(currentOperator.Operands[i]);
		}
		return logicalOperator;
	}

	private Microsoft.Office.Project.Server.Library.FilterSchema.FieldOperator GetXmlGetFilter(FieldOperator currentOperator)
	{
		Microsoft.Office.Project.Server.Library.FilterSchema.FieldOperator fieldOperator = new Microsoft.Office.Project.Server.Library.FilterSchema.FieldOperator();
		if (currentOperator.Field is Field)
		{
			Field field = (Field)currentOperator.Field;
			Microsoft.Office.Project.Server.Library.FilterSchema.Field field2 = new Microsoft.Office.Project.Server.Library.FilterSchema.Field();
			field2.fieldName = field.FieldName;
			field2.sortOrderSpecified = false;
			fieldOperator.matchTypeSpecified = false;
			fieldOperator.Item = field2;
		}
		else if (currentOperator.Field is CustomField)
		{
			CustomField customField = (CustomField)currentOperator.Field;
			Microsoft.Office.Project.Server.Library.FilterSchema.CustomField customField2 = new Microsoft.Office.Project.Server.Library.FilterSchema.CustomField();
			customField2.fieldName = customField.FieldName;
			customField2.customFieldType = (CustomFieldType)customField.PropertyType;
			customField2.sortOrderSpecified = false;
			customField2.tableName = customField.TableName;
			fieldOperator.Item = customField2;
			if (currentOperator.MatchType != MatchType.SingleValue)
			{
				fieldOperator.matchTypeSpecified = true;
				fieldOperator.matchType = (Microsoft.Office.Project.Server.Library.FilterSchema.MatchType)currentOperator.MatchType;
			}
			else
			{
				fieldOperator.matchTypeSpecified = false;
			}
		}
		fieldOperator.fieldOperationType = (Microsoft.Office.Project.Server.Library.FilterSchema.FieldOperationType)currentOperator.Operation;
		fieldOperator.Operand = currentOperator.Operands.ToArray();
		return fieldOperator;
	}
}
