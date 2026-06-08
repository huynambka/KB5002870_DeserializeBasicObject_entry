using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class LocControlStrings
{
	public const string InputControlHtmlSpacerRow = "<tr><td class=\"ms-formspacer\"></td></tr>";

	public const string InputControlHtmlBeforeLabel = "<tr><td class=\"ms-authoringcontrols\" style=\"padding-bottom:2px\" colspan=\"2\" {0}><label {1}>";

	public const string InputControlHtmlAfterLabel = "</label></td></tr>";

	public const string InputControlHtmlBeforeNonIndentedControl = "<tr><td class=\"ms-authoringcontrols\" colspan=\"2\" {0}>";

	public const string InputControlHtmlBeforeIndentedControl = "<tr><td class=\"ms-formspacer\"><img alt=\"\" src=\"{0}\" width=\"10\"/></td><td  class=\"ms-authoringcontrols\" width=\"100%\" {1}>";

	public const string InputControlHtmlAfterControl = "</td></tr>";

	public const string HtmlTextEditorDefaultHtml = "<div class=\"ms-WPBody\"></div>";
}
