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
	// Token: 0x0200383B RID: 14395
	internal class ParameterMaterializer : AbstractMaterializer, IParameterMaterializer, IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x06021309 RID: 135945 RVA: 0x00B83744 File Offset: 0x00B81944
		internal ParameterMaterializer(MaterializerFactory materializerFactory)
			: base(materializerFactory)
		{
		}

		// Token: 0x1700A804 RID: 43012
		// (get) Token: 0x0602130A RID: 135946 RVA: 0x00B8374D File Offset: 0x00B8194D
		protected override int MaxObjectCount
		{
			get
			{
				return 100000;
			}
		}

		// Token: 0x0602130B RID: 135947 RVA: 0x00B83754 File Offset: 0x00B81954
		public uint[] GetParameterIdsForMethod(uint methodId)
		{
			ParameterStruct[] parametersForMethod = base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetParametersForMethod(methodId, base.MaterializerFactory.MetadataCatalog.PartitionId);
			if (parametersForMethod.Length > 255)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ParameterMaterializer_cs0"), new object[]
				{
					255,
					this.InterfaceType.Name
				}), this.InterfaceType, 255, ExceptionHelper.Instance);
			}
			ULS.SendTraceTag(962998906U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} Parameter records for Method with Id '{1}'", new object[] { parametersForMethod.Length, methodId });
			uint[] array = new uint[parametersForMethod.Length];
			this.ProcessRecordSet(array, parametersForMethod);
			this.ValidateParametersForMethod(array);
			return array;
		}

		// Token: 0x0602130C RID: 135948 RVA: 0x00B83830 File Offset: 0x00B81A30
		public ParameterCollection GetParameterCollection(uint[] parameterIds)
		{
			ParameterCollection parameterCollection = new ParameterCollection(parameterIds.Length);
			base.AcquireCacheReadLock();
			try
			{
				foreach (uint num in parameterIds)
				{
					IParameter parameter = (IParameter)this.GetByIdInternal(num);
					parameterCollection.Add(parameter);
				}
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
			return parameterCollection;
		}

		// Token: 0x0602130D RID: 135949 RVA: 0x00B83894 File Offset: 0x00B81A94
		public ParameterCollection GetInputParameterCollection(uint[] parameterIds)
		{
			ParameterCollection parameterCollection = new ParameterCollection(parameterIds.Length);
			base.AcquireCacheReadLock();
			try
			{
				foreach (uint num in parameterIds)
				{
					IParameter parameter = (IParameter)this.GetByIdInternal(num);
					if (parameter.Direction != DirectionType.Return)
					{
						parameterCollection.Add(parameter);
					}
				}
			}
			finally
			{
				base.ReleaseCacheReadLock();
			}
			return parameterCollection;
		}

		// Token: 0x0602130E RID: 135950 RVA: 0x00B83900 File Offset: 0x00B81B00
		protected virtual void ValidateParametersForMethod(uint[] parameterIds)
		{
			base.AcquireCacheReadLock();
			try
			{
				bool flag = false;
				IDictionary<uint, uint> dictionary = new Dictionary<uint, uint>(parameterIds.Length);
				foreach (uint num in parameterIds)
				{
					Parameter parameter = (Parameter)this.GetByIdInternal(num);
					if (dictionary.ContainsKey((uint)parameter.OrdinalNumber))
					{
						throw new DuplicateMetadataObjectException(parameter, "OrdinalNumber", ExceptionHelper.Instance);
					}
					dictionary[(uint)parameter.OrdinalNumber] = (uint)parameter.OrdinalNumber;
					if (parameter.Direction == DirectionType.Return)
					{
						if (flag)
						{
							throw new DuplicateMetadataObjectException(parameter, "Direction", ExceptionHelper.Instance);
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

		// Token: 0x0602130F RID: 135951 RVA: 0x00B839B4 File Offset: 0x00B81BB4
		protected override MetadataObjectStruct LoadMetdataObjectStructFromDatabaseById(uint id)
		{
			return base.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetParameterById(id, false, base.MaterializerFactory.MetadataCatalog.PartitionId);
		}

		// Token: 0x1700A805 RID: 43013
		// (get) Token: 0x06021310 RID: 135952 RVA: 0x00B839DD File Offset: 0x00B81BDD
		protected override Type InterfaceType
		{
			get
			{
				return typeof(IParameter);
			}
		}
	}
}
