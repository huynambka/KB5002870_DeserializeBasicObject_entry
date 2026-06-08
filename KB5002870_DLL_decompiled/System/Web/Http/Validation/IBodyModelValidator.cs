using System.Web.Http.Controllers;
using System.Web.Http.Metadata;

namespace System.Web.Http.Validation;

public interface IBodyModelValidator
{
	bool Validate(object model, Type type, ModelMetadataProvider metadataProvider, HttpActionContext actionContext, string keyPrefix);
}
