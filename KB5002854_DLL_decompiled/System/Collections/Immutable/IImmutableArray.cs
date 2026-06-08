namespace System.Collections.Immutable;

internal interface IImmutableArray
{
	Array Array { get; }

	void ThrowInvalidOperationIfNotInitialized();
}
