using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class ProcessorTable
{
	private const int DictionaryInitialSize = 64;

	public static ReadOnlyDictionary<string, TextFeatureExtractor> BuiltInTextExtractors { get; private set; }

	public static ReadOnlyDictionary<string, NumericFeatureExtractor> BuiltInNumericExtractors { get; private set; }

	public static ReadOnlyDictionary<string, FunctionalProcessor> BuiltInFunctionalProcessors { get; private set; }

	public Dictionary<string, TextFeatureExtractor> TextExtractors { get; private set; }

	public Dictionary<string, NumericFeatureExtractor> NumericExtractors { get; private set; }

	public Dictionary<string, FunctionalProcessor> FunctionalProcessors { get; private set; }

	public Dictionary<string, TextScanProcessor> TextScanProcessors { get; private set; }

	static ProcessorTable()
	{
		BuiltInTextExtractors = new ReadOnlyDictionary<string, TextFeatureExtractor>(new Dictionary<string, TextFeatureExtractor>
		{
			{
				"Item.Extension",
				BuiltInTextFeatureExtractor.Create((PolicyEvaluationContext pc) => pc.SourceItem.Extension)
			},
			{
				"Item.DisplayName",
				BuiltInTextFeatureExtractor.Create((PolicyEvaluationContext pc) => pc.SourceItem.DisplayName)
			},
			{
				"Item.Creator",
				BuiltInTextFeatureExtractor.Create((PolicyEvaluationContext pc) => pc.SourceItem.Creator)
			},
			{
				"Item.LastModifier",
				BuiltInTextFeatureExtractor.Create((PolicyEvaluationContext pc) => pc.SourceItem.LastModifier)
			}
		});
		BuiltInNumericExtractors = new ReadOnlyDictionary<string, NumericFeatureExtractor>(new Dictionary<string, NumericFeatureExtractor>
		{
			{
				"Item.CreationAgeInDays",
				BuiltInNumericFeatureExtractor.Create((PolicyEvaluationContext pc) => (long)(DateTime.UtcNow - pc.SourceItem.WhenCreatedUtc).TotalDays)
			},
			{
				"Item.WhenCreated",
				BuiltInNumericFeatureExtractor.Create((PolicyEvaluationContext pc) => pc.SourceItem.WhenCreatedUtc.Ticks)
			},
			{
				"Item.WhenModified",
				BuiltInNumericFeatureExtractor.Create((PolicyEvaluationContext pc) => pc.SourceItem.WhenLastModifiedUtc.Ticks)
			},
			{
				"Item.ExpiryTime",
				BuiltInNumericFeatureExtractor.Create((PolicyEvaluationContext pc) => pc.SourceItem.ExpiryTime.Ticks)
			},
			{
				"Item.AccessScope",
				BuiltInNumericFeatureExtractor.Create((PolicyEvaluationContext pc) => (long)pc.SourceItem.AccessScope)
			}
		});
		BuiltInFunctionalProcessors = new ReadOnlyDictionary<string, FunctionalProcessor>(new Dictionary<string, FunctionalProcessor>
		{
			{
				"Item.ContentTypeIsNotSupported",
				BuiltInFunctionalProcessor.Create((PolicyEvaluationContext pc) => pc.SourceItem.ContentTypeIsNotSupported)
			},
			{
				"Item.ProcessingLimitExceeded",
				BuiltInFunctionalProcessor.Create((PolicyEvaluationContext pc) => pc.SourceItem.ProcessingLimitExceeded)
			}
		});
	}

	public ProcessorTable()
	{
		TextExtractors = new Dictionary<string, TextFeatureExtractor>(64);
		NumericExtractors = new Dictionary<string, NumericFeatureExtractor>(64);
		FunctionalProcessors = new Dictionary<string, FunctionalProcessor>(64);
		TextScanProcessors = new Dictionary<string, TextScanProcessor>(64);
	}

	public void AddExtractor(TextFeatureExtractor extractor)
	{
		TextExtractors[extractor.Id] = extractor;
	}

	public void AddExtractor(IEnumerable<TextFeatureExtractor> extractors)
	{
		foreach (TextFeatureExtractor extractor in extractors)
		{
			AddExtractor(extractor);
		}
	}

	public void AddExtractor(NumericFeatureExtractor extractor)
	{
		NumericExtractors[extractor.Id] = extractor;
	}

	public void AddExtractor(IEnumerable<NumericFeatureExtractor> extractors)
	{
		foreach (NumericFeatureExtractor extractor in extractors)
		{
			AddExtractor(extractor);
		}
	}

	public void AddProcessor(FunctionalProcessor processor)
	{
		FunctionalProcessors[processor.Id] = processor;
	}

	public void AddProcessor(IEnumerable<FunctionalProcessor> processors)
	{
		foreach (FunctionalProcessor processor in processors)
		{
			AddProcessor(processor);
		}
	}

	public void AddProcessor(TextScanProcessor processor)
	{
		TextScanProcessors[processor.Id] = processor;
	}

	public void AddProcessor(IEnumerable<TextScanProcessor> processors)
	{
		foreach (TextScanProcessor processor in processors)
		{
			AddProcessor(processor);
		}
	}
}
