using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003826 RID: 14374
	internal class IdentifierBuilder : MetadataObjectBuilder
	{
		// Token: 0x060212A1 RID: 135841 RVA: 0x00B81789 File Offset: 0x00B7F989
		internal IdentifierBuilder()
		{
		}

		// Token: 0x060212A2 RID: 135842 RVA: 0x00B81794 File Offset: 0x00B7F994
		[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
		internal override void MaterializeInto(MetadataObject mo, MetadataObjectStruct mds)
		{
			IdentifierStruct identifierStruct = mds as IdentifierStruct;
			base.MaterializeInto(mo, identifierStruct);
			if (identifierStruct.EntityId < 1U)
			{
				throw new InvalidMetadataObjectException(mo, "EntityId", ExceptionHelper.Instance);
			}
			IdentifierBuilder.entityField.SetValue(mo, Entity.GetById(identifierStruct.EntityId, mo.MetadataCatalog.MaterializerFactory));
			try
			{
				Type type = Type.GetType(identifierStruct.TypeName, true);
				IdentifierBuilder.identifierTypeField.SetValue(mo, type);
				if (!(type == typeof(short)) && !(type == typeof(int)) && !(type == typeof(long)) && !(type == typeof(ushort)) && !(type == typeof(uint)) && !(type == typeof(ulong)) && !(type == typeof(string)) && !(type == typeof(DateTime)) && !(type == typeof(TimeSpan)) && !(type == typeof(float)) && !(type == typeof(double)) && !(type == typeof(decimal)) && !(type == typeof(char)) && !(type == typeof(byte)) && !(type == typeof(sbyte)) && !(type == typeof(bool)) && !(type == typeof(Guid)))
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Identifier_PrimitivesOnly"), new object[] { type.FullName }), mo, "IdentifierType", ExceptionHelper.Instance);
				}
			}
			catch (TypeLoadException ex)
			{
				throw new InvalidMetadataObjectException(null, ex, mo, "IdentifierType", ExceptionHelper.Instance);
			}
			catch (FileNotFoundException ex2)
			{
				throw new InvalidMetadataObjectException(null, ex2, mo, "IdentifierType", ExceptionHelper.Instance);
			}
			catch (FileLoadException ex3)
			{
				throw new InvalidMetadataObjectException(null, ex3, mo, "IdentifierType", ExceptionHelper.Instance);
			}
			catch (ArgumentException ex4)
			{
				throw new InvalidMetadataObjectException(null, ex4, mo, "IdentifierType", ExceptionHelper.Instance);
			}
			byte ordinalNumber = identifierStruct.OrdinalNumber;
			if (ordinalNumber >= 0)
			{
				IdentifierBuilder.ordinalNumberField.SetValue(mo, ordinalNumber);
				ULS.SendTraceTag(962998894U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Materialized Identifier fields");
				return;
			}
			throw new InvalidMetadataObjectException(mo, "OrdinalNumber", ExceptionHelper.Instance);
		}

		// Token: 0x0401AE5C RID: 110172
		private static Type identifierType = typeof(Identifier);

		// Token: 0x0401AE5D RID: 110173
		private static FieldInfo entityField = IdentifierBuilder.identifierType.GetField("entity", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE5E RID: 110174
		private static FieldInfo identifierTypeField = IdentifierBuilder.identifierType.GetField("identifierType", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0401AE5F RID: 110175
		private static FieldInfo ordinalNumberField = IdentifierBuilder.identifierType.GetField("ordinalNumber", BindingFlags.Instance | BindingFlags.NonPublic);
	}
}
