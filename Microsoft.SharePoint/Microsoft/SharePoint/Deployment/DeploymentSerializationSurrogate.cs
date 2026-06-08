using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001762 RID: 5986
	internal abstract class DeploymentSerializationSurrogate : ISerializationSurrogate
	{
		// Token: 0x17004C9A RID: 19610
		// (get) Token: 0x0600F801 RID: 63489 RVA: 0x0060CB44 File Offset: 0x0060AD44
		// (set) Token: 0x0600F802 RID: 63490 RVA: 0x0060CB4C File Offset: 0x0060AD4C
		public SPLoggerObject LoggerObject
		{
			get
			{
				return this.m_LoggerObject;
			}
			set
			{
				this.m_LoggerObject = value;
			}
		}

		// Token: 0x17004C9B RID: 19611
		// (get) Token: 0x0600F803 RID: 63491 RVA: 0x0060CB55 File Offset: 0x0060AD55
		// (set) Token: 0x0600F804 RID: 63492 RVA: 0x0060CB5C File Offset: 0x0060AD5C
		public static DateTime LastHeartbeatUpdateTime
		{
			get
			{
				return DeploymentSerializationSurrogate.m_lastHeartbeatUpdateTime;
			}
			set
			{
				DeploymentSerializationSurrogate.m_lastHeartbeatUpdateTime = value;
			}
		}

		// Token: 0x0600F805 RID: 63493 RVA: 0x0060CB64 File Offset: 0x0060AD64
		public DeploymentSerializationSurrogate()
		{
		}

		// Token: 0x0600F806 RID: 63494 RVA: 0x0060CB6C File Offset: 0x0060AD6C
		public virtual void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			if (context.Context == null)
			{
				throw new ArgumentNullException("context");
			}
			ExportObject exportObject = obj as ExportObject;
			if (exportObject == null)
			{
				throw new InvalidOperationException();
			}
			if (exportObject.DataSet != null)
			{
				this.GetDataFromDataSet(exportObject, info, context);
				return;
			}
			this.GetDataFromObjectModel(exportObject, info, context);
		}

		// Token: 0x0600F807 RID: 63495
		public abstract object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector);

		// Token: 0x0600F808 RID: 63496 RVA: 0x0060CBC6 File Offset: 0x0060ADC6
		protected virtual void GetDataFromObjectModel(object obj, SerializationInfo info, StreamingContext context)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600F809 RID: 63497 RVA: 0x0060CBCD File Offset: 0x0060ADCD
		protected virtual void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600F80A RID: 63498 RVA: 0x0060CBD4 File Offset: 0x0060ADD4
		protected virtual void DeleteObject(DeploymentObject deployObject)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600F80B RID: 63499 RVA: 0x0060CBDC File Offset: 0x0060ADDC
		protected virtual Dictionary<string, object> GetSerializationInfoAsDictionary(SerializationInfo info)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>(info.MemberCount);
			foreach (SerializationEntry serializationEntry in info)
			{
				dictionary.Add(serializationEntry.Name, serializationEntry.Value);
			}
			return dictionary;
		}

		// Token: 0x0600F80C RID: 63500 RVA: 0x0060CC24 File Offset: 0x0060AE24
		internal static void UpdateWorkItemHeartbeat(SPDeploymentSettings settings)
		{
			if (!string.IsNullOrEmpty(settings.AzureContainerManifestUri) && settings.MigrationJobWorkItem != null && DeploymentSerializationSurrogate.LastHeartbeatUpdateTime.AddSeconds(settings.CheckpointUpdateIntervalInSec).CompareTo(DateTime.UtcNow) <= 0)
			{
				DeploymentSerializationSurrogate.LastHeartbeatUpdateTime = DateTime.UtcNow;
			}
		}

		// Token: 0x17004C9C RID: 19612
		// (get) Token: 0x0600F80D RID: 63501 RVA: 0x0060CC75 File Offset: 0x0060AE75
		protected ExportObjectManager ExportObjectManager
		{
			get
			{
				return this.ExportContext.ObjectManager;
			}
		}

		// Token: 0x17004C9D RID: 19613
		// (get) Token: 0x0600F80E RID: 63502 RVA: 0x0060CC82 File Offset: 0x0060AE82
		protected SPExportSettings ExportSettings
		{
			get
			{
				if (this.ImportContext != null && this.ImportObjectManager != null)
				{
					return this.ImportObjectManager.ExportSettings;
				}
				return this.ExportContext.Settings;
			}
		}

		// Token: 0x17004C9E RID: 19614
		// (get) Token: 0x0600F80F RID: 63503 RVA: 0x0060CCAB File Offset: 0x0060AEAB
		protected ExportStreamingContext ExportContext
		{
			get
			{
				return this.m_exportContext;
			}
		}

		// Token: 0x0600F810 RID: 63504 RVA: 0x0060CCB3 File Offset: 0x0060AEB3
		protected void InitializeExport(SerializationInfo info, ExportStreamingContext exportContext)
		{
			if (exportContext == null)
			{
				throw new ArgumentNullException("exportContext");
			}
			this.m_exportContext = exportContext;
			if (info != null)
			{
				this.m_infoHelper = new SerializationInfoHelper(info);
			}
		}

		// Token: 0x17004C9F RID: 19615
		// (get) Token: 0x0600F811 RID: 63505 RVA: 0x0060CCD9 File Offset: 0x0060AED9
		protected ImportObjectManager ImportObjectManager
		{
			get
			{
				return this.ImportContext.ObjectManager;
			}
		}

		// Token: 0x17004CA0 RID: 19616
		// (get) Token: 0x0600F812 RID: 63506 RVA: 0x0060CCE6 File Offset: 0x0060AEE6
		protected SPImportSettings ImportSettings
		{
			get
			{
				return this.ImportContext.Settings;
			}
		}

		// Token: 0x17004CA1 RID: 19617
		// (get) Token: 0x0600F813 RID: 63507 RVA: 0x0060CCF3 File Offset: 0x0060AEF3
		protected ImportStreamingContext ImportContext
		{
			get
			{
				return this.m_importContext;
			}
		}

		// Token: 0x17004CA2 RID: 19618
		// (get) Token: 0x0600F814 RID: 63508 RVA: 0x0060CCFB File Offset: 0x0060AEFB
		protected SerializationInfoHelper InfoHelper
		{
			get
			{
				return this.m_infoHelper;
			}
		}

		// Token: 0x0600F815 RID: 63509 RVA: 0x0060CD03 File Offset: 0x0060AF03
		protected void InitializeImport(SerializationInfo info, ImportStreamingContext importContext)
		{
			if (importContext == null)
			{
				throw new ArgumentNullException("importContext");
			}
			this.m_importContext = importContext;
			if (info != null)
			{
				this.m_infoHelper = new SerializationInfoHelper(info);
			}
			this.LoggerObject = null;
		}

		// Token: 0x0600F816 RID: 63510 RVA: 0x0060CD30 File Offset: 0x0060AF30
		protected void InitializeLoggerObject(SPDeploymentObjectType objectType, string attributeName)
		{
			Guid guid = new Guid(this.InfoHelper.Info.GetString("Id"));
			string @string = this.InfoHelper.Info.GetString(attributeName);
			this.InitializeLoggerObject(objectType, guid, @string);
		}

		// Token: 0x0600F817 RID: 63511 RVA: 0x0060CD74 File Offset: 0x0060AF74
		protected void InitializeLoggerObject(SPDeploymentObjectType objectType, ExportObject exportObject)
		{
			this.InitializeLoggerObject(objectType, exportObject.Id, exportObject.Url);
		}

		// Token: 0x0600F818 RID: 63512 RVA: 0x0060CD8C File Offset: 0x0060AF8C
		protected void InitializeLoggerObject(string objectType, string attributeName)
		{
			Guid guid = new Guid(this.InfoHelper.Info.GetString("Id"));
			string @string = this.InfoHelper.Info.GetString(attributeName);
			this.LoggerObject = new SPLoggerObject(objectType, SPUtility.GetUrlFileName(@string));
			this.LoggerObject.DeploymentObject = DeploymentSerializationSurrogate.GetImportObjectForErrorReporting(SPDeploymentObjectType.Site, guid, @string);
			this.ImportSettings.Logger.Log(DeploymentLogSeverity.Progress, this.LoggerObject, SPResource.GetString("Importing", new object[0]));
		}

		// Token: 0x0600F819 RID: 63513 RVA: 0x0060CE14 File Offset: 0x0060B014
		protected void InitializeLoggerObject(SPDeploymentObjectType objectType, Guid originalId, string sourceUrl)
		{
			this.LoggerObject = new SPLoggerObject(objectType.ToString(), SPUtility.GetUrlFileName(sourceUrl));
			this.LoggerObject.DeploymentObject = DeploymentSerializationSurrogate.GetImportObjectForErrorReporting(objectType, originalId, sourceUrl);
			if (this.ImportContext != null)
			{
				this.ImportSettings.Logger.Log(DeploymentLogSeverity.Progress, this.LoggerObject, SPResource.GetString("Importing", new object[0]));
			}
		}

		// Token: 0x0600F81A RID: 63514 RVA: 0x0060CE80 File Offset: 0x0060B080
		private static SPImportObject GetImportObjectForErrorReporting(SPDeploymentObjectType type, Guid id, string url)
		{
			return new SPImportObject
			{
				Type = type,
				Id = id,
				SourceUrl = url
			};
		}

		// Token: 0x0600F81B RID: 63515 RVA: 0x0060CEAC File Offset: 0x0060B0AC
		protected bool HandleDelete(DeploymentObject deplObject)
		{
			if (deplObject != null && deplObject.IsDeleted)
			{
				this.LoggerObject = new SPLoggerObject(deplObject.ObjectType.ToString(), deplObject.Url);
				this.LoggerObject.DeploymentObject = DeploymentSerializationSurrogate.GetImportObjectForErrorReporting(SPDeploymentObjectType.Web, deplObject.Id, deplObject.Url);
				this.ImportObjectManager.Settings.Logger.Log(DeploymentLogSeverity.Verbose, this.LoggerObject, SPResource.GetString("DeletingItem", new object[0]));
				this.DeleteObject(deplObject);
				return true;
			}
			return false;
		}

		// Token: 0x040099FC RID: 39420
		private SPLoggerObject m_LoggerObject;

		// Token: 0x040099FD RID: 39421
		private static DateTime m_lastHeartbeatUpdateTime = DateTime.MinValue;

		// Token: 0x040099FE RID: 39422
		private ExportStreamingContext m_exportContext;

		// Token: 0x040099FF RID: 39423
		private ImportStreamingContext m_importContext;

		// Token: 0x04009A00 RID: 39424
		private SerializationInfoHelper m_infoHelper;
	}
}
