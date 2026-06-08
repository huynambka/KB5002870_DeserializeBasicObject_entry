using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Office.Server.Search.Administration.ContentProcessing;

namespace Microsoft.Office.Server.Search.ContentProcessing.Evaluators.ContentEnrichment;

internal class Trigger
{
	private Predicate<IRecord> trigger;

	private readonly IRecordTypeDescriptor recordTypeDescriptor;

	private readonly int propertiesBucketIndex;

	private readonly string expression;

	private readonly Dictionary<string, ITypeDescriptor> managedPropertiesInBucket;

	internal bool IsParsed => trigger != null;

	internal Trigger(string expression, IRecordTypeDescriptor descriptor, string propertiesBucket, Dictionary<string, ITypeDescriptor> propertiesInBucket)
	{
		this.expression = expression;
		recordTypeDescriptor = descriptor;
		propertiesBucketIndex = descriptor.Position(propertiesBucket);
		managedPropertiesInBucket = propertiesInBucket;
	}

	internal bool ParseTrigger(IEvaluationContext context)
	{
		try
		{
			trigger = EvaluatorFunctionBinder.BindPredicate(expression, recordTypeDescriptor, context, ContentEnrichmentConfiguration.AllowedFunctions, managedPropertiesInBucket, propertiesBucketIndex);
		}
		catch (Exception)
		{
			return false;
		}
		return true;
	}

	internal bool Execute(IRecord record)
	{
		if (trigger != null)
		{
			return trigger(record);
		}
		return false;
	}
}
