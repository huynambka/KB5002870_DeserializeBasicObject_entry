using System.Web.Http.Controllers;

namespace System.Web.Http;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Parameter, Inherited = true, AllowMultiple = false)]
public abstract class ParameterBindingAttribute : Attribute
{
	public abstract HttpParameterBinding GetBinding(HttpParameterDescriptor parameter);
}
