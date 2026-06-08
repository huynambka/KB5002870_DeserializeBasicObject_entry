using System.Linq;

namespace System.Web.OData.Builder.Conventions;

internal class FunctionLinkGenerationConvention : IOperationConvention, IConvention
{
	public void Apply(OperationConfiguration configuration, ODataModelBuilder model)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Invalid comparison between Unknown and I4
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Invalid comparison between Unknown and I4
		FunctionConfiguration function = configuration as FunctionConfiguration;
		if (function == null || !function.IsBindable)
		{
			return;
		}
		if ((int)function.BindingParameter.TypeConfiguration.Kind == 2 && function.GetFunctionLink() == null)
		{
			string bindingParamterType = function.BindingParameter.TypeConfiguration.FullName;
			function.HasFunctionLink((ResourceContext entityContext) => entityContext.GenerateFunctionLink(bindingParamterType, function.FullyQualifiedName, function.Parameters.Select((ParameterConfiguration p) => p.Name)), followsConventions: true);
		}
		else
		{
			if ((int)function.BindingParameter.TypeConfiguration.Kind != 4 || function.GetFeedFunctionLink() != null || (int)((CollectionTypeConfiguration)function.BindingParameter.TypeConfiguration).ElementType.Kind != 2)
			{
				return;
			}
			string bindingParamterType2 = function.BindingParameter.TypeConfiguration.FullName;
			function.HasFeedFunctionLink((ResourceSetContext feedContext) => feedContext.GenerateFunctionLink(bindingParamterType2, function.FullyQualifiedName, function.Parameters.Select((ParameterConfiguration p) => p.Name)), followsConventions: true);
		}
	}
}
