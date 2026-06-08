using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security;
using System.Xml;
using Microsoft.Office.Project.Server.Base;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class TraceEmailData
{
	private static string m_strBaseDirectory = SPDiagnosticsService.Local.LogLocation + "\\ProjectEmail";

	private static bool bIsDumpEnabled = true;

	private static object lockObject = new object();

	private static int NO_OF_FILES_ALLOWED_IN_FOLDER = 3000;

	private static int NO_OF_FILES_TO_CLEAN_UP = 1000;

	internal static void SaveXmlFormat(IPlatformContext context, Guid traceUid, Guid emailTypeUid, XmlDocument xmlData)
	{
		if (!bIsDumpEnabled)
		{
			return;
		}
		lock (lockObject)
		{
			if (!bIsDumpEnabled)
			{
				return;
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(m_strBaseDirectory);
			if (directoryInfo.Exists)
			{
				try
				{
					CleanUpDestinationFolder(directoryInfo, NO_OF_FILES_ALLOWED_IN_FOLDER, NO_OF_FILES_TO_CLEAN_UP);
				}
				catch (Exception ex)
				{
					DisableEmailTracing(ex);
				}
			}
			else
			{
				DisableEmailTracing(string.Format(CultureInfo.InvariantCulture, "[NOTIF] The email tracing folder '{0}' is absent. Email tracing was disabled.", new object[1] { m_strBaseDirectory }));
			}
		}
		if (!bIsDumpEnabled)
		{
			return;
		}
		try
		{
			string text = traceUid.ToString(string.Empty, CultureInfo.InvariantCulture) + ".XML";
			string filename = m_strBaseDirectory + "\\" + text;
			xmlData.Save(filename);
		}
		catch (Exception ex2)
		{
			DisableEmailTracing(ex2);
		}
	}

	internal static void SaveFinalFormat(IPlatformContext context, Guid traceUid, Guid emailTypeUid, string strSubjectLine, string strToLine, string strEmailBody)
	{
		if (!bIsDumpEnabled)
		{
			return;
		}
		lock (lockObject)
		{
			if (!bIsDumpEnabled)
			{
				return;
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(m_strBaseDirectory);
			if (directoryInfo.Exists)
			{
				try
				{
					CleanUpDestinationFolder(directoryInfo, NO_OF_FILES_ALLOWED_IN_FOLDER, NO_OF_FILES_TO_CLEAN_UP);
				}
				catch (Exception ex)
				{
					DisableEmailTracing(ex);
				}
			}
			else
			{
				DisableEmailTracing(string.Format(CultureInfo.InvariantCulture, "[NOTIF] The email tracing folder '{0}' is absent. Email tracing was disabled.", new object[1] { m_strBaseDirectory }));
			}
		}
		if (!bIsDumpEnabled)
		{
			return;
		}
		try
		{
			string text = traceUid.ToString(string.Empty, CultureInfo.InvariantCulture);
			string text2 = text + "_Body.HTM";
			string path = m_strBaseDirectory + "\\" + text2;
			using (StreamWriter streamWriter = new StreamWriter(path))
			{
				streamWriter.Write(strEmailBody);
			}
			string path2 = m_strBaseDirectory + "\\" + text + "_Email.HTM";
			using StreamWriter streamWriter2 = new StreamWriter(path2);
			string value = "<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\"><html>  <head>     <STYLE id=\"boxStyle\" type=\"text/css\">  body{     margin-top: 10px;     FILTER: progid:DXImageTransform.Microsoft.Gradient(gradientType=1,startColorStr=WHITE,endColorStr=#A5AFCE);  }     </STYLE>     <title></title>  </head>  <body>     <table cols=\"2\" cellspacing=\"10\" cellpadding=\"0\" border=\"0\">        <tbody>           <tr>              <td><STRONG>Subject Line: </STRONG>              </td>              <td>" + strSubjectLine + "</td>           </tr>           <tr>              <td><STRONG>To Line: </STRONG>              </td>              <td>" + strToLine + "</td>           </tr>        </tbody>     </table>     <HR />     <BR />     <IFRAME frameborder=\"1\" SCROLLING=\"yes\" src=\"" + text2 + "\" width=\"100%\" height=\"80%\" ></IFRAME>   </body></html>";
			streamWriter2.Write(value);
		}
		catch (Exception ex2)
		{
			DisableEmailTracing(ex2);
		}
	}

	private static int CompareFilesByLastTimeModified(FileInfo file1, FileInfo file2)
	{
		return file1.LastWriteTime.CompareTo(file2.LastWriteTime);
	}

	private static void CleanUpDestinationFolder(DirectoryInfo ulsFolder, int noOfFilesAllowed, int noOfFilesToCleanUp)
	{
		noOfFilesToCleanUp = Math.Min(noOfFilesToCleanUp, noOfFilesAllowed);
		List<FileInfo> list = new List<FileInfo>(ulsFolder.GetFiles());
		if (list.Count <= noOfFilesAllowed)
		{
			return;
		}
		list.Sort(CompareFilesByLastTimeModified);
		int num = 0;
		for (int i = 0; i < noOfFilesToCleanUp; i++)
		{
			try
			{
				list[i].Delete();
			}
			catch (SecurityException)
			{
				throw;
			}
			catch
			{
				num++;
			}
		}
		if (num > noOfFilesToCleanUp / 2)
		{
			throw new NotificationException("Unable to clean the email trace folder. The email tracing will be disabled to prevent overloading the storage drive.");
		}
	}

	private static void DisableEmailTracing(string reason)
	{
		bIsDumpEnabled = false;
	}

	private static void DisableEmailTracing(Exception ex)
	{
		bIsDumpEnabled = false;
	}
}
