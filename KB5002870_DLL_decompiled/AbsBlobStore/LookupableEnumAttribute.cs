using System;

namespace AbsBlobStore;

public abstract class LookupableEnumAttribute : Attribute
{
	public abstract object LookupValue();
}
