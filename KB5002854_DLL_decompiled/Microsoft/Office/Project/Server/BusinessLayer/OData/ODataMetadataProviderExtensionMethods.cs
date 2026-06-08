using System;
using System.Data.Services.Providers;
using System.Globalization;
using System.Linq;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal static class ODataMetadataProviderExtensionMethods
{
	internal static ResourceSet GetCorrespondingEntitySet(this ResourceType entityType)
	{
		object customState = entityType.CustomState;
		ResourceSet val = (ResourceSet)((customState is ResourceSet) ? customState : null);
		if (val == null)
		{
			throw new ArgumentException("entityType was not associated with any ResourceSet");
		}
		return val;
	}

	internal static void SetCorrespondingEntitySet(this ResourceType entityType, ResourceSet entitySet)
	{
		if (entitySet == null)
		{
			throw new ArgumentNullException("entityType");
		}
		entityType.CustomState = entitySet;
	}

	internal static ResourceProperty GetPropertyByName(this ResourceType entityType, string propertyName)
	{
		if (string.IsNullOrWhiteSpace(propertyName))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Invalid property name for entity: {0}", new object[1] { entityType.Name }), "propertyName");
		}
		return entityType.Properties.FirstOrDefault((ResourceProperty p) => p.Name.Equals(propertyName, StringComparison.Ordinal));
	}

	internal static string GetAssociationName(this ResourceProperty property1, ResourceSet entitySet1, ResourceProperty property2, ResourceSet entitySet2)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		if ((int)property1.Kind != 8 && (int)property1.Kind != 16)
		{
			throw new ArgumentException("Unexpected property type");
		}
		if (property2 != null)
		{
			if ((int)property2.Kind != 8 && (int)property2.Kind != 16)
			{
				throw new ArgumentException("Unexpected property type");
			}
			return string.Format(CultureInfo.InvariantCulture, "Relation_{0}_{1}", new object[2]
			{
				GetFullPropertyName(property1.Name, entitySet1.Name, property2.Name, entitySet2.Name, first: true),
				GetFullPropertyName(property1.Name, entitySet1.Name, property2.Name, entitySet2.Name, first: false)
			});
		}
		bool flag = (int)property1.Kind == 8;
		return string.Format(CultureInfo.InvariantCulture, "{0}_{1}_{2}_{3}", flag ? "FK" : "Ref", entitySet1.Name, property1.Name, flag ? entitySet2.ResourceType.Name : entitySet2.Name);
	}

	private static string GetFullPropertyName(string propName1, string entityName1, string propName2, string entityName2, bool first)
	{
		int num = string.Compare(entityName1, entityName2, StringComparison.Ordinal);
		if ((first && num < 0) || (!first && num > 0))
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}_{1}_{2}_{3}", entityName1, propName1, entityName2, propName2);
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}_{1}_{2}_{3}", entityName2, propName2, entityName1, propName1);
	}
}
