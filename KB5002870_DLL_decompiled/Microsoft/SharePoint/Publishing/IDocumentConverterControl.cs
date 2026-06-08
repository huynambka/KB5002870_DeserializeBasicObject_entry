using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[Obsolete("This interface is obsolete - use the specialized Office services instead for conversions", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IDocumentConverterControl
{
	SPContentType ContentType { get; set; }

	bool RequiresConfiguration { get; }

	string ConverterSettings { get; set; }

	string SectionDisplayTitle { get; }
}
