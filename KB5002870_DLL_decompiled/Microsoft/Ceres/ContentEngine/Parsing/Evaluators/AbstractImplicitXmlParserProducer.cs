using System.Globalization;
using System.Xml.Linq;
using Microsoft.Ceres.ContentEngine.Parsing.Operators;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal abstract class AbstractImplicitXmlParserProducer : AbstractXmlParserProducer
{
	protected AbstractImplicitXmlParserProducer(IEvaluationContext context)
		: base(context)
	{
	}

	protected override void MapElements(IRecord inputRecord, IUpdateableRecord record, XElement recordRoot)
	{
		ResetBucketField(inputRecord);
		if (recordRoot != null)
		{
			Map(record, recordRoot);
		}
	}

	protected abstract void Map(IUpdateableRecord record, XElement recordRoot);

	protected void DoAttributes(XElement element, IUpdateableRecord resultRecord)
	{
		foreach (XAttribute item in element.Attributes())
		{
			MapAttributeToField("@" + item.Name.LocalName, item, resultRecord);
		}
	}

	private void MapAttributeToField(string keyName, XAttribute attribute, IUpdateableRecord record)
	{
		if (base.Mappings.ContainsKey(keyName))
		{
			UpdateMappedField(record, base.Mappings[keyName], attribute.Value);
		}
		else if (((RecordProducerBase<XmlParserOperator>)(object)this).Operator.UnmappedElementsToBucket)
		{
			base.PropertiesField.AddField(keyName, (IField)(object)StandardFields.GetStandardStringField(attribute.Value), (ITypeDescriptor)(object)BuiltInTypes.StringType);
		}
	}

	protected void MapElementToField(string keyName, XElement element, IUpdateableRecord record)
	{
		if (base.Mappings.ContainsKey(keyName))
		{
			UpdateMappedField(record, base.Mappings[keyName], element);
		}
		else if (((RecordProducerBase<XmlParserOperator>)(object)this).Operator.UnmappedElementsToBucket)
		{
			IField val = ((IBucketField)base.PropertiesField)[keyName];
			if (val == null)
			{
				base.PropertiesField.AddField(keyName, (IField)(object)StandardFields.GetStandardStringField(element.Value), (ITypeDescriptor)(object)BuiltInTypes.StringType);
				return;
			}
			string text = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3] { val.Value, base.MultipleValueDelimiter, element.Value });
			base.PropertiesField.SetField(keyName, (IField)(object)StandardFields.GetStandardStringField(text), (ITypeDescriptor)(object)BuiltInTypes.StringType);
		}
	}
}
