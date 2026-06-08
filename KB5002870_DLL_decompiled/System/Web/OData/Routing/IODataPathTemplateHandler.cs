using System.Web.OData.Routing.Template;

namespace System.Web.OData.Routing;

public interface IODataPathTemplateHandler
{
	ODataPathTemplate ParseTemplate(string odataPathTemplate, IServiceProvider requestContainer);
}
