using System.Web.UI;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal interface ISmtPageControl
{
	SmtContextManager GetSmtContextManager();

	Control GetPostBackHandler();

	string GetDeleteScript(string smtContext);

	string GetDeleteWebScript(string smtContext);
}
