using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class EmailSubmitConnectionHost : EmailSubmitConnection
{
	private DataAdapter _dataAdapter;

	public override string Name => _dataAdapter.Name;

	public override XPathTypedValue To
	{
		get
		{
			XPathTypedValue mailTo = null;
			OMSecurityContext.ExecuteOMCall(((DataAdapterEmail)_dataAdapter).Document.Solution, SecurityLevel.Domain, delegate
			{
				mailTo = ((DataAdapterEmail)_dataAdapter).To;
			});
			return mailTo;
		}
	}

	public override XPathTypedValue CC
	{
		get
		{
			XPathTypedValue cc = null;
			OMSecurityContext.ExecuteOMCall(((DataAdapterEmail)_dataAdapter).Document.Solution, SecurityLevel.Domain, delegate
			{
				cc = ((DataAdapterEmail)_dataAdapter).CC;
			});
			return cc;
		}
	}

	public override XPathTypedValue Bcc
	{
		get
		{
			XPathTypedValue bcc = null;
			OMSecurityContext.ExecuteOMCall(((DataAdapterEmail)_dataAdapter).Document.Solution, SecurityLevel.Domain, delegate
			{
				bcc = ((DataAdapterEmail)_dataAdapter).Bcc;
			});
			return bcc;
		}
	}

	public override XPathTypedValue Subject
	{
		get
		{
			XPathTypedValue subject = null;
			OMSecurityContext.ExecuteOMCall(((DataAdapterEmail)_dataAdapter).Document.Solution, SecurityLevel.Domain, delegate
			{
				subject = ((DataAdapterEmail)_dataAdapter).Subject;
			});
			return subject;
		}
	}

	public override string Introduction
	{
		get
		{
			string intro = null;
			OMSecurityContext.ExecuteOMCall(((DataAdapterEmail)_dataAdapter).Document.Solution, SecurityLevel.Domain, delegate
			{
				intro = ((DataAdapterEmail)_dataAdapter).Intro;
			});
			if (intro == null)
			{
				return string.Empty;
			}
			return intro;
		}
		set
		{
			OMSecurityContext.ExecuteOMCall(((DataAdapterEmail)_dataAdapter).Document.Solution, SecurityLevel.Domain, delegate
			{
				((DataAdapterEmail)_dataAdapter).Intro = value;
			});
		}
	}

	public override XPathTypedValue AttachmentFileName
	{
		get
		{
			XPathTypedValue attachmentName = null;
			OMSecurityContext.ExecuteOMCall(((DataAdapterEmail)_dataAdapter).Document.Solution, SecurityLevel.Domain, delegate
			{
				attachmentName = ((DataAdapterEmail)_dataAdapter).AttachmentFileName;
			});
			return attachmentName;
		}
	}

	public override EmailAttachmentType EmailAttachmentType
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			EmailAttachmentType attachmentType = (EmailAttachmentType)0;
			OMSecurityContext.ExecuteOMCall(((DataAdapterEmail)_dataAdapter).Document.Solution, SecurityLevel.Domain, delegate
			{
				//IL_0011: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Unknown result type (might be due to invalid IL or missing references)
				attachmentType = ((DataAdapterEmail)_dataAdapter).EmailAttachmentType;
			});
			return attachmentType;
		}
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			OMSecurityContext.ExecuteOMCall(((DataAdapterEmail)_dataAdapter).Document.Solution, SecurityLevel.Domain, delegate
			{
				//IL_0011: Unknown result type (might be due to invalid IL or missing references)
				((DataAdapterEmail)_dataAdapter).EmailAttachmentType = value;
			});
		}
	}

	internal EmailSubmitConnectionHost(DataAdapter dataAdapter)
	{
		_dataAdapter = dataAdapter;
	}

	public override void Execute()
	{
		OMSecurityContext.ExecuteOMCall(((DataAdapterEmail)_dataAdapter).Document.Solution, SecurityLevel.Domain, OMExceptionManager.DataAdapterExceptionFilter, delegate
		{
			_dataAdapter.Execute();
		});
	}

	public override void Execute(XPathNavigator input)
	{
		OMSecurityContext.ExecuteOMCall(((DataAdapterEmail)_dataAdapter).Document.Solution, SecurityLevel.Domain, OMExceptionManager.DataAdapterExceptionFilter, delegate
		{
			((DataAdapterEmail)_dataAdapter).Execute(XPathNavigatorHost.UnWrap(input));
		});
	}
}
