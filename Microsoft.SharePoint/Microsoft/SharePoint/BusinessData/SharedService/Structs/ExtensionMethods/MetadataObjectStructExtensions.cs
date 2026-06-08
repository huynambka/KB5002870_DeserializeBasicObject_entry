using System;
using System.Collections.Generic;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

namespace Microsoft.SharePoint.BusinessData.SharedService.Structs.ExtensionMethods
{
	// Token: 0x0200380A RID: 14346
	internal static class MetadataObjectStructExtensions
	{
		// Token: 0x06021214 RID: 135700 RVA: 0x00B7EFC8 File Offset: 0x00B7D1C8
		public static MetadataObject CreateShell(this MetadataObjectStruct metadataObjectStruct, DatabaseBackedMetadataCatalog dbmc)
		{
			if (Type.GetTypeHandle(metadataObjectStruct).Equals(typeof(ActionParameterStruct).TypeHandle))
			{
				return new ActionParameter(dbmc);
			}
			if (Type.GetTypeHandle(metadataObjectStruct).Equals(typeof(ActionStruct).TypeHandle))
			{
				return new Microsoft.SharePoint.BusinessData.MetadataModel.Static.Action(dbmc);
			}
			if (Type.GetTypeHandle(metadataObjectStruct).Equals(typeof(AssociationStruct).TypeHandle))
			{
				return new Association(dbmc);
			}
			if (Type.GetTypeHandle(metadataObjectStruct).Equals(typeof(AssociationGroupStruct).TypeHandle))
			{
				return new AssociationGroup(dbmc);
			}
			if (Type.GetTypeHandle(metadataObjectStruct).Equals(typeof(DataClassStruct).TypeHandle))
			{
				return new DataClass(dbmc);
			}
			if (Type.GetTypeHandle(metadataObjectStruct).Equals(typeof(EntityStruct).TypeHandle))
			{
				return new Entity(dbmc);
			}
			if (Type.GetTypeHandle(metadataObjectStruct).Equals(typeof(FilterDescriptorStruct).TypeHandle))
			{
				return new FilterDescriptor(dbmc);
			}
			if (Type.GetTypeHandle(metadataObjectStruct).Equals(typeof(IdentifierStruct).TypeHandle))
			{
				return new Identifier(dbmc);
			}
			if (Type.GetTypeHandle(metadataObjectStruct).Equals(typeof(LobSystemInstanceStruct).TypeHandle))
			{
				return new LobSystemInstance(dbmc);
			}
			if (Type.GetTypeHandle(metadataObjectStruct).Equals(typeof(LobSystemStruct).TypeHandle))
			{
				return new LobSystem(dbmc);
			}
			if (Type.GetTypeHandle(metadataObjectStruct).Equals(typeof(MethodInstanceStruct).TypeHandle))
			{
				return new MethodInstance(dbmc);
			}
			if (Type.GetTypeHandle(metadataObjectStruct).Equals(typeof(MethodStruct).TypeHandle))
			{
				return new Method(dbmc);
			}
			if (Type.GetTypeHandle(metadataObjectStruct).Equals(typeof(ParameterStruct).TypeHandle))
			{
				return new Parameter(dbmc);
			}
			if (Type.GetTypeHandle(metadataObjectStruct).Equals(typeof(TypeDescriptorStruct).TypeHandle))
			{
				return new TypeDescriptor(dbmc);
			}
			throw new InvalidProgramException();
		}

		// Token: 0x06021215 RID: 135701 RVA: 0x00B7F1F8 File Offset: 0x00B7D3F8
		public static MetadataObjectBuilder GetBuilder(this MetadataObjectStruct metadataObjectStruct)
		{
			return MetadataObjectStructExtensions.buildersByStructType[metadataObjectStruct.GetType().TypeHandle];
		}

		// Token: 0x0401AE31 RID: 110129
		private static IDictionary<RuntimeTypeHandle, MetadataObjectBuilder> buildersByStructType = new Dictionary<RuntimeTypeHandle, MetadataObjectBuilder>
		{
			{
				typeof(ActionParameterStruct).TypeHandle,
				new ActionParameterBuilder()
			},
			{
				typeof(ActionStruct).TypeHandle,
				new ActionBuilder()
			},
			{
				typeof(AssociationStruct).TypeHandle,
				new AssociationBuilder()
			},
			{
				typeof(AssociationGroupStruct).TypeHandle,
				new AssociationGroupBuilder()
			},
			{
				typeof(DataClassStruct).TypeHandle,
				new DataClassBuilder()
			},
			{
				typeof(EntityStruct).TypeHandle,
				new EntityBuilder()
			},
			{
				typeof(FilterDescriptorStruct).TypeHandle,
				new FilterDescriptorBuilder()
			},
			{
				typeof(IdentifierStruct).TypeHandle,
				new IdentifierBuilder()
			},
			{
				typeof(LobSystemInstanceStruct).TypeHandle,
				new LobSystemInstanceBuilder()
			},
			{
				typeof(LobSystemStruct).TypeHandle,
				new LobSystemBuilder()
			},
			{
				typeof(MethodInstanceStruct).TypeHandle,
				new MethodInstanceBuilder()
			},
			{
				typeof(MethodStruct).TypeHandle,
				new MethodBuilder()
			},
			{
				typeof(ParameterStruct).TypeHandle,
				new ParameterBuilder()
			},
			{
				typeof(TypeDescriptorStruct).TypeHandle,
				new TypeDescriptorBuilder()
			}
		};
	}
}
