using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Xslt;

namespace Microsoft.SharePoint.WebPartPages;

internal class AppDomainHelper
{
	private const int MAXCOUNT = 100;

	internal const string CustomizeXslProperty = "CustomizedXsl";

	internal const string CustomizeXslDictionary = "CustomizeXslDictionary";

	private static object g_Lock = new object();

	private static AppDomain _serializeAppDomain;

	private static int _executionCounter;

	public static AppDomain CurrentAppDomain
	{
		get
		{
			if (_serializeAppDomain == null)
			{
				EnsureAppDomain();
			}
			return _serializeAppDomain;
		}
	}

	private static void EnsureAppDomain()
	{
		if (_serializeAppDomain == null)
		{
			lock (g_Lock)
			{
				if (_serializeAppDomain == null)
				{
					_serializeAppDomain = AppDomain.CreateDomain("serialization");
				}
			}
		}
		lock (g_Lock)
		{
			_executionCounter++;
		}
		if (_executionCounter > 100)
		{
			lock (g_Lock)
			{
				AppDomain.Unload(_serializeAppDomain);
				_serializeAppDomain = AppDomain.CreateDomain("serialization");
				_executionCounter = 0;
			}
		}
	}

	public static byte[] DoSerialize(STransform baseXslt, string Xsl, string baseViewID, string templateType, string viewStyleID, GenerateCustomXsl delg)
	{
		try
		{
			EnsureAppDomain();
			lock (g_Lock)
			{
				DomainRunner domainRunner = new DomainRunner(delg, Xsl, null, baseXslt, baseViewID, templateType, viewStyleID, ULS.CorrelationGet());
				_serializeAppDomain.DoCallBack(domainRunner.Invoke2);
				return (byte[])_serializeAppDomain.GetData("CustomizedXsl");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(862939442u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", "Error while executing in separate appdomain: " + ex.ToString());
		}
		return null;
	}

	public static DeltaCompilationResult DoSerializeEx(STransform baseXslt, string webUrl, string Xsl, Dictionary<string, Tuple<string, DateTime, byte>> dict, string baseViewID, string templateType, string viewStyleID, GenerateCustomXslEx delg)
	{
		try
		{
			EnsureAppDomain();
			lock (g_Lock)
			{
				DomainRunner domainRunner = new DomainRunner(delg, webUrl, Xsl, dict, baseXslt, baseViewID, templateType, viewStyleID, ULS.CorrelationGet());
				_serializeAppDomain.DoCallBack(domainRunner.Invoke2);
				return (DeltaCompilationResult)_serializeAppDomain.GetData("CustomizedXsl");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1701394796u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", "Error while executing in separate appdomain: " + ex.ToString());
		}
		return null;
	}
}
