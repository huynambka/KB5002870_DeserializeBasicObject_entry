using System;

namespace AngleSharp.Attributes;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Event, Inherited = false)]
public sealed class DomLenientThisAttribute : Attribute
{
}
