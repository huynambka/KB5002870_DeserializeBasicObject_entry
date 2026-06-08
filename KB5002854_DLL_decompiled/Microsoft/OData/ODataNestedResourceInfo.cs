using System;
using System.Diagnostics;
using Microsoft.OData.Evaluation;

namespace Microsoft.OData;

[DebuggerDisplay("{Name}")]
public sealed class ODataNestedResourceInfo : ODataItem
{
	private ODataResourceMetadataBuilder metadataBuilder;

	private Uri url;

	private bool hasNavigationLink;

	private Uri associationLinkUrl;

	private bool hasAssociationUrl;

	public bool? IsCollection { get; set; }

	public string Name { get; set; }

	public Uri Url
	{
		get
		{
			if (metadataBuilder != null && !IsComplex)
			{
				url = metadataBuilder.GetNavigationLinkUri(Name, url, hasNavigationLink);
				hasNavigationLink = true;
			}
			return url;
		}
		set
		{
			url = value;
			hasNavigationLink = true;
		}
	}

	public Uri AssociationLinkUrl
	{
		get
		{
			if (metadataBuilder != null && !IsComplex)
			{
				associationLinkUrl = metadataBuilder.GetAssociationLinkUri(Name, associationLinkUrl, hasAssociationUrl);
				hasAssociationUrl = true;
			}
			return associationLinkUrl;
		}
		set
		{
			associationLinkUrl = value;
			hasAssociationUrl = true;
		}
	}

	internal Uri ContextUrl { get; set; }

	internal ODataResourceMetadataBuilder MetadataBuilder
	{
		get
		{
			return metadataBuilder;
		}
		set
		{
			metadataBuilder = value;
		}
	}

	internal ODataNestedResourceInfoSerializationInfo SerializationInfo { get; set; }

	internal bool IsComplex { get; set; }
}
