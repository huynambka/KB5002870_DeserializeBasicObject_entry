using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.BuiltInFields;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.Json;

internal class BucketFieldBuilder
{
	private static readonly ListDescriptor<string> StringListType;

	private static readonly ListDescriptor<bool?> BoolListType;

	private static readonly ListDescriptor<int?> IntListType;

	private static readonly ListDescriptor<byte[]> BlobListType;

	private static readonly ListDescriptor<DateTime?> DateTimeListType;

	private static readonly ListDescriptor<double?> DoubleListType;

	private static readonly ListDescriptor<long?> LongListType;

	private static readonly ListDescriptor<Guid?> GuidListType;

	static BucketFieldBuilder()
	{
		StringListType = StandardFields.ListDescriptor<string>((ITypeDescriptor)(object)BuiltInTypes.StringType);
		BoolListType = StandardFields.ListDescriptor<bool?>((ITypeDescriptor)(object)BuiltInTypes.BooleanType);
		IntListType = StandardFields.ListDescriptor<int?>((ITypeDescriptor)(object)BuiltInTypes.Int32Type);
		BlobListType = StandardFields.ListDescriptor<byte[]>((ITypeDescriptor)(object)BuiltInTypes.BlobType);
		DateTimeListType = StandardFields.ListDescriptor<DateTime?>((ITypeDescriptor)(object)BuiltInTypes.DateTimeType);
		DoubleListType = StandardFields.ListDescriptor<double?>((ITypeDescriptor)(object)BuiltInTypes.DoubleType);
		LongListType = StandardFields.ListDescriptor<long?>((ITypeDescriptor)(object)BuiltInTypes.Int64Type);
		GuidListType = StandardFields.ListDescriptor<Guid?>((ITypeDescriptor)(object)BuiltInTypes.GuidType);
	}

	public void Build(IUpdateableBucketField bucketField, IEnumerable<KeyValuePair<string, object>> properties, string prefix = "")
	{
		if (properties == null)
		{
			return;
		}
		foreach (KeyValuePair<string, object> property in properties)
		{
			try
			{
				Type type = null;
				if (property.Value != null)
				{
					type = property.Value.GetType();
				}
				string key = property.Key;
				if (type == typeof(string))
				{
					AddPropertyToBucket(bucketField, key, (IField)(object)StandardFields.GetStandardStringField((string)property.Value), (ITypeDescriptor)(object)BuiltInTypes.StringType, prefix);
				}
				else if (type == typeof(DateTime))
				{
					AddPropertyToBucket(bucketField, key, (IField)(object)StandardFields.GetStandardDateTimeField((DateTime?)(DateTime)property.Value), (ITypeDescriptor)(object)BuiltInTypes.DateTimeType, prefix);
				}
				else if (type == typeof(long))
				{
					AddPropertyToBucket(bucketField, key, (IField)(object)StandardFields.GetStandardInt64Field((long?)(long)property.Value), (ITypeDescriptor)(object)BuiltInTypes.Int64Type, prefix);
				}
				else if (type == typeof(int))
				{
					AddPropertyToBucket(bucketField, key, (IField)(object)StandardFields.GetStandardInt32Field((int?)(int)property.Value), (ITypeDescriptor)(object)BuiltInTypes.Int32Type, prefix);
				}
				else if (type == typeof(bool))
				{
					AddPropertyToBucket(bucketField, key, (IField)(object)StandardFields.GetStandardBooleanField((bool?)(bool)property.Value), (ITypeDescriptor)(object)BuiltInTypes.BooleanType, prefix);
				}
				else if (type == typeof(Guid))
				{
					AddPropertyToBucket(bucketField, key, (IField)(object)StandardFields.GetStandardGuidField((Guid?)(Guid)property.Value), (ITypeDescriptor)(object)BuiltInTypes.GuidType, prefix);
				}
				else if (type == typeof(double))
				{
					AddPropertyToBucket(bucketField, key, (IField)(object)StandardFields.GetStandardDoubleField((double?)(double)property.Value), (ITypeDescriptor)(object)BuiltInTypes.DoubleType, prefix);
				}
				else if (type == typeof(float))
				{
					AddPropertyToBucket(bucketField, key, (IField)(object)StandardFields.GetStandardDoubleField((double?)Convert.ToDouble((float)property.Value)), (ITypeDescriptor)(object)BuiltInTypes.DoubleType, prefix);
				}
				else if (type == typeof(short))
				{
					AddPropertyToBucket(bucketField, key, (IField)(object)StandardFields.GetStandardInt32Field((int?)(int)property.Value), (ITypeDescriptor)(object)BuiltInTypes.Int32Type, prefix);
				}
				else if (type == typeof(byte[]))
				{
					AddPropertyToBucket(bucketField, key, (IField)(object)StandardFields.GetStandardBlobField((byte[])property.Value), (ITypeDescriptor)(object)BuiltInTypes.BlobType, prefix);
				}
				else
				{
					if (!(property.Value is IList))
					{
						continue;
					}
					IList list = property.Value as IList;
					if (list.Count == 0)
					{
						continue;
					}
					if (list[0] is string)
					{
						IUpdateableListField<string> val = (IUpdateableListField<string>)(object)((FieldImplDescriptorBase<ListType>)(object)StringListType).CreateField();
						foreach (string item in list)
						{
							val.Add(item);
						}
						AddPropertyToBucket(bucketField, key, (IField)(object)val, ((FieldImplDescriptorBase<ListType>)(object)StringListType).Type, prefix);
					}
					else if (list[0] is short)
					{
						IUpdateableListField<int?> val2 = (IUpdateableListField<int?>)(object)((FieldImplDescriptorBase<ListType>)(object)IntListType).CreateField();
						foreach (int item2 in list)
						{
							val2.Add((int?)item2);
						}
						AddPropertyToBucket(bucketField, key, (IField)(object)val2, ((FieldImplDescriptorBase<ListType>)(object)IntListType).Type, prefix);
					}
					else if (list[0] is long)
					{
						IUpdateableListField<long?> val3 = (IUpdateableListField<long?>)(object)((FieldImplDescriptorBase<ListType>)(object)LongListType).CreateField();
						foreach (long item3 in list)
						{
							val3.Add((long?)item3);
						}
						AddPropertyToBucket(bucketField, key, (IField)(object)val3, ((FieldImplDescriptorBase<ListType>)(object)LongListType).Type, prefix);
					}
					else if (list[0] is int)
					{
						IUpdateableListField<int?> val4 = (IUpdateableListField<int?>)(object)((FieldImplDescriptorBase<ListType>)(object)IntListType).CreateField();
						foreach (int item4 in list)
						{
							val4.Add((int?)item4);
						}
						AddPropertyToBucket(bucketField, key, (IField)(object)val4, ((FieldImplDescriptorBase<ListType>)(object)IntListType).Type, prefix);
					}
					else if (list[0] is float)
					{
						IUpdateableListField<double?> val5 = (IUpdateableListField<double?>)(object)((FieldImplDescriptorBase<ListType>)(object)DoubleListType).CreateField();
						foreach (float item5 in list)
						{
							val5.Add((double?)Convert.ToDouble(item5));
						}
						AddPropertyToBucket(bucketField, key, (IField)(object)val5, ((FieldImplDescriptorBase<ListType>)(object)DoubleListType).Type, prefix);
					}
					else if (list[0] is double)
					{
						IUpdateableListField<double?> val6 = (IUpdateableListField<double?>)(object)((FieldImplDescriptorBase<ListType>)(object)DoubleListType).CreateField();
						foreach (double item6 in list)
						{
							val6.Add((double?)item6);
						}
						AddPropertyToBucket(bucketField, key, (IField)(object)val6, ((FieldImplDescriptorBase<ListType>)(object)DoubleListType).Type, prefix);
					}
					else if (list[0] is bool)
					{
						IUpdateableListField<bool?> val7 = (IUpdateableListField<bool?>)(object)((FieldImplDescriptorBase<ListType>)(object)BoolListType).CreateField();
						foreach (bool item7 in list)
						{
							val7.Add((bool?)item7);
						}
						AddPropertyToBucket(bucketField, key, (IField)(object)val7, ((FieldImplDescriptorBase<ListType>)(object)BoolListType).Type, prefix);
					}
					else if (list[0] is DateTime)
					{
						IUpdateableListField<DateTime?> val8 = (IUpdateableListField<DateTime?>)(object)((FieldImplDescriptorBase<ListType>)(object)DateTimeListType).CreateField();
						foreach (DateTime item8 in list)
						{
							val8.Add((DateTime?)item8);
						}
						AddPropertyToBucket(bucketField, key, (IField)(object)val8, ((FieldImplDescriptorBase<ListType>)(object)DateTimeListType).Type, prefix);
					}
					else if (list[0] is Guid)
					{
						IUpdateableListField<Guid?> val9 = (IUpdateableListField<Guid?>)(object)((FieldImplDescriptorBase<ListType>)(object)GuidListType).CreateField();
						foreach (Guid item9 in list)
						{
							val9.Add((Guid?)item9);
						}
						AddPropertyToBucket(bucketField, key, (IField)(object)val9, ((FieldImplDescriptorBase<ListType>)(object)GuidListType).Type, prefix);
					}
					else
					{
						if (!(list[0] is byte[]))
						{
							continue;
						}
						IUpdateableListField<byte[]> val10 = (IUpdateableListField<byte[]>)(object)((FieldImplDescriptorBase<ListType>)(object)BlobListType).CreateField();
						foreach (byte[] item10 in list)
						{
							val10.Add(item10);
						}
						AddPropertyToBucket(bucketField, key, (IField)(object)val10, ((FieldImplDescriptorBase<ListType>)(object)BlobListType).Type, prefix);
					}
					continue;
				}
			}
			catch (InvalidCastException)
			{
			}
		}
	}

	private void AddPropertyToBucket(IUpdateableBucketField bucketField, string propertyName, IField propertyValue, ITypeDescriptor propertyType, string prefix)
	{
		if (bucketField != null)
		{
			string text = (string.IsNullOrEmpty(prefix) ? propertyName : (prefix + propertyName));
			IField val = ((IBucketField)bucketField)[text];
			if (val == null)
			{
				bucketField.AddField(text, propertyValue, propertyType);
			}
		}
	}
}
