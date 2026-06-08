using System;

namespace Microsoft.SharePoint.JsonUtilities;

[AttributeUsage(AttributeTargets.Property)]
public sealed class JsonIgnore : Attribute
{
}
