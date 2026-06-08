using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileMessage;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPMobileMessageServiceResponse
{
	protected internal string m_Namespace;

	private SPMobileMessageServiceErrorCode m_ErrorCode = SPMobileMessageServiceErrorCode.InvalidResponse;

	private string m_ErrorText = string.Empty;

	private string m_Xml;

	public string Xml => m_Xml;

	public SPMobileMessageServiceErrorCode ErrorCode
	{
		get
		{
			return m_ErrorCode;
		}
		internal set
		{
			m_ErrorCode = value;
		}
	}

	public string ErrorText
	{
		get
		{
			return m_ErrorText;
		}
		internal set
		{
			m_ErrorText = value;
		}
	}

	public bool IsValid => ErrorCode == SPMobileMessageServiceErrorCode.Success;

	public SPMobileMessageServiceResponse(string responseXml)
	{
		m_Xml = responseXml;
		Parse();
	}

	public SPMobileMessageServiceResponse(Exception e)
	{
		if (e != null)
		{
			m_ErrorCode = SPErrorCodeHelper.FromException(e);
			m_ErrorText = e.Message;
			return;
		}
		throw new ArgumentNullException("e");
	}

	private void Parse()
	{
		ErrorCode = SPMobileMessageServiceErrorCode.InvalidResponse;
		if (string.IsNullOrEmpty(Xml))
		{
			return;
		}
		try
		{
			ParseWorker(Xml);
			if (Validate())
			{
				ErrorCode = SPMobileMessageServiceErrorCode.Success;
			}
		}
		catch (XmlException)
		{
		}
		catch (FormatException)
		{
		}
		catch (OverflowException)
		{
		}
		catch (ArgumentNullException)
		{
		}
	}

	protected internal abstract void ParseWorker(string responseXml);

	protected internal abstract bool Validate();
}
