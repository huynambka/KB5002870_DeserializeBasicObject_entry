using System;
using System.Collections.Generic;

namespace Microsoft.Xslt;

internal class STransformResolver : IMethodCollectionResolver
{
	private List<STransform> transforms = new List<STransform>();

	public void AddTransform(STransform transform)
	{
		if (transform.Guid == Guid.Empty)
		{
			throw new ArgumentException("Transform must be created using the STransform.CreateBaseTransform method.", "transform");
		}
		transforms.Add(transform);
	}

	public MethodCollection ResolveGuid(Guid guid)
	{
		foreach (STransform transform in transforms)
		{
			if (transform.Guid == guid)
			{
				return transform;
			}
		}
		return null;
	}
}
