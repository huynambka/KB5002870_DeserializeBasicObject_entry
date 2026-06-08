using System;
using Microsoft.OData.UriParser;

namespace Microsoft.OData;

public sealed class ODataMessageWriterSettings
{
	private string acceptCharSets;

	private string acceptMediaTypes;

	private Uri baseUri;

	private ODataFormat format;

	private ODataMessageQuotas messageQuotas;

	private ODataUri odataUri;

	private Func<string, bool> shouldIncludeAnnotation;

	private bool? useFormat;

	private ValidationKinds validations;

	public ValidationKinds Validations
	{
		get
		{
			return validations;
		}
		set
		{
			validations = value;
			ThrowIfTypeConflictsWithMetadata = (validations & ValidationKinds.ThrowIfTypeConflictsWithMetadata) != 0;
			ThrowOnDuplicatePropertyNames = (validations & ValidationKinds.ThrowOnDuplicatePropertyNames) != 0;
			ThrowOnUndeclaredPropertyForNonOpenType = (validations & ValidationKinds.ThrowOnUndeclaredPropertyForNonOpenType) != 0;
		}
	}

	public Uri BaseUri
	{
		get
		{
			return baseUri;
		}
		set
		{
			baseUri = UriUtils.EnsureTaillingSlash(value);
		}
	}

	public bool EnableMessageStreamDisposal { get; set; }

	public bool EnableCharactersCheck { get; set; }

	public string JsonPCallback { get; set; }

	public ODataMessageQuotas MessageQuotas
	{
		get
		{
			if (messageQuotas == null)
			{
				messageQuotas = new ODataMessageQuotas();
			}
			return messageQuotas;
		}
		set
		{
			messageQuotas = value;
		}
	}

	public ODataUri ODataUri
	{
		get
		{
			return odataUri ?? (odataUri = new ODataUri());
		}
		set
		{
			odataUri = value;
		}
	}

	public ODataVersion? Version { get; set; }

	internal IWriterValidator Validator { get; private set; }

	internal bool ThrowIfTypeConflictsWithMetadata { get; private set; }

	internal bool ThrowOnDuplicatePropertyNames { get; private set; }

	internal bool ThrowOnUndeclaredPropertyForNonOpenType { get; private set; }

	internal string AcceptableMediaTypes => acceptMediaTypes;

	internal string AcceptableCharsets => acceptCharSets;

	internal ODataFormat Format => format;

	internal bool IsIndividualProperty
	{
		get
		{
			if (ODataUri.Path != null)
			{
				return ODataUri.Path.IsIndividualProperty();
			}
			return false;
		}
	}

	internal Uri MetadataDocumentUri => ODataUri.MetadataDocumentUri;

	internal bool? UseFormat => useFormat;

	internal SelectExpandClause SelectExpandClause => ODataUri.SelectAndExpand;

	internal SelectedPropertiesNode SelectedProperties
	{
		get
		{
			if (SelectExpandClause == null)
			{
				return SelectedPropertiesNode.EntireSubtree;
			}
			return SelectedPropertiesNode.Create(SelectExpandClause);
		}
	}

	internal Func<string, bool> ShouldIncludeAnnotation
	{
		get
		{
			return shouldIncludeAnnotation;
		}
		set
		{
			shouldIncludeAnnotation = value;
		}
	}

	public ODataMessageWriterSettings()
	{
		EnableMessageStreamDisposal = true;
		EnableCharactersCheck = false;
		Validations = ValidationKinds.All;
		Validator = new WriterValidator(this);
	}

	public ODataMessageWriterSettings Clone()
	{
		ODataMessageWriterSettings oDataMessageWriterSettings = new ODataMessageWriterSettings();
		oDataMessageWriterSettings.CopyFrom(this);
		return oDataMessageWriterSettings;
	}

	public void SetContentType(string acceptableMediaTypes, string acceptableCharSets)
	{
		acceptMediaTypes = (string.Equals(acceptableMediaTypes, "json", StringComparison.OrdinalIgnoreCase) ? "application/json" : acceptableMediaTypes);
		acceptCharSets = acceptableCharSets;
		format = null;
		useFormat = false;
	}

	public void SetContentType(ODataFormat payloadFormat)
	{
		acceptCharSets = null;
		acceptMediaTypes = null;
		format = payloadFormat;
		useFormat = true;
	}

	internal static ODataMessageWriterSettings CreateWriterSettings(IServiceProvider container, ODataMessageWriterSettings other)
	{
		ODataMessageWriterSettings oDataMessageWriterSettings = ((container != null) ? container.GetRequiredService<ODataMessageWriterSettings>() : new ODataMessageWriterSettings());
		if (other != null)
		{
			oDataMessageWriterSettings.CopyFrom(other);
		}
		return oDataMessageWriterSettings;
	}

	internal void SetServiceDocumentUri(Uri serviceDocumentUri)
	{
		ODataUri.ServiceRoot = serviceDocumentUri;
	}

	internal bool HasJsonPaddingFunction()
	{
		return !string.IsNullOrEmpty(JsonPCallback);
	}

	internal bool ShouldSkipAnnotation(string annotationName)
	{
		if (ShouldIncludeAnnotation != null)
		{
			return !ShouldIncludeAnnotation(annotationName);
		}
		return true;
	}

	private void CopyFrom(ODataMessageWriterSettings other)
	{
		ExceptionUtils.CheckArgumentNotNull(other, "other");
		acceptCharSets = other.acceptCharSets;
		acceptMediaTypes = other.acceptMediaTypes;
		BaseUri = other.BaseUri;
		EnableMessageStreamDisposal = other.EnableMessageStreamDisposal;
		EnableCharactersCheck = other.EnableCharactersCheck;
		format = other.format;
		JsonPCallback = other.JsonPCallback;
		messageQuotas = new ODataMessageQuotas(other.MessageQuotas);
		ODataUri = other.ODataUri.Clone();
		shouldIncludeAnnotation = other.shouldIncludeAnnotation;
		useFormat = other.useFormat;
		Version = other.Version;
		validations = other.validations;
		ThrowIfTypeConflictsWithMetadata = other.ThrowIfTypeConflictsWithMetadata;
		ThrowOnDuplicatePropertyNames = other.ThrowOnDuplicatePropertyNames;
		ThrowOnUndeclaredPropertyForNonOpenType = other.ThrowOnUndeclaredPropertyForNonOpenType;
	}
}
