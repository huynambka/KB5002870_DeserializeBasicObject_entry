using System.Collections.Generic;

namespace System.Web.Http.Metadata.Providers;

public class CachedDataAnnotationsModelMetadata : CachedModelMetadata<CachedDataAnnotationsMetadataAttributes>
{
	public CachedDataAnnotationsModelMetadata(CachedDataAnnotationsModelMetadata prototype, Func<object> modelAccessor)
		: base((CachedModelMetadata<CachedDataAnnotationsMetadataAttributes>)prototype, modelAccessor)
	{
	}

	public CachedDataAnnotationsModelMetadata(DataAnnotationsModelMetadataProvider provider, Type containerType, Type modelType, string propertyName, IEnumerable<Attribute> attributes)
		: base(provider, containerType, modelType, propertyName, new CachedDataAnnotationsMetadataAttributes(attributes))
	{
	}

	protected override bool ComputeConvertEmptyStringToNull()
	{
		if (base.PrototypeCache.DisplayFormat == null)
		{
			return base.ComputeConvertEmptyStringToNull();
		}
		return base.PrototypeCache.DisplayFormat.ConvertEmptyStringToNull;
	}

	protected override string ComputeDescription()
	{
		if (base.PrototypeCache.Display == null)
		{
			return base.ComputeDescription();
		}
		return base.PrototypeCache.Display.GetDescription();
	}

	protected override bool ComputeIsReadOnly()
	{
		if (base.PrototypeCache.Editable != null)
		{
			return !base.PrototypeCache.Editable.AllowEdit;
		}
		if (base.PrototypeCache.ReadOnly != null)
		{
			return base.PrototypeCache.ReadOnly.IsReadOnly;
		}
		return base.ComputeIsReadOnly();
	}

	public override string GetDisplayName()
	{
		if (base.PrototypeCache.Display != null)
		{
			string name = base.PrototypeCache.Display.GetName();
			if (name != null)
			{
				return name;
			}
		}
		if (base.PrototypeCache.DisplayName != null)
		{
			string displayName = base.PrototypeCache.DisplayName.DisplayName;
			if (displayName != null)
			{
				return displayName;
			}
		}
		return base.GetDisplayName();
	}
}
