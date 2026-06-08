using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static
{
	// Token: 0x0200384F RID: 14415
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class TypeDescriptor : MetadataObject, ITypeDescriptor, IMetadataObject, IMetadataStruct, ITypeDescriptorInternal
	{
		// Token: 0x06021412 RID: 136210 RVA: 0x00B886D2 File Offset: 0x00B868D2
		internal TypeDescriptor(DatabaseBackedMetadataCatalog metadataCatalog)
			: base(metadataCatalog)
		{
			this.Initialize();
		}

		// Token: 0x06021413 RID: 136211 RVA: 0x00B886EC File Offset: 0x00B868EC
		internal static TypeDescriptor GetById(uint metadataObjectId, MaterializerFactory materializerFactory)
		{
			return (TypeDescriptor)materializerFactory.CreateTypeDescriptorMaterializer().GetById(metadataObjectId);
		}

		// Token: 0x1700A834 RID: 43060
		// (get) Token: 0x06021414 RID: 136212 RVA: 0x00B8870C File Offset: 0x00B8690C
		public string TypeName
		{
			get
			{
				return this.typeName;
			}
		}

		// Token: 0x1700A835 RID: 43061
		// (get) Token: 0x06021415 RID: 136213 RVA: 0x00B88714 File Offset: 0x00B86914
		public string InterpretedTypeName
		{
			get
			{
				return this.typeName;
			}
		}

		// Token: 0x1700A836 RID: 43062
		// (get) Token: 0x06021416 RID: 136214 RVA: 0x00B8871C File Offset: 0x00B8691C
		public string LobName
		{
			get
			{
				return this.lobName;
			}
		}

		// Token: 0x1700A837 RID: 43063
		// (get) Token: 0x06021417 RID: 136215 RVA: 0x00B88724 File Offset: 0x00B86924
		public bool IsReadOnly
		{
			get
			{
				return (short)(this.Flags & TypeDescriptorFlags.ReadOnly) == 16;
			}
		}

		// Token: 0x1700A838 RID: 43064
		// (get) Token: 0x06021418 RID: 136216 RVA: 0x00B88734 File Offset: 0x00B86934
		public bool ContainsReadOnly
		{
			get
			{
				return (this.flags & 4096) == 4096;
			}
		}

		// Token: 0x1700A839 RID: 43065
		// (get) Token: 0x06021419 RID: 136217 RVA: 0x00B8874A File Offset: 0x00B8694A
		public TypeDescriptorFlags Flags
		{
			get
			{
				return (TypeDescriptorFlags)this.flags;
			}
		}

		// Token: 0x1700A83A RID: 43066
		// (get) Token: 0x0602141A RID: 136218 RVA: 0x00B88752 File Offset: 0x00B86952
		public bool IsCollection
		{
			get
			{
				return (this.flags & 8) == 8;
			}
		}

		// Token: 0x1700A83B RID: 43067
		// (get) Token: 0x0602141B RID: 136219 RVA: 0x00B88760 File Offset: 0x00B86960
		public bool IsSortInput
		{
			get
			{
				return (this.flags & 64) == 64;
			}
		}

		// Token: 0x1700A83C RID: 43068
		// (get) Token: 0x0602141C RID: 136220 RVA: 0x00B88770 File Offset: 0x00B86970
		public bool ContainsIdentifier
		{
			get
			{
				return (this.flags & 16384) == 16384;
			}
		}

		// Token: 0x1700A83D RID: 43069
		// (get) Token: 0x0602141D RID: 136221 RVA: 0x00B88786 File Offset: 0x00B86986
		public bool ContainsFilterDescriptor
		{
			get
			{
				return (this.flags & 8192) == 8192;
			}
		}

		// Token: 0x0602141E RID: 136222 RVA: 0x00B8879C File Offset: 0x00B8699C
		public IParameter GetParameter()
		{
			IParameterMaterializer parameterMaterializer = base.MaterializerFactory.CreateParameterMaterializer();
			if (this.parameterObjectCacheInvalidationStamp != parameterMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.parameterObjectCacheInvalidationStamp != parameterMaterializer.ObjectCacheInvalidationStamp)
					{
						this.parameter = (Parameter)parameterMaterializer.GetById(Convert.ToUInt32(this.parameter.Id, CultureInfo.InvariantCulture));
						this.parameterObjectCacheInvalidationStamp = parameterMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.parameter;
		}

		// Token: 0x0602141F RID: 136223 RVA: 0x00B8883C File Offset: 0x00B86A3C
		public ITypeDescriptorCollection GetChildTypeDescriptors()
		{
			uint[] array = null;
			ITypeDescriptorMaterializer typeDescriptorMaterializer = base.MaterializerFactory.CreateTypeDescriptorMaterializer();
			if (this.childTypeDescriptors == null || this.childTypeDescriptorRelationshipCacheInvalidationStamp != typeDescriptorMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.childTypeDescriptors == null || this.childTypeDescriptorRelationshipCacheInvalidationStamp != typeDescriptorMaterializer.RelationshipCacheInvalidationStamp)
					{
						array = typeDescriptorMaterializer.GetChildTypeDescriptorIds((uint)base.Id);
						this.childTypeDescriptorRelationshipCacheInvalidationStamp = typeDescriptorMaterializer.RelationshipCacheInvalidationStamp;
						this.childTypeDescriptors = null;
					}
				}
			}
			if (this.childTypeDescriptors == null || this.childTypeDescriptorObjectCacheInvalidationStamp != typeDescriptorMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.childTypeDescriptors == null || this.childTypeDescriptorObjectCacheInvalidationStamp != typeDescriptorMaterializer.ObjectCacheInvalidationStamp)
					{
						if (array == null)
						{
							array = typeDescriptorMaterializer.GetChildTypeDescriptorIds((uint)base.Id);
						}
						this.childTypeDescriptors = typeDescriptorMaterializer.GetTypeDescriptorCollection(array);
						this.childTypeDescriptorObjectCacheInvalidationStamp = typeDescriptorMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.childTypeDescriptors;
		}

		// Token: 0x06021420 RID: 136224 RVA: 0x00B8895C File Offset: 0x00B86B5C
		public IIdentifier GetIdentifier()
		{
			if (this.identifier != null)
			{
				IIdentifierMaterializer identifierMaterializer = base.MaterializerFactory.CreateIdentifierMaterializer();
				if (this.identifierObjectCacheInvalidationStamp != identifierMaterializer.ObjectCacheInvalidationStamp)
				{
					lock (this.syncRoot1)
					{
						if (this.identifierObjectCacheInvalidationStamp != identifierMaterializer.ObjectCacheInvalidationStamp)
						{
							this.identifier = (Identifier)identifierMaterializer.GetById(Convert.ToUInt32(this.identifier.Id, CultureInfo.InvariantCulture));
							this.identifierObjectCacheInvalidationStamp = identifierMaterializer.ObjectCacheInvalidationStamp;
						}
						goto IL_00B5;
					}
					goto IL_0087;
				}
				IL_00B5:
				return this.identifier;
			}
			IL_0087:
			if (!this.ContainsIdentifier)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_TypeDescriptor_cs0"));
			}
			throw new InvalidMetadataObjectException(this, "IdentifierId", ExceptionHelper.Instance);
		}

		// Token: 0x06021421 RID: 136225 RVA: 0x00B88A34 File Offset: 0x00B86C34
		public IFilterDescriptor GetFilterDescriptor()
		{
			if (this.filterDescriptorId > 0U && this.filterDescriptorId < 2147483647U)
			{
				return (IFilterDescriptor)base.MaterializerFactory.CreateFilterDescriptorMaterializer().GetById(this.filterDescriptorId);
			}
			if (!this.ContainsFilterDescriptor)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_TypeDescriptor_cs1"));
			}
			throw new InvalidMetadataObjectException(this, "FilterDescriptorId", ExceptionHelper.Instance);
		}

		// Token: 0x06021422 RID: 136226 RVA: 0x00B88AA8 File Offset: 0x00B86CA8
		public IAssociation GetAssociation()
		{
			if (this.associationId > 0U && this.associationId < 2147483647U)
			{
				return (IAssociation)base.MaterializerFactory.CreateAssociationMaterializer().GetById(this.associationId);
			}
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_NoAssociation"), new object[]
			{
				base.Name,
				this.GetParameter().Name,
				this.GetParameter().GetMethod().Name
			}));
		}

		// Token: 0x06021423 RID: 136227 RVA: 0x00B88B40 File Offset: 0x00B86D40
		public ITypeDescriptor GetParentTypeDescriptor()
		{
			if (this.parentTypeDescriptorId != 0U)
			{
				ITypeDescriptorMaterializer typeDescriptorMaterializer = base.MaterializerFactory.CreateTypeDescriptorMaterializer();
				if (this.parentTypeDescriptorObjectCacheInvalidationStamp != typeDescriptorMaterializer.ObjectCacheInvalidationStamp)
				{
					lock (this.syncRoot1)
					{
						if (this.parentTypeDescriptorObjectCacheInvalidationStamp != typeDescriptorMaterializer.ObjectCacheInvalidationStamp)
						{
							this.parentTypeDescriptor = (TypeDescriptor)typeDescriptorMaterializer.GetById(Convert.ToUInt32(this.parentTypeDescriptorId, CultureInfo.InvariantCulture));
							this.parentTypeDescriptorObjectCacheInvalidationStamp = typeDescriptorMaterializer.ObjectCacheInvalidationStamp;
						}
						goto IL_0099;
					}
					goto IL_007F;
				}
				IL_0099:
				return this.parentTypeDescriptor;
			}
			IL_007F:
			throw new MetadataObjectNotFoundException(typeof(TypeDescriptor), "ParentTypeDescriptorId", ExceptionHelper.Instance);
		}

		// Token: 0x06021424 RID: 136228 RVA: 0x00B88BFC File Offset: 0x00B86DFC
		public bool IsRoot()
		{
			bool flag = false;
			if (this.parentTypeDescriptorId == 0U)
			{
				flag = true;
			}
			else if (this.parentTypeDescriptorId > 0U && this.parentTypeDescriptorId < 2147483647U)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06021425 RID: 136229 RVA: 0x00B88C30 File Offset: 0x00B86E30
		public bool IsLeaf()
		{
			ITypeDescriptorMaterializer typeDescriptorMaterializer = base.MaterializerFactory.CreateTypeDescriptorMaterializer();
			if (this.childTypeDescriptors == null || this.childTypeDescriptorRelationshipCacheInvalidationStamp != typeDescriptorMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.childTypeDescriptors == null || this.childTypeDescriptorRelationshipCacheInvalidationStamp != typeDescriptorMaterializer.RelationshipCacheInvalidationStamp)
					{
						uint[] childTypeDescriptorIds = typeDescriptorMaterializer.GetChildTypeDescriptorIds((uint)base.Id);
						this.childTypeDescriptorRelationshipCacheInvalidationStamp = typeDescriptorMaterializer.RelationshipCacheInvalidationStamp;
						this.childTypeDescriptors = typeDescriptorMaterializer.GetTypeDescriptorCollection(childTypeDescriptorIds);
					}
				}
			}
			return this.childTypeDescriptors.Count == 0;
		}

		// Token: 0x1700A83E RID: 43070
		// (get) Token: 0x06021426 RID: 136230 RVA: 0x00B88CDC File Offset: 0x00B86EDC
		public bool IsIdentifierSet
		{
			get
			{
				return this.identifier != null;
			}
		}

		// Token: 0x1700A83F RID: 43071
		// (get) Token: 0x06021427 RID: 136231 RVA: 0x00B88CEC File Offset: 0x00B86EEC
		public bool IsFilterDescriptorSet
		{
			get
			{
				PortalLog.EnterFunctionTag(0, ULSCat.msoulscat_WSS_General, "TypeDescriptor.IsFilterDescriptorSet");
				bool flag = this.filterDescriptorId != 0U;
				PortalLog.LeaveFunctionTag(0, ULSCat.msoulscat_WSS_General, "TypeDescriptor.IsFilterDescriptorSet");
				return flag;
			}
		}

		// Token: 0x1700A840 RID: 43072
		// (get) Token: 0x06021428 RID: 136232 RVA: 0x00B88D27 File Offset: 0x00B86F27
		public bool IsAssociationSet
		{
			get
			{
				return this.associationId > 0U;
			}
		}

		// Token: 0x06021429 RID: 136233 RVA: 0x00B88D34 File Offset: 0x00B86F34
		public bool TryGetDefaultValue(IMethodInstance forMethodInstance, out object value)
		{
			if (forMethodInstance == null)
			{
				throw new ArgumentNullException("forMethodInstance");
			}
			IDefaultValueMaterializer defaultValueMaterializer = base.MaterializerFactory.CreateDefaultValueMaterializer();
			if (this.defaultValuesByMethodInstanceId == null || this.defaultValuesCacheInvalidationStamp != defaultValueMaterializer.CacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.defaultValuesByMethodInstanceId == null || this.defaultValuesCacheInvalidationStamp != defaultValueMaterializer.CacheInvalidationStamp)
					{
						this.defaultValuesByMethodInstanceId = defaultValueMaterializer.GetDefaultValuesForTypeDescriptor((uint)base.Id);
						this.defaultValuesCacheInvalidationStamp = defaultValueMaterializer.CacheInvalidationStamp;
					}
				}
				Parameter parameter = this.GetParameter() as Parameter;
				Type dotNetType = parameter.InnerTypeReflector.GetDotNetType(this);
				foreach (object obj2 in this.defaultValuesByMethodInstanceId.Values)
				{
					if (obj2 != null && !dotNetType.IsAssignableFrom(obj2.GetType()))
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_TypeDescriptor_cs2"), new object[] { base.Id, base.Name }), this, "TypeName", ExceptionHelper.Instance);
					}
				}
			}
			if (this.defaultValuesByMethodInstanceId.Contains((uint)forMethodInstance.Id))
			{
				value = this.defaultValuesByMethodInstanceId[(uint)forMethodInstance.Id];
				return true;
			}
			value = null;
			return false;
		}

		// Token: 0x0602142A RID: 136234 RVA: 0x00B88ED4 File Offset: 0x00B870D4
		ITypeDescriptorCollection ITypeDescriptorInternal.GetTypeDescriptorsWithIdentifiers()
		{
			return TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(this);
		}

		// Token: 0x0602142B RID: 136235 RVA: 0x00B88EE1 File Offset: 0x00B870E1
		ITypeDescriptorCollection ITypeDescriptorInternal.GetTypeDescriptorsRecursive()
		{
			return TypeDescriptorRuntime.Instance.GetTypeDescriptorsRecursive(this);
		}

		// Token: 0x0602142C RID: 136236 RVA: 0x00B88EEE File Offset: 0x00B870EE
		ITypeDescriptorCollection ITypeDescriptorInternal.GetTypeDescriptorsRecursive(Filter filterDelegate)
		{
			return TypeDescriptorRuntime.Instance.GetTypeDescriptorsRecursive(this, filterDelegate);
		}

		// Token: 0x0602142D RID: 136237 RVA: 0x00B88F14 File Offset: 0x00B87114
		ITypeDescriptorCollection ITypeDescriptorInternal.GetLeaves()
		{
			return TypeDescriptorRuntime.Instance.GetTypeDescriptorsRecursive(this, (ITypeDescriptor candidate) => base.Id == candidate.Id || candidate.IsLeaf());
		}

		// Token: 0x1700A841 RID: 43073
		// (get) Token: 0x0602142E RID: 136238 RVA: 0x00B88F2D File Offset: 0x00B8712D
		// (set) Token: 0x0602142F RID: 136239 RVA: 0x00B88F35 File Offset: 0x00B87135
		MemberInfo ITypeDescriptorInternal.ReflectionMemberInfo
		{
			get
			{
				return this.memberInfo;
			}
			set
			{
				this.memberInfo = value;
			}
		}

		// Token: 0x1700A842 RID: 43074
		// (get) Token: 0x06021430 RID: 136240 RVA: 0x00B88F3E File Offset: 0x00B8713E
		// (set) Token: 0x06021431 RID: 136241 RVA: 0x00B88F46 File Offset: 0x00B87146
		Type ITypeDescriptorInternal.ResolvedType
		{
			get
			{
				return this.resolvedType;
			}
			set
			{
				this.resolvedType = value;
			}
		}

		// Token: 0x1700A843 RID: 43075
		// (get) Token: 0x06021432 RID: 136242 RVA: 0x00B88F4F File Offset: 0x00B8714F
		// (set) Token: 0x06021433 RID: 136243 RVA: 0x00B88F57 File Offset: 0x00B87157
		InterpretedRule[] ITypeDescriptorInternal.Rules
		{
			get
			{
				return this.rules;
			}
			set
			{
			}
		}

		// Token: 0x1700A844 RID: 43076
		// (get) Token: 0x06021434 RID: 136244 RVA: 0x00B88F59 File Offset: 0x00B87159
		bool ITypeDescriptorInternal.DoesChildrenContainRules
		{
			get
			{
				return (this.flags & 2048) == 2048;
			}
		}

		// Token: 0x06021435 RID: 136245 RVA: 0x00B88F70 File Offset: 0x00B87170
		protected new void Initialize()
		{
			this.typeName = null;
			this.lobName = null;
			this.flags = 0;
			this.rules = null;
			this.parameter = null;
			this.parameterObjectCacheInvalidationStamp = uint.MaxValue;
			this.parentTypeDescriptorId = 0U;
			this.parentTypeDescriptor = null;
			this.parentTypeDescriptorObjectCacheInvalidationStamp = uint.MaxValue;
			this.identifier = null;
			this.identifierObjectCacheInvalidationStamp = uint.MaxValue;
			this.filterDescriptorId = 0U;
			this.associationId = 0U;
			this.childTypeDescriptors = null;
			this.childTypeDescriptorRelationshipCacheInvalidationStamp = uint.MaxValue;
			this.childTypeDescriptorObjectCacheInvalidationStamp = uint.MaxValue;
			this.defaultValuesByMethodInstanceId = null;
			this.defaultValuesCacheInvalidationStamp = uint.MaxValue;
		}

		// Token: 0x0401AF53 RID: 110419
		internal const string ParameterFieldName = "parameter";

		// Token: 0x0401AF54 RID: 110420
		internal const string ParentTypeDescriptorIdFieldName = "parentTypeDescriptorId";

		// Token: 0x0401AF55 RID: 110421
		internal const string TypeNameFieldName = "typeName";

		// Token: 0x0401AF56 RID: 110422
		internal const string LobNameFieldName = "lobName";

		// Token: 0x0401AF57 RID: 110423
		internal const string IdentifierFieldName = "identifier";

		// Token: 0x0401AF58 RID: 110424
		internal const string UnboundIdentifierNameFieldName = "unboundIdentifierName";

		// Token: 0x0401AF59 RID: 110425
		internal const string UnboundIdentifierEntityNameFieldName = "unboundIdentifierEntityName";

		// Token: 0x0401AF5A RID: 110426
		internal const string UnboundIdentifierEntityNamespaceFieldName = "unboundIdentifierEntityNamespace";

		// Token: 0x0401AF5B RID: 110427
		internal const string FilterDescriptorIdFieldName = "filterDescriptorId";

		// Token: 0x0401AF5C RID: 110428
		internal const string AssociationIdFieldName = "associationId";

		// Token: 0x0401AF5D RID: 110429
		internal const string AssociationNameFieldName = "associationName";

		// Token: 0x0401AF5E RID: 110430
		internal const string AssociationEntityNameFieldName = "associationEntityName";

		// Token: 0x0401AF5F RID: 110431
		internal const string AssociationEntityNamespaceFieldName = "associationEntityNamespace";

		// Token: 0x0401AF60 RID: 110432
		internal const string FlagsFieldName = "flags";

		// Token: 0x0401AF61 RID: 110433
		internal const string RulesFieldName = "rules";

		// Token: 0x0401AF62 RID: 110434
		private object syncRoot1 = new object();

		// Token: 0x0401AF63 RID: 110435
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private string typeName;

		// Token: 0x0401AF64 RID: 110436
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private string lobName;

		// Token: 0x0401AF65 RID: 110437
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private short flags;

		// Token: 0x0401AF66 RID: 110438
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private InterpretedRule[] rules;

		// Token: 0x0401AF67 RID: 110439
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private Parameter parameter;

		// Token: 0x0401AF68 RID: 110440
		private uint parameterObjectCacheInvalidationStamp;

		// Token: 0x0401AF69 RID: 110441
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private uint parentTypeDescriptorId;

		// Token: 0x0401AF6A RID: 110442
		private TypeDescriptor parentTypeDescriptor;

		// Token: 0x0401AF6B RID: 110443
		private uint parentTypeDescriptorObjectCacheInvalidationStamp;

		// Token: 0x0401AF6C RID: 110444
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private Identifier identifier;

		// Token: 0x0401AF6D RID: 110445
		private uint identifierObjectCacheInvalidationStamp;

		// Token: 0x0401AF6E RID: 110446
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private uint filterDescriptorId;

		// Token: 0x0401AF6F RID: 110447
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private uint associationId;

		// Token: 0x0401AF70 RID: 110448
		private Microsoft.SharePoint.BusinessData.MetadataModel.Collections.TypeDescriptorCollection childTypeDescriptors;

		// Token: 0x0401AF71 RID: 110449
		private uint childTypeDescriptorRelationshipCacheInvalidationStamp;

		// Token: 0x0401AF72 RID: 110450
		private uint childTypeDescriptorObjectCacheInvalidationStamp;

		// Token: 0x0401AF73 RID: 110451
		private IDictionary defaultValuesByMethodInstanceId;

		// Token: 0x0401AF74 RID: 110452
		private uint defaultValuesCacheInvalidationStamp;

		// Token: 0x0401AF75 RID: 110453
		private MemberInfo memberInfo;

		// Token: 0x0401AF76 RID: 110454
		private Type resolvedType;
	}
}
