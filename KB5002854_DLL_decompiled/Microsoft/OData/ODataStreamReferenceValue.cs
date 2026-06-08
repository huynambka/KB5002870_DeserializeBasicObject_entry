using System;
using Microsoft.OData.Evaluation;

namespace Microsoft.OData;

public sealed class ODataStreamReferenceValue : ODataValue
{
	private ODataResourceMetadataBuilder metadataBuilder;

	private string edmPropertyName;

	private Uri editLink;

	private Uri computedEditLink;

	private Uri readLink;

	private Uri computedReadLink;

	public Uri EditLink
	{
		get
		{
			Uri uri;
			if (!HasNonComputedEditLink)
			{
				uri = computedEditLink;
				if ((object)uri == null)
				{
					if (metadataBuilder != null)
					{
						return computedEditLink = metadataBuilder.GetStreamEditLink(edmPropertyName);
					}
					return null;
				}
			}
			else
			{
				uri = editLink;
			}
			return uri;
		}
		set
		{
			editLink = value;
			HasNonComputedEditLink = true;
		}
	}

	public Uri ReadLink
	{
		get
		{
			Uri uri;
			if (!HasNonComputedReadLink)
			{
				uri = computedReadLink;
				if ((object)uri == null)
				{
					if (metadataBuilder != null)
					{
						return computedReadLink = metadataBuilder.GetStreamReadLink(edmPropertyName);
					}
					return null;
				}
			}
			else
			{
				uri = readLink;
			}
			return uri;
		}
		set
		{
			readLink = value;
			HasNonComputedReadLink = true;
		}
	}

	public string ContentType { get; set; }

	public string ETag { get; set; }

	internal bool HasNonComputedEditLink { get; private set; }

	internal bool HasNonComputedReadLink { get; private set; }

	internal void SetMetadataBuilder(ODataResourceMetadataBuilder builder, string propertyName)
	{
		metadataBuilder = builder;
		edmPropertyName = propertyName;
		computedEditLink = null;
		computedReadLink = null;
	}

	internal ODataResourceMetadataBuilder GetMetadataBuilder()
	{
		return metadataBuilder;
	}
}
