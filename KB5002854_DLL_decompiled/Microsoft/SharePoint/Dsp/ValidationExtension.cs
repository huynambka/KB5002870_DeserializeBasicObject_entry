using System;
using System.Web;
using System.Web.Services.Protocols;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Dsp;

[Obsolete("Use the Lists web service instead.")]
internal class ValidationExtension : SoapExtension
{
	private SPDataRetrievalServicesSettings m_adminSettings;

	private SPWeb m_spweb;

	[Obsolete("Use the Lists web service instead.")]
	public ValidationExtension()
	{
	}

	[Obsolete("Use the Lists web service instead.")]
	public override object GetInitializer(LogicalMethodInfo methinfo, SoapExtensionAttribute soapxat)
	{
		return null;
	}

	[Obsolete("Use the Lists web service instead.")]
	public override object GetInitializer(Type tAdapterInfo)
	{
		return tAdapterInfo;
	}

	[Obsolete("Use the Lists web service instead.")]
	public override void Initialize(object oInitializer)
	{
	}

	[Obsolete("Use the Lists web service instead.")]
	public override void ProcessMessage(SoapMessage soapmsg)
	{
		switch (soapmsg.Stage)
		{
		case SoapMessageStage.BeforeDeserialize:
			CheckAccessRight();
			DspAdapter.CheckDspEnabled(ref m_spweb, ref m_adminSettings, null);
			break;
		default:
			DspExceptionHandler.ThrowSoapException("Server.Dsp.InternalError", "Invalid stage when pre-processing the soap message.");
			break;
		case SoapMessageStage.BeforeSerialize:
		case SoapMessageStage.AfterSerialize:
		case SoapMessageStage.AfterDeserialize:
			break;
		}
	}

	private void CheckAccessRight()
	{
		try
		{
			if (m_spweb == null)
			{
				HttpContext current = HttpContext.Current;
				if (current != null)
				{
					m_spweb = SPControl.GetContextWeb(current);
				}
			}
			if (m_spweb != null)
			{
				((SPSecurableObject)m_spweb).CheckPermissions((SPBasePermissions)131072);
			}
		}
		catch (Exception ex)
		{
			if (ex.GetType() == typeof(UnauthorizedAccessException))
			{
				throw;
			}
			DspExceptionHandler.ThrowSoapException("Client.Dsp.InvalidSite", "Failed to verify user permissions.");
		}
	}
}
