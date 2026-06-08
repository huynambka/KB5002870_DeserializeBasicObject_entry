using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static
{
	// Token: 0x0200384E RID: 14414
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class Parameter : MetadataObject, IParameterInternal, IParameter, IMetadataObject, IMetadataStruct
	{
		// Token: 0x06021407 RID: 136199 RVA: 0x00B883BF File Offset: 0x00B865BF
		internal Parameter(DatabaseBackedMetadataCatalog metadataCatalog)
			: base(metadataCatalog)
		{
			this.Initialize();
		}

		// Token: 0x06021408 RID: 136200 RVA: 0x00B883DC File Offset: 0x00B865DC
		internal static Parameter GetById(uint metadataObjectId, MaterializerFactory materializerFactory)
		{
			return (Parameter)materializerFactory.CreateParameterMaterializer().GetById(metadataObjectId);
		}

		// Token: 0x1700A830 RID: 43056
		// (get) Token: 0x06021409 RID: 136201 RVA: 0x00B883FC File Offset: 0x00B865FC
		public DirectionType Direction
		{
			get
			{
				return this.direction;
			}
		}

		// Token: 0x1700A831 RID: 43057
		// (get) Token: 0x0602140A RID: 136202 RVA: 0x00B88404 File Offset: 0x00B86604
		public byte OrdinalNumber
		{
			get
			{
				return this.ordinalNumber;
			}
		}

		// Token: 0x0602140B RID: 136203 RVA: 0x00B8840C File Offset: 0x00B8660C
		public IMethod GetMethod()
		{
			IMethodMaterializer methodMaterializer = base.MaterializerFactory.CreateMethodMaterializer();
			if (this.methodObjectCacheInvalidationStamp != methodMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.methodObjectCacheInvalidationStamp != methodMaterializer.ObjectCacheInvalidationStamp)
					{
						this.method = (Method)methodMaterializer.GetById(Convert.ToUInt32(this.method.Id, CultureInfo.InvariantCulture));
						this.methodObjectCacheInvalidationStamp = methodMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.method;
		}

		// Token: 0x0602140C RID: 136204 RVA: 0x00B884AC File Offset: 0x00B866AC
		public ITypeDescriptor GetRootTypeDescriptor()
		{
			ITypeDescriptorMaterializer typeDescriptorMaterializer = base.MaterializerFactory.CreateTypeDescriptorMaterializer();
			if (this.rootTypeDescriptorId == 0U || this.rootTypeDescriptorRelationshipCacheInvalidationStamp != typeDescriptorMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.rootTypeDescriptorId == 0U || this.rootTypeDescriptorRelationshipCacheInvalidationStamp != typeDescriptorMaterializer.RelationshipCacheInvalidationStamp)
					{
						this.rootTypeDescriptorId = typeDescriptorMaterializer.GetRootTypeDescriptorId((uint)base.Id);
						this.rootTypeDescriptorRelationshipCacheInvalidationStamp = typeDescriptorMaterializer.RelationshipCacheInvalidationStamp;
					}
				}
			}
			if (this.rootTypeDescriptorId != 0U)
			{
				if (this.rootTypeDescriptorObjectCacheInvalidationStamp != typeDescriptorMaterializer.ObjectCacheInvalidationStamp)
				{
					lock (this.syncRoot1)
					{
						if (this.rootTypeDescriptorObjectCacheInvalidationStamp != typeDescriptorMaterializer.ObjectCacheInvalidationStamp)
						{
							this.rootTypeDescriptor = (TypeDescriptor)typeDescriptorMaterializer.GetById(Convert.ToUInt32(this.rootTypeDescriptorId, CultureInfo.InvariantCulture));
							this.rootTypeDescriptorObjectCacheInvalidationStamp = typeDescriptorMaterializer.ObjectCacheInvalidationStamp;
							this.rootRuleConsidered = false;
						}
					}
				}
				return this.rootTypeDescriptor;
			}
			return null;
		}

		// Token: 0x0602140D RID: 136205 RVA: 0x00B885D0 File Offset: 0x00B867D0
		public object CreateDefaultInstance(IMethodInstance forMethodInstance)
		{
			return ParameterRuntime.Instance.CreateDefaultInstance(this, forMethodInstance);
		}

		// Token: 0x0602140E RID: 136206 RVA: 0x00B885DE File Offset: 0x00B867DE
		object IParameterInternal.CreateDefaultInstanceInternal(IMethodInstance forMethodInstance)
		{
			return ParameterRuntime.Instance.CreateDefaultInstanceInternal(this, forMethodInstance);
		}

		// Token: 0x1700A832 RID: 43058
		// (get) Token: 0x0602140F RID: 136207 RVA: 0x00B885EC File Offset: 0x00B867EC
		public ITypeReflector TypeReflector
		{
			get
			{
				if (!this.ruleInitialized && !this.rootRuleConsidered)
				{
					ITypeDescriptorInternal typeDescriptorInternal = this.GetRootTypeDescriptor() as ITypeDescriptorInternal;
					ILobSystem lobSystem = this.GetMethod().GetDataClass().GetLobSystem();
					if (typeDescriptorInternal.DoesChildrenContainRules || typeDescriptorInternal.Rules != null || RuleInterpretingTypeReflector.HasRulesForSystem(lobSystem, lobSystem.GetProperties()))
					{
						this.innerTypeReflector = this.typeReflector;
						this.typeReflector = new RuleInterpretingTypeReflector(this.typeReflector, lobSystem, lobSystem.GetProperties());
						this.ruleInitialized = true;
					}
					this.rootRuleConsidered = true;
				}
				return this.typeReflector;
			}
		}

		// Token: 0x1700A833 RID: 43059
		// (get) Token: 0x06021410 RID: 136208 RVA: 0x00B8867C File Offset: 0x00B8687C
		internal ITypeReflector InnerTypeReflector
		{
			get
			{
				if (this.innerTypeReflector == null)
				{
					this.innerTypeReflector = this.typeReflector;
				}
				return this.innerTypeReflector;
			}
		}

		// Token: 0x06021411 RID: 136209 RVA: 0x00B88698 File Offset: 0x00B86898
		protected new void Initialize()
		{
			this.method = null;
			this.methodObjectCacheInvalidationStamp = uint.MaxValue;
			this.rootTypeDescriptor = null;
			this.rootTypeDescriptorObjectCacheInvalidationStamp = uint.MaxValue;
			this.rootTypeDescriptorRelationshipCacheInvalidationStamp = uint.MaxValue;
			this.typeReflector = null;
			this.direction = DirectionType.In;
			this.ordinalNumber = 0;
		}

		// Token: 0x0401AF41 RID: 110401
		internal const string MethodFieldName = "method";

		// Token: 0x0401AF42 RID: 110402
		internal const string RootTypeDescriptorIdFieldName = "rootTypeDescriptorId";

		// Token: 0x0401AF43 RID: 110403
		internal const string OrdinalNumberFieldName = "ordinalNumber";

		// Token: 0x0401AF44 RID: 110404
		internal const string DirectionFieldName = "direction";

		// Token: 0x0401AF45 RID: 110405
		internal const string TypeReflectorFieldName = "typeReflector";

		// Token: 0x0401AF46 RID: 110406
		private object syncRoot1 = new object();

		// Token: 0x0401AF47 RID: 110407
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private byte ordinalNumber;

		// Token: 0x0401AF48 RID: 110408
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private DirectionType direction;

		// Token: 0x0401AF49 RID: 110409
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private ITypeReflector typeReflector;

		// Token: 0x0401AF4A RID: 110410
		private ITypeReflector innerTypeReflector;

		// Token: 0x0401AF4B RID: 110411
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private Method method;

		// Token: 0x0401AF4C RID: 110412
		private uint methodObjectCacheInvalidationStamp;

		// Token: 0x0401AF4D RID: 110413
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private uint rootTypeDescriptorId;

		// Token: 0x0401AF4E RID: 110414
		private TypeDescriptor rootTypeDescriptor;

		// Token: 0x0401AF4F RID: 110415
		private uint rootTypeDescriptorRelationshipCacheInvalidationStamp;

		// Token: 0x0401AF50 RID: 110416
		private uint rootTypeDescriptorObjectCacheInvalidationStamp;

		// Token: 0x0401AF51 RID: 110417
		private bool ruleInitialized;

		// Token: 0x0401AF52 RID: 110418
		private bool rootRuleConsidered;
	}
}
