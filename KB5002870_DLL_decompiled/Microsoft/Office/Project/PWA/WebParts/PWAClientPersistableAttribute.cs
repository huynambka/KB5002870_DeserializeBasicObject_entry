using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.WebParts;

[AttributeUsage(AttributeTargets.Property)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class PWAClientPersistableAttribute : Attribute
{
}
