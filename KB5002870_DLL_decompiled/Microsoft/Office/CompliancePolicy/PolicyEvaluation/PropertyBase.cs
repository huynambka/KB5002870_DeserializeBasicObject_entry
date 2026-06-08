using System;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public abstract class PropertyBase
{
	private Guid cacheKey = Guid.Empty;

	public string Id { get; protected set; }

	protected Guid CacheKey
	{
		get
		{
			if (cacheKey == Guid.Empty)
			{
				cacheKey = Guid.NewGuid();
			}
			return cacheKey;
		}
	}

	internal PropertyBase()
	{
		Id = string.Empty;
	}

	protected PropertyBase(PropertyData processorData, CreationContext creationContext)
	{
		if (string.IsNullOrWhiteSpace(processorData.Id))
		{
			throw new CompliancePolicyValidationException("Processor Data must contain an identifier");
		}
		Id = processorData.Id;
	}

	public virtual void Link(LinkingContext context)
	{
	}
}
