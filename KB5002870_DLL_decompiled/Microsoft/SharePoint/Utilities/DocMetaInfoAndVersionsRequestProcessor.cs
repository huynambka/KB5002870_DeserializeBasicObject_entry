using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.ServiceModel;
using System.Web;
using Cobalt;
using Cobalt.PerformanceTracing;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal class DocMetaInfoAndVersionsRequestProcessor : RequestExecutor
{
	internal class VersionComparer : IComparer
	{
		int IComparer.Compare(object o1, object o2)
		{
			return ((SPFileVersion)o1).ID.CompareTo(((SPFileVersion)o2).ID);
		}
	}

	private SPFile m_spFile;

	private SPWeb m_spWeb;

	private Dictionary<string, string> m_loginToDisplayName = new Dictionary<string, string>();

	public SPFile SpFile
	{
		get
		{
			return m_spFile;
		}
		set
		{
			m_spFile = value;
		}
	}

	public SPWeb SpWeb
	{
		get
		{
			return m_spWeb;
		}
		set
		{
			m_spWeb = value;
		}
	}

	public override bool HandlesRequest(Request request)
	{
		return request.RequestCategory == RequestCategory.DocMetaInfoAndVersions;
	}

	protected override void OnExecuteRequest(Request request)
	{
		if (request.Completed)
		{
			return;
		}
		if (m_spFile == null)
		{
			request.SetCompletedWithError(new Error(ErrorValue.RequestFailedForUnknownReason));
			return;
		}
		try
		{
			if (request is VersionsRequest versions)
			{
				HandleVersions(versions);
			}
			else if (request is DocMetaInfoRequest docMetaInfo)
			{
				HandleDocMetaInfo(docMetaInfo);
			}
			else
			{
				request.SetCompletedWithError(new Error(ErrorValue.RequestNotSupported));
			}
		}
		catch (FileNotFoundException)
		{
			request.SetCompletedWithError(new Error(ErrorValue.FileNotFound));
		}
		catch (CommunicationException ex2)
		{
			if (ex2.InnerException == null || (ex2.InnerException.GetType() == typeof(HttpException) && ((HttpException)ex2.InnerException).ErrorCode != -2147024809))
			{
				ULS.SendExceptionTag(17363780u, ULSCat.msoulscat_WSS_Cobalt, ex2);
			}
			request.SetCompletedWithError(new Error(ErrorValue.InvalidArgument, ex2.Message));
		}
		catch (Exception e)
		{
			HostServices.Instance.CompleteRequestWithError(request, e);
		}
	}

	private bool GetDisplayNameFromFile(SPFile file, string loginName, out string displayName)
	{
		if (m_loginToDisplayName.TryGetValue(loginName, out displayName))
		{
			return true;
		}
		try
		{
			displayName = file.ModifiedBy.Name;
		}
		catch
		{
			return false;
		}
		if (!string.IsNullOrEmpty(displayName))
		{
			m_loginToDisplayName[loginName] = displayName;
			return true;
		}
		return false;
	}

	private bool GetDisplayNameFromVersion(SPFileVersion version, string loginName, out string displayName)
	{
		if (m_loginToDisplayName.TryGetValue(loginName, out displayName))
		{
			return true;
		}
		try
		{
			displayName = version.CreatedBy.Name;
		}
		catch
		{
			return false;
		}
		if (!string.IsNullOrEmpty(displayName))
		{
			m_loginToDisplayName[loginName] = displayName;
			return true;
		}
		return false;
	}

	private void HandleVersions(VersionsRequest versions)
	{
		versions.Output = new VersionsRequest.OutputType();
		SPList documentLibrary = m_spFile.DocumentLibrary;
		if (documentLibrary != null)
		{
			Guid iD = documentLibrary.ID;
			versions.Output.Id = iD.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			versions.Output.Enabled = documentLibrary.EnableVersioning;
			versions.Output.Url = SPUtility.GetWebLayoutsFolder(m_spWeb) + "LstSetng.aspx?List=" + versions.Output.Id;
		}
		else
		{
			versions.Output.Id = Guid.Empty.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			versions.Output.Enabled = false;
			versions.Output.Url = SPUtility.GetWebLayoutsFolder(m_spWeb) + "Error.aspx?ErrorId=VersioningNotSupported";
		}
		ServerVersion serverVersion = new ServerVersion();
		serverVersion.Version = "@" + m_spFile.UIVersionLabel;
		serverVersion.Url = m_spFile.FullPath.ToString();
		serverVersion.Created = SPUtility.FormatDate(m_spWeb, m_spFile.TimeLastModified, SPDateFormat.DateTime);
		serverVersion.CreatedRaw = SPUtility.CreateISO8601DateTimeFromSystemDateTime(m_spFile.TimeLastModified);
		if (GetDisplayNameFromFile(loginName: serverVersion.CreatedBy = (string)m_spFile.Properties["vti_modifiedby"], file: m_spFile, displayName: out var displayName))
		{
			serverVersion.CreatedByName = displayName;
		}
		serverVersion.Size = (ulong)m_spFile.Length;
		serverVersion.Comments = m_spFile.CheckInComment;
		versions.Output.Versions = new List<ServerVersion>();
		versions.Output.Versions.Add(serverVersion);
		SPFileVersionCollection versions2 = m_spFile.Versions;
		ArrayList arrayList = new ArrayList();
		foreach (SPFileVersion item in versions2)
		{
			arrayList.Add(item);
		}
		arrayList.Sort(new VersionComparer());
		foreach (SPFileVersion item2 in arrayList)
		{
			ServerVersion serverVersion2 = new ServerVersion();
			serverVersion2.Version = item2.VersionLabel;
			serverVersion2.Url = m_spWeb.Url + "/" + item2.Url;
			serverVersion2.Created = SPUtility.FormatDate(m_spWeb, item2.Created, SPDateFormat.DateTime);
			serverVersion2.CreatedRaw = SPUtility.CreateISO8601DateTimeFromSystemDateTime(item2.Created);
			ServerVersion serverVersion3 = serverVersion2;
			string loginName = (serverVersion3.CreatedBy = (string)item2.Properties["vti_modifiedby"]);
			if (GetDisplayNameFromVersion(item2, loginName, out displayName))
			{
				serverVersion3.CreatedByName = displayName;
			}
			serverVersion3.Size = (ulong)item2.Length;
			serverVersion3.Comments = item2.CheckInComment;
			versions.Output.Versions.Add(serverVersion3);
		}
		versions.SetCompletedSuccessfully();
	}

	private void HandleDocMetaInfo(DocMetaInfoRequest docMetaInfo)
	{
		docMetaInfo.Output = new DocMetaInfoRequest.OutputType();
		using (ComponentTracer.Create(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, "HandleDocMetaInfo", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\DocMetaInfoAndVersionsRequestProcessor.cs", 265))
		{
			using (new SPMonitoredScope("Cobalt: DocMetaInfo", 15000u, new SPSqlQueryCounter()))
			{
				docMetaInfo.Output.FileProperties = new Dictionary<string, string>();
				if (m_spFile.Exists)
				{
					foreach (DictionaryEntry property in m_spFile.Properties)
					{
						string text = property.Key.ToString();
						if (!DoesStringContainValidXml(text))
						{
							continue;
						}
						if (property.Value.GetType() == typeof(DateTime))
						{
							DateTime dateTime = DateTime.SpecifyKind((DateTime)property.Value, DateTimeKind.Utc);
							docMetaInfo.Output.FileProperties.Add(text, dateTime.ToString("s", CultureInfo.InvariantCulture));
							continue;
						}
						string text2 = property.Value.ToString();
						if (DoesStringContainValidXml(text2))
						{
							docMetaInfo.Output.FileProperties.Add(text, text2);
						}
					}
				}
				docMetaInfo.Output.FolderProperties = new Dictionary<string, string>();
				try
				{
					if (!m_spFile.Exists && !m_spFile.ParentFolder.Exists)
					{
						docMetaInfo.SetCompletedWithError(CobaltUtils.MapHResultToCobaltError(-2147024893));
						return;
					}
					foreach (DictionaryEntry property2 in m_spFile.ParentFolder.Properties)
					{
						string text3 = property2.Key.ToString();
						if (!DoesStringContainValidXml(text3))
						{
							continue;
						}
						if (property2.Value.GetType() == typeof(DateTime))
						{
							DateTime dateTime2 = DateTime.SpecifyKind((DateTime)property2.Value, DateTimeKind.Utc);
							docMetaInfo.Output.FolderProperties.Add(text3, dateTime2.ToString("s", CultureInfo.InvariantCulture));
							continue;
						}
						string text4 = property2.Value.ToString();
						if (DoesStringContainValidXml(text4))
						{
							docMetaInfo.Output.FolderProperties.Add(text3, text4);
						}
					}
				}
				catch (UnauthorizedAccessException)
				{
					try
					{
						if (!m_spFile.Exists && (m_spFile.DocumentLibrary == null || !m_spFile.DocumentLibrary.RootFolder.Exists))
						{
							docMetaInfo.SetCompletedWithError(CobaltUtils.MapHResultToCobaltError(-2147024893));
							return;
						}
						if (m_spFile.DocumentLibrary != null)
						{
							foreach (DictionaryEntry property3 in m_spFile.DocumentLibrary.RootFolder.Properties)
							{
								string text5 = property3.Key.ToString();
								if (!IsListSpecificFolderProperty(text5))
								{
									continue;
								}
								if (property3.Value.GetType() == typeof(DateTime))
								{
									DateTime dateTime3 = DateTime.SpecifyKind((DateTime)property3.Value, DateTimeKind.Utc);
									docMetaInfo.Output.FolderProperties.Add(text5, dateTime3.ToString("s", CultureInfo.InvariantCulture));
									continue;
								}
								string text6 = property3.Value.ToString();
								if (DoesStringContainValidXml(text6))
								{
									docMetaInfo.Output.FolderProperties.Add(text5, text6);
								}
							}
						}
					}
					catch (UnauthorizedAccessException)
					{
					}
				}
				docMetaInfo.SetCompletedSuccessfully();
			}
		}
	}

	private bool DoesStringContainValidXml(string str)
	{
		foreach (char c in str)
		{
			if (c < ' ' && SPHttpUtility.XML1_0ValidCharMap[(uint)c] != 1)
			{
				return false;
			}
		}
		return true;
	}

	private bool IsListSpecificFolderProperty(string str)
	{
		switch (str)
		{
		case "vti_listenableversioning":
		case "vti_listrequirecheckout":
		case "vti_listenableminorversions":
		case "vti_listenablemoderation":
			return true;
		default:
			return false;
		}
	}
}
