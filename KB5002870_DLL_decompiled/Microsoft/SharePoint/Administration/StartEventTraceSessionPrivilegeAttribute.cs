using System;

namespace Microsoft.SharePoint.Administration;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
[Serializable]
public sealed class StartEventTraceSessionPrivilegeAttribute : Attribute
{
}
