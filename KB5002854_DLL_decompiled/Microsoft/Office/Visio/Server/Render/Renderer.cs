using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using Microsoft.Office.Graphics;
using Microsoft.Office.Visio.Server.Common;
using Microsoft.Office.Visio.Server.Model;
using Microsoft.Office.Visio.Server.TextServices;

namespace Microsoft.Office.Visio.Server.Render;

internal static class Renderer
{
	internal static void StartSB()
	{
		SbLogRdm.Init();
		int num = SBInitializer.StartSB();
		if (num != 0)
		{
			Logger.Current.LogEvent(LogEventType.RasterizerInitializationFailed, num.ToString(CultureInfo.InvariantCulture));
			throw new InvalidOperationException();
		}
	}

	internal static void StopSB()
	{
		Logger.Current.StartMethodTag(1446677u, LogCategory.RDM, "Renderer.StopSB");
		SBInitializer.StopSB();
	}

	internal static SbRasterPng GetSbRasterPng(RenderingPage renderingPage)
	{
		Logger.Current.StartMethodTag(1446678u, LogCategory.RDM, "Renderer.GetSbRasterPng");
		return renderingPage.GetSbRasterPng(ZoomScale.Zoom80);
	}

	internal static RenderingDiagram GetRenderingDiagram(Document document)
	{
		Logger.Current.StartMethodTag(1446679u, LogCategory.RDM, "Renderer.GetRenderingDiagram");
		return new RenderingDiagram(document);
	}

	internal static RenderingDiagram ProcessAll(Document doc, bool firstPageOnly)
	{
		Logger.Current.StartMethodTag(1446680u, LogCategory.RDM, "Renderer.ProcessAll");
		RenderingDiagram renderingDiagram = GetRenderingDiagram(doc);
		using (new ThreadTextShared())
		{
			renderingDiagram.Render(null, firstPageOnly);
		}
		renderingDiagram.Rasterize();
		return renderingDiagram;
	}

	internal static string GetPngFilePath(string folder, string pngFilePrefix, string pageName, ZoomScale zoom)
	{
		Logger.Current.StartMethodTag(1446681u, LogCategory.RDM, "Renderer.GetPngFilePath");
		if (folder == null)
		{
			folder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location.ToString());
		}
		string text = string.Empty;
		string text2;
		string text3;
		checked
		{
			if (folder != null && folder.Length > 0 && folder[folder.Length - 1] != Path.DirectorySeparatorChar)
			{
				text += Path.DirectorySeparatorChar;
			}
			if (pngFilePrefix == null || (pngFilePrefix != null && pngFilePrefix.Length == 0))
			{
				pngFilePrefix = "File";
			}
			text2 = folder + text + pngFilePrefix + "_";
			text3 = RenderUtility.CleanFileName(pageName);
			int num = text2.Length + text3.Length + 8 - 259;
			if (num > 0)
			{
				text3 = text3.Substring(0, text3.Length - num);
				Logger.Current.LogMessageTag(2209110u, LogCategory.RDM, LogTraceLevel.Medium, "Page name {0} is too long and is trimmed to {1}", pageName, text3);
			}
		}
		return text2 + text3 + "_" + (int)zoom + ".png";
	}

	internal static void SaveFile(string file, byte[] data)
	{
		FileStream fileStream = new FileStream(file, FileMode.Create, FileAccess.Write);
		fileStream.Write(data, 0, data.Length);
		fileStream.Close();
	}
}
