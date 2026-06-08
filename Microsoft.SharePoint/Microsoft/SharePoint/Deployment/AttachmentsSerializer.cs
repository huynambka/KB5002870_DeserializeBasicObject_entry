using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001764 RID: 5988
	internal sealed class AttachmentsSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600F827 RID: 63527 RVA: 0x0060E0A0 File Offset: 0x0060C2A0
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
				this.GetDataFromDataSet(obj, info, context);
				return;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x0600F828 RID: 63528 RVA: 0x0060E0DC File Offset: 0x0060C2DC
		protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
		{
			DataRow dataRow = (DataRow)obj;
			ExportStreamingContext exportStreamingContext = (ExportStreamingContext)context.Context;
			SPExportSettings settings = exportStreamingContext.Settings;
			ExportDataFileManager exportFileManager = exportStreamingContext.ExportFileManager;
			ExportObjectManager objectManager = ((ExportStreamingContext)context.Context).ObjectManager;
			string text = (string)dataRow.ItemArray[11];
			settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("AttachmentImportExport", new object[]
			{
				SPResource.GetString("Exporting", new object[0]),
				text
			}));
			Guid guid = new Guid(dataRow.ItemArray[2].ToString());
			info.AddValue("Url", text);
			string text2 = text;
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
					string text3;
					string text4;
					stream = SPFile.GetFileStream(web, SPResourcePath.FromDecodedUrlUnsafe(text, false), SPFileLevel.Published, OpenBinaryFlags.OpenBinaryFlags_Unprotected, null, out text3, out text4);
				}
				catch (Exception ex)
				{
					SPExportObject spexportObject = new SPExportObject();
					spexportObject.Id = (Guid)dataRow.ItemArray[1];
					spexportObject.Type = SPDeploymentObjectType.File;
					spexportObject.Url = text2;
					settings.Logger.Log(DeploymentLogSeverity.Error, spexportObject, ex, false);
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
				string text5 = exportFileManager.AddFile(stream);
				info.AddValue("FileValue", text5);
			}
			finally
			{
				if (stream != null)
				{
					stream.Close();
				}
			}
			FileSerializer.HandleMetaInfo(objectManager, web, dataRow.ItemArray[5], info);
		}

		// Token: 0x0600F829 RID: 63529 RVA: 0x0060E324 File Offset: 0x0060C524
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			SPListItem splistItem = obj as SPListItem;
			base.InitializeImport(null, context.Context as ImportStreamingContext);
			XmlElement xmlElement = (XmlElement)info.GetValue("Attachment", typeof(XmlElement));
			SPLoggerObject sploggerObject = (SPLoggerObject)info.GetValue("SPLoggerObject", typeof(SPLoggerObject));
			string attribute = xmlElement.GetAttribute("Name");
			base.InitializeLoggerObject(SPDeploymentObjectType.ListItem, new Guid(xmlElement.GetAttribute("Id")), attribute);
			base.LoggerObject.Type = "Attachment";
			base.LoggerObject.Indention = sploggerObject.Indention;
			if (!xmlElement.HasAttribute("FailureMessage"))
			{
				for (int i = 0; i < splistItem.Attachments.Count; i++)
				{
					if (splistItem.Attachments[i] == attribute)
					{
						return splistItem;
					}
				}
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("Importing", new object[0]));
				string attribute2 = xmlElement.GetAttribute("FileValue");
				FileInfo fileInfo = FileSerializer.GetFileInfo(base.ImportContext, attribute2);
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Start();
				long num;
				byte[] array;
				long length;
				using (SPFileStream targetFileStream = FileSerializer.GetTargetFileStream(base.ImportSettings, fileInfo, attribute2, splistItem.Web, sploggerObject))
				{
					stopwatch.Stop();
					num = (long)stopwatch.Elapsed.TotalMilliseconds;
					array = new byte[targetFileStream.Length];
					targetFileStream.Read(array, 0, array.Length);
					length = targetFileStream.Length;
				}
				try
				{
					stopwatch.Restart();
					splistItem.Attachments.AddAttachment(SPResourcePath.FromDecodedUrlUnsafe(attribute, false), array);
					stopwatch.Stop();
					long num2 = (long)stopwatch.Elapsed.TotalMilliseconds;
					base.ImportSettings.Logger.Statistics.IncrementFileStats(length, num, num2);
					base.ImportSettings.Logger.RealTimeLogger.LogJobProgress(base.ImportSettings.Logger.Statistics);
					DeploymentSerializationSurrogate.UpdateWorkItemHeartbeat(base.ImportSettings);
				}
				catch (Exception ex)
				{
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, false);
					if (base.ImportSettings.HaltOnNonfatalError)
					{
						throw;
					}
				}
				return splistItem;
			}
			string @string = SPResource.GetString("ImportedItemFailedOnExport", new object[] { xmlElement.GetAttribute("FailureMessage") });
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, @string);
			if (base.ImportSettings.HaltOnNonfatalError)
			{
				throw new SPException(@string);
			}
			return null;
		}
	}
}
