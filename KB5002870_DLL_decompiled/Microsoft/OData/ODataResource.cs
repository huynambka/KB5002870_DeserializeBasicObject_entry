using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using Microsoft.OData.Evaluation;

namespace Microsoft.OData;

[DebuggerDisplay("Id: {Id} TypeName: {TypeName}")]
public sealed class ODataResource : ODataItem
{
	private ODataResourceMetadataBuilder metadataBuilder;

	private string etag;

	private bool hasNonComputedETag;

	private Uri id;

	private bool hasNonComputedId;

	private Uri editLink;

	private bool hasNonComputedEditLink;

	private Uri readLink;

	private bool hasNonComputedReadLink;

	private ODataStreamReferenceValue mediaResource;

	private IEnumerable<ODataProperty> properties;

	private List<ODataAction> actions = new List<ODataAction>();

	private List<ODataFunction> functions = new List<ODataFunction>();

	private ODataResourceSerializationInfo serializationInfo;

	public string ETag
	{
		get
		{
			return MetadataBuilder.GetETag();
		}
		set
		{
			etag = value;
			hasNonComputedETag = true;
		}
	}

	public Uri Id
	{
		get
		{
			return MetadataBuilder.GetId();
		}
		set
		{
			id = value;
			hasNonComputedId = true;
		}
	}

	public Uri EditLink
	{
		get
		{
			return MetadataBuilder.GetEditLink();
		}
		set
		{
			editLink = value;
			hasNonComputedEditLink = true;
		}
	}

	public bool IsTransient { get; set; }

	public Uri ReadLink
	{
		get
		{
			return MetadataBuilder.GetReadLink();
		}
		set
		{
			readLink = value;
			hasNonComputedReadLink = true;
		}
	}

	public ODataStreamReferenceValue MediaResource
	{
		get
		{
			return MetadataBuilder.GetMediaResource();
		}
		set
		{
			mediaResource = value;
		}
	}

	public IEnumerable<ODataAction> Actions => MetadataBuilder.GetActions();

	public IEnumerable<ODataFunction> Functions => MetadataBuilder.GetFunctions();

	public IEnumerable<ODataProperty> Properties
	{
		get
		{
			return MetadataBuilder.GetProperties(properties);
		}
		set
		{
			properties = value;
		}
	}

	public string TypeName { get; set; }

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "We want to allow the same instance annotation collection instance to be shared across ODataLib OM instances.")]
	public ICollection<ODataInstanceAnnotation> InstanceAnnotations
	{
		get
		{
			return GetInstanceAnnotations();
		}
		set
		{
			SetInstanceAnnotations(value);
		}
	}

	internal ODataResourceMetadataBuilder MetadataBuilder
	{
		get
		{
			if (metadataBuilder == null)
			{
				metadataBuilder = new NoOpResourceMetadataBuilder(this);
			}
			return metadataBuilder;
		}
		set
		{
			metadataBuilder = value;
		}
	}

	internal Uri NonComputedId => id;

	internal bool HasNonComputedId => hasNonComputedId;

	internal Uri NonComputedEditLink => editLink;

	internal bool HasNonComputedEditLink => hasNonComputedEditLink;

	internal Uri NonComputedReadLink => readLink;

	internal bool HasNonComputedReadLink => hasNonComputedReadLink;

	internal string NonComputedETag => etag;

	internal bool HasNonComputedETag => hasNonComputedETag;

	internal ODataStreamReferenceValue NonComputedMediaResource => mediaResource;

	internal IEnumerable<ODataProperty> NonComputedProperties => properties;

	internal IEnumerable<ODataAction> NonComputedActions
	{
		get
		{
			if (actions != null)
			{
				return new ReadOnlyEnumerable<ODataAction>(actions);
			}
			return null;
		}
	}

	internal IEnumerable<ODataFunction> NonComputedFunctions
	{
		get
		{
			if (functions != null)
			{
				return new ReadOnlyEnumerable<ODataFunction>(functions);
			}
			return null;
		}
	}

	internal ODataResourceSerializationInfo SerializationInfo
	{
		get
		{
			return serializationInfo;
		}
		set
		{
			serializationInfo = ODataResourceSerializationInfo.Validate(value);
		}
	}

	public void AddAction(ODataAction action)
	{
		ExceptionUtils.CheckArgumentNotNull(action, "action");
		if (!actions.Contains(action))
		{
			actions.Add(action);
		}
	}

	public void AddFunction(ODataFunction function)
	{
		ExceptionUtils.CheckArgumentNotNull(function, "function");
		if (!functions.Contains(function))
		{
			functions.Add(function);
		}
	}
}
