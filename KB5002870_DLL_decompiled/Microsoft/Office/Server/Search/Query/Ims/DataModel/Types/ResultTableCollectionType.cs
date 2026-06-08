using System;
using Microsoft.Ceres.Evaluation.DataModel.Types;

namespace Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;

[Serializable]
public class ResultTableCollectionType : AbstractTypeDescriptor
{
	public override Uri XmlnsUri => AbstractTypeDescriptor.BuiltInXmlNamespace;

	public override string TypeName => "ResultTableCollection";

	public override Type FieldType => typeof(IResultTableCollectionField);

	public override Type UpdateableFieldType => typeof(IUpdateableResultTableCollectionField);

	public override Type ValueType => typeof(ResultTableCollection);

	public override int Compare(IField field1, IField field2)
	{
		return CompareFields((IResultTableCollectionField)field1, (IResultTableCollectionField)field2);
	}

	public static int CompareFields(IResultTableCollectionField field1, IResultTableCollectionField field2)
	{
		if (Fields.IsNull((IField)field1))
		{
			if (Fields.IsNull((IField)field2))
			{
				return 0;
			}
			return -1;
		}
		if (Fields.IsNull((IField)field2))
		{
			return 1;
		}
		return CompareTerms(field1.ResultTableCollectionValue.QueryTerms, field2.ResultTableCollectionValue.QueryTerms);
	}

	private static int CompareTerms(string[] terms1, string[] terms2)
	{
		if (terms1 == null)
		{
			if (terms2 == null)
			{
				return 0;
			}
			return -1;
		}
		if (terms2 == null)
		{
			return 1;
		}
		int num = 0;
		int num2 = 0;
		while (num < terms1.Length)
		{
			string strA = terms1[num];
			if (num2 >= terms2.Length)
			{
				return 1;
			}
			string strB = terms2[num2];
			int num3 = string.CompareOrdinal(strA, strB);
			if (num3 != 0)
			{
				return num3;
			}
			num++;
			num2++;
		}
		if (num2 < terms2.Length)
		{
			return -1;
		}
		return 0;
	}
}
