using System.CodeDom.Compiler;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SPSCrawl;

[GeneratedCode("wsdl", "2.0.50727.42")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public delegate void EnumerateMySiteHostsExCompletedEventHandler(object sender, EnumerateMySiteHostsExCompletedEventArgs e);
