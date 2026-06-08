using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Administration;

[Guid("FB30E224-C739-43a7-8BEA-11D170824A6A")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
[Obsolete]
internal sealed class ProjectSite : SPPersistedObject
{
}
