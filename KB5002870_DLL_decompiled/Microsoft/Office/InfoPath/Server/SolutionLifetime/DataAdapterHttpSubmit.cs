using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class DataAdapterHttpSubmit : DataAdapter
{
	private sealed class HttpSubmitAttributes : IBinarySerializable
	{
		private string _name;

		private string _method;

		private string _href;

		internal string Name
		{
			get
			{
				return _name;
			}
			set
			{
				_name = value;
			}
		}

		internal string Href
		{
			get
			{
				return _href;
			}
			set
			{
				_href = value;
			}
		}

		internal string Method
		{
			get
			{
				return _method;
			}
			set
			{
				_method = value;
			}
		}

		internal HttpSubmitAttributes()
		{
		}

		public void Serialize(EnhancedBinaryWriter writer)
		{
			writer.WriteStringOrNull(_name);
			writer.WriteStringOrNull(_method);
			writer.WriteStringOrNull(_href);
		}

		internal void Deserialize(EnhancedBinaryReader reader)
		{
			_name = reader.ReadStringOrNull();
			_method = reader.ReadStringOrNull();
			_href = reader.ReadStringOrNull();
		}
	}

	private HttpSubmitAttributes _httpAdapter;

	public override string Name => _httpAdapter.Name;

	private HttpSubmitAttributes Properties => _httpAdapter;

	public override DataAdapterKind Kind => DataAdapterKind.Submit;

	internal DataAdapterHttpSubmit()
	{
		_httpAdapter = new HttpSubmitAttributes();
	}

	internal DataAdapterHttpSubmit(Solution solution, EnhancedBinaryReader reader)
		: this()
	{
		_solution = solution;
		Deserialize(reader);
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		_httpAdapter.Serialize(writer);
		BaseSerialize(writer);
	}

	internal sealed override void Deserialize(EnhancedBinaryReader reader)
	{
		_httpAdapter.Deserialize(reader);
		BaseDeserialize(reader);
	}

	internal sealed override void Parse(XPathNavigator dataAdapterNode, XPathNavigator serverConfigNode, XmlNamespaceManager solutionNamespaceManager, Solution solution)
	{
		_solution = solution;
		_httpAdapter.Name = "useHttpSubmit";
		_httpAdapter.Method = dataAdapterNode.GetAttribute("method", string.Empty);
		_httpAdapter.Href = dataAdapterNode.GetAttribute("href", string.Empty);
		ReadDclInformation(serverConfigNode, "xsf2:useHttpHandlerExtension", solutionNamespaceManager);
	}

	internal override Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter CreateSessionAdapter(Document document)
	{
		try
		{
			return new Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapterHttpSubmit(this, document);
		}
		catch (DataAdapterException dataAdapterException)
		{
			DataAdapter.EnsureSubmitCustomMessage(dataAdapterException, this);
			throw;
		}
	}

	internal void Execute(string href, XPathNavigator input, Document document, DataAdapterCredentials credentials, bool useDcl)
	{
		Canary.CheckCanaryPassedValidation();
		try
		{
			if (href == null)
			{
				href = _httpAdapter.Href;
			}
			UTF8Encoding uTF8Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
			Uri uri = CreateUriForDataConnection(document, href, UriKind.Absolute);
			byte[] bytes = uTF8Encoding.GetBytes(input.OuterXml);
			uri = DataAdapterUtil.GetDomainSafeUri(this, document, uri, useDcl);
			CheckUdcDataRequireSsl(uri, credentials);
			SubmitSync(uri, _httpAdapter.Method, bytes, credentials);
		}
		catch (DataAdapterException dataAdapterException)
		{
			DataAdapter.EnsureSubmitCustomMessage(dataAdapterException, this);
			throw;
		}
	}

	internal void SubmitSync(Uri targetUri, string method, byte[] data, DataAdapterCredentials credentials)
	{
		HttpWebResponse httpWebResponse = null;
		Stopwatch stopwatch = null;
		try
		{
			HttpWebRequest httpWebRequest = SetupWebRequest(targetUri, method, data, credentials);
			stopwatch = Stopwatch.StartNew();
			using (Stream stream = httpWebRequest.GetRequestStream())
			{
				stream.Write(data, 0, data.Length);
			}
			httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			DataAdapterTimer.ReportExecutionTime(stopwatch.ElapsedMilliseconds);
			DataAdapter.LogSsoAttempted(credentials);
			httpWebRequest = null;
		}
		catch (WebException ex)
		{
			if (ex.Status == WebExceptionStatus.Timeout)
			{
				Monitoring.LogEventTag(1831942251u, MonitoringEvent.IpfsDataConnectionTimeout, base.Solution, Name);
			}
			HandleExecuteException(ex, this);
		}
		finally
		{
			if (httpWebResponse != null)
			{
				httpWebResponse.Close();
				if (stopwatch != null)
				{
					DataAdapterTimer.ReportExecutionTime(stopwatch.ElapsedMilliseconds);
				}
			}
		}
	}

	private static HttpWebRequest SetupWebRequest(Uri targetUri, string method, byte[] data, DataAdapterCredentials credentials)
	{
		WebRequest webRequest = DataAdapter.CreateWebRequestHelper(targetUri);
		HttpWebRequest httpWebRequest = (HttpWebRequest)webRequest;
		httpWebRequest.Method = method;
		httpWebRequest.Credentials = GetCredentials(targetUri, credentials);
		httpWebRequest.ContentLength = data.Length;
		httpWebRequest.ContentType = "text/xml";
		httpWebRequest.Timeout = DatabaseHelper.GetAdminOMTimeout();
		return httpWebRequest;
	}

	private void HandleExecuteException(Exception exception, DataAdapter dataAdapter)
	{
		DataAdapterException ex = new DataAdapterException(this, DataAdapterExceptionType.UseSubmitErrorMessage, exception, InfoPathResourceManager.Ids.DataAdapterSubmitFailed, InfoPathResourceManager.Ids.DataAdapterHttpSubmitHttpSendFailed);
		ex.SetLogIdFromUlsEvent(ULSEvent.eventIpfsDataAdapterSubmitFailure);
		DataAdapter.EnsureSubmitCustomMessage(ex, dataAdapter);
		throw ex;
	}

	private static ICredentials GetCredentials(Uri targetUri, DataAdapterCredentials credentials)
	{
		return DataAdapter.CreateCredentialCache(targetUri, credentials);
	}
}
