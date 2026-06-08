using System;

namespace Microsoft.Web.Design.Server;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Enum)]
public sealed class NoNameChangeOnRemoteAuthoringAttribute : Attribute
{
}
