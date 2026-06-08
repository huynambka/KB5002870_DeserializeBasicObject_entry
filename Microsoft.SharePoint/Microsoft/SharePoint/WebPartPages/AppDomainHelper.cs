using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Xslt;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D18 RID: 11544
	internal class AppDomainHelper
	{
		// Token: 0x170091A3 RID: 37283
		// (get) Token: 0x0601BEF9 RID: 114425 RVA: 0x0097CDD2 File Offset: 0x0097AFD2
		public static AppDomain CurrentAppDomain
		{
			get
			{
				if (AppDomainHelper._serializeAppDomain == null)
				{
					AppDomainHelper.EnsureAppDomain();
				}
				return AppDomainHelper._serializeAppDomain;
			}
		}

		// Token: 0x0601BEFA RID: 114426 RVA: 0x0097CDE8 File Offset: 0x0097AFE8
		private static void EnsureAppDomain()
		{
			if (AppDomainHelper._serializeAppDomain == null)
			{
				lock (AppDomainHelper.g_Lock)
				{
					if (AppDomainHelper._serializeAppDomain == null)
					{
						AppDomainHelper._serializeAppDomain = AppDomain.CreateDomain("serialization");
					}
				}
			}
			lock (AppDomainHelper.g_Lock)
			{
				AppDomainHelper._executionCounter++;
			}
			if (AppDomainHelper._executionCounter > 100)
			{
				lock (AppDomainHelper.g_Lock)
				{
					AppDomain.Unload(AppDomainHelper._serializeAppDomain);
					AppDomainHelper._serializeAppDomain = AppDomain.CreateDomain("serialization");
					AppDomainHelper._executionCounter = 0;
				}
			}
		}

		// Token: 0x0601BEFB RID: 114427 RVA: 0x0097CEC8 File Offset: 0x0097B0C8
		public static byte[] DoSerialize(STransform baseXslt, string Xsl, string baseViewID, string templateType, string viewStyleID, GenerateCustomXsl delg)
		{
			try
			{
				AppDomainHelper.EnsureAppDomain();
				lock (AppDomainHelper.g_Lock)
				{
					DomainRunner domainRunner = new DomainRunner(delg, Xsl, null, baseXslt, baseViewID, templateType, viewStyleID, ULS.CorrelationGet());
					AppDomainHelper._serializeAppDomain.DoCallBack(new CrossAppDomainDelegate(domainRunner.Invoke2));
					return (byte[])AppDomainHelper._serializeAppDomain.GetData("CustomizedXsl");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(862939442U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", new object[] { "Error while executing in separate appdomain: " + ex.ToString() });
			}
			return null;
		}

		// Token: 0x0601BEFC RID: 114428 RVA: 0x0097CF90 File Offset: 0x0097B190
		public static DeltaCompilationResult DoSerializeEx(STransform baseXslt, string webUrl, string Xsl, Dictionary<string, Tuple<string, DateTime, byte>> dict, string baseViewID, string templateType, string viewStyleID, GenerateCustomXslEx delg)
		{
			try
			{
				AppDomainHelper.EnsureAppDomain();
				lock (AppDomainHelper.g_Lock)
				{
					DomainRunner domainRunner = new DomainRunner(delg, webUrl, Xsl, dict, baseXslt, baseViewID, templateType, viewStyleID, ULS.CorrelationGet());
					AppDomainHelper._serializeAppDomain.DoCallBack(new CrossAppDomainDelegate(domainRunner.Invoke2));
					return (DeltaCompilationResult)AppDomainHelper._serializeAppDomain.GetData("CustomizedXsl");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1701394796U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", new object[] { "Error while executing in separate appdomain: " + ex.ToString() });
			}
			return null;
		}

		// Token: 0x04017597 RID: 95639
		private const int MAXCOUNT = 100;

		// Token: 0x04017598 RID: 95640
		internal const string CustomizeXslProperty = "CustomizedXsl";

		// Token: 0x04017599 RID: 95641
		internal const string CustomizeXslDictionary = "CustomizeXslDictionary";

		// Token: 0x0401759A RID: 95642
		private static object g_Lock = new object();

		// Token: 0x0401759B RID: 95643
		private static AppDomain _serializeAppDomain;

		// Token: 0x0401759C RID: 95644
		private static int _executionCounter;
	}
}
