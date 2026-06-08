using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x0200383D RID: 14397
	internal class TypeDescriptorBuilder : MetadataObjectBuilder
	{
		// Token: 0x06021315 RID: 135957 RVA: 0x00B83B36 File Offset: 0x00B81D36
		internal TypeDescriptorBuilder()
		{
		}

		// Token: 0x06021316 RID: 135958 RVA: 0x00B83B40 File Offset: 0x00B81D40
		[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
		internal override void MaterializeInto(MetadataObject s, MetadataObjectStruct mds)
		{
			TypeDescriptorStruct typeDescriptorStruct = mds as TypeDescriptorStruct;
			TypeDescriptor typeDescriptor = s as TypeDescriptor;
			base.MaterializeInto(s, typeDescriptorStruct);
			if (typeDescriptorStruct.ParameterId < 1U)
			{
				throw new InvalidMetadataObjectException(s, "ParameterId", ExceptionHelper.Instance);
			}
			TypeDescriptorBuilder.parameterField.SetValue(s, Parameter.GetById(typeDescriptorStruct.ParameterId, s.MetadataCatalog.MaterializerFactory));
			TypeDescriptorBuilder.parentTypeDescriptorIdField.SetValue(s, typeDescriptorStruct.ParentTypeDescriptorId);
			TypeDescriptorBuilder.typeNameField.SetValue(s, typeDescriptorStruct.TypeName);
			TypeDescriptorBuilder.lobNameField.SetValue(s, typeDescriptorStruct.LobName);
			if (typeDescriptorStruct.IdentifierId != 0U && !typeDescriptorStruct.ContainsIdentifier)
			{
				throw new InvalidMetadataObjectException(s, "ContainsIdentifier", ExceptionHelper.Instance);
			}
			if (typeDescriptorStruct.AssociationReferenceName != null)
			{
				typeDescriptorStruct.IdentifierId = 0U;
			}
			TypeDescriptorBuilder.identifierField.SetValue(s, (typeDescriptorStruct.IdentifierId != 0U) ? Identifier.GetById(typeDescriptorStruct.IdentifierId, s.MetadataCatalog.MaterializerFactory) : null);
			if (typeDescriptorStruct.FilterDescriptorId != 0U && !typeDescriptorStruct.ContainsFilterDescriptor)
			{
				throw new InvalidMetadataObjectException(s, "ContainsFilterDescriptor", ExceptionHelper.Instance);
			}
			TypeDescriptorBuilder.filterDescriptorIdField.SetValue(s, typeDescriptorStruct.FilterDescriptorId);
			TypeDescriptorBuilder.associationIdField.SetValue(s, typeDescriptorStruct.AssociationId);
			TypeDescriptorFlagsInternal typeDescriptorFlagsInternal = (typeDescriptorStruct.ContainsIdentifier ? TypeDescriptorFlagsInternal.ContainsIdentifier : TypeDescriptorFlagsInternal.None);
			typeDescriptorFlagsInternal |= (typeDescriptorStruct.ContainsFilterDescriptor ? TypeDescriptorFlagsInternal.ContainsFilterDescriptor : TypeDescriptorFlagsInternal.None);
			typeDescriptorFlagsInternal |= (typeDescriptorStruct.ContainsReadOnly ? TypeDescriptorFlagsInternal.ContainsReadOnly : TypeDescriptorFlagsInternal.None);
			typeDescriptorFlagsInternal |= (typeDescriptorStruct.ChildrenContainRules ? TypeDescriptorFlagsInternal.ChildrenContainRules : TypeDescriptorFlagsInternal.None);
			TypeDescriptorFlags flags = typeDescriptorStruct.Flags;
			TypeDescriptorBuilder.flagsField.SetValue(s, (short)(typeDescriptorFlagsInternal | (TypeDescriptorFlagsInternal)flags));
			if (!string.IsNullOrEmpty(typeDescriptorStruct.SerializedRules))
			{
				InterpretedRule[] array = InterpretedRule.DeserializeAll(typeDescriptorStruct.SerializedRules);
				ILobSystemStruct lobSystem = typeDescriptor.GetParameter().GetMethod().GetDataClass()
					.GetLobSystem();
				foreach (InterpretedRule interpretedRule in array)
				{
					interpretedRule.Initialize(lobSystem);
				}
				TypeDescriptorBuilder.rulesField.SetValue(s, array);
			}
			this.ValidateIdentifierId(typeDescriptor);
			ULS.SendTraceTag(962999088U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized TypeDescriptor fields");
		}

		// Token: 0x06021317 RID: 135959 RVA: 0x00B83D6C File Offset: 0x00B81F6C
		protected virtual void ValidateIdentifierId(TypeDescriptor s)
		{
			if (s.IsIdentifierSet)
			{
				IIdentifier identifier = s.GetIdentifier();
				Parameter parameter = s.GetParameter() as Parameter;
				Type type;
				if (((ITypeDescriptorInternal)s).Rules != null && ((ITypeDescriptorInternal)s).Rules.Length > 0)
				{
					ILobSystem lobSystem = parameter.GetMethod().GetDataClass().GetLobSystem();
					type = new RuleInterpretingTypeReflector(parameter.InnerTypeReflector, lobSystem, lobSystem.GetProperties()).GetDotNetType(s);
				}
				else
				{
					type = parameter.InnerTypeReflector.GetDotNetType(s);
				}
				if (!identifier.IdentifierType.IsAssignableFrom(type) && (!type.IsGenericType || !type.GetGenericTypeDefinition().Equals(typeof(Nullable<>)) || !identifier.IdentifierType.IsAssignableFrom(type.GetGenericArguments()[0])))
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_IdentifierTypeDoesNotMatchTypeDescriptorType"), new object[] { s.Name, s.Id, s.TypeName }), s, "TypeName", ExceptionHelper.Instance);
				}
			}
		}

		// Token: 0x0401AE87 RID: 110215
		private static Type typeDescriptorType = typeof(TypeDescriptor);

		// Token: 0x0401AE88 RID: 110216
		private static FieldInfo parameterField = TypeDescriptorBuilder.typeDescriptorType.GetField("parameter", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE89 RID: 110217
		private static FieldInfo parentTypeDescriptorIdField = TypeDescriptorBuilder.typeDescriptorType.GetField("parentTypeDescriptorId", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE8A RID: 110218
		private static FieldInfo typeNameField = TypeDescriptorBuilder.typeDescriptorType.GetField("typeName", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE8B RID: 110219
		private static FieldInfo lobNameField = TypeDescriptorBuilder.typeDescriptorType.GetField("lobName", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE8C RID: 110220
		private static FieldInfo identifierField = TypeDescriptorBuilder.typeDescriptorType.GetField("identifier", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE8D RID: 110221
		private static FieldInfo filterDescriptorIdField = TypeDescriptorBuilder.typeDescriptorType.GetField("filterDescriptorId", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE8E RID: 110222
		private static FieldInfo associationIdField = TypeDescriptorBuilder.typeDescriptorType.GetField("associationId", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE8F RID: 110223
		private static FieldInfo flagsField = TypeDescriptorBuilder.typeDescriptorType.GetField("flags", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE90 RID: 110224
		private static FieldInfo rulesField = TypeDescriptorBuilder.typeDescriptorType.GetField("rules", BindingFlags.Instance | BindingFlags.NonPublic);
	}
}
