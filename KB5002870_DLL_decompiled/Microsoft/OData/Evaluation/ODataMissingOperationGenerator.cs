using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Microsoft.OData.Edm;
using Microsoft.OData.JsonLight;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.Evaluation;

internal sealed class ODataMissingOperationGenerator
{
	private readonly IODataMetadataContext metadataContext;

	private readonly IODataResourceMetadataContext resourceMetadataContext;

	private List<ODataAction> computedActions;

	private List<ODataFunction> computedFunctions;

	internal ODataMissingOperationGenerator(IODataResourceMetadataContext resourceMetadataContext, IODataMetadataContext metadataContext)
	{
		this.resourceMetadataContext = resourceMetadataContext;
		this.metadataContext = metadataContext;
	}

	internal IEnumerable<ODataAction> GetComputedActions()
	{
		ComputeMissingOperationsToResource();
		return computedActions;
	}

	internal IEnumerable<ODataFunction> GetComputedFunctions()
	{
		ComputeMissingOperationsToResource();
		return computedFunctions;
	}

	private static HashSet<IEdmOperation> GetOperationsInEntry(ODataResource resource, IEdmModel model, Uri metadataDocumentUri)
	{
		HashSet<IEdmOperation> hashSet = new HashSet<IEdmOperation>(EqualityComparer<IEdmOperation>.Default);
		IEnumerable<ODataOperation> enumerable = ODataUtilsInternal.ConcatEnumerables((IEnumerable<ODataOperation>)resource.NonComputedActions, (IEnumerable<ODataOperation>)resource.NonComputedFunctions);
		if (enumerable != null)
		{
			foreach (ODataOperation item in enumerable)
			{
				string propertyName = UriUtils.UriToString(item.Metadata);
				string uriFragmentFromMetadataReferencePropertyName = ODataJsonLightUtils.GetUriFragmentFromMetadataReferencePropertyName(metadataDocumentUri, propertyName);
				IEnumerable<IEdmOperation> enumerable2 = model.ResolveOperations(uriFragmentFromMetadataReferencePropertyName);
				if (enumerable2 == null)
				{
					continue;
				}
				foreach (IEdmOperation item2 in enumerable2)
				{
					hashSet.Add(item2);
				}
			}
		}
		return hashSet;
	}

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "Parameter type is needed to get binding type.")]
	private void ComputeMissingOperationsToResource()
	{
		if (computedActions != null)
		{
			return;
		}
		computedActions = new List<ODataAction>();
		computedFunctions = new List<ODataFunction>();
		HashSet<IEdmOperation> operationsInEntry = GetOperationsInEntry(resourceMetadataContext.Resource, metadataContext.Model, metadataContext.MetadataDocumentUri);
		foreach (IEdmOperation selectedBindableOperation in resourceMetadataContext.SelectedBindableOperations)
		{
			if (!operationsInEntry.Contains(selectedBindableOperation))
			{
				string metadataReferencePropertyName = '#' + ODataJsonLightUtils.GetMetadataReferenceName(metadataContext.Model, selectedBindableOperation);
				bool isAction;
				ODataOperation oDataOperation = ODataJsonLightUtils.CreateODataOperation(metadataContext.MetadataDocumentUri, metadataReferencePropertyName, selectedBindableOperation, out isAction);
				if (selectedBindableOperation.Parameters.Any() && resourceMetadataContext.ActualResourceTypeName != ExtensionMethods.FullName(selectedBindableOperation.Parameters.First().Type))
				{
					oDataOperation.BindingParameterTypeName = ExtensionMethods.FullName(selectedBindableOperation.Parameters.First().Type);
				}
				oDataOperation.SetMetadataBuilder(resourceMetadataContext.Resource.MetadataBuilder, metadataContext.MetadataDocumentUri);
				if (isAction)
				{
					computedActions.Add((ODataAction)oDataOperation);
				}
				else
				{
					computedFunctions.Add((ODataFunction)oDataOperation);
				}
			}
		}
	}
}
