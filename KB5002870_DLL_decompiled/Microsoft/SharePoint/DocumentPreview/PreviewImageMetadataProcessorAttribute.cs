using System;

namespace Microsoft.SharePoint.DocumentPreview;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class PreviewImageMetadataProcessorAttribute : Attribute
{
}
