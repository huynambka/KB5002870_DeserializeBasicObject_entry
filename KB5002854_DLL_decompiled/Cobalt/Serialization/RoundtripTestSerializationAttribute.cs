using System;

namespace Cobalt.Serialization;

[AttributeUsage(AttributeTargets.Class)]
public sealed class RoundtripTestSerializationAttribute : Attribute
{
}
