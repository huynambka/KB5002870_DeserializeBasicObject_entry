using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Deployment;

internal sealed class AttachmentsSerializer : DeploymentSerializationSurrogate
{
	public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		if (context.Context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (obj is DataRow)
		{
			GetDataFromDataSet(obj, info, context);
			return;
		}
		throw new InvalidOperationException();
	}

	protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
	{
		DataRow dataRow = (DataRow)obj;
		ExportStreamingContext exportStreamingContext = (ExportStreamingContext)context.Context;
		SPExportSettings settings = exportStreamingContext.Settings;
		ExportDataFileManager exportFileManager = exportStreamingContext.ExportFileManager;
		ExportObjectManager objectManager = ((ExportStreamingContext)context.Context).ObjectManager;
		string text = (string)dataRow.ItemArray[11];
		settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("AttachmentImportExport", SPResource.GetString("Exporting"), text));
		Guid guid = new Guid(dataRow.ItemArray[2].ToString());
		info.AddValue("Url", text);
		string url = text;
		info.AddValue("Id", dataRow.ItemArray[1]);
		info.AddValue("ParentWebId", guid);
		info.AddValue("Name", dataRow.ItemArray[10]);
		info.AddValue("TimeCreated", dataRow.ItemArray[6]);
		info.AddValue("TimeLastModified", dataRow.ItemArray[7]);
		SPWeb web = objectManager.GetWeb(guid);
		if (!text.StartsWith("/"))
		{
			text = "/" + text;
		}
		if (text.StartsWith(web.ServerRelativeUrl))
		{
			text = text.Substring(web.ServerRelativeUrl.Length);
		}
		if (text.StartsWith("/"))
		{
			text = text.Substring(1);
		}
		Stream stream = null;
		try
		{
			try
			{
				stream = SPFile.GetFileStream(web, SPResourcePath.FromDecodedUrlUnsafe(text), SPFileLevel.Published, (OpenBinaryFlags)2, null, out var _, out var _);
			}
			catch (Exception ex)
			{
				SPExportObject sPExportObject = new SPExportObject();
				sPExportObject.Id = (Guid)dataRow.ItemArray[1];
				sPExportObject.Type = SPDeploymentObjectType.File;
				sPExportObject.Url = url;
				settings.Logger.Log(DeploymentLogSeverity.Error, sPExportObject, ex, throwNewException: false);
				info.AddValue("FailureMessage", ex.Message);
				if (settings.HaltOnNonfatalError)
				{
					throw;
				}
			}
			if (stream == null)
			{
				return;
			}
			string value = exportFileManager.AddFile(stream);
			info.AddValue("FileValue", value);
		}
		finally
		{
			stream?.Close();
		}
		FileSerializer.HandleMetaInfo(objectManager, web, dataRow.ItemArray[5], info);
	}

	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		SPListItem sPListItem = obj as SPListItem;
		InitializeImport(null, context.Context as ImportStreamingContext);
		XmlElement xmlElement = (XmlElement)info.GetValue("Attachment", typeof(XmlElement));
		SPLoggerObject sPLoggerObject = (SPLoggerObject)info.GetValue("SPLoggerObject", typeof(SPLoggerObject));
		string attribute = xmlElement.GetAttribute("Name");
		InitializeLoggerObject(SPDeploymentObjectType.ListItem, new Guid(xmlElement.GetAttribute("Id")), attribute);
		base.LoggerObject.Type = "Attachment";
		base.LoggerObject.Indention = sPLoggerObject.Indention;
		if (xmlElement.HasAttribute("FailureMessage"))
		{
			string text = SPResource.GetString("ImportedItemFailedOnExport", xmlElement.GetAttribute("FailureMessage"));
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, text);
			if (base.ImportSettings.HaltOnNonfatalError)
			{
				throw new SPException(text);
			}
			return null;
		}
		for (int i = 0; i < sPListItem.Attachments.Count; i++)
		{
			if (sPListItem.Attachments[i] == attribute)
			{
				return sPListItem;
			}
		}
		base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("Importing"));
		string attribute2 = xmlElement.GetAttribute("FileValue");
		FileInfo fileInfo = FileSerializer.GetFileInfo(base.ImportContext, attribute2);
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		long downloadTime;
		byte[] array;
		long length;
		using (SPFileStream sPFileStream = FileSerializer.GetTargetFileStream(base.ImportSettings, fileInfo, attribute2, sPListItem.Web, sPLoggerObject))
		{
			stopwatch.Stop();
			downloadTime = (long)stopwatch.Elapsed.TotalMilliseconds;
			array = new byte[sPFileStream.Length];
			sPFileStream.Read(array, 0, array.Length);
			length = sPFileStream.Length;
		}
		try
		{
			stopwatch.Restart();
			sPListItem.Attachments.AddAttachment(SPResourcePath.FromDecodedUrlUnsafe(attribute), array);
			stopwatch.Stop();
			long creationTime = (long)stopwatch.Elapsed.TotalMilliseconds;
			base.ImportSettings.Logger.Statistics.IncrementFileStats(length, downloadTime, creationTime);
			base.ImportSettings.Logger.RealTimeLogger.LogJobProgress(base.ImportSettings.Logger.Statistics);
			DeploymentSerializationSurrogate.UpdateWorkItemHeartbeat(base.ImportSettings);
		}
		catch (Exception exception)
		{
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, exception, throwNewException: false);
			if (base.ImportSettings.HaltOnNonfatalError)
			{
				throw;
			}
		}
		return sPListItem;
	}
}
