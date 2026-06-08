using System;

namespace Microsoft.SharePoint.Packaging;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
internal sealed class UrlSourceAttribute : Attribute
{
}
