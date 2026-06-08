using System;
using Microsoft.OData.Edm;

namespace Microsoft.OData;

public sealed class ODataMessageReaderSettings
{
	private Uri baseUri;

	private ODataMessageQuotas messageQuotas;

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
			ThrowOnDuplicatePropertyNames = (validations & ValidationKinds.ThrowOnDuplicatePropertyNames) != 0;
			ThrowIfTypeConflictsWithMetadata = (validations & ValidationKinds.ThrowIfTypeConflictsWithMetadata) != 0;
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

	public Func<IEdmType, string, IEdmType> ClientCustomTypeResolver { get; set; }

	public bool EnablePrimitiveTypeConversion { get; set; }

	public bool EnableMessageStreamDisposal { get; set; }

	public bool EnableCharactersCheck { get; set; }

	public ODataVersion MaxProtocolVersion { get; set; }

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

	public Func<string, bool> ShouldIncludeAnnotation { get; set; }

	internal IReaderValidator Validator { get; private set; }

	internal bool ThrowOnDuplicatePropertyNames { get; private set; }

	internal bool ThrowIfTypeConflictsWithMetadata { get; private set; }

	internal bool ThrowOnUndeclaredPropertyForNonOpenType { get; private set; }

	public ODataMessageReaderSettings()
	{
		ClientCustomTypeResolver = null;
		EnablePrimitiveTypeConversion = true;
		EnableMessageStreamDisposal = true;
		EnableCharactersCheck = false;
		MaxProtocolVersion = ODataVersion.V4;
		Validations = ValidationKinds.All;
		Validator = new ReaderValidator(this);
	}

	public ODataMessageReaderSettings Clone()
	{
		ODataMessageReaderSettings oDataMessageReaderSettings = new ODataMessageReaderSettings();
		oDataMessageReaderSettings.CopyFrom(this);
		return oDataMessageReaderSettings;
	}

	internal static ODataMessageReaderSettings CreateReaderSettings(IServiceProvider container, ODataMessageReaderSettings other)
	{
		ODataMessageReaderSettings oDataMessageReaderSettings = ((container != null) ? container.GetRequiredService<ODataMessageReaderSettings>() : new ODataMessageReaderSettings());
		if (other != null)
		{
			oDataMessageReaderSettings.CopyFrom(other);
		}
		return oDataMessageReaderSettings;
	}

	internal bool ShouldSkipAnnotation(string annotationName)
	{
		if (ShouldIncludeAnnotation != null)
		{
			return !ShouldIncludeAnnotation(annotationName);
		}
		return true;
	}

	private void CopyFrom(ODataMessageReaderSettings other)
	{
		ExceptionUtils.CheckArgumentNotNull(other, "other");
		BaseUri = other.BaseUri;
		ClientCustomTypeResolver = other.ClientCustomTypeResolver;
		EnableMessageStreamDisposal = other.EnableMessageStreamDisposal;
		EnablePrimitiveTypeConversion = other.EnablePrimitiveTypeConversion;
		EnableCharactersCheck = other.EnableCharactersCheck;
		messageQuotas = new ODataMessageQuotas(other.MessageQuotas);
		MaxProtocolVersion = other.MaxProtocolVersion;
		ShouldIncludeAnnotation = other.ShouldIncludeAnnotation;
		validations = other.validations;
		ThrowOnDuplicatePropertyNames = other.ThrowOnDuplicatePropertyNames;
		ThrowIfTypeConflictsWithMetadata = other.ThrowIfTypeConflictsWithMetadata;
		ThrowOnUndeclaredPropertyForNonOpenType = other.ThrowOnUndeclaredPropertyForNonOpenType;
	}
}
