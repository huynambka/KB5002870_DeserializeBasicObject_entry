using System;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Web;
using System.Web.Caching;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.Office.Visio.Server.GraphicsServer;

namespace Microsoft.Office.Visio.Server;

internal class VwaCacheManager
{
	public enum CacheDataType
	{
		VwaCacheItemType,
		VwaErrorInfoType
	}

	private const string DiagramEntityPrefix = "DiagramEntity";

	private static bool ForceStateService => false;

	public static string GenerateBaseKey(bool useStateService)
	{
		ULS.SendTraceTag(4015307u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Generating base key");
		string text = null;
		if (useStateService)
		{
			try
			{
				ULS.SendTraceTag(1714894703u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Generating key using the state service.");
				return StateKey.GenerateKey().ToString();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1714894704u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "GenerateKey failed. Exception: {0}", ex.ToString());
			}
		}
		ULS.SendTraceTag(1714894705u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Generating key from Guid.");
		return Guid.NewGuid().ToString("N", CultureInfo.InvariantCulture);
	}

	public static void CacheDiagramEntity(DiagramEntity entity, HighContrastSettings hcSettings)
	{
		ULS.SendTraceTag(4015308u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Caching diagram entity");
		string key = MakeKey(entity.Tag, "DiagramEntity", hcSettings);
		DiagramEntity diagramEntity = (DiagramEntity)HttpContext.Current.Cache.Get(key);
		if (diagramEntity == null && entity.MaxCacheAge != TimeSpan.Zero)
		{
			ULS.SendTraceTag(1651258488u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Inserting DiagramEntity in memory cache.");
			DateTime absoluteExpiration = entity.LastModified.Add(entity.MaxCacheAge);
			HttpContext.Current.Cache.Insert(key, entity, null, absoluteExpiration, Cache.NoSlidingExpiration);
		}
	}

	public static DiagramEntity GetDiagramEntity(string baseKey, HighContrastSettings hcSettings)
	{
		ULS.SendTraceTag(4015309u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Getting diagram entity");
		string key = MakeKey(baseKey, "DiagramEntity", hcSettings);
		return (DiagramEntity)HttpContext.Current.Cache.Get(key);
	}

	public static void StoreShapeInfo(string baseKey, RasterDiagram diagram)
	{
		ULS.SendTraceTag(963195241u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Storing shape information.");
		VwaCacheItem data = new VwaCacheItem(diagram.ShapeInfo, diagram.CacheAge);
		CreateState(baseKey, data, 2);
	}

	public static void StoreShapeInfo(string baseKey, string shapeInfo, int cacheAge)
	{
		ULS.SendTraceTag(1835495732u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Storing SbRasterDiagram shape information.");
		VwaCacheItem data = new VwaCacheItem(shapeInfo, cacheAge);
		CreateState(baseKey, data, 2);
	}

	public static void StoreErrorInfo(string baseKey, Exception exception)
	{
		ULS.SendTraceTag(963195246u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Storing error information.");
		VwaErrorInfo data = VwaErrorInfo.Create(exception);
		CreateState(baseKey, data, 2);
	}

	public static VwaCacheItem RetrieveShapeInfo(string baseKey)
	{
		ULS.SendTraceTag(4015310u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Retrieving shape information.");
		CacheDataType type = CacheDataType.VwaCacheItemType;
		object obj = PeekState(baseKey, type);
		VwaCacheItem vwaCacheItem = obj as VwaCacheItem;
		if (obj != null && vwaCacheItem == null)
		{
			ULS.SendTraceTag(1714894706u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "State data type missmatch.");
		}
		return vwaCacheItem;
	}

	public static VwaErrorInfo RetrieveErrorInfo(string baseKey)
	{
		ULS.SendTraceTag(4015311u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Retrieving error information.");
		CacheDataType type = CacheDataType.VwaErrorInfoType;
		object obj = PeekState(baseKey, type);
		VwaErrorInfo vwaErrorInfo = (VwaErrorInfo)obj;
		if (obj != null && vwaErrorInfo == null)
		{
			ULS.SendTraceTag(1714894707u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "State data type missmatch.");
		}
		return vwaErrorInfo;
	}

	public static void DeleteShapeInfo(string baseKey)
	{
		ULS.SendTraceTag(4015312u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Deleting shape information");
		DeleteState(baseKey);
	}

	public static void DeleteErrorInfo(string baseKey)
	{
		ULS.SendTraceTag(4015313u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Deleting error information");
		DeleteState(baseKey);
	}

	private static string MakeKey(string baseKey, string prefix, HighContrastSettings hcSettings)
	{
		string text = "";
		if (hcSettings != null && hcSettings.IsHighContrast)
		{
			text = $"{hcSettings.BackgroundColor}{hcSettings.ForegroundColor}";
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}_{1}_{2}", new object[3] { prefix, baseKey, text });
	}

	private static void CreateState(string key, object data, int timeout)
	{
		if (!ForceStateService)
		{
			ULS.SendTraceTag(1714894708u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Storing data in the memory cache.");
			DateTime absoluteExpiration = DateTime.UtcNow.AddMinutes(timeout);
			HttpContext.Current.Cache.Insert(key, data, null, absoluteExpiration, Cache.NoSlidingExpiration, CacheItemPriority.High, null);
		}
		try
		{
			ULS.SendTraceTag(1714894709u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Storing data in the state database.");
			StateKey key2 = StateKey.ParseKey(key);
			byte[] state = Serialize(data);
			StateManager.Current.CreateState(key2, state, timeout);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1714894710u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "CreateState failed. Key: {0} Exception: {1}", key, ex.ToString());
		}
	}

	private static object PeekState(string key, CacheDataType type)
	{
		object obj = null;
		if (!ForceStateService)
		{
			ULS.SendTraceTag(1714894711u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Retrieving data from the memory cache.");
			obj = HttpContext.Current.Cache.Get(key);
			if (obj != null)
			{
				return obj;
			}
		}
		try
		{
			ULS.SendTraceTag(1714894712u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Retrieving data from the state database.");
			StateKey key2 = StateKey.ParseKey(key);
			byte[] dataBytes = StateManager.Current.PeekState(key2);
			return Deserialize(dataBytes, type);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1714894713u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "PeekState failed. Key: {0} Exception: {1}", key, ex.ToString());
		}
		return null;
	}

	private static void DeleteState(string key)
	{
		if (!ForceStateService)
		{
			ULS.SendTraceTag(1714894714u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Deleting data from the memory cache.");
			HttpContext.Current.Cache.Remove(key);
		}
		try
		{
			ULS.SendTraceTag(1714894896u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Verbose, "Deleting data from the state database.");
			StateKey key2 = StateKey.ParseKey(key);
			StateManager.Current.DeleteState(key2);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1714894897u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "DeleteState failed. Key: {0} Exception: {1}", key, ex.ToString());
		}
	}

	private static byte[] Serialize(object data)
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Serialize(memoryStream, data);
		return memoryStream.ToArray();
	}

	private static object Deserialize(byte[] dataBytes, CacheDataType type)
	{
		using MemoryStream serializationStream = new MemoryStream(dataBytes);
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		if (type == CacheDataType.VwaCacheItemType)
		{
			binaryFormatter.Binder = new Microsoft.Office.Server.Security.SafeSerialization.ExplicitReferenceSerializationBinder<VwaCacheItem>("VwaCache Deserialization");
		}
		else
		{
			binaryFormatter.Binder = new Microsoft.Office.Server.Security.SafeSerialization.ExplicitReferenceSerializationBinder<VwaErrorInfo>("VwaCache Deserialization");
		}
		return binaryFormatter.Deserialize(serializationStream);
	}
}
