using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal abstract class DeploymentSerializationSurrogate : ISerializationSurrogate
{
	private SPLoggerObject m_LoggerObject;

	private static DateTime m_lastHeartbeatUpdateTime = DateTime.MinValue;

	private ExportStreamingContext m_exportContext;

	private ImportStreamingContext m_importContext;

	private SerializationInfoHelper m_infoHelper;

	public SPLoggerObject LoggerObject
	{
		get
		{
			return m_LoggerObject;
		}
		set
		{
			m_LoggerObject = value;
		}
	}

	public static DateTime LastHeartbeatUpdateTime
	{
		get
		{
			return m_lastHeartbeatUpdateTime;
		}
		set
		{
			m_lastHeartbeatUpdateTime = value;
		}
	}

	protected ExportObjectManager ExportObjectManager => ExportContext.ObjectManager;

	protected SPExportSettings ExportSettings
	{
		get
		{
			if (ImportContext != null && ImportObjectManager != null)
			{
				return ImportObjectManager.ExportSettings;
			}
			return ExportContext.Settings;
		}
	}

	protected ExportStreamingContext ExportContext => m_exportContext;

	protected ImportObjectManager ImportObjectManager => ImportContext.ObjectManager;

	protected SPImportSettings ImportSettings => ImportContext.Settings;

	protected ImportStreamingContext ImportContext => m_importContext;

	protected SerializationInfoHelper InfoHelper => m_infoHelper;

	public DeploymentSerializationSurrogate()
	{
	}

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
		if (!(obj is ExportObject exportObject))
		{
			throw new InvalidOperationException();
		}
		if (exportObject.DataSet != null)
		{
			GetDataFromDataSet(exportObject, info, context);
		}
		else
		{
			GetDataFromObjectModel(exportObject, info, context);
		}
	}

	public abstract object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector);

	protected virtual void GetDataFromObjectModel(object obj, SerializationInfo info, StreamingContext context)
	{
		throw new NotImplementedException();
	}

	protected virtual void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
	{
		throw new NotImplementedException();
	}

	protected virtual void DeleteObject(DeploymentObject deployObject)
	{
		throw new NotImplementedException();
	}

	protected virtual Dictionary<string, object> GetSerializationInfoAsDictionary(SerializationInfo info)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>(info.MemberCount);
		SerializationInfoEnumerator enumerator = info.GetEnumerator();
		while (enumerator.MoveNext())
		{
			SerializationEntry current = enumerator.Current;
			dictionary.Add(current.Name, current.Value);
		}
		return dictionary;
	}

	internal static void UpdateWorkItemHeartbeat(SPDeploymentSettings settings)
	{
		if (!string.IsNullOrEmpty(settings.AzureContainerManifestUri) && settings.MigrationJobWorkItem != null && LastHeartbeatUpdateTime.AddSeconds(settings.CheckpointUpdateIntervalInSec).CompareTo(DateTime.UtcNow) <= 0)
		{
			LastHeartbeatUpdateTime = DateTime.UtcNow;
		}
	}

	protected void InitializeExport(SerializationInfo info, ExportStreamingContext exportContext)
	{
		if (exportContext == null)
		{
			throw new ArgumentNullException("exportContext");
		}
		m_exportContext = exportContext;
		if (info != null)
		{
			m_infoHelper = new SerializationInfoHelper(info);
		}
	}

	protected void InitializeImport(SerializationInfo info, ImportStreamingContext importContext)
	{
		if (importContext == null)
		{
			throw new ArgumentNullException("importContext");
		}
		m_importContext = importContext;
		if (info != null)
		{
			m_infoHelper = new SerializationInfoHelper(info);
		}
		LoggerObject = null;
	}

	protected void InitializeLoggerObject(SPDeploymentObjectType objectType, string attributeName)
	{
		Guid originalId = new Guid(InfoHelper.Info.GetString("Id"));
		string sourceUrl = InfoHelper.Info.GetString(attributeName);
		InitializeLoggerObject(objectType, originalId, sourceUrl);
	}

	protected void InitializeLoggerObject(SPDeploymentObjectType objectType, ExportObject exportObject)
	{
		InitializeLoggerObject(objectType, exportObject.Id, exportObject.Url);
	}

	protected void InitializeLoggerObject(string objectType, string attributeName)
	{
		Guid id = new Guid(InfoHelper.Info.GetString("Id"));
		string url = InfoHelper.Info.GetString(attributeName);
		LoggerObject = new SPLoggerObject(objectType, SPUtility.GetUrlFileName(url));
		LoggerObject.DeploymentObject = GetImportObjectForErrorReporting(SPDeploymentObjectType.Site, id, url);
		ImportSettings.Logger.Log(DeploymentLogSeverity.Progress, LoggerObject, SPResource.GetString("Importing"));
	}

	protected void InitializeLoggerObject(SPDeploymentObjectType objectType, Guid originalId, string sourceUrl)
	{
		LoggerObject = new SPLoggerObject(objectType.ToString(), SPUtility.GetUrlFileName(sourceUrl));
		LoggerObject.DeploymentObject = GetImportObjectForErrorReporting(objectType, originalId, sourceUrl);
		if (ImportContext != null)
		{
			ImportSettings.Logger.Log(DeploymentLogSeverity.Progress, LoggerObject, SPResource.GetString("Importing"));
		}
	}

	private static SPImportObject GetImportObjectForErrorReporting(SPDeploymentObjectType type, Guid id, string url)
	{
		SPImportObject sPImportObject = new SPImportObject();
		sPImportObject.Type = type;
		sPImportObject.Id = id;
		sPImportObject.SourceUrl = url;
		return sPImportObject;
	}

	protected bool HandleDelete(DeploymentObject deplObject)
	{
		if (deplObject != null && deplObject.IsDeleted)
		{
			LoggerObject = new SPLoggerObject(deplObject.ObjectType.ToString(), deplObject.Url);
			LoggerObject.DeploymentObject = GetImportObjectForErrorReporting(SPDeploymentObjectType.Web, deplObject.Id, deplObject.Url);
			ImportObjectManager.Settings.Logger.Log(DeploymentLogSeverity.Verbose, LoggerObject, SPResource.GetString("DeletingItem"));
			DeleteObject(deplObject);
			return true;
		}
		return false;
	}
}
