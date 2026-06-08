using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal static class SecurityMetadata
{
	internal class GuidFieldValueAndIdentifyingAttribute<TIdentifyingAttribute>
	{
		internal Guid Value;

		internal TIdentifyingAttribute Attribute;
	}

	internal static IReadOnlyCollection<GuidFieldValueAndIdentifyingAttribute<GlobalSecurityActionAttribute>> GlobalSecurityActions { get; private set; }

	internal static IReadOnlyCollection<GuidFieldValueAndIdentifyingAttribute<ProjectCategorySecurityActionAttribute>> ProjectCategorySecurityActions { get; private set; }

	internal static IReadOnlyCollection<GuidFieldValueAndIdentifyingAttribute<ResourceCategorySecurityActionAttribute>> ResourceCategorySecurityActions { get; private set; }

	internal static IReadOnlyCollection<GuidFieldValueAndIdentifyingAttribute<SecurityFeatureAttribute>> SecurityFeatures { get; private set; }

	internal static ISet<Guid> GlobalSecurityActionGuids { get; private set; }

	internal static ISet<Guid> ProjectCategorySecurityActionGuids { get; private set; }

	internal static ISet<Guid> ResourceCategorySecurityActionGuids { get; private set; }

	internal static IReadOnlyDictionary<Guid, string> TokenNamesByFeatureActionGuid { get; private set; }

	static SecurityMetadata()
	{
		GlobalSecurityActions = GetGuidFieldValuesAndIdentifyingAttributes<PSSecurityGlobalPermission, GlobalSecurityActionAttribute>();
		ProjectCategorySecurityActions = GetGuidFieldValuesAndIdentifyingAttributes<PSSecurityCategoryPermission, ProjectCategorySecurityActionAttribute>();
		ResourceCategorySecurityActions = GetGuidFieldValuesAndIdentifyingAttributes<PSSecurityCategoryPermission, ResourceCategorySecurityActionAttribute>();
		SecurityFeatures = GetGuidFieldValuesAndIdentifyingAttributes<PSSecurityFeature, SecurityFeatureAttribute>();
		GlobalSecurityActionGuids = GlobalSecurityActions.ToSet((GuidFieldValueAndIdentifyingAttribute<GlobalSecurityActionAttribute> item) => item.Value);
		ProjectCategorySecurityActionGuids = ProjectCategorySecurityActions.ToSet((GuidFieldValueAndIdentifyingAttribute<ProjectCategorySecurityActionAttribute> item) => item.Value);
		ResourceCategorySecurityActionGuids = ResourceCategorySecurityActions.ToSet((GuidFieldValueAndIdentifyingAttribute<ResourceCategorySecurityActionAttribute> item) => item.Value);
		TokenNamesByFeatureActionGuid = GlobalSecurityActions.Select((GuidFieldValueAndIdentifyingAttribute<GlobalSecurityActionAttribute> item) => Tuple.Create(item.Value, item.Attribute.TokenName)).Concat(ProjectCategorySecurityActions.Select((GuidFieldValueAndIdentifyingAttribute<ProjectCategorySecurityActionAttribute> item) => Tuple.Create(item.Value, item.Attribute.TokenName))).Concat(ResourceCategorySecurityActions.Select((GuidFieldValueAndIdentifyingAttribute<ResourceCategorySecurityActionAttribute> item) => Tuple.Create(item.Value, item.Attribute.TokenName)))
			.Concat(SecurityFeatures.Select((GuidFieldValueAndIdentifyingAttribute<SecurityFeatureAttribute> item) => Tuple.Create(item.Value, item.Attribute.TokenName)))
			.ToDictionary((Tuple<Guid, string> item) => item.Item1, (Tuple<Guid, string> item) => item.Item2);
	}

	private static IReadOnlyCollection<GuidFieldValueAndIdentifyingAttribute<TIdentifyingAttribute>> GetGuidFieldValuesAndIdentifyingAttributes<TContainingStruct, TIdentifyingAttribute>() where TContainingStruct : struct where TIdentifyingAttribute : Attribute
	{
		return (IReadOnlyCollection<GuidFieldValueAndIdentifyingAttribute<TIdentifyingAttribute>>)(object)(from f in typeof(TContainingStruct).GetFields(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
			where f.IsInitOnly && f.FieldType == typeof(Guid) && f.GetCustomAttribute<ObsoleteAttribute>() == null
			select new GuidFieldValueAndIdentifyingAttribute<TIdentifyingAttribute>
			{
				Value = (Guid)f.GetValue(null),
				Attribute = f.GetCustomAttribute<TIdentifyingAttribute>()
			} into t
			where t.Attribute != null
			select t).ToArray();
	}
}
