using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static
{
	// Token: 0x0200384D RID: 14413
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class Method : MetadataObject, IMethodInternal, IMethod, IMetadataObject, IMetadataStruct
	{
		// Token: 0x060213F8 RID: 136184 RVA: 0x00B87C89 File Offset: 0x00B85E89
		internal Method(DatabaseBackedMetadataCatalog metadataCatalog)
			: base(metadataCatalog)
		{
			this.Initialize();
		}

		// Token: 0x060213F9 RID: 136185 RVA: 0x00B87CA4 File Offset: 0x00B85EA4
		internal static Method GetById(uint methodId, MaterializerFactory materializerFactory)
		{
			return (Method)materializerFactory.CreateMethodMaterializer().GetById(methodId);
		}

		// Token: 0x1700A82E RID: 43054
		// (get) Token: 0x060213FA RID: 136186 RVA: 0x00B87CC4 File Offset: 0x00B85EC4
		public bool IsStatic
		{
			get
			{
				return this.isStatic;
			}
		}

		// Token: 0x1700A82F RID: 43055
		// (get) Token: 0x060213FB RID: 136187 RVA: 0x00B87CCC File Offset: 0x00B85ECC
		public string LobName
		{
			get
			{
				return this.lobName;
			}
		}

		// Token: 0x060213FC RID: 136188 RVA: 0x00B87CD4 File Offset: 0x00B85ED4
		public IDataClass GetDataClass()
		{
			IDataClassMaterializer dataClassMaterializer = base.MaterializerFactory.CreateDataClassMaterializer();
			if (this.dataClassObjectCacheInvalidationStamp != dataClassMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.dataClassObjectCacheInvalidationStamp != dataClassMaterializer.ObjectCacheInvalidationStamp)
					{
						this.dataClass = (DataClass)dataClassMaterializer.GetById(Convert.ToUInt32(this.dataClass.Id, CultureInfo.InvariantCulture));
						this.dataClassObjectCacheInvalidationStamp = dataClassMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.dataClass;
		}

		// Token: 0x060213FD RID: 136189 RVA: 0x00B87D74 File Offset: 0x00B85F74
		public INamedMethodInstanceDictionary GetMethodInstances()
		{
			uint[] array = null;
			IMethodInstanceMaterializer methodInstanceMaterializer = base.MaterializerFactory.CreateMethodInstanceMaterializer();
			if (this.methodInstances == null || this.methodInstanceRelationshipCacheInvalidationStamp != methodInstanceMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.methodInstances == null || this.methodInstanceRelationshipCacheInvalidationStamp != methodInstanceMaterializer.RelationshipCacheInvalidationStamp)
					{
						array = methodInstanceMaterializer.GetMethodInstanceIdsForMethod((uint)base.Id);
						this.methodInstanceRelationshipCacheInvalidationStamp = methodInstanceMaterializer.RelationshipCacheInvalidationStamp;
						this.methodInstances = null;
					}
				}
			}
			if (this.methodInstances == null || this.methodInstanceObjectCacheInvalidationStamp != methodInstanceMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.methodInstances == null || this.methodInstanceObjectCacheInvalidationStamp != methodInstanceMaterializer.ObjectCacheInvalidationStamp)
					{
						if (array == null)
						{
							array = methodInstanceMaterializer.GetMethodInstanceIdsForMethod((uint)base.Id);
						}
						this.methodInstances = methodInstanceMaterializer.GetNamedMethodInstanceDictionary(array);
						this.methodInstanceObjectCacheInvalidationStamp = methodInstanceMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.methodInstances;
		}

		// Token: 0x060213FE RID: 136190 RVA: 0x00B87E94 File Offset: 0x00B86094
		public IParameterCollection GetParameters()
		{
			uint[] array = null;
			IParameterMaterializer parameterMaterializer = base.MaterializerFactory.CreateParameterMaterializer();
			if (this.parameters == null || this.parameterRelationshipCacheInvalidationStamp != parameterMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.parameters == null || this.parameterRelationshipCacheInvalidationStamp != parameterMaterializer.RelationshipCacheInvalidationStamp)
					{
						array = parameterMaterializer.GetParameterIdsForMethod((uint)base.Id);
						this.parameterRelationshipCacheInvalidationStamp = parameterMaterializer.RelationshipCacheInvalidationStamp;
						this.parameters = null;
					}
				}
			}
			if (this.parameters == null || this.parameterObjectCacheInvalidationStamp != parameterMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.parameters == null || this.parameterObjectCacheInvalidationStamp != parameterMaterializer.ObjectCacheInvalidationStamp)
					{
						if (array == null)
						{
							array = parameterMaterializer.GetParameterIdsForMethod((uint)base.Id);
						}
						this.parameters = parameterMaterializer.GetParameterCollection(array);
						this.parameterObjectCacheInvalidationStamp = parameterMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.parameters;
		}

		// Token: 0x060213FF RID: 136191 RVA: 0x00B87FB4 File Offset: 0x00B861B4
		IParameterCollection IMethodInternal.GetNonReturnParameters()
		{
			return MethodRuntime.Instance.GetNonReturnParameters(this);
		}

		// Token: 0x06021400 RID: 136192 RVA: 0x00B87FC4 File Offset: 0x00B861C4
		public IFilterDescriptorCollection GetFilterDescriptors()
		{
			uint[] array = null;
			IFilterDescriptorMaterializer filterDescriptorMaterializer = base.MaterializerFactory.CreateFilterDescriptorMaterializer();
			if (this.filterDescriptors == null || this.filterDescriptorRelationshipCacheInvalidationStamp != filterDescriptorMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.filterDescriptors == null || this.filterDescriptorRelationshipCacheInvalidationStamp != filterDescriptorMaterializer.RelationshipCacheInvalidationStamp)
					{
						array = filterDescriptorMaterializer.GetFilterDescriptorIdsForMethod((uint)base.Id);
						this.filterDescriptorRelationshipCacheInvalidationStamp = filterDescriptorMaterializer.RelationshipCacheInvalidationStamp;
						this.filterDescriptors = null;
					}
				}
			}
			if (this.filterDescriptors == null || this.filterDescriptorObjectCacheInvalidationStamp != filterDescriptorMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.filterDescriptors == null || this.filterDescriptorObjectCacheInvalidationStamp != filterDescriptorMaterializer.ObjectCacheInvalidationStamp)
					{
						if (array == null)
						{
							array = filterDescriptorMaterializer.GetFilterDescriptorIdsForMethod((uint)base.Id);
						}
						this.filterDescriptors = filterDescriptorMaterializer.GetUserInputFilterDescriptorCollection(array);
						this.filterDescriptorObjectCacheInvalidationStamp = filterDescriptorMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.filterDescriptors;
		}

		// Token: 0x06021401 RID: 136193 RVA: 0x00B880E4 File Offset: 0x00B862E4
		public IFilterDescriptorCollection GetSystemFilterDescriptors()
		{
			uint[] array = null;
			IFilterDescriptorMaterializer filterDescriptorMaterializer = base.MaterializerFactory.CreateFilterDescriptorMaterializer();
			if (this.systemFilterDescriptors == null || this.filterDescriptorRelationshipCacheInvalidationStamp != filterDescriptorMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.systemFilterDescriptors == null || this.filterDescriptorRelationshipCacheInvalidationStamp != filterDescriptorMaterializer.RelationshipCacheInvalidationStamp)
					{
						array = filterDescriptorMaterializer.GetFilterDescriptorIdsForMethod((uint)base.Id);
						this.filterDescriptorRelationshipCacheInvalidationStamp = filterDescriptorMaterializer.RelationshipCacheInvalidationStamp;
						this.systemFilterDescriptors = null;
					}
				}
			}
			if (this.systemFilterDescriptors == null || this.filterDescriptorObjectCacheInvalidationStamp != filterDescriptorMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.systemFilterDescriptors == null || this.filterDescriptorObjectCacheInvalidationStamp != filterDescriptorMaterializer.ObjectCacheInvalidationStamp)
					{
						if (array == null)
						{
							array = filterDescriptorMaterializer.GetFilterDescriptorIdsForMethod((uint)base.Id);
						}
						this.systemFilterDescriptors = filterDescriptorMaterializer.GetSystemFilterDescriptorCollection(array);
						this.filterDescriptorObjectCacheInvalidationStamp = filterDescriptorMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.systemFilterDescriptors;
		}

		// Token: 0x06021402 RID: 136194 RVA: 0x00B88204 File Offset: 0x00B86404
		IFilterDescriptorCollection IMethodInternal.GetAllFilterDescriptors()
		{
			uint[] array = null;
			IFilterDescriptorMaterializer filterDescriptorMaterializer = base.MaterializerFactory.CreateFilterDescriptorMaterializer();
			if (this.allFilterDescriptors == null || this.filterDescriptorRelationshipCacheInvalidationStamp != filterDescriptorMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.allFilterDescriptors == null || this.filterDescriptorRelationshipCacheInvalidationStamp != filterDescriptorMaterializer.RelationshipCacheInvalidationStamp)
					{
						array = filterDescriptorMaterializer.GetFilterDescriptorIdsForMethod((uint)base.Id);
						this.filterDescriptorRelationshipCacheInvalidationStamp = filterDescriptorMaterializer.RelationshipCacheInvalidationStamp;
						this.allFilterDescriptors = null;
					}
				}
			}
			if (this.allFilterDescriptors == null || this.filterDescriptorObjectCacheInvalidationStamp != filterDescriptorMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.allFilterDescriptors == null || this.filterDescriptorObjectCacheInvalidationStamp != filterDescriptorMaterializer.ObjectCacheInvalidationStamp)
					{
						if (array == null)
						{
							array = filterDescriptorMaterializer.GetFilterDescriptorIdsForMethod((uint)base.Id);
						}
						this.allFilterDescriptors = filterDescriptorMaterializer.GetAllFilterDescriptorCollection(array);
						this.filterDescriptorObjectCacheInvalidationStamp = filterDescriptorMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.allFilterDescriptors;
		}

		// Token: 0x06021403 RID: 136195 RVA: 0x00B88324 File Offset: 0x00B86524
		public IFilterCollection GetFilters(IMethodInstance methodInstance)
		{
			return MethodRuntime.Instance.GetFilters(this, methodInstance);
		}

		// Token: 0x06021404 RID: 136196 RVA: 0x00B88332 File Offset: 0x00B86532
		public object[] CreateDefaultParameterInstances(IMethodInstance forMethodInstance)
		{
			return MethodRuntime.Instance.CreateDefaultParameterInstances(this, forMethodInstance);
		}

		// Token: 0x06021405 RID: 136197 RVA: 0x00B88340 File Offset: 0x00B86540
		object[] IMethodInternal.CreateDefaultParameterInstancesInternal(IMethodInstance forMethodInstance, IParameterCollection nonReturnParameters)
		{
			return MethodRuntime.Instance.CreateDefaultParameterInstancesInternal(this, forMethodInstance, nonReturnParameters);
		}

		// Token: 0x06021406 RID: 136198 RVA: 0x00B88350 File Offset: 0x00B86550
		protected new void Initialize()
		{
			this.isStatic = true;
			this.lobName = null;
			this.dataClass = null;
			this.dataClassObjectCacheInvalidationStamp = uint.MaxValue;
			this.methodInstances = null;
			this.methodInstanceRelationshipCacheInvalidationStamp = uint.MaxValue;
			this.methodInstanceObjectCacheInvalidationStamp = uint.MaxValue;
			this.filterDescriptors = null;
			this.systemFilterDescriptors = null;
			this.filterDescriptorRelationshipCacheInvalidationStamp = uint.MaxValue;
			this.filterDescriptorObjectCacheInvalidationStamp = uint.MaxValue;
			this.parameters = null;
			this.parameterRelationshipCacheInvalidationStamp = uint.MaxValue;
			this.parameterObjectCacheInvalidationStamp = uint.MaxValue;
		}

		// Token: 0x0401AF2D RID: 110381
		internal const string ProxyPropertyName = "Proxy";

		// Token: 0x0401AF2E RID: 110382
		internal const string DataClassFieldName = "dataClass";

		// Token: 0x0401AF2F RID: 110383
		internal const string IsStaticFieldName = "isStatic";

		// Token: 0x0401AF30 RID: 110384
		internal const string LobNameFieldName = "lobName";

		// Token: 0x0401AF31 RID: 110385
		private object syncRoot1 = new object();

		// Token: 0x0401AF32 RID: 110386
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private bool isStatic;

		// Token: 0x0401AF33 RID: 110387
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private string lobName;

		// Token: 0x0401AF34 RID: 110388
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private DataClass dataClass;

		// Token: 0x0401AF35 RID: 110389
		private uint dataClassObjectCacheInvalidationStamp;

		// Token: 0x0401AF36 RID: 110390
		private NamedMethodInstanceDictionary methodInstances;

		// Token: 0x0401AF37 RID: 110391
		private uint methodInstanceRelationshipCacheInvalidationStamp;

		// Token: 0x0401AF38 RID: 110392
		private uint methodInstanceObjectCacheInvalidationStamp;

		// Token: 0x0401AF39 RID: 110393
		private ParameterCollection parameters;

		// Token: 0x0401AF3A RID: 110394
		private uint parameterRelationshipCacheInvalidationStamp;

		// Token: 0x0401AF3B RID: 110395
		private uint parameterObjectCacheInvalidationStamp;

		// Token: 0x0401AF3C RID: 110396
		private FilterDescriptorCollection filterDescriptors;

		// Token: 0x0401AF3D RID: 110397
		private FilterDescriptorCollection systemFilterDescriptors;

		// Token: 0x0401AF3E RID: 110398
		private FilterDescriptorCollection allFilterDescriptors;

		// Token: 0x0401AF3F RID: 110399
		private uint filterDescriptorRelationshipCacheInvalidationStamp;

		// Token: 0x0401AF40 RID: 110400
		private uint filterDescriptorObjectCacheInvalidationStamp;
	}
}
