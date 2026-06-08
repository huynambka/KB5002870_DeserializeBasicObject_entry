using System;
using System.IO;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Publishing.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class ContentDeploymentUploadPage : UnsecuredLayoutsPageBase
{
	internal static class QueryStringParams
	{
		internal const string FileName = "filename";

		internal const string RemoteJobId = "remoteJobId";
	}

	private const int DefaultBuferSize = 1048576;

	private void OnPageLoad(object sender, EventArgs e)
	{
		string text = "unknown";
		try
		{
			ULS.SendTraceTag(828859241u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "Uploading file");
			((Page)this).Response.BufferOutput = true;
			string text2 = ((Page)this).Request.QueryString["remoteJobId"];
			text2 = text2.Trim("'\"\\".ToCharArray());
			Guid remoteJobId = new Guid(text2);
			string text3 = ((Page)this).Request.QueryString["filename"];
			text3 = text3.Trim("'\"\\".ToCharArray());
			if (string.IsNullOrEmpty(text3))
			{
				throw new ContentDeploymentException(Resources.GetFormattedString("CDUploadInvalidFilename", text3));
			}
			text3 = Path.GetFileName(text3);
			string pathForRemoteJob = ContentDeploymentJob.GetPathForRemoteJob(remoteJobId);
			text = Path.Combine(pathForRemoteJob, text3);
			WriteFile(text);
			((Page)this).Response.Clear();
			((Page)this).Response.StatusCode = 200;
			ULS.SendTraceTag(828859242u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "Upload file '{0}' succeeded", text);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(846674041u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Unexpected, "Upload file '{0}' failed: Exception thrown was: {1}", text, ex.ToString());
			((Page)this).Response.Clear();
			((Page)this).Response.StatusCode = 500;
			throw;
		}
		finally
		{
			((Page)this).Response.End();
		}
	}

	protected void OnSubmit(object sender, EventArgs e)
	{
	}

	private int WriteFile(string filepath)
	{
		int byteswritten = 0;
		Stream inputStream = null;
		BufferedStream inputBufferedStream = null;
		FileStream outputFileStream = null;
		BufferedStream outputBufferedStream = null;
		ULS.SendWatsonOnExceptionTag(943289466u, ULSCat.msoulscat_CMS_ContentPropagation, "File upload failed.", fRethrowException: true, delegate
		{
			Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(checked(delegate
			{
				FileInfo fileInfo = new FileInfo(filepath);
				if (fileInfo.Exists)
				{
					throw new ContentDeploymentException(Resources.GetFormattedString("CDErrorUploadFileAlreadyExists", filepath));
				}
				DirectoryInfo directory = fileInfo.Directory;
				if (!directory.Exists)
				{
					ContentDeploymentJob.CreateDirectoryAsProcessAccount(directory.FullName);
				}
				inputStream = ((Page)this).Request.InputStream;
				inputBufferedStream = new BufferedStream(inputStream, 1048576);
				outputFileStream = new FileStream(filepath, FileMode.Create, FileAccess.ReadWrite, FileShare.None);
				outputBufferedStream = new BufferedStream(outputFileStream, 1048576);
				int num;
				while (-1 != (num = inputBufferedStream.ReadByte()))
				{
					outputFileStream.WriteByte((byte)num);
					byteswritten++;
				}
				outputBufferedStream.Flush();
			}));
		}, delegate(Exception exception)
		{
			ULS.SendTraceTag(943289648u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Unexpected, "File upload of '{0}' failed. Exception {1}", filepath, exception.ToString());
			throw new ContentDeploymentException(Resources.GetFormattedString("CDErrorGenericIOException", filepath, exception.Message), exception);
		}, delegate
		{
			if (inputBufferedStream != null)
			{
				inputBufferedStream.Close();
			}
			if (inputStream != null)
			{
				inputStream.Close();
			}
			if (outputBufferedStream != null)
			{
				outputBufferedStream.Close();
			}
			if (outputFileStream != null)
			{
				outputFileStream.Close();
			}
		});
		return byteswritten;
	}

	protected override void OnInit(EventArgs e)
	{
		InitializeComponent();
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	private void InitializeComponent()
	{
		((Control)this).Load += OnPageLoad;
	}
}
