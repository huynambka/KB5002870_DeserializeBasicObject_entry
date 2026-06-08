using Microsoft.OData.Edm;

namespace System.Web.OData;

public interface IEdmObject
{
	IEdmTypeReference GetEdmType();
}
