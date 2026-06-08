using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using Cobalt;
using Cobalt.PerformanceTracing;
using Microsoft.FileServices.Exceptions;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Helpers;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "stream", RequiredRight = ResourceRight.None, ServerTypeId = "4C84C4FD-0A10-431B-8599-68B5657424A9", ClientLibraryTargets = ClientLibraryTargets.RESTful, ReadStreamMethodClientName = "Content", EntityKeyPropertyNames = "Name")]
internal sealed class ItemStream : IEntityTagComparer
{
	private SPFile m_file;

	private Uri m_uri;

	private SPFileVersion m_fileVersion;

	private SPFileLevel? m_fileLevelOverride;

	private string m_streamName;

	private Guid m_streamGuid;

	private uint m_streamIndex;

	private long m_streamSize;

	private string m_eTag;

	private string m_streamExtension;

	private static readonly Guid UseGetExtendedGuidFromStreamNameFromVroomKillSwitch = Guid.Parse("8C3B01A7-5CCD-4EA1-9AE8-F40053563CA6");

	[ClientCallableProperty(Name = "name", RequiredRight = ResourceRight.None)]
	public string Name => m_streamName;

	[ClientCallableProperty(Name = "size", RequiredRight = ResourceRight.None)]
	public long Size => m_streamSize;

	[ClientCallableProperty(Name = "url", RequiredRight = ResourceRight.None)]
	public string Url => m_uri.OriginalString;

	[ClientCallableProperty(Name = "eTag", RequiredRight = ResourceRight.None)]
	public string ETag
	{
		get
		{
			if (string.IsNullOrEmpty(m_eTag) && m_file != null)
			{
				m_eTag = m_file.ETag;
			}
			return m_eTag;
		}
	}

	public bool IsOriginalContent => m_streamName.Equals("content", StringComparison.OrdinalIgnoreCase);

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, Name = "content", RequiredRight = ResourceRight.None)]
	public Stream Content
	{
		get
		{
			RESTfulOperationContext current = RESTfulOperationContext.Current;
			if (current != null)
			{
				if (FeatureHelper.Instance.IsKilled(ItemVersionEntitySet.VersionsKillSwitch, "2017/04/27", "FileServiceV2Versions"))
				{
					string uriString = SPUrlUtility.CombineUrl(Url, "streamContent");
					current.Location = new Uri(uriString);
				}
				else
				{
					current.Location = m_uri;
				}
				current.StatusCode = HttpStatusCode.Found;
			}
			return Stream.Null;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, Name = "streamContent", Internal = true, RequiredRight = ResourceRight.None)]
	public Stream StreamContent
	{
		get
		{
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Expected O, but got Unknown
			using (ComponentTracer.Create(ComponentId.Fsv2GetStreamContent, "StreamContent", "d:\\dbs\\el\\zlt\\dev\\spdx\\fsv2\\core\\ItemStream.cs", 252))
			{
				SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.GetStreamsMonitoringData.APIName, TaggingUtilities.ReserveTag(18614479u), TaggingUtilities.ReserveTag(18614480u), TaggingUtilities.ReserveTag(18614481u), (SPLogType)0, (Dictionary<string, object>)null);
				try
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					CheckRequestMatchHeaders(readingContent: true, out var _);
					Stream stream;
					if (m_fileVersion != null && IsOriginalContent)
					{
						stream = FileItemStreamHelper.CreateResponseStream(m_fileVersion, m_streamGuid, m_streamIndex, null, IsOriginalContent, isStubFile: false, m_streamExtension);
						dictionary.Add("Version Label", m_fileVersion.VersionLabel);
					}
					else
					{
						if (m_file == null)
						{
							throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Getting alternate streams on versions other than /published, /checkout, or /draft is not supported");
						}
						bool isStubFile = false;
						if (IsOriginalContent && m_file.Item != null && m_file.Item.Properties.ContainsKey("vti_bitsstubfile") && string.Equals("TRUE", (string)m_file.Item.Properties["vti_bitsstubfile"], StringComparison.OrdinalIgnoreCase))
						{
							isStubFile = true;
						}
						stream = FileItemStreamHelper.CreateResponseStream(m_file, m_streamGuid, m_streamIndex, StreamCTag, IsOriginalContent, isStubFile, m_fileLevelOverride, m_streamExtension);
						dictionary.Add("SPFile", m_file.ServerRelativeUrl);
					}
					dictionary.Add("Stream name", m_streamName);
					dictionary.Add("Stream size", stream.Length);
					((SPReliabilityMonitorBase)val).Success(dictionary);
					return stream;
				}
				catch (Exception e)
				{
					Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.GetStreamsMonitoringData, e);
					if (ex != null)
					{
						throw ex;
					}
					throw;
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
		}
	}

	private string StreamCTag
	{
		get
		{
			string result = m_file.ContentTag;
			if (m_file.Item != null)
			{
				result = FileSystemItem.BuildCTag(m_file.Item.UniqueId, m_file.Item.ContentVersion);
			}
			return result;
		}
	}

	internal ItemStream(string streamName, string url, SPFileVersion fileVersion)
		: this(streamName, null, null, url, fileVersion)
	{
	}

	internal ItemStream(string streamName, Guid? streamGuid, uint? streamIndex, string url, SPFileVersion fileVersion)
		: this(streamName, streamGuid, streamIndex, url, null, fileVersion)
	{
	}

	internal ItemStream(string streamName, string url, SPFile file, SPFileVersion fileVersion = null, SPFileLevel? fileLevelOverride = null)
		: this(streamName, null, null, url, file, fileVersion, fileLevelOverride)
	{
	}

	internal ItemStream(string streamName, Guid? streamGuid, uint? streamIndex, string url, SPFile file, SPFileVersion fileVersion = null, SPFileLevel? fileLevelOverride = null)
	{
		m_streamName = streamName;
		m_uri = new Uri(url);
		m_fileLevelOverride = fileLevelOverride;
		m_fileVersion = fileVersion;
		m_file = file;
		if (fileVersion != null)
		{
			m_streamSize = fileVersion.Length;
		}
		else if (file != null)
		{
			m_streamSize = file.Length;
		}
		if (streamGuid.HasValue && streamIndex.HasValue)
		{
			m_streamGuid = streamGuid.Value;
			m_streamIndex = streamIndex.Value;
		}
		else if (!FeatureHelper.Instance.IsKilled(UseGetExtendedGuidFromStreamNameFromVroomKillSwitch, "20170815", "UseGetExtendedGuidFromStreamNameFromVroomKillSwitch"))
		{
			Selma.Get<IAlternateStreamHelper>().GetExtendedGuidFromStreamName(streamName, out m_streamGuid, out m_streamIndex);
		}
		else
		{
			FileItemStreamHelper.GetExtendedGuidFromStreamName(streamName, out m_streamGuid, out m_streamIndex);
		}
		m_streamExtension = StreamHelper.GetFileExtension(streamName);
	}

	[ClientCallableMethod(Name = "uploadContent", RequiredRight = ResourceRight.None)]
	public void PutContent(Stream contentStream)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		if (IsOriginalContent)
		{
			throw new NotSupportedException("It is not supported to update the original content");
		}
		if (m_file == null)
		{
			throw new NotSupportedException("Uploading content to versions other than /published, /checkout, or /draft is not supported.");
		}
		if (!CanCallerWriteStreams())
		{
			ULS.SendTraceTag(18904459u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "The request uploadContent is not allowed");
			throw new UnauthorizedAccessException("The request is unauthorized.");
		}
		SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.PutContentMonitoringData.APIName, TaggingUtilities.ReserveTag(18614482u), TaggingUtilities.ReserveTag(18614483u), TaggingUtilities.ReserveTag(18614484u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			if (contentStream.Length == 0)
			{
				throw new ArgumentNullException("contentStream");
			}
			if (contentStream.Length > (long)FileItemStreamHelper.GetMaximumFileSizeInBytes())
			{
				throw new NotSupportedException("The stream is too large");
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			CheckRequestMatchHeaders(readingContent: false, out var ifMatch);
			ULS.SendTraceTag(18614486u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "PutContent: setting stream [streamLevel = {0}; guid = {1}; index = {2}; fileLevel={3}]", new object[4]
			{
				(object)(SPFileLevel)(((_003F?)m_fileLevelOverride) ?? m_file.Level),
				m_streamGuid,
				m_streamIndex,
				m_file.Level
			});
			FileItemStreamHelper.SetAlternateStream(contentStream, m_streamGuid, m_streamIndex, m_file, (SPFileLevel)(((_003F?)m_fileLevelOverride) ?? m_file.Level), ifMatch);
			if (RESTfulOperationContext.Current != null)
			{
				RESTfulOperationContext.Current.StatusCode = HttpStatusCode.OK;
			}
			dictionary.Add("SPFile", m_file.ServerRelativeUrl);
			dictionary.Add("Stream name", m_streamName);
			dictionary.Add("Stream size", contentStream.Length);
			((SPReliabilityMonitorBase)val).Success(dictionary);
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.PutContentMonitoringData, e, val);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	bool IEntityTagComparer.Matches(string currentETag)
	{
		string expectedETag;
		return ((IEntityTagComparer)this).Matches(currentETag, out expectedETag);
	}

	bool IEntityTagComparer.Matches(string currentETag, out string expectedETag)
	{
		expectedETag = m_file.ETag;
		return currentETag == expectedETag;
	}

	private bool CanCallerWriteStreams()
	{
		if (SPAppRequestContext.Current != null)
		{
			string clientId = SPAppRequestContext.Current.ClientId;
			if (IsAppIdAllowed(clientId))
			{
				return true;
			}
			ULS.SendTraceTag(18904460u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "The app appId={0} is not allowed to call Put Stream", new object[1] { clientId });
		}
		else
		{
			ULS.SendTraceTag(18904461u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Not app request is present.");
		}
		return false;
	}

	private bool IsAppIdAllowed(string appId)
	{
		string[] appsTrustedForPutAlternateStream = FileServiceConstants.AppsTrustedForPutAlternateStream;
		foreach (string text in appsTrustedForPutAlternateStream)
		{
			if (text.Equals(appId, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(18904462u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "The put stream request is from a trusted app appId={0}.", new object[1] { appId });
				return true;
			}
		}
		foreach (SPFileServiceKnownAppId fileStreamsKnownAppId in SPWebService.ContentService.FileStreamsKnownAppIds)
		{
			if (appId.Equals(fileStreamsKnownAppId.AppId, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(18904463u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "The put stream request is from a trusted app appId={0} registered in SPWebService.", new object[1] { appId });
				return true;
			}
		}
		return false;
	}

	private void CheckRequestMatchHeaders(bool readingContent, out string ifMatch)
	{
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		string text = (readingContent ? "StreamContent" : "PutContent");
		MonitoringData apiMonitoringData = (readingContent ? MonitoringDataProvider.GetStreamsMonitoringData : MonitoringDataProvider.PutContentMonitoringData);
		ifMatch = string.Empty;
		string value = string.Empty;
		if (RESTfulOperationContext.Current != null && RESTfulOperationContext.Current.RequestProcessor is IRestRequestProcessor restRequestProcessor)
		{
			restRequestProcessor.Headers.TryGetValue("If-Match", out ifMatch);
			restRequestProcessor.Headers.TryGetValue("X-SP-CONTENTTAG", out value);
		}
		if (!string.IsNullOrEmpty(ifMatch))
		{
			if (m_file != null && (readingContent || (SPFileLevel?)m_file.Level == m_fileLevelOverride))
			{
				if (!((IEntityTagComparer)this).Matches(ifMatch))
				{
					throw new ResourceModifiedFileServiceException(apiMonitoringData);
				}
			}
			else
			{
				ULS.SendTraceTag(19981343u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "{0}: Bypassing ETag match [streamLevel = {1}; fileLevel = {2}; inETag = {3}; fileETag={4}]", new object[5] { text, m_fileLevelOverride, m_file.Level, ifMatch, m_file.ETag });
			}
		}
		else
		{
			ULS.SendTraceTag(19981344u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)100, "{0}: no If-Match header was found", new object[1] { text });
		}
		if (!string.IsNullOrEmpty(value))
		{
			if (m_file != null && (readingContent || (SPFileLevel?)m_file.Level == m_fileLevelOverride))
			{
				if (StreamCTag != value)
				{
					throw new ResourceModifiedFileServiceException(apiMonitoringData);
				}
				return;
			}
			ULS.SendTraceTag(20284310u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "{0}: Bypassing CTag match [streamLevel = {1}; fileLevel = {2}; inCTag = {3}; fileCTag={4}]", new object[5] { text, m_fileLevelOverride, m_file.Level, value, StreamCTag });
		}
		else
		{
			ULS.SendTraceTag(20284311u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)100, "{0}: no SP CTag header was found", new object[1] { text });
		}
	}
}
