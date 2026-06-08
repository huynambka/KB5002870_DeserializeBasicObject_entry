using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[AttributeUsage(AttributeTargets.Method)]
internal sealed class InProcessInvocationRequiresSerializationAttribute : Attribute
{
}
