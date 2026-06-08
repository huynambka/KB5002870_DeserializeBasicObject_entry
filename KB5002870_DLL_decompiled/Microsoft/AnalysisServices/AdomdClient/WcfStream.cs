using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Principal;
using System.Text.RegularExpressions;
using System.Threading;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class WcfStream : TransportCapabilitiesAwareXmlaStream
{
	public const string DefaultHttpContentType = "text/xml";

	public const string DefaultNegotiationFlags = "1,0,0,0,0";

	private const string contentTypeParam = "content_type";

	private static readonly string recognizedContentTypes = "(" + "text/xml".Replace("+", "\\+") + ")|(" + "application/xml+xpress".Replace("+", "\\+") + ")|(" + "application/sx".Replace("+", "\\+") + " )|(" + "application/sx+xpress".Replace("+", "\\+") + ")";

	private static readonly string contentRegExpr = "^(\\s*)(?<content_type>(" + recognizedContentTypes + "))(\\s*)((;(.*))|)(\\s*)\\z";

	private static readonly Regex contentTypeRegex = new Regex(contentRegExpr, RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private List<byte[]> buffers = new List<byte[]>();

	private Stream responseStream;

	private WindowsPrincipal logonWindowsPrincipal;

	private WindowsIdentity logonWindowsIdentity;

	private IDisposable spSite;

	private string loginName;

	private string serverEndpointAddress;

	private string databaseId;

	private string applicationName;

	private bool isFirstRequest = true;

	private bool specificVersion;

	private bool outdatedVersion;

	private string userAgent = "ADOMD.NET";

	private string userAddress = string.Empty;

	private string responseFlags;

	private string responseContentType;

	private string soapAction;

	private void Init()
	{
		if (buffers.Count != 0)
		{
			buffers = new List<byte[]>();
		}
		if (responseStream != null)
		{
			responseStream.Dispose();
			responseStream = null;
		}
		responseFlags = string.Empty;
		responseContentType = string.Empty;
	}

	internal WcfStream(string dataSource, string serverEndpointAddress, bool specificVersion, string loginName, string databaseId, DataType desiredRequestType, DataType desiredResponseType, string applicationName)
		: base(desiredRequestType, desiredResponseType)
	{
		try
		{
			Init();
			spSite = XmlaClient.CreateSPSite(dataSource);
			this.serverEndpointAddress = serverEndpointAddress;
			this.loginName = loginName;
			this.databaseId = databaseId;
			this.applicationName = applicationName;
			this.specificVersion = specificVersion;
			logonWindowsIdentity = WindowsIdentity.GetCurrent();
			logonWindowsPrincipal = new WindowsPrincipal(WindowsIdentity.GetCurrent());
			XmlaClient.UlsWriterSetCurrentRequestCategoryToRequestProcessing();
		}
		catch (XmlaStreamException e)
		{
			XmlaClient.UlsWriterLogException(e);
			throw;
		}
		catch (Exception ex)
		{
			XmlaClient.UlsWriterLogException(ex);
			throw new XmlaStreamException(ex);
		}
	}

	public override void Close()
	{
	}

	public override void Dispose()
	{
		try
		{
			logonWindowsPrincipal = null;
			if (logonWindowsIdentity != null)
			{
				logonWindowsIdentity.Dispose();
				logonWindowsIdentity = null;
			}
			if (spSite != null)
			{
				spSite.Dispose();
				spSite = null;
			}
			if (responseStream != null)
			{
				responseStream.Dispose();
				responseStream = null;
			}
			disposed = true;
		}
		finally
		{
			base.Dispose(disposing: true);
		}
	}

	public override int Read(byte[] buffer, int offset, int size)
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		if (offset < 0)
		{
			throw new ArgumentOutOfRangeException("offset");
		}
		if (size < 0)
		{
			throw new ArgumentOutOfRangeException("size");
		}
		if (size + offset > buffer.Length)
		{
			throw new ArgumentException(XmlaSR.InvalidArgument, "buffer");
		}
		try
		{
			int num = 0;
			GetResponseStream();
			return responseStream.Read(buffer, offset, size);
		}
		catch (XmlaStreamException e)
		{
			XmlaClient.UlsWriterLogException(e);
			throw;
		}
		catch (Exception ex)
		{
			XmlaClient.UlsWriterLogException(ex);
			throw new XmlaStreamException(ex);
		}
	}

	public override void Write(byte[] buffer, int offset, int size)
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
		try
		{
			byte[] array = new byte[size];
			Array.Copy(buffer, offset, array, 0, size);
			buffers.Add(array);
		}
		catch (XmlaStreamException e)
		{
			XmlaClient.UlsWriterLogException(e);
			throw;
		}
		catch (Exception ex)
		{
			XmlaClient.UlsWriterLogException(ex);
			throw new XmlaStreamException(ex);
		}
	}

	public override void WriteEndOfMessage()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
	}

	public override void WriteSoapActionHeader(string action)
	{
		soapAction = action;
	}

	public override void Skip()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
		try
		{
			Init();
		}
		catch (XmlaStreamException e)
		{
			XmlaClient.UlsWriterLogException(e);
			throw;
		}
		catch (Exception ex)
		{
			XmlaClient.UlsWriterLogException(ex);
			throw new XmlaStreamException(ex);
		}
	}

	public override void Flush()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(null);
		}
	}

	public override DataType GetResponseDataType()
	{
		try
		{
			GetResponseStream();
			Match match = contentTypeRegex.Match(responseContentType);
			if (!match.Success)
			{
				throw new AdomdUnknownResponseException(XmlaSR.UnsupportedDataFormat(responseContentType), "");
			}
			DataType dataTypeFromString = DataTypes.GetDataTypeFromString(match.Groups["content_type"].Value);
			if (dataTypeFromString == DataType.Undetermined || dataTypeFromString == DataType.Unknown)
			{
				throw new AdomdUnknownResponseException(XmlaSR.UnsupportedDataFormat(responseContentType), "");
			}
			return dataTypeFromString;
		}
		catch (XmlaStreamException e)
		{
			XmlaClient.UlsWriterLogException(e);
			throw;
		}
		catch (Exception ex)
		{
			XmlaClient.UlsWriterLogException(ex);
			throw new XmlaStreamException(ex);
		}
	}

	private void GetResponseStreamHelper()
	{
		responseFlags = "1,0,0,0,0";
		responseContentType = "text/xml";
		try
		{
			long num = 0L;
			foreach (byte[] buffer in buffers)
			{
				num += buffer.Length;
			}
			byte[] array;
			if (1 == buffers.Count)
			{
				array = buffers[0];
			}
			else
			{
				array = new byte[num];
				long num2 = 0L;
				foreach (byte[] buffer2 in buffers)
				{
					buffer2.CopyTo(array, num2);
					num2 += buffer2.Length;
				}
			}
			responseStream = XmlaClient.GetResponseStreamHelper(spSite, new MemoryStream(array), serverEndpointAddress, loginName, databaseId, specificVersion, isFirstRequest, userAgent, applicationName, userAddress, "1,0,0,0,0", "text/xml", ref responseFlags, ref responseContentType, ref outdatedVersion);
			isFirstRequest = false;
		}
		catch (XmlaStreamException e)
		{
			XmlaClient.UlsWriterLogException(e);
			throw;
		}
		catch (Exception ex)
		{
			XmlaClient.UlsWriterLogException(ex);
			throw new XmlaStreamException(ex);
		}
		finally
		{
			if (buffers.Count != 0)
			{
				buffers = new List<byte[]>();
			}
		}
	}

	private void GetResponseStream()
	{
		if (outdatedVersion)
		{
			throw new AdomdConnectionException(XmlaSR.Connection_WorkbookIsOutdated);
		}
		if (responseStream != null)
		{
			return;
		}
		IPrincipal currentPrincipal = Thread.CurrentPrincipal;
		try
		{
			Thread.CurrentPrincipal = logonWindowsPrincipal;
			using (WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent())
			{
				if (logonWindowsIdentity.User != windowsIdentity.User)
				{
					using (logonWindowsIdentity.Impersonate())
					{
						GetResponseStreamHelper();
					}
				}
				else
				{
					GetResponseStreamHelper();
				}
			}
			if (outdatedVersion)
			{
				throw new AdomdConnectionException(XmlaSR.Connection_WorkbookIsOutdated);
			}
			DetermineNegotiatedOptions();
		}
		catch (XmlaStreamException e)
		{
			XmlaClient.UlsWriterLogException(e);
			throw;
		}
		catch (Exception ex)
		{
			XmlaClient.UlsWriterLogException(ex);
			throw new XmlaStreamException(ex);
		}
		finally
		{
			Thread.CurrentPrincipal = currentPrincipal;
		}
	}

	protected override void DetermineNegotiatedOptions()
	{
		if (!base.NegotiatedOptions)
		{
			GetResponseStream();
			TransportCapabilities transportCapabilities = new TransportCapabilities();
			if (!string.IsNullOrEmpty(responseFlags))
			{
				transportCapabilities.FromString(responseFlags);
			}
			transportCapabilities.ContentTypeNegotiated = true;
			SetTransportCapabilities(transportCapabilities);
		}
	}
}
