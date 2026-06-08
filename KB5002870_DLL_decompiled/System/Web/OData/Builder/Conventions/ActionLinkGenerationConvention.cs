namespace System.Web.OData.Builder.Conventions;

internal class ActionLinkGenerationConvention : IOperationConvention, IConvention
{
	public void Apply(OperationConfiguration configuration, ODataModelBuilder model)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Invalid comparison between Unknown and I4
		ActionConfiguration action = configuration as ActionConfiguration;
		if (action == null || !action.IsBindable)
		{
			return;
		}
		if ((int)action.BindingParameter.TypeConfiguration.Kind == 2 && action.GetActionLink() == null)
		{
			if ((int)action.BindingParameter.TypeConfiguration.Kind == 2 && action.GetActionLink() == null)
			{
				string bindingParameterType = action.BindingParameter.TypeConfiguration.FullName;
				action.HasActionLink((ResourceContext entityContext) => entityContext.GenerateActionLink(bindingParameterType, action.FullyQualifiedName), followsConventions: true);
			}
		}
		else if ((int)action.BindingParameter.TypeConfiguration.Kind == 4 && action.GetFeedActionLink() == null && (int)((CollectionTypeConfiguration)action.BindingParameter.TypeConfiguration).ElementType.Kind == 2)
		{
			string bindingParameterType2 = action.BindingParameter.TypeConfiguration.FullName;
			action.HasFeedActionLink((ResourceSetContext feedContext) => feedContext.GenerateActionLink(bindingParameterType2, action.FullyQualifiedName), followsConventions: true);
		}
	}
}
