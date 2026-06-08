using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.ServiceModel;
using System.Threading;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class RefreshEngine
{
	private Core core;

	private DiagramRequest request;

	private PublishedDiagram publishedDiagram;

	private VectorDiagram outputDiagram;

	private Exception recalcException;

	private XmlDocument shapeInfoXmlDoc;

	private string updatedShapeInfo;

	private string updatedShapeGraphics;

	private List<DiagramResource> updatedFonts;

	private Guid correlationGuid;

	internal VectorDiagram OutputDiagram => CreateOutputDiagram(disableRefresh: false);

	internal RefreshEngine(Core core, DiagramRequest request, PublishedDiagram publishedDiagram)
	{
		this.core = core;
		this.request = request;
		this.publishedDiagram = publishedDiagram;
		updatedFonts = new List<DiagramResource>();
	}

	internal VectorDiagram CreateOutputDiagram(bool disableRefresh)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Expected O, but got Unknown
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Expected O, but got Unknown
		checked
		{
			VGSPage page = publishedDiagram.GetPage((ulong)((BaseRequestContract)request).PageNumber);
			if (!page.IsStatic && !disableRefresh)
			{
				Refresh();
			}
			else
			{
				updatedShapeGraphics = page.VGSShapeGraphic;
				updatedFonts.Clear();
				updatedShapeInfo = page.VGSShapeInfo.XmlString;
			}
			outputDiagram = new VectorDiagram();
			if (((BaseRequestContract)request).DataSources != null)
			{
				((DiagramBase)outputDiagram).DataSources = ((BaseRequestContract)request).DataSources;
			}
			else
			{
				outputDiagram.OutputPage = new RenderedPage();
				SetPrecomputedPageSize(page);
				outputDiagram.OutputPage.Width = page.Width;
				outputDiagram.OutputPage.Height = page.Height;
				outputDiagram.AreaMaps = page.VGSShapeOutline;
				outputDiagram.OutputPage.ShapeInfo = updatedShapeInfo;
				ApplyDocumentInfo();
				if (disableRefresh && !request.IsStaticPage)
				{
					SetRefreshWarningFlag();
				}
				outputDiagram.OutputPage.ShapeInfo = shapeInfoXmlDoc.OuterXml;
				outputDiagram.OutputPage.Xaml = updatedShapeGraphics;
				outputDiagram.OutputPage.Resources = (DiagramResource[])(object)new DiagramResource[page.Resources.Count + publishedDiagram.Resources.Count + updatedFonts.Count];
				for (int i = 0; i < page.Resources.Count; i++)
				{
					VGSByteData vGSByteData = page.Resources[i];
					outputDiagram.OutputPage.Resources[i] = new DiagramResource();
					outputDiagram.OutputPage.Resources[i].Name = vGSByteData.Name;
					outputDiagram.OutputPage.Resources[i].ByteData = vGSByteData.GetByteData();
				}
				for (int j = 0; j < publishedDiagram.Resources.Count; j++)
				{
					VGSByteData vGSByteData2 = publishedDiagram.Resources[j];
					outputDiagram.OutputPage.Resources[page.Resources.Count + j] = new DiagramResource();
					outputDiagram.OutputPage.Resources[page.Resources.Count + j].Name = vGSByteData2.Name;
					outputDiagram.OutputPage.Resources[page.Resources.Count + j].ByteData = vGSByteData2.GetByteData();
				}
				for (int k = 0; k < updatedFonts.Count; k++)
				{
					outputDiagram.OutputPage.Resources[page.Resources.Count + publishedDiagram.Resources.Count + k] = updatedFonts[k];
				}
				((DiagramBase)outputDiagram).CacheAge = CalculateCacheAge(page.IsStatic);
			}
			return outputDiagram;
		}
	}

	private static void SetPrecomputedPageSize(VGSPage page)
	{
		if (page.Width > 0 && page.Height > 0)
		{
			return;
		}
		string text = null;
		string text2 = null;
		XmlReaderSettings settings = VwaUtility.CreateSafeXmlReaderSettings();
		StringReader stringReader = new StringReader(page.VGSShapeGraphic);
		try
		{
			using XmlReader xmlReader = XmlReader.Create(stringReader, settings);
			stringReader = null;
			if (xmlReader.ReadToFollowing("Canvas"))
			{
				text = xmlReader.GetAttribute("Width");
				text2 = xmlReader.GetAttribute("Height");
			}
		}
		finally
		{
			stringReader?.Dispose();
		}
		double result = 0.0;
		double result2 = 0.0;
		if (!string.IsNullOrEmpty(text) && !double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
		{
			result = 0.0;
		}
		if (!string.IsNullOrEmpty(text2) && !double.TryParse(text2, NumberStyles.Float, CultureInfo.InvariantCulture, out result2))
		{
			result2 = 0.0;
		}
		if (result > 0.0 && result2 > 0.0)
		{
			page.Width = Convert.ToInt32(Math.Ceiling(result));
			page.Height = Convert.ToInt32(Math.Ceiling(result2));
		}
	}

	private void Refresh()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Invalid comparison between Unknown and I4
		ULS.SendTraceTag(4285462u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "[Telemetry] Refresh triggered on file: {0}", publishedDiagram.FileUrl);
		bool flag = ((BaseRequestContract)request).DataSources == null;
		publishedDiagram.CurrentPageIndex = Convert.ToUInt64(((BaseRequestContract)request).PageNumber);
		VGSPage page = publishedDiagram.GetPage(checked((ulong)((BaseRequestContract)request).PageNumber));
		PerfmonDuration val = new PerfmonDuration();
		val.Start(PCID.VsrvVGSDataRefreshTime, PCID.VsrvVGSDataRefreshTimeBase);
		XmlDocument xmlDocument = new XmlDocument();
		VwaUtility.SafeLoadXml(publishedDiagram.VGSDataConnection, xmlDocument);
		DataProviderManager dataManager = DataProviderManager.CreateDataProviderManager(xmlDocument.CreateNavigator(), core.DisableConfigChecks, publishedDiagram.FileUrl, ((BaseRequestContract)request).PageNumber);
		if (flag)
		{
			List<AddonDataSource> list = new List<AddonDataSource>();
			foreach (DataProvider value in dataManager.DataProviders.Values)
			{
				if (value != null && (int)value.ProviderType == 6 && value.Queries.Count > 0)
				{
					AddonDataProvider addonDataProvider = (AddonDataProvider)value;
					addonDataProvider.GatherDataSourceInfo();
					list.Add(addonDataProvider.DataSource);
				}
			}
			if (list.Count > 0)
			{
				((BaseRequestContract)request).DataSources = list.ToArray();
			}
		}
		else
		{
			AddonDataProvider addonDataProvider2 = null;
			AddonDataSource[] dataSources = ((BaseRequestContract)request).DataSources;
			foreach (AddonDataSource val2 in dataSources)
			{
				if (dataManager.DataProviders[val2.Id] is AddonDataProvider addonDataProvider3)
				{
					addonDataProvider3.DataSource = val2;
				}
			}
			((BaseRequestContract)request).DataSources = null;
		}
		if (flag && ((BaseRequestContract)request).DataSources != null)
		{
			return;
		}
		updatedShapeGraphics = page.VGSShapeGraphic;
		updatedFonts.Clear();
		updatedShapeInfo = page.VGSShapeInfo.XmlString;
		if (dataManager.DataProviders.Count <= 0)
		{
			return;
		}
		dataManager.ExecuteAsynchronousQueries();
		val.End();
		ULS.SendTraceTag(1664709432u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start recalc for {0}", new object[1] { ((BaseRequestContract)request).FileUri }));
		correlationGuid = ULS.CorrelationGetVisibleID();
		ThreadStart start = delegate
		{
			Recalc(page, dataManager, correlationGuid);
		};
		Thread thread = new Thread(start);
		int millisecondsTimeout = (core.DisableConfigChecks ? 3600000 : checked(VisioServerContext.Default.ConfigurationManager.ServiceSettings.MaxRecalcDuration * 1000));
		thread.Start();
		thread.Join(millisecondsTimeout);
		if (thread.IsAlive)
		{
			thread.Abort();
			thread.Join(100);
			if (recalcException is ThreadAbortException)
			{
				recalcException = null;
			}
			ULS.SendTraceTag(1664709433u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "terminating recalc for {0}", new object[1] { ((BaseRequestContract)request).FileUri }));
			throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)26));
		}
		if (recalcException != null)
		{
			ULS.SendTraceTag(1664709473u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "recalc failed for {0} due to {1}", new object[2]
			{
				((BaseRequestContract)request).FileUri,
				recalcException.ToString()
			}));
			throw recalcException;
		}
		ULS.SendTraceTag(1664709474u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "End recalc for {0}", new object[1] { ((BaseRequestContract)request).FileUri }));
	}

	private void Recalc(VGSPage page, DataProviderManager dataManager, Guid correlationId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		ULS.CorrelationStart(correlationId);
		try
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			PerfmonDuration val = new PerfmonDuration();
			val.Start(PCID.VsrvVGSDataBindingTime, PCID.VsrvVGSDataBindingTimeBase);
			XmlDocument xmlDocument = new XmlDocument();
			VwaUtility.SafeLoadXml(page.VGSShapeInfo.XmlString, xmlDocument);
			if (dataManager != null)
			{
				DataBinding dataBinding = new DataBinding(dataManager, publishedDiagram);
				dataBinding.ShapeInfoChanged = dictionary;
				dataBinding.Load(publishedDiagram.VGSDataBinding);
				dataBinding.UpdateShapeInfo(xmlDocument.CreateNavigator());
			}
			else
			{
				DataBinding.SetBindingStatus(xmlDocument.CreateNavigator(), (DataBindingStates)1073741824);
			}
			if (dictionary.Count > 0)
			{
				DataGraphicRecalc dataGraphicRecalc = new DataGraphicRecalc(xmlDocument.CreateNavigator(), page);
				dataGraphicRecalc.ShapeInfoChanged = dictionary;
				updatedShapeGraphics = dataGraphicRecalc.Recalc(out updatedFonts);
				dataGraphicRecalc.XamlUpdater = null;
			}
			val.End();
			updatedShapeInfo = xmlDocument.OuterXml;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1718433592u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "recalc failed : {0}", new object[1] { ex.ToString() }));
			recalcException = ex;
		}
		finally
		{
			ULS.CorrelationEnd();
		}
	}

	private XmlDocument CreateShapeInfoXmlDoc()
	{
		if (shapeInfoXmlDoc == null)
		{
			shapeInfoXmlDoc = new XmlDocument();
			VwaUtility.SafeLoadXml(outputDiagram.OutputPage.ShapeInfo, shapeInfoXmlDoc);
		}
		return shapeInfoXmlDoc;
	}

	private void ApplyDocumentInfo()
	{
		XmlDocument xmlDocument = CreateShapeInfoXmlDoc();
		XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("DocumentID");
		xmlAttribute.Value = publishedDiagram.FileUniqueID.ToString();
		xmlDocument.DocumentElement.Attributes.Append(xmlAttribute);
		xmlAttribute = xmlDocument.CreateAttribute("DocumentTimestamp");
		xmlAttribute.Value = publishedDiagram.TimeLastModified.Ticks.ToString(CultureInfo.InvariantCulture);
		xmlDocument.DocumentElement.Attributes.Append(xmlAttribute);
	}

	private void SetRefreshWarningFlag()
	{
		XmlDocument xmlDocument = CreateShapeInfoXmlDoc();
		XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("RefreshWarning");
		xmlAttribute.Value = "1";
		xmlDocument.DocumentElement.Attributes.Append(xmlAttribute);
	}

	private int CalculateCacheAge(bool staticPage)
	{
		if (core.DisableConfigChecks)
		{
			return 34560;
		}
		if (staticPage)
		{
			return VisioServerContext.Default.ConfigurationManager.ServiceSettings.MaxDiagramCacheAge;
		}
		return VisioServerContext.Default.ConfigurationManager.ServiceSettings.MinDiagramCacheAge;
	}
}
