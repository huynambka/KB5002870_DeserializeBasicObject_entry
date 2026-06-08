using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035E7 RID: 13799
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class Parameter : AccessControlledMetadataObject
	{
		// Token: 0x06020164 RID: 131428 RVA: 0x00B1CAB4 File Offset: 0x00B1ACB4
		internal Parameter(uint id, string name, bool isCached, int version, uint methodId, byte ordinalNumber, DirectionType direction, AdministrationMetadataCatalog metadataCatalog)
			: base(id, name, isCached, version, metadataCatalog)
		{
			this.methodId = methodId;
			if (this.methodId == 0U)
			{
				throw new ArgumentOutOfRangeException("methodId");
			}
			this.OrdinalNumber = ordinalNumber;
			this.Direction = direction;
		}

		// Token: 0x1700A499 RID: 42137
		// (get) Token: 0x06020165 RID: 131429 RVA: 0x00B1CAEE File Offset: 0x00B1ACEE
		public Method Method
		{
			get
			{
				return Method.GetById(this.methodId, this.MetadataCatalog);
			}
		}

		// Token: 0x1700A49A RID: 42138
		// (get) Token: 0x06020166 RID: 131430 RVA: 0x00B1CB01 File Offset: 0x00B1AD01
		// (set) Token: 0x06020167 RID: 131431 RVA: 0x00B1CB09 File Offset: 0x00B1AD09
		public byte OrdinalNumber
		{
			get
			{
				return this.ordinalNumber;
			}
			set
			{
				this.ordinalNumber = value;
			}
		}

		// Token: 0x1700A49B RID: 42139
		// (get) Token: 0x06020168 RID: 131432 RVA: 0x00B1CB14 File Offset: 0x00B1AD14
		public TypeDescriptor RootTypeDescriptor
		{
			get
			{
				TypeDescriptorStruct rootTypeDescriptorForParameter = this.MetadataCatalog.ServiceApplicationProxy.GetRootTypeDescriptorForParameter(base.Id, this.MetadataCatalog.PartitionId);
				if (rootTypeDescriptorForParameter != null)
				{
					this.rootTypeDescriptorId = rootTypeDescriptorForParameter.Id;
					return TypeDescriptor.GetById(this.rootTypeDescriptorId, this.MetadataCatalog);
				}
				this.rootTypeDescriptorId = 0U;
				return null;
			}
		}

		// Token: 0x1700A49C RID: 42140
		// (get) Token: 0x06020169 RID: 131433 RVA: 0x00B1CB6C File Offset: 0x00B1AD6C
		// (set) Token: 0x0602016A RID: 131434 RVA: 0x00B1CB74 File Offset: 0x00B1AD74
		public DirectionType Direction
		{
			get
			{
				return this.direction;
			}
			set
			{
				this.direction = value;
			}
		}

		// Token: 0x1700A49D RID: 42141
		// (get) Token: 0x0602016B RID: 131435 RVA: 0x00B1CB80 File Offset: 0x00B1AD80
		internal Type TypeReflectorType
		{
			get
			{
				Type type;
				try
				{
					type = Type.GetType(this.MetadataCatalog.ServiceApplicationProxy.GetTypeReflectorTypeNameForParameter((ParameterStruct)this.CreateStruct()), true);
				}
				catch (TypeLoadException)
				{
					throw new InvalidMetadataPropertyException("TypeReflectorTypeName", base.Name, base.GetType());
				}
				catch (FileNotFoundException)
				{
					throw new InvalidMetadataPropertyException("TypeReflectorTypeName", base.Name, base.GetType());
				}
				catch (FileLoadException)
				{
					throw new InvalidMetadataPropertyException("TypeReflectorTypeName", base.Name, base.GetType());
				}
				return type;
			}
		}

		// Token: 0x0602016C RID: 131436 RVA: 0x00B1CC24 File Offset: 0x00B1AE24
		public TypeDescriptor GetTypeDescriptorByNameAndLevel(string name, int level)
		{
			TypeDescriptorStruct[] typeDescriptorsByNameAndLevelForParameter = this.MetadataCatalog.ServiceApplicationProxy.GetTypeDescriptorsByNameAndLevelForParameter(name, base.Id, level, this.MetadataCatalog.PartitionId);
			if (typeDescriptorsByNameAndLevelForParameter.Length == 0 || (level < 0 && typeDescriptorsByNameAndLevelForParameter.Length > 1))
			{
				throw new MetadataObjectNotFoundException(typeof(TypeDescriptor), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptorAdmin_NotFoundByNameAndLevel"), new object[]
				{
					(level < 0) ? "?" : level.ToString(CultureInfo.CurrentCulture),
					name
				}));
			}
			if (typeDescriptorsByNameAndLevelForParameter.Length == 1 && level < 0)
			{
				return TypeDescriptor.CreateFrom(typeDescriptorsByNameAndLevelForParameter[0], this.MetadataCatalog);
			}
			foreach (TypeDescriptorStruct typeDescriptorStruct in typeDescriptorsByNameAndLevelForParameter)
			{
				if (Convert.ToInt32(this.MetadataCatalog.ServiceApplicationProxy.GetLevelForTypeDescriptor(typeDescriptorStruct)) == level)
				{
					return TypeDescriptor.CreateFrom(typeDescriptorStruct, this.MetadataCatalog);
				}
			}
			throw new MetadataObjectNotFoundException(typeof(TypeDescriptor), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptorAdmin_NotFoundByNameAndLevel"), new object[]
			{
				(level < 0) ? "?" : level.ToString(CultureInfo.CurrentCulture),
				name
			}));
		}

		// Token: 0x0602016D RID: 131437 RVA: 0x00B1CD64 File Offset: 0x00B1AF64
		public TypeDescriptor FindRootTypeDescriptor()
		{
			TypeDescriptorStruct rootTypeDescriptorForParameter = this.MetadataCatalog.ServiceApplicationProxy.GetRootTypeDescriptorForParameter(base.Id, this.MetadataCatalog.PartitionId);
			if (rootTypeDescriptorForParameter != null)
			{
				return TypeDescriptor.CreateFrom(rootTypeDescriptorForParameter, this.MetadataCatalog);
			}
			return null;
		}

		// Token: 0x0602016E RID: 131438 RVA: 0x00B1CDA4 File Offset: 0x00B1AFA4
		public TypeDescriptor CreateRootTypeDescriptor(string name, bool isCached, string typeName, string lobName, IdentifierReference identifierReference, FilterDescriptor filterDescriptor, TypeDescriptorFlags flags, AssociationReference associationReference, AdministrationMetadataCatalog metadataCatalog)
		{
			return TypeDescriptor.Create(name, isCached, typeName, lobName, identifierReference, filterDescriptor, flags, associationReference, this, null, metadataCatalog);
		}

		// Token: 0x0602016F RID: 131439 RVA: 0x00B1CDC7 File Offset: 0x00B1AFC7
		public bool IsReturnParameter()
		{
			return this.MetadataCatalog.ServiceApplicationProxy.IsParameterReferencedByMethodInstance(base.Id, this.MetadataCatalog.PartitionId);
		}

		// Token: 0x06020170 RID: 131440 RVA: 0x00B1CDEC File Offset: 0x00B1AFEC
		public static Parameter GetById(uint id, AdministrationMetadataCatalog metadataCatalog)
		{
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			ParameterStruct parameterById = metadataCatalog.ServiceApplicationProxy.GetParameterById(id, true, metadataCatalog.PartitionId);
			return Parameter.CreateFrom(parameterById, metadataCatalog);
		}

		// Token: 0x06020171 RID: 131441 RVA: 0x00B1CE24 File Offset: 0x00B1B024
		internal static Parameter Create(string name, bool isCached, DirectionType direction, Method method, AdministrationMetadataCatalog metadataCatalog)
		{
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[] { "Parameter" }), "name");
			}
			if (name.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[] { "Parameter" }), "name");
			}
			if (!Enum.IsDefined(typeof(DirectionType), direction))
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Parameter_DirectionInvalidException"), "direction");
			}
			ParameterStruct parameterStruct = new ParameterStruct(0U, name, isCached, 0, 0, direction, method.Id, 0U, metadataCatalog.PartitionId);
			ParameterStruct parameterStruct2 = (ParameterStruct)metadataCatalog.ServiceApplicationProxy.Create(parameterStruct, method.CreateStruct());
			metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return Parameter.CreateFrom(parameterStruct2, metadataCatalog);
		}

		// Token: 0x06020172 RID: 131442 RVA: 0x00B1CF34 File Offset: 0x00B1B134
		public override void Read()
		{
			ParameterStruct parameterById = this.MetadataCatalog.ServiceApplicationProxy.GetParameterById(base.Id, true, this.MetadataCatalog.PartitionId);
			this.ReadCommon(parameterById);
			if (this.methodId != parameterById.MethodId)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Parameter_MethodChanged"));
			}
		}

		// Token: 0x06020173 RID: 131443 RVA: 0x00B1CF90 File Offset: 0x00B1B190
		public static Parameter MergeXml(string xml, out string[] errors, PackageContents packageContents, Method method, string settingId)
		{
			if (xml == null)
			{
				throw new ArgumentNullException("xml");
			}
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
			}
			MetadataObjectStruct metadataObjectStruct = new ParameterStruct();
			method.MetadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, method.CreateStruct(), ref metadataObjectStruct, settingId);
			method.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return Parameter.CreateFrom((ParameterStruct)metadataObjectStruct, method.MetadataCatalog);
		}

		// Token: 0x06020174 RID: 131444 RVA: 0x00B1D020 File Offset: 0x00B1B220
		public static Parameter ReadXml(string xml, out string[] errors, PackageContents packageContents, Method method)
		{
			if (xml == null)
			{
				throw new ArgumentNullException("xml");
			}
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			MetadataObjectStruct metadataObjectStruct = new ParameterStruct();
			method.MetadataCatalog.ServiceApplicationProxy.ReadXml(xml, out errors, packageContents, method.CreateStruct(), ref metadataObjectStruct);
			method.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return Parameter.CreateFrom((ParameterStruct)metadataObjectStruct, method.MetadataCatalog);
		}

		// Token: 0x06020175 RID: 131445 RVA: 0x00B1D0AB File Offset: 0x00B1B2AB
		internal static Parameter CreateFrom(ParameterStruct parameterStruct, AdministrationMetadataCatalog metadataCatalog)
		{
			return new Parameter(parameterStruct.Id, parameterStruct.Name, parameterStruct.IsCached, parameterStruct.ObjectVersion, parameterStruct.MethodId, parameterStruct.OrdinalNumber, parameterStruct.Direction, metadataCatalog);
		}

		// Token: 0x06020176 RID: 131446 RVA: 0x00B1D0DD File Offset: 0x00B1B2DD
		internal override MetadataObjectStruct CreateStruct()
		{
			return new ParameterStruct(this);
		}

		// Token: 0x0401A44B RID: 107595
		private uint methodId;

		// Token: 0x0401A44C RID: 107596
		private byte ordinalNumber;

		// Token: 0x0401A44D RID: 107597
		private uint rootTypeDescriptorId;

		// Token: 0x0401A44E RID: 107598
		private DirectionType direction;
	}
}
