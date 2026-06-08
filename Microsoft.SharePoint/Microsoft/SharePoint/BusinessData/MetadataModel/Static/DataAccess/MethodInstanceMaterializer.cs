using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003838 RID: 14392
	internal class MethodInstanceMaterializer : AbstractMaterializer, IMethodInstanceMaterializer, IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x060212F4 RID: 135924 RVA: 0x00B82E72 File Offset: 0x00B81072
		internal MethodInstanceMaterializer(MaterializerFactory materializerFactory)
			: base(materializerFactory)
		{
		}

		// Token: 0x1700A800 RID: 43008
		// (get) Token: 0x060212F5 RID: 135925 RVA: 0x00B82E7B File Offset: 0x00B8107B
		protected override int MaxObjectCount
		{
			get
			{
				return 25000;
			}
		}

		// Token: 0x060212F6 RID: 135926 RVA: 0x00B82E84 File Offset: 0x00B81084
		public NamedMethodInstanceDictionary GetNamedMethodInstanceDictionary(uint[] methodInstanceIds)
		{
			NamedMethodInstanceDictionary namedMethodInstanceDictionary = new NamedMethodInstanceDictionary(methodInstanceIds.Length);
			base.AcquireCacheReadLock();
			try
			{
				foreach (uint num in methodInstanceIds)
				{
					IMethodInstance methodInstance = (IMethodInstance)this.GetByIdInternal(num);
					namedMethodInstanceDictionary.Set(methodInstance.Name, methodInstance);
				}
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
			return namedMethodInstanceDictionary;
		}

		// Token: 0x060212F7 RID: 135927 RVA: 0x00B82EF0 File Offset: 0x00B810F0
		public uint[] GetMethodInstanceIdsForDataClass(uint dataClassId)
		{
			MethodInstanceStruct[] methodInstancesForDataClass = base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetMethodInstancesForDataClass(dataClassId, base.MaterializerFactory.MetadataCatalog.PartitionId);
			if (methodInstancesForDataClass.Length > 750)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_MethodInstanceMaterializer_cs2"), new object[]
				{
					750,
					this.InterfaceType.Name
				}), this.InterfaceType, 750, ExceptionHelper.Instance);
			}
			ULS.SendTraceTag(962998903U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} MethodInstance records for Method with Id '{1}'", new object[] { methodInstancesForDataClass.Length, dataClassId });
			uint[] array = new uint[methodInstancesForDataClass.Length];
			this.ProcessRecordSet(array, methodInstancesForDataClass);
			this.ValidateMethodInstancesForDataClass(array);
			return array;
		}

		// Token: 0x060212F8 RID: 135928 RVA: 0x00B82FCC File Offset: 0x00B811CC
		public uint[] GetMethodInstanceIdsForMethod(uint methodId)
		{
			IDataClass dataClass = ((Method)base.MaterializerFactory.CreateMethodMaterializer().GetById(methodId)).GetDataClass();
			uint[] methodInstanceIdsForDataClass = this.GetMethodInstanceIdsForDataClass((uint)dataClass.Id);
			IList<uint> list = new List<uint>();
			base.AcquireCacheReadLock();
			try
			{
				foreach (uint num in methodInstanceIdsForDataClass)
				{
					IMethodInstance methodInstance = (IMethodInstance)this.GetByIdInternal(num);
					if (methodInstance.GetMethod().Id == (long)((ulong)methodId))
					{
						list.Add((uint)methodInstance.Id);
					}
				}
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
			uint[] array2 = new uint[list.Count];
			list.CopyTo(array2, 0);
			if (array2.Length > 15)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_MethodInstanceMaterializer_cs0"), new object[]
				{
					15,
					this.InterfaceType.Name
				}), this.InterfaceType, 15, ExceptionHelper.Instance);
			}
			return array2;
		}

		// Token: 0x060212F9 RID: 135929 RVA: 0x00B830E0 File Offset: 0x00B812E0
		public uint GetFinderMethodInstanceIdForEntity(uint entityId)
		{
			uint[] methodInstanceIdsForDataClass = this.GetMethodInstanceIdsForDataClass(entityId);
			base.AcquireCacheReadLock();
			try
			{
				foreach (uint num in methodInstanceIdsForDataClass)
				{
					IMethodInstance methodInstance = (IMethodInstance)this.GetByIdInternal(num);
					if (methodInstance.MethodInstanceType == MethodInstanceType.Finder)
					{
						return (uint)methodInstance.Id;
					}
				}
				throw new MetadataObjectNotFoundException(this.InterfaceType, "MethodInstanceType=" + MethodInstanceType.Finder, ExceptionHelper.Instance);
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
			uint num2;
			return num2;
		}

		// Token: 0x060212FA RID: 135930 RVA: 0x00B83170 File Offset: 0x00B81370
		public uint GetSpecificFinderMethodInstanceIdForEntity(uint entityId)
		{
			uint[] methodInstanceIdsForDataClass = this.GetMethodInstanceIdsForDataClass(entityId);
			base.AcquireCacheReadLock();
			try
			{
				foreach (uint num in methodInstanceIdsForDataClass)
				{
					IMethodInstance methodInstance = (IMethodInstance)this.GetByIdInternal(num);
					if (methodInstance.MethodInstanceType == MethodInstanceType.SpecificFinder)
					{
						return (uint)methodInstance.Id;
					}
				}
				throw new MetadataObjectNotFoundException(this.InterfaceType, "MethodInstanceType=" + MethodInstanceType.SpecificFinder, ExceptionHelper.Instance);
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
			uint num2;
			return num2;
		}

		// Token: 0x060212FB RID: 135931 RVA: 0x00B83200 File Offset: 0x00B81400
		public uint GetCheckAccessMethodInstanceIdForEntity(uint entityId)
		{
			uint[] methodInstanceIdsForDataClass = this.GetMethodInstanceIdsForDataClass(entityId);
			base.AcquireCacheReadLock();
			try
			{
				foreach (uint num in methodInstanceIdsForDataClass)
				{
					IMethodInstance methodInstance = (IMethodInstance)this.GetByIdInternal(num);
					if (methodInstance.MethodInstanceType == MethodInstanceType.AccessChecker)
					{
						return (uint)methodInstance.Id;
					}
				}
				throw new MetadataObjectNotFoundException(this.InterfaceType, "MethodInstanceType=" + MethodInstanceType.AccessChecker, ExceptionHelper.Instance);
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
			uint num2;
			return num2;
		}

		// Token: 0x060212FC RID: 135932 RVA: 0x00B83290 File Offset: 0x00B81490
		protected void ValidateMethodInstancesForDataClass(uint[] methodInstanceIds)
		{
			base.AcquireCacheReadLock();
			try
			{
				bool flag = false;
				IDictionary<string, string> dictionary = new Dictionary<string, string>(methodInstanceIds.Length);
				foreach (uint num in methodInstanceIds)
				{
					IMethodInstance methodInstance = (IMethodInstance)this.GetByIdInternal(num);
					if (dictionary.ContainsKey(methodInstance.Name))
					{
						throw new DuplicateMetadataObjectException(methodInstance, "Name", ExceptionHelper.Instance);
					}
					dictionary[methodInstance.Name] = methodInstance.Name;
					if (methodInstance.MethodInstanceType != MethodInstanceType.GenericInvoker && !(methodInstance.GetMethod().GetDataClass() is Entity))
					{
						throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_MethodInstanceMaterializer_cs1"), methodInstance, "MethodInstanceType", ExceptionHelper.Instance);
					}
					if (methodInstance.MethodInstanceType == MethodInstanceType.AccessChecker)
					{
						if (flag)
						{
							throw new DuplicateMetadataObjectException(methodInstance, "MethodInstanceType", ExceptionHelper.Instance);
						}
						flag = true;
					}
				}
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
		}

		// Token: 0x060212FD RID: 135933 RVA: 0x00B83384 File Offset: 0x00B81584
		protected override MetadataObjectStruct LoadMetdataObjectStructFromDatabaseById(uint id)
		{
			return base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetMethodInstanceById(id, false, base.MaterializerFactory.MetadataCatalog.PartitionId);
		}

		// Token: 0x1700A801 RID: 43009
		// (get) Token: 0x060212FE RID: 135934 RVA: 0x00B833AD File Offset: 0x00B815AD
		protected override Type InterfaceType
		{
			get
			{
				return typeof(IMethodInstance);
			}
		}
	}
}
