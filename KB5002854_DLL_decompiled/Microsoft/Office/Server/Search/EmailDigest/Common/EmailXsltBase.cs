using System;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Xml;
using System.Xml.Xsl;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.Office.Server.Search.EmailDigest.Common;

[DataContract]
internal class EmailXsltBase : IEmailXslt
{
	private static XslCompiledTransform xsltTransform;

	private string ULSPrefix;

	private string XsltFileName;

	private string Xslt { get; set; }

	public EmailXsltBase(string xsltFileName, string ULSPrefix)
	{
		XsltFileName = xsltFileName;
		this.ULSPrefix = ULSPrefix;
	}

	public string GetHtml(Stream xmlStream)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ReadXsltFromAssembly();
		XslCompiledTransform compiledTransform = GetCompiledTransform(Xslt);
		XsltArgumentList arguments = new XsltArgumentList();
		SPChunkedStream val = new SPChunkedStream();
		try
		{
			compiledTransform.Transform(XmlReader.Create(xmlStream), arguments, (Stream)(object)val);
			((Stream)(object)val).Position = 0L;
			ULS.SendTraceTag(7644042u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, ULSPrefix + "HTML stream length: {0}", ((Stream)(object)val).Length);
			using StreamReader streamReader = new StreamReader((Stream)(object)val);
			string text = streamReader.ReadToEnd();
			ULS.SendTraceTag(7644043u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, ULSPrefix + "HTML length: {0}", text.Length);
			return text;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void ReadXsltFromAssembly()
	{
		ULS.SendTraceTag(7644044u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, ULSPrefix + "Starting to Reading the xslt : {0}", XsltFileName);
		using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(XsltFileName);
		if (stream != null)
		{
			using (StreamReader streamReader = new StreamReader(stream))
			{
				Xslt = streamReader.ReadToEnd();
				ULS.SendTraceTag(7644045u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, ULSPrefix + "Read the xslt : {0}", XsltFileName);
				return;
			}
		}
		ULS.SendTraceTag(7644046u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, ULSPrefix + "Couldn't read the xslt : {0}", XsltFileName);
	}

	private XslCompiledTransform GetCompiledTransform(string xslt)
	{
		if (xsltTransform != null)
		{
			return xsltTransform;
		}
		XslCompiledTransform xslCompiledTransform = new XslCompiledTransform();
		try
		{
			xslCompiledTransform.Load(new XmlTextReader(new StringReader(xslt))
			{
				DtdProcessing = DtdProcessing.Ignore,
				XmlResolver = null
			}, new XsltSettings(), null);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7644047u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, ULSPrefix + "Exception loading xslt transform: {0}. {1}", ex.GetType(), ex.StackTrace);
			throw;
		}
		xsltTransform = xslCompiledTransform;
		return xslCompiledTransform;
	}
}
