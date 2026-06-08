using System;
using Microsoft.OData.Evaluation;
using Microsoft.OData.JsonLight;

namespace Microsoft.OData;

public abstract class ODataOperation : ODataAnnotatable
{
	private ODataResourceMetadataBuilder metadataBuilder;

	private string title;

	private bool hasNonComputedTitle;

	private string computedTitle;

	private Uri target;

	private bool hasNonComputedTarget;

	private Uri computedTarget;

	private string operationFullName;

	private string parameterNames;

	public Uri Metadata { get; set; }

	public string Title
	{
		get
		{
			string text;
			if (!hasNonComputedTitle)
			{
				text = computedTitle;
				if (text == null)
				{
					if (metadataBuilder != null)
					{
						return computedTitle = metadataBuilder.GetOperationTitle(operationFullName);
					}
					return null;
				}
			}
			else
			{
				text = title;
			}
			return text;
		}
		set
		{
			title = value;
			hasNonComputedTitle = true;
		}
	}

	public Uri Target
	{
		get
		{
			Uri uri;
			if (!hasNonComputedTarget)
			{
				uri = computedTarget;
				if ((object)uri == null)
				{
					if (metadataBuilder != null)
					{
						return computedTarget = metadataBuilder.GetOperationTargetUri(operationFullName, BindingParameterTypeName, parameterNames);
					}
					return null;
				}
			}
			else
			{
				uri = target;
			}
			return uri;
		}
		set
		{
			target = value;
			hasNonComputedTarget = true;
		}
	}

	internal string BindingParameterTypeName { get; set; }

	internal void SetMetadataBuilder(ODataResourceMetadataBuilder builder, Uri metadataDocumentUri)
	{
		ODataJsonLightValidationUtils.ValidateOperation(metadataDocumentUri, this);
		metadataBuilder = builder;
		operationFullName = ODataJsonLightUtils.GetFullyQualifiedOperationName(metadataDocumentUri, UriUtils.UriToString(Metadata), out parameterNames);
		computedTitle = null;
		computedTarget = null;
	}

	internal ODataResourceMetadataBuilder GetMetadataBuilder()
	{
		return metadataBuilder;
	}
}
