using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal class TypeDescriptorBuilder : MetadataObjectBuilder
{
	private static Type typeDescriptorType = typeof(TypeDescriptor);

	private static FieldInfo parameterField = typeDescriptorType.GetField("parameter", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo parentTypeDescriptorIdField = typeDescriptorType.GetField("parentTypeDescriptorId", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo typeNameField = typeDescriptorType.GetField("typeName", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo lobNameField = typeDescriptorType.GetField("lobName", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo identifierField = typeDescriptorType.GetField("identifier", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo filterDescriptorIdField = typeDescriptorType.GetField("filterDescriptorId", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo associationIdField = typeDescriptorType.GetField("associationId", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo flagsField = typeDescriptorType.GetField("flags", BindingFlags.Instance | BindingFlags.NonPublic);

	private static FieldInfo rulesField = typeDescriptorType.GetField("rules", BindingFlags.Instance | BindingFlags.NonPublic);

	internal TypeDescriptorBuilder()
	{
	}

	[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
	internal override void MaterializeInto(MetadataObject s, MetadataObjectStruct mds)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		TypeDescriptorStruct typeDescriptorStruct = mds as TypeDescriptorStruct;
		TypeDescriptor typeDescriptor = s as TypeDescriptor;
		base.MaterializeInto(s, typeDescriptorStruct);
		if (typeDescriptorStruct.ParameterId < 1)
		{
			throw new InvalidMetadataObjectException((IMetadataObject)(object)s, "ParameterId", ExceptionHelper.Instance);
		}
		parameterField.SetValue(s, Parameter.GetById(typeDescriptorStruct.ParameterId, s.MetadataCatalog.MaterializerFactory));
		parentTypeDescriptorIdField.SetValue(s, typeDescriptorStruct.ParentTypeDescriptorId);
		typeNameField.SetValue(s, typeDescriptorStruct.TypeName);
		lobNameField.SetValue(s, typeDescriptorStruct.LobName);
		if (typeDescriptorStruct.IdentifierId != 0 && !typeDescriptorStruct.ContainsIdentifier)
		{
			throw new InvalidMetadataObjectException((IMetadataObject)(object)s, "ContainsIdentifier", ExceptionHelper.Instance);
		}
		if (typeDescriptorStruct.AssociationReferenceName != null)
		{
			typeDescriptorStruct.IdentifierId = 0u;
		}
		identifierField.SetValue(s, (typeDescriptorStruct.IdentifierId != 0) ? Identifier.GetById(typeDescriptorStruct.IdentifierId, s.MetadataCatalog.MaterializerFactory) : null);
		if (typeDescriptorStruct.FilterDescriptorId != 0 && !typeDescriptorStruct.ContainsFilterDescriptor)
		{
			throw new InvalidMetadataObjectException((IMetadataObject)(object)s, "ContainsFilterDescriptor", ExceptionHelper.Instance);
		}
		filterDescriptorIdField.SetValue(s, typeDescriptorStruct.FilterDescriptorId);
		associationIdField.SetValue(s, typeDescriptorStruct.AssociationId);
		TypeDescriptorFlagsInternal typeDescriptorFlagsInternal = (typeDescriptorStruct.ContainsIdentifier ? TypeDescriptorFlagsInternal.ContainsIdentifier : TypeDescriptorFlagsInternal.None);
		typeDescriptorFlagsInternal = (TypeDescriptorFlagsInternal)((int)typeDescriptorFlagsInternal | (typeDescriptorStruct.ContainsFilterDescriptor ? 8192 : 0));
		typeDescriptorFlagsInternal = (TypeDescriptorFlagsInternal)((int)typeDescriptorFlagsInternal | (typeDescriptorStruct.ContainsReadOnly ? 4096 : 0));
		typeDescriptorFlagsInternal = (TypeDescriptorFlagsInternal)((int)typeDescriptorFlagsInternal | (typeDescriptorStruct.ChildrenContainRules ? 2048 : 0));
		TypeDescriptorFlags flags = typeDescriptorStruct.Flags;
		flagsField.SetValue(s, (short)(typeDescriptorFlagsInternal | flags));
		if (!string.IsNullOrEmpty(typeDescriptorStruct.SerializedRules))
		{
			InterpretedRule[] array = InterpretedRule.DeserializeAll(typeDescriptorStruct.SerializedRules);
			ILobSystemStruct lobSystem = (ILobSystemStruct)(object)typeDescriptor.GetParameter().GetMethod().GetDataClass()
				.GetLobSystem();
			InterpretedRule[] array2 = array;
			foreach (InterpretedRule interpretedRule in array2)
			{
				interpretedRule.Initialize(lobSystem);
			}
			rulesField.SetValue(s, array);
		}
		ValidateIdentifierId(typeDescriptor);
		ULS.SendTraceTag(962999088u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized TypeDescriptor fields");
	}

	protected virtual void ValidateIdentifierId(TypeDescriptor s)
	{
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		if (s.IsIdentifierSet)
		{
			IIdentifier identifier = s.GetIdentifier();
			Type type = null;
			Parameter parameter = s.GetParameter() as Parameter;
			if (((ITypeDescriptorInternal)s).Rules != null && ((ITypeDescriptorInternal)s).Rules.Length > 0)
			{
				ILobSystem lobSystem = parameter.GetMethod().GetDataClass().GetLobSystem();
				type = new RuleInterpretingTypeReflector(parameter.InnerTypeReflector, (ILobSystemStruct)(object)lobSystem, ((IMetadataObject)lobSystem).GetProperties()).GetDotNetType((ITypeDescriptor)(object)s);
			}
			else
			{
				type = parameter.InnerTypeReflector.GetDotNetType((ITypeDescriptor)(object)s);
			}
			if (!identifier.IdentifierType.IsAssignableFrom(type) && (!type.IsGenericType || !type.GetGenericTypeDefinition().Equals(typeof(Nullable<>)) || !identifier.IdentifierType.IsAssignableFrom(type.GetGenericArguments()[0])))
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_IdentifierTypeDoesNotMatchTypeDescriptorType"), new object[3] { s.Name, s.Id, s.TypeName }), (IMetadataObject)(object)s, "TypeName", ExceptionHelper.Instance);
			}
		}
	}
}
