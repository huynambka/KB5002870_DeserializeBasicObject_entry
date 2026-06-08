using System.Web.UI;

namespace Microsoft.Web.Design.Server;

public interface IServerElementDesigner
{
	Control Control { get; }

	string PreviewHtml { get; }

	IServerElementMarkup Markup { get; }
}
