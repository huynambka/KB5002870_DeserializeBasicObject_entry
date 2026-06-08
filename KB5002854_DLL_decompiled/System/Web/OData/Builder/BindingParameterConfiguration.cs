using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData.Edm;

namespace System.Web.OData.Builder;

public class BindingParameterConfiguration : ParameterConfiguration
{
	public const string DefaultBindingParameterName = "bindingParameter";

	public BindingParameterConfiguration(string name, IEdmTypeConfiguration parameterType)
		: base(name, parameterType)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		EdmTypeKind kind = parameterType.Kind;
		if ((int)kind == 4)
		{
			kind = (parameterType as CollectionTypeConfiguration).ElementType.Kind;
		}
		if ((int)kind != 2)
		{
			throw Error.Argument("parameterType", SRResources.InvalidBindingParameterType, parameterType.FullName);
		}
	}
}
