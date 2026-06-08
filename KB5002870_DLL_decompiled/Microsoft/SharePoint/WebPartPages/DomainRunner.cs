using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Xslt;

namespace Microsoft.SharePoint.WebPartPages;

[Serializable]
internal class DomainRunner
{
	private GenerateCustomXsl _delegate;

	private GenerateCustomXslEx _delegate2;

	private STransform _baseXslt;

	private string _xsl;

	private string _webUrl;

	private string _baseViewID;

	private string _templateType;

	private string _viewStyleID;

	private Guid _correlationId;

	private Dictionary<string, Tuple<string, DateTime, byte>> m_dict = new Dictionary<string, Tuple<string, DateTime, byte>>();

	public DomainRunner(GenerateCustomXsl delg, string Xsl, Dictionary<string, Tuple<string, DateTime, byte>> dict, STransform baseXslt, string baseViewID, string templateType, string viewStyleID, Guid correlationId)
	{
		_delegate = delg;
		_baseXslt = baseXslt;
		_xsl = Xsl;
		_baseViewID = baseViewID;
		_templateType = templateType;
		_viewStyleID = viewStyleID;
		_correlationId = correlationId;
		if (dict != null)
		{
			m_dict = new Dictionary<string, Tuple<string, DateTime, byte>>(dict);
		}
	}

	public DomainRunner(GenerateCustomXslEx delg, string webUrl, string Xsl, Dictionary<string, Tuple<string, DateTime, byte>> dict, STransform baseXslt, string baseViewID, string templateType, string viewStyleID, Guid correlationId)
	{
		_delegate2 = delg;
		_webUrl = webUrl;
		_baseXslt = baseXslt;
		_xsl = Xsl;
		_baseViewID = baseViewID;
		_templateType = templateType;
		_viewStyleID = viewStyleID;
		_correlationId = correlationId;
		if (dict != null)
		{
			m_dict = new Dictionary<string, Tuple<string, DateTime, byte>>(dict);
		}
	}

	public void Invoke()
	{
		ULS.CorrelationStart(_correlationId);
		if (_delegate != null)
		{
			try
			{
				AppDomain.CurrentDomain.SetData("CustomizedXsl", _delegate(_baseXslt, _xsl, _baseViewID, _templateType, _viewStyleID));
			}
			catch (Exception ex)
			{
				AppDomain.CurrentDomain.SetData("CustomizedXsl", null);
				ULS.SendTraceTag(1630827577u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", "Error while delta-compile custom Xsl: " + ex.ToString());
			}
		}
		else if (_delegate2 != null)
		{
			try
			{
				AppDomain.CurrentDomain.SetData("CustomizeXslDictionary", m_dict);
				AppDomain.CurrentDomain.SetData("CustomizedXsl", _delegate2(_baseXslt, _webUrl, _xsl, _baseViewID, _templateType, _viewStyleID));
			}
			catch (Exception ex2)
			{
				AppDomain.CurrentDomain.SetData("CustomizedXsl", null);
				ULS.SendTraceTag(1701394797u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", "Error while delta-compile custom Xsl for dataformwebpart: " + ex2.ToString());
			}
			finally
			{
				AppDomain.CurrentDomain.SetData("CustomizeXslDictionary", null);
			}
		}
		ULS.CorrelationEnd();
	}

	public void Invoke2()
	{
		Thread thread = new Thread(Invoke, 1048576);
		thread.Start();
		thread.Join();
	}
}
