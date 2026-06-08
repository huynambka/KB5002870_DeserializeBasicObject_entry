namespace System.Web.Http.Controllers;

public interface IControllerConfiguration
{
	void Initialize(HttpControllerSettings controllerSettings, HttpControllerDescriptor controllerDescriptor);
}
