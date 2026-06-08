using Microsoft.Data.Edm;
using Microsoft.Data.OData;

namespace Microsoft.SharePoint.Client.Rest;

internal static class JsonLightUtility
{
	internal static void LightupJsonLightWriter(RESTfulQuery query, ODataFeed feed, object entity, ProxyContext proxyContext)
	{
		if (query != null && query.QueryableExpression != null && query.QueryableExpression.OfTypeFilter != null)
		{
			ServerStub serverStub = ProxyMap.GetServerStub(query.QueryableExpression.OfTypeFilter, proxyContext.ServiceHost);
			LightupJsonLightWriter((ODataItem)(object)feed, entity, proxyContext, serverStub.TargetTypeScriptClientFullName);
		}
		else
		{
			LightupJsonLightWriter((ODataItem)(object)feed, entity, proxyContext, null);
		}
	}

	internal static void LightupJsonLightWriter(ODataItem item, object entity, ProxyContext proxyContext, string expectedTypeName)
	{
		ServerStub serverStub = ProxyMap.GetServerStub(entity.GetType(), proxyContext.ServiceHost);
		string entityTypeFullName = serverStub.GetEntityTypeFullName(entity, proxyContext);
		LightupJsonLightWriter(item, entityTypeFullName, proxyContext, expectedTypeName);
	}

	internal static void LightupJsonLightWriter(ODataItem item, string entityTypeFullName, ProxyContext proxyContext, string expectedTypeName)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		IEdmSchemaType obj = ((IEdmModel)proxyContext.EdmModel).FindDeclaredType(entityTypeFullName);
		IEdmEntityType edmEntityType = (IEdmEntityType)(object)((obj is IEdmEntityType) ? obj : null);
		ClientCallableEdmModelBuilder instance = ClientCallableEdmModelBuilder.GetInstance(proxyContext);
		IEdmEntitySet orCreateEntitySet = (IEdmEntitySet)(object)instance.GetOrCreateEntitySet(instance.EntityContainer, edmEntityType);
		string elementTypeFullName = ExtensionMethods.FullName((IEdmSchemaElement)(object)orCreateEntitySet.ElementType);
		string entitySetFullName = ExtensionMethods.FullName((IEdmSchemaElement)(object)((IEdmEntityContainerElement)orCreateEntitySet).Container) + "." + ((IEdmNamedElement)orCreateEntitySet).Name;
		LightupJsonLightWriter(item, proxyContext, expectedTypeName, elementTypeFullName, entitySetFullName);
	}

	internal static void LightupJsonLightWriter(RESTfulQuery query, ODataFeed feed, ProxyContext proxyContext, string elementTypeFullName, string entitySetFullName)
	{
		if (query != null && query.QueryableExpression != null && query.QueryableExpression.OfTypeFilter != null)
		{
			ServerStub serverStub = ProxyMap.GetServerStub(query.QueryableExpression.OfTypeFilter, proxyContext.ServiceHost);
			LightupJsonLightWriter((ODataItem)(object)feed, proxyContext, serverStub.TargetTypeScriptClientFullName, elementTypeFullName, entitySetFullName);
		}
		else
		{
			LightupJsonLightWriter((ODataItem)(object)feed, proxyContext, null, elementTypeFullName, entitySetFullName);
		}
	}

	internal static void LightupJsonLightWriter(ODataItem item, ProxyContext proxyContext, string expectedTypeName, string elementTypeFullName, string entitySetFullName)
	{
		LightupJsonLightWriter(item, proxyContext, expectedTypeName, elementTypeFullName, entitySetFullName, null);
	}

	private static void LightupJsonLightWriter(ODataItem item, ProxyContext proxyContext, string expectedTypeName, string elementTypeFullName, string entitySetFullName, bool? isSingleton)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		ODataFeedAndEntrySerializationInfo val = new ODataFeedAndEntrySerializationInfo();
		val.EntitySetElementTypeName = elementTypeFullName;
		val.EntitySetName = entitySetFullName;
		val.ExpectedTypeName = ((expectedTypeName != null) ? expectedTypeName : elementTypeFullName);
		if (((object)item).GetType() == typeof(ODataEntry))
		{
			ODataObjectModelExtensions.SetSerializationInfo((ODataEntry)item, val);
		}
		else
		{
			ODataObjectModelExtensions.SetSerializationInfo((ODataFeed)item, val);
		}
	}
}
