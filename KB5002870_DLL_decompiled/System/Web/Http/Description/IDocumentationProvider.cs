using System.Web.Http.Controllers;

namespace System.Web.Http.Description;

public interface IDocumentationProvider
{
	string GetDocumentation(HttpControllerDescriptor controllerDescriptor);

	string GetDocumentation(HttpActionDescriptor actionDescriptor);

	string GetDocumentation(HttpParameterDescriptor parameterDescriptor);

	string GetResponseDocumentation(HttpActionDescriptor actionDescriptor);
}
