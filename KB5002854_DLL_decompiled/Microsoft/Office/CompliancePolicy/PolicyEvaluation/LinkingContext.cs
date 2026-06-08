namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class LinkingContext
{
	private ProcessorTable ProcessorTable { get; set; }

	private ProcessorFactory ProcessorFactory { get; set; }

	internal LinkingContext(ProcessorTable processorTable, ProcessorFactory processorFactory)
	{
		ArgumentValidator.ThrowIfNull("processorTable", processorTable);
		ProcessorTable = processorTable;
		ProcessorFactory = processorFactory;
	}

	public FunctionalProcessor GetFunctionalProcessor(string id)
	{
		FunctionalProcessor processor = null;
		if (!TryGetFunctionalProcessor(id, out processor))
		{
			throw new UnsupportedProcessorException($"Could not find '{id}' functional processor");
		}
		return processor;
	}

	public TextScanProcessor GetTextScanProcessor(string id)
	{
		TextScanProcessor processor = null;
		if (!TryGetTextScanProcessor(id, out processor))
		{
			throw new UnsupportedProcessorException($"Could not find '{id}' text scan processor");
		}
		return processor;
	}

	public TextFeatureExtractor GetTextExtractor(string id)
	{
		TextFeatureExtractor extractor = null;
		if (!TryGetTextExtractor(id, out extractor))
		{
			throw new UnsupportedExtractorException($"Could not find '{id}' text extractor");
		}
		return extractor;
	}

	public NumericFeatureExtractor GetNumericExtractor(string id)
	{
		NumericFeatureExtractor extractor = null;
		if (!TryGetNumericExtractor(id, out extractor))
		{
			throw new UnsupportedExtractorException($"Could not find '{id}' numeric extractor");
		}
		return extractor;
	}

	public bool TryGetFunctionalProcessor(string id, out FunctionalProcessor processor)
	{
		if ((ProcessorFactory == null || !ProcessorFactory.TryGetFunctionalProcessor(id, out processor)) && !ProcessorTable.BuiltInFunctionalProcessors.TryGetValue(id, out processor))
		{
			return ProcessorTable.FunctionalProcessors.TryGetValue(id, out processor);
		}
		return true;
	}

	public bool TryGetTextScanProcessor(string id, out TextScanProcessor processor)
	{
		if (ProcessorFactory == null || !ProcessorFactory.TryGetTextScanProcessor(id, out processor))
		{
			return ProcessorTable.TextScanProcessors.TryGetValue(id, out processor);
		}
		return true;
	}

	public bool TryGetTextExtractor(string id, out TextFeatureExtractor extractor)
	{
		if ((ProcessorFactory == null || !ProcessorFactory.TryGetTextExtractor(id, out extractor)) && !ProcessorTable.BuiltInTextExtractors.TryGetValue(id, out extractor))
		{
			return ProcessorTable.TextExtractors.TryGetValue(id, out extractor);
		}
		return true;
	}

	public bool TryGetNumericExtractor(string id, out NumericFeatureExtractor extractor)
	{
		if ((ProcessorFactory == null || !ProcessorFactory.TryGetNumericExtractor(id, out extractor)) && !ProcessorTable.BuiltInNumericExtractors.TryGetValue(id, out extractor))
		{
			return ProcessorTable.NumericExtractors.TryGetValue(id, out extractor);
		}
		return true;
	}
}
