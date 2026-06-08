using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Parser;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003881 RID: 14465
	internal class DataClassAccessor : IndividuallySecurableMetadataObjectAccessor
	{
		// Token: 0x06021728 RID: 137000 RVA: 0x00BA309F File Offset: 0x00BA129F
		protected DataClassAccessor()
		{
		}

		// Token: 0x1700A888 RID: 43144
		// (get) Token: 0x06021729 RID: 137001 RVA: 0x00BA30A8 File Offset: 0x00BA12A8
		public static DataClassAccessor Value
		{
			get
			{
				if (DataClassAccessor.value == null)
				{
					lock (DataClassAccessor.syncRoot)
					{
						if (DataClassAccessor.value == null)
						{
							DataClassAccessor.value = new DataClassAccessor();
						}
					}
				}
				return DataClassAccessor.value;
			}
		}

		// Token: 0x0602172A RID: 137002 RVA: 0x00BA3100 File Offset: 0x00BA1300
		public DataClassStruct[] GetDataClassesForSystem(uint lobSystemId, bool activeOnly, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (lobSystemId == 0U)
			{
				throw new ArgumentOutOfRangeException("lobSystemId");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetDataClassesForSystemWithCount", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@SystemId", DbType.Int32, lobSystemId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ActiveOnly", DbType.Boolean, activeOnly, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			DataClassStruct[] array = this.CreateTStructs<DataClassStruct>(dbSessionWrapper, dbCommand, true, partitionId);
			EntityStruct[] entitiesForSystem = EntityAccessor.Value.GetEntitiesForSystem(lobSystemId, activeOnly, partitionId, dbSessionWrapper);
			DataClassStruct[] array2 = new DataClassStruct[array.Length + entitiesForSystem.Length];
			array.CopyTo(array2, 0);
			entitiesForSystem.CopyTo(array2, array.Length);
			return array2;
		}

		// Token: 0x0602172B RID: 137003 RVA: 0x00BA31B4 File Offset: 0x00BA13B4
		public override MetadataObjectStruct GetMetadataObjectById(uint dataClassId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			MetadataObjectStruct metadataObjectById = base.GetMetadataObjectById<DataClassStruct>(dataClassId, false, partitionId, "proc_ar_GetDataClassById", dbSessionWrapper);
			if (metadataObjectById != null)
			{
				return metadataObjectById;
			}
			MetadataObjectStruct metadataObjectById2;
			try
			{
				metadataObjectById2 = EntityAccessor.Value.GetMetadataObjectById(dataClassId, performErrorCheck, partitionId, dbSessionWrapper);
			}
			catch (Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(this.MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_MetadataObjectNotFoundById"), new object[] { dataClassId.ToString(CultureInfo.CurrentCulture) }));
			}
			return metadataObjectById2;
		}

		// Token: 0x0602172C RID: 137004 RVA: 0x00BA3238 File Offset: 0x00BA1438
		public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct parentStruct, DbSessionWrapper dbSessionWrapper)
		{
			return null;
		}

		// Token: 0x0602172D RID: 137005 RVA: 0x00BA323B File Offset: 0x00BA143B
		public override MetadataObjectStruct Update(MetadataObjectStruct entityStruct, DbSessionWrapper dbSessionWrapper)
		{
			return base.Update(entityStruct, dbSessionWrapper);
		}

		// Token: 0x0602172E RID: 137006 RVA: 0x00BA3245 File Offset: 0x00BA1445
		public override void Delete(MetadataObjectStruct entityStruct, DbSessionWrapper dbSessionWrapper)
		{
			base.Delete(entityStruct, dbSessionWrapper);
		}

		// Token: 0x0602172F RID: 137007 RVA: 0x00BA324F File Offset: 0x00BA144F
		public override MetadataObjectStruct MergeXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct lobSystemStruct, string settingId, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper)
		{
			return null;
		}

		// Token: 0x06021730 RID: 137008 RVA: 0x00BA3252 File Offset: 0x00BA1452
		public override MetadataObjectStruct ReadXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct parentStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			return null;
		}

		// Token: 0x06021731 RID: 137009 RVA: 0x00BA3255 File Offset: 0x00BA1455
		internal override MetadataObjectStruct ReadXmlInternal(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct parentStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			return null;
		}

		// Token: 0x06021732 RID: 137010 RVA: 0x00BA3258 File Offset: 0x00BA1458
		public override void WriteXml(MetadataObjectStruct entityStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			base.WriteXml(entityStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
		}

		// Token: 0x06021733 RID: 137011 RVA: 0x00BA326B File Offset: 0x00BA146B
		protected internal override MetadataObjectStruct CreateStruct()
		{
			return new DataClassStruct();
		}

		// Token: 0x06021734 RID: 137012 RVA: 0x00BA3274 File Offset: 0x00BA1474
		protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
		{
			base.FillStruct(metadataObjectStruct, reader);
			DataClassStruct dataClassStruct = metadataObjectStruct as DataClassStruct;
			dataClassStruct.Namespace = (string)reader["Namespace"];
			dataClassStruct.Version = Util.BuildVersion((int)reader["MajorVersion"], (int)reader["MinorVersion"], (int)reader["BuildVersion"], (int)reader["RevisionVersion"]);
			dataClassStruct.LobSystemId = Convert.ToUInt32((int)reader["SystemId"]);
			dataClassStruct.Active = (bool)reader["Active"];
		}

		// Token: 0x06021735 RID: 137013 RVA: 0x00BA3324 File Offset: 0x00BA1524
		protected override MetadataObjectStruct[] GetIndividuallySecurableMetadataObjectChildrenForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			IList<MetadataObjectStruct> list = new List<MetadataObjectStruct>(5);
			foreach (MethodStruct methodStruct in MethodAccessor.Value.GetMethodsForDataClass(metadataObjectStruct.Id, metadataObjectStruct.PartitionId, dbSessionWrapper))
			{
				list.Add(methodStruct);
			}
			foreach (MethodInstanceStruct methodInstanceStruct in MethodInstanceAccessor.Value.GetMethodInstancesForDataClass(metadataObjectStruct.Id, metadataObjectStruct.PartitionId, dbSessionWrapper))
			{
				list.Add(methodInstanceStruct);
			}
			MetadataObjectStruct[] array = new MetadataObjectStruct[list.Count];
			list.CopyTo(array, 0);
			return array;
		}

		// Token: 0x1700A889 RID: 43145
		// (get) Token: 0x06021736 RID: 137014 RVA: 0x00BA33BF File Offset: 0x00BA15BF
		protected internal override Type MetadataObjectType
		{
			get
			{
				return typeof(IEntity);
			}
		}

		// Token: 0x0401B02A RID: 110634
		private static DataClassAccessor value;

		// Token: 0x0401B02B RID: 110635
		private static object syncRoot = new object();
	}
}
