using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Web.Common.RequestPipe;

namespace Microsoft.Office.ConversionServices.Local;

internal abstract class LocalAppWorkerProcessManagerEnvironment : IAppManagerEnvironment, IEnvironment
{
	private Guid m_id;

	public string AppServerHostPath => Path.Combine(SetupUtility.InstallLocation, "WebServices\\ConversionServices");

	public int BackendCacheStreamingBufferSize
	{
		get
		{
			Log.TraceTag(1832021808u, Log.Category.Generic, Log.Level.Error, "Unimplemented method called");
			throw new NotImplementedException();
		}
	}

	public TimeSpan ExpireDocumentFromBackendCacheIfNotAccessedTime
	{
		get
		{
			Log.TraceTag(1832021809u, Log.Category.Generic, Log.Level.Error, "Unimplemented method called");
			throw new NotImplementedException();
		}
	}

	public TimeSpan ExpireDocumentsFromBackendCacheTime
	{
		get
		{
			Log.TraceTag(1832021810u, Log.Category.Generic, Log.Level.Error, "Unimplemented method called");
			throw new NotImplementedException();
		}
	}

	public bool IsStrongNamingNeeded => true;

	public string LocalCacheStoreDirectory
	{
		get
		{
			Log.TraceTag(1832021811u, Log.Category.Generic, Log.Level.Error, "Unimplemented method called");
			throw new NotImplementedException();
		}
	}

	public int MaxBackendConcurrentDataCalls
	{
		get
		{
			Log.TraceTag(1832021812u, Log.Category.Generic, Log.Level.Error, "Unimplemented method called");
			throw new NotImplementedException();
		}
	}

	public int MaxBackendConcurrentDownloads
	{
		get
		{
			Log.TraceTag(1832021813u, Log.Category.Generic, Log.Level.Error, "Unimplemented method called");
			throw new NotImplementedException();
		}
	}

	public int MaxBackendQueuedConversions => int.MaxValue;

	public int MaxBackendWaitingQueuePosition
	{
		get
		{
			Log.TraceTag(1832021814u, Log.Category.Generic, Log.Level.Error, "Unimplemented method called");
			throw new NotImplementedException();
		}
	}

	public int MaxBackendWaitingDataCalls
	{
		get
		{
			Log.TraceTag(1832021815u, Log.Category.Generic, Log.Level.Error, "Unimplemented method called");
			throw new NotImplementedException();
		}
	}

	public bool UseLocalStore => false;

	public uint MaxStarvationCount => 3u;

	public abstract WorkerType WorkerTypesFromCurrentServerRoles { get; }

	public string AppChannelServiceHostAddress => string.Format(CultureInfo.InvariantCulture, "net.pipe://127.0.0.1/WordServer{0}", new object[1] { m_id });

	public string AppServerHostExe => "WordServerWorker.exe";

	public string BackendAppServiceConfigName
	{
		get
		{
			Log.TraceTag(1832021816u, Log.Category.Generic, Log.Level.Error, "Unimplemented method called");
			throw new NotImplementedException();
		}
	}

	public string BackendAppServiceHostAddress
	{
		get
		{
			Log.TraceTag(1832021817u, Log.Category.Generic, Log.Level.Error, "Unimplemented method called");
			throw new NotImplementedException();
		}
	}

	public TimeSpan RequestTimeout
	{
		get
		{
			Log.TraceTag(1832021857u, Log.Category.Generic, Log.Level.Error, "Unimplemented method called");
			throw new NotImplementedException();
		}
	}

	public abstract Dictionary<string, IWorkerDescription> WorkerDescriptions { get; }

	public event EventHandler Updated;

	internal LocalAppWorkerProcessManagerEnvironment(Guid id)
	{
		m_id = id;
	}

	public abstract IWorkerDescription GetWorkerDescription(WorkerType workerType);

	public abstract WorkerType GetWorkerType(string workerName);

	internal static T GetBaseSetting<T>(string settingName, T defaultValue)
	{
		TryGetBaseSetting(settingName, defaultValue, out var value);
		return value;
	}

	internal static bool TryGetBaseSetting<T>(string settingName, T defaultValue, out T value)
	{
		if (!BaseSettings.Settings.ContainsKey(settingName))
		{
			Log.TraceTag(1832021858u, Log.Category.SaveDocument, Log.Level.Verbose, "Requested setting '{0}' not found.", settingName);
		}
		else
		{
			if (BaseSettings.Settings[settingName].Value is T)
			{
				value = (T)BaseSettings.Settings[settingName].Value;
				return true;
			}
			Log.TraceTag(1832021859u, Log.Category.SaveDocument, Log.Level.Verbose, "Setting '{0}', but was of type '{1}', not requested type '{2}'.", settingName, BaseSettings.Settings[settingName].GetType(), typeof(T));
		}
		value = defaultValue;
		return false;
	}
}
