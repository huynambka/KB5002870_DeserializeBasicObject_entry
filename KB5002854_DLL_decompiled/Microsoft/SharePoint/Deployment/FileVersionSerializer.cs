using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal sealed class FileVersionSerializer : DeploymentSerializationSurrogate
{
	private DataRow m_ParentDataRow;

	private ExportStreamingContext m_ExportContext;

	private string FileUrl => (string)m_ParentDataRow.ItemArray[1];

	private SPWeb GetParentWeb(DataRow parentDataRow)
	{
		Guid webId = (Guid)parentDataRow.ItemArray[3];
		SPWeb result = null;
		if (m_ExportContext != null)
		{
			ExportObjectManager objectManager = m_ExportContext.ObjectManager;
			result = objectManager.GetWeb(webId);
		}
		return result;
	}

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
		m_ExportContext = (ExportStreamingContext)context.Context;
		if (obj is DataRow)
		{
			GetDataFromDataSet(obj, info, context);
			return;
		}
		throw new InvalidOperationException();
	}

	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		throw new NotImplementedException();
	}

	protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
	{
		DataRow dataRow = (DataRow)obj;
		ExportDataFileManager exportFileManager = m_ExportContext.ExportFileManager;
		InitializeExport(info, context.Context as ExportStreamingContext);
		if (dataRow.ItemArray.Length == 14)
		{
			GetDataFromDocsRow(dataRow, info, exportFileManager, m_ExportContext.ObjectManager);
		}
		else
		{
			GetDataFromVersionsRow(dataRow, info, exportFileManager, m_ExportContext.ObjectManager);
		}
	}

	private void GetParentInfo(SerializationInfo info, SPWeb parentWeb)
	{
		info.AddValue("Url", FileUrl);
		info.AddValue("ParentWebId", parentWeb.ID);
		info.AddValue("Name", m_ParentDataRow.ItemArray[15]);
	}

	private void GetDataFromVersionsRow(DataRow fileData, SerializationInfo info, ExportDataFileManager fileManager, ExportObjectManager objectManager)
	{
		SPWeb sPWeb = null;
		SPExportSettings settings = m_ExportContext.Settings;
		m_ParentDataRow = fileData.GetParentRow("FileVersionRelation");
		sPWeb = GetParentWeb(m_ParentDataRow);
		GetParentInfo(info, sPWeb);
		info.AddValue("Id", fileData.ItemArray[0]);
		int num = (int)fileData.ItemArray[1];
		string text = (num / SPFile.MAX_MINORVERSION).ToString(CultureInfo.InvariantCulture) + "." + (num % SPFile.MAX_MINORVERSION).ToString(CultureInfo.InvariantCulture);
		info.AddValue("Version", text);
		settings.Logger.Log(DeploymentLogSeverity.None, SPResource.GetString("ExportingFileVersion", SPResource.GetString("Exporting"), text));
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
					string fileUrl = SPUtility.ConvertToServiceRelUrl("/" + FileUrl, sPWeb.ServerRelativeUrl);
					stream = SPFileVersion.GetFileVersionStream(sPWeb, fileUrl, num, (OpenBinaryFlags)2);
				}
				string value = fileManager.AddFile(stream);
				info.AddValue("FileValue", value);
			}
			catch (Exception ex)
			{
				objectManager.Settings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, throwNewException: false);
				info.AddValue("FailureMessage", ex.Message);
				if (settings.HaltOnNonfatalError)
				{
					throw;
				}
			}
			finally
			{
				stream?.Close();
			}
		}
		int num3 = (int)fileData.ItemArray[3];
		if (((ulong)num3 & 0x1000000uL) == 16777216)
		{
			info.AddValue("NoExecute", value: true);
		}
		if (((int)fileData.ItemArray[3] & 0x40) == 0)
		{
			string text2 = null;
			info.AddValue("IsGhosted", value: true);
			if (!m_ParentDataRow.IsNull(16))
			{
				text2 = (string)m_ParentDataRow.ItemArray[16];
				info.AddValue("SetupPath", text2);
				if (!flag && settings.ExportFrontEndFileStreams)
				{
					byte[] array = null;
					try
					{
						byte compatLevel = (byte)sPWeb.Site.CompatibilityLevel;
						array = (byte[])sPWeb.Request.GetGhostedFile(compatLevel, text2);
						string value2 = fileManager.AddFile(array);
						info.AddValue("FileValue", value2);
					}
					catch (Exception ex2)
					{
						settings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex2, throwNewException: false);
						info.AddValue("FailureMessage", ex2.Message);
						if (settings.HaltOnNonfatalError)
						{
							throw;
						}
					}
				}
			}
			if (!m_ParentDataRow.IsNull(17))
			{
				FileSerializer.AddUser(m_ParentDataRow.ItemArray[17].ToString(), "SetupPathUser", objectManager, info);
			}
			if (!m_ParentDataRow.IsNull(18))
			{
				info.AddValue("SetupPathVersion", m_ParentDataRow.ItemArray[18]);
			}
		}
		FileSerializer.HandleMetaInfo(objectManager, sPWeb, fileData.ItemArray[4], info);
		FileSerializer.GetWebPartDataFromDataSet(fileData, base.ExportSettings, bUseWebPartVersion: true, info, containsMinor: true);
	}

	private void GetDataFromDocsRow(DataRow fileData, SerializationInfo info, ExportDataFileManager fileManager, ExportObjectManager objectManager)
	{
		SPWeb sPWeb = null;
		SPExportSettings settings = m_ExportContext.Settings;
		m_ParentDataRow = fileData.GetParentRow("FileDocsRelation");
		sPWeb = GetParentWeb(m_ParentDataRow);
		GetParentInfo(info, sPWeb);
		info.AddValue("Id", fileData.ItemArray[0]);
		int num = (int)fileData.ItemArray[1];
		byte level = (byte)fileData.ItemArray[7];
		string text = (num / SPFile.MAX_MINORVERSION).ToString(CultureInfo.InvariantCulture) + "." + (num % SPFile.MAX_MINORVERSION).ToString(CultureInfo.InvariantCulture);
		info.AddValue("Version", text);
		settings.Logger.Log(DeploymentLogSeverity.None, SPResource.GetString("ExportingFileVersion", SPResource.GetString("Exporting"), text));
		bool flag = (int)fileData.ItemArray[11] == 1;
		string text2 = null;
		byte value = 16;
		if (!fileData.IsNull(8))
		{
			text2 = (string)fileData.ItemArray[8];
			info.AddValue("SetupPath", text2);
			if (!fileData.IsNull(10))
			{
				value = (byte)fileData.ItemArray[10];
			}
			info.AddValue("SetupPathVersion", value);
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
		if (((ulong)num3 & 0x1000000uL) == 16777216)
		{
			info.AddValue("NoExecute", value: true);
		}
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
					string path = SPUtility.ConvertToServiceRelUrl("/" + FileUrl, sPWeb.ServerRelativeUrl);
					stream = SPFile.GetFileStream(sPWeb, SPResourcePath.FromDecodedUrlUnsafe(path), (SPFileLevel)level, (OpenBinaryFlags)2, null, out var _, out var _);
				}
				string value2 = fileManager.AddFile(stream);
				info.AddValue("FileValue", value2);
			}
			catch (Exception ex)
			{
				objectManager.Settings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, throwNewException: false);
				info.AddValue("FailureMessage", ex.Message);
				if (settings.HaltOnNonfatalError)
				{
					throw;
				}
			}
			finally
			{
				stream?.Close();
			}
		}
		else if (!string.IsNullOrEmpty(text2))
		{
			byte[] array = null;
			try
			{
				byte compatLevel = (byte)sPWeb.Site.CompatibilityLevel;
				array = (byte[])sPWeb.Request.GetGhostedFile(compatLevel, text2);
				string value3 = fileManager.AddFile(array);
				info.AddValue("FileValue", value3);
			}
			catch (Exception ex2)
			{
				settings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex2, throwNewException: false);
				info.AddValue("FailureMessage", ex2.Message);
				if (settings.HaltOnNonfatalError)
				{
					throw;
				}
			}
		}
		FileSerializer.HandleMetaInfo(objectManager, sPWeb, fileData.ItemArray[5], info);
	}
}
