using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Ceres.ContentEngine.Parsing.Operators;
using Microsoft.Ceres.ContentEngine.Processing;
using Microsoft.Ceres.ContentEngine.Types;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal abstract class AbstractXmlParserProducer : AbstractParserProducer<XmlParserOperator>
{
	private int outputFieldPos;

	private int outputEncodingFieldPos;

	private XmlReaderSettings settings;

	private IRecord emptyHolder;

	protected IDictionary<string, XmlToFieldMappingDescriptor> Mappings { get; private set; }

	protected string MultipleValueDelimiter { get; private set; }

	protected AbstractXmlParserProducer(IEvaluationContext context)
		: base(context)
	{
	}

	protected override void Initialize()
	{
		base.Initialize();
		outputFieldPos = ((CieSingleOutputProducer<XmlParserOperator>)this).OutputImplDescriptor.Type.Position(((RecordProducerBase<XmlParserOperator>)(object)this).Operator.OutputField);
		if ((object)base.InputFieldReader.InputFieldType == (AbstractTypeDescriptor)(object)BuiltInTypes.StringType || (object)base.InputFieldReader.InputFieldType == (AbstractTypeDescriptor)(object)TextualType.Singleton)
		{
			outputEncodingFieldPos = -1;
		}
		else
		{
			outputEncodingFieldPos = ((CieSingleOutputProducer<XmlParserOperator>)this).OutputDescriptor.RecordType.Position(((RecordProducerBase<XmlParserOperator>)(object)this).Operator.EncodingField);
			base.InputFieldReader.SetEncodingField(((RecordProducerBase<XmlParserOperator>)(object)this).Operator.EncodingField);
		}
		Mappings = new Dictionary<string, XmlToFieldMappingDescriptor>();
		foreach (XmlToFieldMapping mapping in ((RecordProducerBase<XmlParserOperator>)(object)this).Operator.Mappings)
		{
			if (string.IsNullOrEmpty(mapping.XmlEntityExpression))
			{
				mapping.XmlEntityExpression = mapping.FieldName;
			}
			Mappings[mapping.XmlEntityExpression] = new XmlToFieldMappingDescriptor(mapping, ((CieSingleOutputProducer<XmlParserOperator>)this).OutputDescriptor.RecordType.Position(mapping.FieldName));
		}
		settings = new XmlReaderSettings
		{
			CloseInput = true,
			ConformanceLevel = ConformanceLevel.Auto,
			DtdProcessing = DtdProcessing.Prohibit,
			IgnoreComments = true,
			IgnoreProcessingInstructions = true,
			IgnoreWhitespace = false,
			XmlResolver = null
		};
		emptyHolder = (IRecord)(object)RecordImplDescriptors.StandardImplementation(((CieSingleOutputProducer<XmlParserOperator>)this).OutputDescriptor.RecordType).CreateUpdatableRecord();
		MultipleValueDelimiter = ((RecordProducerBase<XmlParserOperator>)(object)this).Operator.MultipleValueDelimiter;
	}

	protected override IEnumerator<IRecord> ProcessInputRecord(IRecord inputRecord)
	{
		using XmlReader reader = XmlReader.Create(base.InputFieldReader.GetReader(inputRecord), settings);
		foreach (XElement doc in Parse(reader, ((RecordProducerBase<XmlParserOperator>)(object)this).Operator.IgnoreNamespaces, ((RecordProducerBase<XmlParserOperator>)(object)this).Operator.RecordRootPath))
		{
			IUpdateableRecord holder = (IUpdateableRecord)((RecordProducerBase<XmlParserOperator>)(object)this).OutputProperties.Holder;
			foreach (XmlToFieldMappingDescriptor value in Mappings.Values)
			{
				holder[value.Position].UpdateFrom(((IFieldTuple)emptyHolder)[value.Position]);
			}
			if (outputFieldPos >= 0)
			{
				((IUpdateableXmlField)holder[outputFieldPos]).XmlValue = doc;
			}
			MapElements(inputRecord, holder, doc);
			if (outputEncodingFieldPos >= 0 && base.InputFieldReader.EncodingName != null)
			{
				holder[outputEncodingFieldPos].Value = base.InputFieldReader.EncodingName;
			}
			yield return (IRecord)(object)holder;
		}
	}

	private static IEnumerable<XElement> Parse(XmlReader reader, bool ignoreNamespace, string recordRootPath)
	{
		string currentPath = string.Empty;
		bool match = false;
		while (match || reader.Read())
		{
			match = false;
			switch (reader.NodeType)
			{
			case XmlNodeType.EndElement:
				currentPath = currentPath.Remove(currentPath.Length - reader.LocalName.Length - 1);
				break;
			case XmlNodeType.Element:
			{
				string elementName = (ignoreNamespace ? reader.LocalName : reader.Name);
				currentPath = ((currentPath.Length == 1) ? ('/' + elementName) : (currentPath + '/' + elementName));
				if (currentPath.Equals(recordRootPath) || recordRootPath.Equals("/"))
				{
					string name = elementName;
					XElement element = (XElement)XNode.ReadFrom(reader);
					match = true;
					currentPath = currentPath.Remove(currentPath.Length - name.Length - 1);
					yield return element;
				}
				else if (reader.IsEmptyElement)
				{
					currentPath = currentPath.Remove(currentPath.Length - reader.LocalName.Length - 1);
				}
				break;
			}
			}
		}
	}

	protected abstract void MapElements(IRecord inputRecord, IUpdateableRecord record, XElement recordRoot);

	protected void UpdateMappedField(IUpdateableRecord record, XmlToFieldMappingDescriptor mappingDescriptor, object value)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			mappingDescriptor.TypeDelegate(record[mappingDescriptor.Position], value, ((OperatorBase)(object)((RecordProducerBase<XmlParserOperator>)(object)this).Operator).Label, ((AbstractParserOperator<XmlParserOperator>)(object)((RecordProducerBase<XmlParserOperator>)(object)this).Operator).Annotate, mappingDescriptor, MultipleValueDelimiter);
		}
		catch (ArgumentException ex)
		{
			throw new EvaluationException((Exception)ex);
		}
		catch (FormatException ex2)
		{
			throw new EvaluationException((Exception)ex2);
		}
	}
}
