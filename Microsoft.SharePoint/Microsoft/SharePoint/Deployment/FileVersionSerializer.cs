using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001788 RID: 6024
	internal sealed class FileVersionSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600F9E9 RID: 63977 RVA: 0x0061F990 File Offset: 0x0061DB90
		private SPWeb GetParentWeb(DataRow parentDataRow)
		{
			Guid guid = (Guid)parentDataRow.ItemArray[3];
			SPWeb spweb = null;
			if (this.m_ExportContext != null)
			{
				ExportObjectManager objectManager = this.m_ExportContext.ObjectManager;
				spweb = objectManager.GetWeb(guid);
			}
			return spweb;
		}

		// Token: 0x17004D03 RID: 19715
		// (get) Token: 0x0600F9EA RID: 63978 RVA: 0x0061F9CA File Offset: 0x0061DBCA
		private string FileUrl
		{
			get
			{
				return (string)this.m_ParentDataRow.ItemArray[1];
			}
		}

		// Token: 0x0600F9EB RID: 63979 RVA: 0x0061F9E0 File Offset: 0x0061DBE0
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
			this.m_ExportContext = (ExportStreamingContext)context.Context;
			if (obj is DataRow)
			{
				this.GetDataFromDataSet(obj, info, context);
				return;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x0600F9EC RID: 63980 RVA: 0x0061FA38 File Offset: 0x0061DC38
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600F9ED RID: 63981 RVA: 0x0061FA40 File Offset: 0x0061DC40
		protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
		{
			DataRow dataRow = (DataRow)obj;
			ExportDataFileManager exportFileManager = this.m_ExportContext.ExportFileManager;
			base.InitializeExport(info, context.Context as ExportStreamingContext);
			if (dataRow.ItemArray.Length == 14)
			{
				this.GetDataFromDocsRow(dataRow, info, exportFileManager, this.m_ExportContext.ObjectManager);
				return;
			}
			this.GetDataFromVersionsRow(dataRow, info, exportFileManager, this.m_ExportContext.ObjectManager);
		}

		// Token: 0x0600F9EE RID: 63982 RVA: 0x0061FAA8 File Offset: 0x0061DCA8
		private void GetParentInfo(SerializationInfo info, SPWeb parentWeb)
		{
			info.AddValue("Url", this.FileUrl);
			info.AddValue("ParentWebId", parentWeb.ID);
			info.AddValue("Name", this.m_ParentDataRow.ItemArray[15]);
		}

		// Token: 0x0600F9EF RID: 63983 RVA: 0x0061FAF8 File Offset: 0x0061DCF8
		private void GetDataFromVersionsRow(DataRow fileData, SerializationInfo info, ExportDataFileManager fileManager, ExportObjectManager objectManager)
		{
			SPWeb spweb = null;
			SPExportSettings settings = this.m_ExportContext.Settings;
			this.m_ParentDataRow = fileData.GetParentRow("FileVersionRelation");
			spweb = this.GetParentWeb(this.m_ParentDataRow);
			this.GetParentInfo(info, spweb);
			info.AddValue("Id", fileData.ItemArray[0]);
			int num = (int)fileData.ItemArray[1];
			string text = (num / SPFile.MAX_MINORVERSION).ToString(CultureInfo.InvariantCulture) + "." + (num % SPFile.MAX_MINORVERSION).ToString(CultureInfo.InvariantCulture);
			info.AddValue("Version", text);
			settings.Logger.Log(DeploymentLogSeverity.None, SPResource.GetString("ExportingFileVersion", new object[]
			{
				SPResource.GetString("Exporting", new object[0]),
				text
			}));
			info.AddValue("CheckinComment", fileData.ItemArray[5]);
			info.AddValue("TimeCreated", fileData.ItemArray[2]);
			int num2 = (int)fileData.ItemArray[7];
			bool flag = (int)fileData.ItemArray[6] == 1;
			if (flag)
			{
				Stream stream = null;
				try
				{
					if (num2 == 0)
					{
						stream = new MemoryStream();
					}
					else
					{
						string text2 = SPUtility.ConvertToServiceRelUrl("/" + this.FileUrl, spweb.ServerRelativeUrl);
						stream = SPFileVersion.GetFileVersionStream(spweb, text2, num, OpenBinaryFlags.OpenBinaryFlags_Unprotected);
					}
					string text3 = fileManager.AddFile(stream);
					info.AddValue("FileValue", text3);
				}
				catch (Exception ex)
				{
					objectManager.Settings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, false);
					info.AddValue("FailureMessage", ex.Message);
					if (settings.HaltOnNonfatalError)
					{
						throw;
					}
				}
				finally
				{
					if (stream != null)
					{
						stream.Close();
					}
				}
			}
			int num3 = (int)fileData.ItemArray[3];
			if (((long)num3 & 16777216L) == 16777216L)
			{
				info.AddValue("NoExecute", true);
			}
			if (((int)fileData.ItemArray[3] & 64) == 0)
			{
				info.AddValue("IsGhosted", true);
				if (!this.m_ParentDataRow.IsNull(16))
				{
					string text4 = (string)this.m_ParentDataRow.ItemArray[16];
					info.AddValue("SetupPath", text4);
					if (!flag && settings.ExportFrontEndFileStreams)
					{
						try
						{
							byte b = (byte)spweb.Site.CompatibilityLevel;
							byte[] array = (byte[])spweb.Request.GetGhostedFile(b, text4);
							string text5 = fileManager.AddFile(array);
							info.AddValue("FileValue", text5);
						}
						catch (Exception ex2)
						{
							settings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex2, false);
							info.AddValue("FailureMessage", ex2.Message);
							if (settings.HaltOnNonfatalError)
							{
								throw;
							}
						}
					}
				}
				if (!this.m_ParentDataRow.IsNull(17))
				{
					FileSerializer.AddUser(this.m_ParentDataRow.ItemArray[17].ToString(), "SetupPathUser", objectManager, info);
				}
				if (!this.m_ParentDataRow.IsNull(18))
				{
					info.AddValue("SetupPathVersion", this.m_ParentDataRow.ItemArray[18]);
				}
			}
			FileSerializer.HandleMetaInfo(objectManager, spweb, fileData.ItemArray[4], info);
			FileSerializer.GetWebPartDataFromDataSet(fileData, base.ExportSettings, true, info, true);
		}

		// Token: 0x0600F9F0 RID: 63984 RVA: 0x0061FE64 File Offset: 0x0061E064
		private void GetDataFromDocsRow(DataRow fileData, SerializationInfo info, ExportDataFileManager fileManager, ExportObjectManager objectManager)
		{
			SPWeb spweb = null;
			SPExportSettings settings = this.m_ExportContext.Settings;
			this.m_ParentDataRow = fileData.GetParentRow("FileDocsRelation");
			spweb = this.GetParentWeb(this.m_ParentDataRow);
			this.GetParentInfo(info, spweb);
			info.AddValue("Id", fileData.ItemArray[0]);
			int num = (int)fileData.ItemArray[1];
			byte b = (byte)fileData.ItemArray[7];
			string text = (num / SPFile.MAX_MINORVERSION).ToString(CultureInfo.InvariantCulture) + "." + (num % SPFile.MAX_MINORVERSION).ToString(CultureInfo.InvariantCulture);
			info.AddValue("Version", text);
			settings.Logger.Log(DeploymentLogSeverity.None, SPResource.GetString("ExportingFileVersion", new object[]
			{
				SPResource.GetString("Exporting", new object[0]),
				text
			}));
			bool flag = (int)fileData.ItemArray[11] == 1;
			string text2 = null;
			byte b2 = 16;
			if (!fileData.IsNull(8))
			{
				text2 = (string)fileData.ItemArray[8];
				info.AddValue("SetupPath", text2);
				if (!fileData.IsNull(10))
				{
					b2 = (byte)fileData.ItemArray[10];
				}
				info.AddValue("SetupPathVersion", b2);
			}
			if (!fileData.IsNull(9))
			{
				FileSerializer.AddUser(fileData.ItemArray[9].ToString(), "SetupPathUser", objectManager, info);
			}
			info.AddValue("TimeCreated", fileData.ItemArray[2]);
			info.AddValue("TimeLastModified", fileData.ItemArray[3]);
			info.AddValue("CheckinComment", fileData.ItemArray[6]);
			int num2 = (int)fileData.ItemArray[13];
			int num3 = (int)fileData.ItemArray[4];
			if (((long)num3 & 16777216L) == 16777216L)
			{
				info.AddValue("NoExecute", true);
			}
			if (flag)
			{
				Stream stream = null;
				try
				{
					try
					{
						if (num2 == 0)
						{
							stream = new MemoryStream();
						}
						else
						{
							string text3 = SPUtility.ConvertToServiceRelUrl("/" + this.FileUrl, spweb.ServerRelativeUrl);
							string text4;
							string text5;
							stream = SPFile.GetFileStream(spweb, SPResourcePath.FromDecodedUrlUnsafe(text3, false), (SPFileLevel)b, OpenBinaryFlags.OpenBinaryFlags_Unprotected, null, out text4, out text5);
						}
						string text6 = fileManager.AddFile(stream);
						info.AddValue("FileValue", text6);
					}
					catch (Exception ex)
					{
						objectManager.Settings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, false);
						info.AddValue("FailureMessage", ex.Message);
						if (settings.HaltOnNonfatalError)
						{
							throw;
						}
					}
					goto IL_0310;
				}
				finally
				{
					if (stream != null)
					{
						stream.Close();
					}
				}
			}
			if (!string.IsNullOrEmpty(text2))
			{
				try
				{
					byte b3 = (byte)spweb.Site.CompatibilityLevel;
					byte[] array = (byte[])spweb.Request.GetGhostedFile(b3, text2);
					string text7 = fileManager.AddFile(array);
					info.AddValue("FileValue", text7);
				}
				catch (Exception ex2)
				{
					settings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex2, false);
					info.AddValue("FailureMessage", ex2.Message);
					if (settings.HaltOnNonfatalError)
					{
						throw;
					}
				}
			}
			IL_0310:
			FileSerializer.HandleMetaInfo(objectManager, spweb, fileData.ItemArray[5], info);
		}

		// Token: 0x04009AA6 RID: 39590
		private DataRow m_ParentDataRow;

		// Token: 0x04009AA7 RID: 39591
		private ExportStreamingContext m_ExportContext;
	}
}
