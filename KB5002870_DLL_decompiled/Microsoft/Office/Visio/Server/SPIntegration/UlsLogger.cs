using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.Common;

namespace Microsoft.Office.Visio.Server.SPIntegration;

internal sealed class UlsLogger : Logger
{
	private static UlsLogger logger = null;

	private static object lockObject = new object();

	public static UlsLogger Instance
	{
		get
		{
			if (logger == null)
			{
				lock (lockObject)
				{
					if (logger == null)
					{
						logger = new UlsLogger();
					}
				}
			}
			return logger;
		}
	}

	private UlsLogger()
	{
	}

	public override void LogMessageTag(uint tag, LogCategory category, LogTraceLevel level, string output, params object[] data)
	{
		ULS.SendTraceTag(tag, ParseCategory(category), ParseTraceLevel(level), output, data);
	}

	public override void LogEvent(LogEventType type, params string[] data)
	{
		HasValidEventParameters(type, data);
		switch (type)
		{
		case LogEventType.RasterizationFailed:
			ULSEvent.eventVsrvRasterizationFailed.Send(data[0]);
			break;
		case LogEventType.FileNotFound:
			ULSEvent.eventVsrvFileNotFound.Send(data[0], data[1]);
			break;
		case LogEventType.PrimaryKeyColumnDeleted:
			ULSEvent.eventVsrvPrimaryKeyColumnDeleted.Send(data[0]);
			break;
		case LogEventType.InvalidDataTypeInODCCache:
			ULSEvent.eventVsrvInvalidDataTypeInODCCache.Send(data[0], data[1]);
			break;
		case LogEventType.InvalidDataTypeInPublishedCache:
			ULSEvent.eventVsrvInvalidDataTypeInPublishedCache.Send(data[0], data[1]);
			break;
		case LogEventType.InvalidDataTypeInRenderedCache:
			ULSEvent.eventVsrvInvalidDataTypeInRenderedCache.Send(data[0], data[1]);
			break;
		case LogEventType.ConfigurationManagerNotFound:
			ULSEvent.eventVsrvConfigurationManagerNotFound.Send(data[0]);
			break;
		case LogEventType.TrustedDataProviderError:
			ULSEvent.eventVsrvTrustedDataProviderError.Send(data[0], int.Parse(data[1], CultureInfo.InvariantCulture));
			break;
		case LogEventType.RasterDiagramGenerationFailed:
			ULSEvent.eventVsrvRasterDiagramGenerationFailed.Send(data[0], data[1]);
			break;
		case LogEventType.VectorDiagramGenerationFailed:
			ULSEvent.eventVsrvVectorDiagramGenerationFailed.Send(data[0], data[1]);
			break;
		case LogEventType.FailedToGetRasterDiagram:
			ULSEvent.eventVsrvFailedToGetRasterDiagram.Send(data[0], data[1], data[2]);
			break;
		case LogEventType.FailedToGetVectorDiagram:
			ULSEvent.eventVsrvFailedToGetVectorDiagram.Send(data[0], data[1], data[2]);
			break;
		case LogEventType.ApplicationProxyInvalidEndpoint:
			ULSEvent.eventVsrvApplicationProxyInvalidEndpoint.Send(data[0], data[1]);
			break;
		case LogEventType.DataProviderConnectionFailed:
			ULSEvent.eventVsrvDataProviderConnectionFailed.Send(data[0], data[1]);
			break;
		case LogEventType.FileParseFailed:
			ULSEvent.eventVsrvFileParseFailed.Send(data[0], data[1]);
			break;
		case LogEventType.RasterizerInitializationFailed:
			ULSEvent.eventVsrvRasterizerInitializationFailed.Send(data[0]);
			break;
		case LogEventType.VSDXFileParseError:
			ULSEvent.eventVsrvVSDXFileParseError.Send(data[0], data[1]);
			break;
		case LogEventType.VSDXFailedToGetDiagram:
			ULSEvent.eventVsrvVSDXFailedToGetDiagram.Send(data[0], data[1], data[2]);
			break;
		case LogEventType.VSDXDiagramGenerationFailed:
			ULSEvent.eventVsrvVSDXDiagramGenerationFailed.Send(data[0], data[1], data[2]);
			break;
		case LogEventType.FailedToGetXMLFromStateService:
			ULSEvent.eventVsrvFailedToGetXMLFromStateService.Send(data[0], data[1]);
			break;
		case LogEventType.FailedToSaveComment:
			ULSEvent.eventVsrvFailedToSaveComment.Send(data[0], data[1]);
			break;
		case LogEventType.ServiceUnavailable:
			ULSEvent.eventVsrvServiceUnavailable.Send(data[0]);
			break;
		case LogEventType.SecureStoreNotConfigured:
			ULSEvent.eventVsrvSecureStoreNotConfigured.Send(data[0]);
			break;
		case LogEventType.CacheNotFound:
			ULSEvent.eventVsrvCacheNotFound.Send();
			break;
		case LogEventType.PermissionDenied:
			ULSEvent.eventVsrvPermissionDenied.Send(data[0]);
			break;
		case LogEventType.ConnectionPermissionDenied:
			ULSEvent.eventVsrvConnectionPermissionDenied.Send(data[0], data[1], data[2]);
			break;
		case LogEventType.TimeoutExceeded:
			ULSEvent.eventVsrvTimeoutExceeded.Send();
			break;
		}
	}

	public override void StartMethodTag(uint tag, LogCategory category, string methodName)
	{
		ULS.SendTraceTag(tag, ParseCategory(category), ULSTraceLevel.Verbose, "Enter method {0}", methodName);
	}

	public override void EndMethodTag(uint tag, LogCategory category, string methodName)
	{
		ULS.SendTraceTag(tag, ParseCategory(category), ULSTraceLevel.Verbose, "End method {0}", methodName);
	}

	private static ULSCat ParseCategory(LogCategory category)
	{
		return category switch
		{
			LogCategory.Administration => ULSCat.msoulscat_VSRV_Administration, 
			LogCategory.DataConnection => ULSCat.msoulscat_VSRV_DataConnection, 
			LogCategory.FileHandler => ULSCat.msoulscat_VSRV_FileHandler, 
			LogCategory.Refresh => ULSCat.msoulscat_VSRV_Refresh, 
			LogCategory.VisioWebAccess => ULSCat.msoulscat_VSRV_VisioWebAccess, 
			LogCategory.RDM => ULSCat.msoulscat_VSRV_RDM, 
			LogCategory.Model => ULSCat.msoulscat_VSRV_Model, 
			LogCategory.Recalc => ULSCat.msoulscat_VSRV_Recalc, 
			LogCategory.Parser => ULSCat.msoulscat_VSRV_Parser, 
			_ => ULSCat.msoulscat_VSRV_VisioGraphicsService, 
		};
	}

	private static ULSTraceLevel ParseTraceLevel(LogTraceLevel type)
	{
		return type switch
		{
			LogTraceLevel.Unexpected => ULSTraceLevel.Unexpected, 
			LogTraceLevel.Monitorable => ULSTraceLevel.Unexpected, 
			LogTraceLevel.High => ULSTraceLevel.High, 
			LogTraceLevel.Medium => ULSTraceLevel.Medium, 
			LogTraceLevel.Verbose => ULSTraceLevel.Verbose, 
			_ => ULSTraceLevel.VerboseEx, 
		};
	}

	private static bool HasValidEventParameters(LogEventType type, params string[] data)
	{
		switch (type)
		{
		case LogEventType.CacheNotFound:
		case LogEventType.TimeoutExceeded:
			return data.Length == 0;
		case LogEventType.RasterizationFailed:
		case LogEventType.PrimaryKeyColumnDeleted:
		case LogEventType.ConfigurationManagerNotFound:
		case LogEventType.RasterizerInitializationFailed:
		case LogEventType.ServiceUnavailable:
		case LogEventType.SecureStoreNotConfigured:
		case LogEventType.PermissionDenied:
			return data.Length == 1;
		case LogEventType.FileNotFound:
		case LogEventType.InvalidDataTypeInODCCache:
		case LogEventType.InvalidDataTypeInPublishedCache:
		case LogEventType.InvalidDataTypeInRenderedCache:
		case LogEventType.TrustedDataProviderError:
		case LogEventType.RasterDiagramGenerationFailed:
		case LogEventType.VectorDiagramGenerationFailed:
		case LogEventType.ApplicationProxyInvalidEndpoint:
		case LogEventType.DataProviderConnectionFailed:
		case LogEventType.FileParseFailed:
		case LogEventType.VSDXFileParseError:
		case LogEventType.FailedToGetXMLFromStateService:
		case LogEventType.FailedToSaveComment:
			return data.Length == 2;
		case LogEventType.FailedToGetRasterDiagram:
		case LogEventType.FailedToGetVectorDiagram:
		case LogEventType.VSDXFailedToGetDiagram:
		case LogEventType.VSDXDiagramGenerationFailed:
		case LogEventType.ConnectionPermissionDenied:
			return data.Length == 3;
		default:
			return false;
		}
	}
}
