using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Principal;
using System.ServiceModel;
using System.Text;
using System.Threading;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Schema;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Win32;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationPages;

internal class PackageImporter : LongRunningOperationJob
{
	private byte[] buffer;

	private PackageContents packageContents;

	private Model importedModel;

	private IntPtr threadToken = IntPtr.Zero;

	private Table warningsTable;

	private string error;

	private int totalLines;

	private int warnings;

	private string siteUrl;

	private string serviceApplicationId;

	private AdministrationMetadataCatalog adminCatalog;

	private string resourceStringId;

	private Encoding modelEncoding;

	private bool importDone;

	private SPServiceContext serviceContext;

	private IPrincipal importIdentity;

	public IPrincipal ImportIdentity
	{
		get
		{
			return importIdentity;
		}
		set
		{
			importIdentity = value;
		}
	}

	public PackageImporter(Stream stream, PackageContents packageContents, string siteUrl, AdministrationMetadataCatalog catalog, string appId, string stringId)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		serviceContext = SPServiceContext.Current;
		adminCatalog = catalog;
		serviceApplicationId = appId;
		resourceStringId = stringId;
		Init(stream, packageContents, siteUrl);
	}

	public override void DoWork()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPServiceContextScope val = new SPServiceContextScope(serviceContext);
		try
		{
			((LongRunningOperationJob)this).NavigateWhenDoneUrl = siteUrl + "BDCApplications.aspx?AppId=" + serviceApplicationId;
			((LongRunningOperationJob)this).WaitMessage = SPResource.GetString(base.m_currentPageThreadUICulture, "BDC_BeginPackageProcessing", new object[0]);
			((LongRunningOperationJob)this).UpdateStatus();
			MemoryStream memoryStream = new MemoryStream(buffer);
			XmlTextReader xmlTextReader = null;
			try
			{
				xmlTextReader = new XmlTextReader(memoryStream);
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlTextReader.Read();
				modelEncoding = xmlTextReader.Encoding;
				while (xmlTextReader.Read())
				{
				}
				totalLines = xmlTextReader.LineNumber;
				((LongRunningOperationJob)this).TotalOperationsToBePerformed = totalLines;
				((LongRunningOperationJob)this).OperationsPerformed = 0;
				xmlTextReader.Close();
				memoryStream.Close();
				((LongRunningOperationJob)this).UpdateStatus();
				memoryStream = new MemoryStream(buffer);
				importDone = false;
				if (SPSecurity.AuthenticationMode == AuthenticationMode.Windows)
				{
					SPThreadPool.QueueUserWorkItemWithImpersonation((WaitCallback)Import, (object)memoryStream);
				}
				else
				{
					if (ImportIdentity != null)
					{
						Thread.CurrentPrincipal = importIdentity;
					}
					SPThreadPool.QueueServiceRequestWorkItem((WaitCallback)Import, (object)memoryStream);
				}
				bool flag = false;
				while (!flag)
				{
					if (((LongRunningOperationJob)this).IsStatusUpdateNeeded)
					{
						lock (adminCatalog)
						{
							double importProgress = adminCatalog.GetImportProgress(((LongRunningOperationJob)this).JobId);
							if (!importDone)
							{
								((LongRunningOperationJob)this).OperationsPerformed = (int)((double)totalLines * importProgress);
								((LongRunningOperationJob)this).WaitMessage = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(base.m_currentPageThreadUICulture, "BDC_PackageProcessingStatus", new object[0]), new object[1] { (int)(importProgress * 100.0) });
								((LongRunningOperationJob)this).UpdateStatus();
							}
							else
							{
								flag = true;
							}
						}
					}
					else
					{
						Thread.Sleep(10);
					}
				}
				((LongRunningOperationJob)this).OperationsPerformed = totalLines;
				if (importedModel != null)
				{
					foreach (LobSystem allReferencedLobSystem in importedModel.AllReferencedLobSystems)
					{
						if (((AccessControlledMetadataObject)allReferencedLobSystem).GetAccessControlList().AccessCheck((BdcRights)2))
						{
							BDCAdminHelper.SetLastModifiedTime((MetadataObject)(object)allReferencedLobSystem);
						}
					}
					SetFinalStatus();
				}
				else
				{
					((LongRunningOperationJob)this).StatusDescription = RenderError(error);
				}
			}
			catch (XmlException ex)
			{
				((LongRunningOperationJob)this).StatusDescription = RenderError(string.Format(CultureInfo.CurrentUICulture, "{0} {1}", new object[2]
				{
					SPResource.GetString(base.m_currentPageThreadUICulture, "BDC_ModelNotWellFormed", new object[0]),
					ex.Message
				}));
			}
			finally
			{
				((LongRunningOperationJob)this).UpdateStatus();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void Init(Stream stream, PackageContents pkgContents, string url)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		((LongRunningOperationJob)this).JobTitle = SPResource.GetString("BDC_ImportingApplicationDefinition", new object[0]);
		siteUrl = url;
		buffer = new byte[stream.Length];
		stream.Read(buffer, 0, buffer.Length);
		packageContents = pkgContents;
		warningsTable = new Table();
		warningsTable.Attributes.Add("class", "ms-descriptiontext");
		warningsTable.Attributes.Add("cellspacing", "2");
		warningsTable.Attributes.Add("cellpadding", "2");
		warningsTable.ID = "warningsTable";
		warningsTable.Attributes.Add("width", "100%");
	}

	private void Import(object stream)
	{
		//IL_012a: Expected O, but got Unknown
		//IL_026a: Expected O, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		SPServiceContextScope val = null;
		try
		{
			if (SPServiceContext.Current == (SPServiceContext)null)
			{
				val = new SPServiceContextScope(serviceContext);
			}
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			MemoryStream memoryStream = stream as MemoryStream;
			CultureInfo currentUICulture = null;
			CultureInfo currentCulture = null;
			try
			{
				currentUICulture = Thread.CurrentThread.CurrentUICulture;
				currentCulture = Thread.CurrentThread.CurrentCulture;
				if (threadToken != IntPtr.Zero)
				{
					AdvApi.SetThreadToken(IntPtr.Zero, threadToken);
				}
				if (adminCatalog == null)
				{
					throw new ArgumentException(SPResource.GetString("BDC_AdminCatalogIsNull", new object[0]));
				}
				Utility.SetThreadCulture(base.m_currentPageThreadCulture, base.m_currentPageThreadUICulture, true);
				string[] array = null;
				string text = null;
				try
				{
					using StreamReader streamReader = new StreamReader(memoryStream, modelEncoding);
					text = streamReader.ReadToEnd();
				}
				finally
				{
					memoryStream.Close();
				}
				importedModel = adminCatalog.ImportPackage(text, ref array, packageContents, resourceStringId, false, ((LongRunningOperationJob)this).JobId);
				if (array != null)
				{
					string[] array2 = array;
					foreach (string warning in array2)
					{
						AddWarning(warning);
					}
				}
			}
			catch (PackageFormatException ex)
			{
				PackageFormatException ex2 = ex;
				LogException((Exception)(object)ex2, "Import", (ULSTraceLevel)20);
				if (((Exception)(object)ex2).InnerException != null)
				{
					LogException(((Exception)(object)ex2).InnerException, "Import", (ULSTraceLevel)20);
					if (((Exception)(object)ex2).InnerException is WebException)
					{
						error = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("BDC_ImportErrorLineNumber", new object[0]), new object[1] { ((Exception)(object)ex2).InnerException.Message });
					}
					else if (((Exception)(object)ex2).InnerException is XmlSchemaValidationException)
					{
						StringBuilder stringBuilder = new StringBuilder(SPResource.GetString("BDC_ImportSchemaErrorPrefix", new object[0]));
						stringBuilder.Append(" ");
						stringBuilder.Append(((Exception)(object)ex2).Message);
						error = stringBuilder.ToString();
					}
					else
					{
						error = ((Exception)(object)ex2).Message;
					}
				}
				else
				{
					error = ((Exception)(object)ex2).Message;
				}
			}
			catch (CommunicationException e)
			{
				LogException(e, "Import");
				error = SPResource.GetString("BDC_ImportErrorCommunication", new object[0]);
			}
			catch (TimeoutException e2)
			{
				LogException(e2, "Import");
				error = SPResource.GetString("BDC_ImportErrorTimeout", new object[0]);
			}
			catch (AccessDeniedException ex3)
			{
				AccessDeniedException ex4 = ex3;
				LogException((Exception)(object)ex4, "Import", (ULSTraceLevel)20);
				error = ((Exception)(object)ex4).Message;
			}
			catch (QuotaExceededException ex5)
			{
				LogException(ex5, "Import", (ULSTraceLevel)20);
				error = ex5.Message;
			}
			catch (InvalidOperationException ex6)
			{
				LogException(ex6, "Import", (ULSTraceLevel)20);
				error = ex6.Message;
			}
			catch (Exception e3)
			{
				LogException(e3, "Import");
				error = SPResource.GetString("BDC_ImportErrorWaitMessage", new object[0]);
			}
			finally
			{
				Thread.CurrentThread.CurrentUICulture = currentUICulture;
				Thread.CurrentThread.CurrentCulture = currentCulture;
				importDone = true;
			}
		}
		finally
		{
			if (val != null)
			{
				val.Dispose();
			}
		}
	}

	private void SetFinalStatus()
	{
		((LongRunningOperationJob)this).OperationsPerformed = ((LongRunningOperationJob)this).TotalOperationsToBePerformed;
		((LongRunningOperationJob)this).StatusDescription = RenderStatus();
		((LongRunningOperationJob)this).JobTitle = SPResource.GetString(base.m_currentPageThreadUICulture, "BDC_ImportingApplicationDefinition", new object[0]);
		((LongRunningOperationJob)this).RetryNavigateUrl = string.Empty;
	}

	private static string GetDisplayName(MetadataObject metadataObject)
	{
		if (!metadataObject.ContainsLocalizedDisplayName())
		{
			return metadataObject.DefaultDisplayName;
		}
		return metadataObject.LocalizedDisplayName;
	}

	private void AddWarning(string warning)
	{
		warnings++;
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Attributes.Add("style", "width:15px");
		Image image = new Image();
		image.ImageUrl = "/_layouts/images/setrect.gif";
		tableCell.Controls.Add(image);
		image.AlternateText = string.Empty;
		image.GenerateEmptyAlternateText = true;
		TableCell tableCell2 = new TableCell();
		if (CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft)
		{
			tableCell2.HorizontalAlign = HorizontalAlign.Right;
		}
		else
		{
			tableCell2.HorizontalAlign = HorizontalAlign.Left;
		}
		tableCell2.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(warning)));
		tableRow.Cells.Add(tableCell2);
		warningsTable.Rows.Add(tableRow);
	}

	private string RenderError(string oneError)
	{
		((LongRunningOperationJob)this).RetryNavigateUrl = siteUrl + "AddBDCApplication.aspx?AppId=" + serviceApplicationId;
		((LongRunningOperationJob)this).JobTitle = SPResource.GetString(base.m_currentPageThreadUICulture, "BDC_ImportingApplicationDefinition", new object[0]);
		string text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(base.m_currentPageThreadUICulture, "BDC_ImportFailedMessage", new object[0]), new object[1] { oneError }));
		return text + "<br/><br/>" + SPHttpUtility.HtmlEncode(SPResource.GetString("ErrorPageRequestGuid", new object[0]) + ULS.CorrelationGetVisibleID().ToString()) + "<br/>";
	}

	private string RenderStatus()
	{
		if (warnings > 0)
		{
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(new StringWriter(CultureInfo.InvariantCulture));
			htmlTextWriter.Write(SPResource.GetString(base.m_currentPageThreadUICulture, "BDC_ImportSuccessfulMessage", new object[0]));
			htmlTextWriter.Write(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(base.m_currentPageThreadUICulture, "BDC_ImportWarningsMessage", new object[0]), new object[1] { warnings }));
			htmlTextWriter.Write("<br/><br/>");
			htmlTextWriter.Write("<table border=\"0\" cellspacing=\"0\" cellpadding=\"4\" width=\"100%\" class=\"ms-settingsframe\">");
			htmlTextWriter.Write("<tr>");
			htmlTextWriter.Write("<td class=\"ms-linksectionheader\">");
			htmlTextWriter.Write(SPResource.GetString(base.m_currentPageThreadUICulture, "BDC_Warnings", new object[0]));
			htmlTextWriter.Write("</td>");
			htmlTextWriter.Write("</tr>");
			htmlTextWriter.Write("</table>");
			warningsTable.RenderControl(htmlTextWriter);
			return htmlTextWriter.InnerWriter.ToString();
		}
		return SPResource.GetString(base.m_currentPageThreadUICulture, "BDC_ImportSuccessfulMessage", new object[0]);
	}

	private void LogException(Exception e, string methodName)
	{
		LogException(e, methodName, (ULSTraceLevel)10);
	}

	private void LogException(Exception e, string methodName, ULSTraceLevel logLevel)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (e != null)
		{
			ULS.SendTraceTag(962998627u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, logLevel, string.Format(CultureInfo.InvariantCulture, "Exception thrown in method {0}. Exception type is {1}. The error message is {2}", new object[3]
			{
				methodName,
				e.GetType().FullName,
				e.Message
			}));
		}
	}
}
