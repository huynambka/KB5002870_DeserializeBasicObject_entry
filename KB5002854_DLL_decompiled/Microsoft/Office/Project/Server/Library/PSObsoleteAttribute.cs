using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.Library;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface | AttributeTargets.Delegate, Inherited = false)]
[ComVisible(true)]
[Serializable]
public sealed class PSObsoleteAttribute : Attribute
{
}
