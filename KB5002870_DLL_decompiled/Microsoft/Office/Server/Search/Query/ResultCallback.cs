using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public delegate void ResultCallback(XmlDocument xmlDoc);
