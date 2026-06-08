using System.ComponentModel;
using System.Web.Services;
using Microsoft.SharePoint.EmailIntegration;

namespace Microsoft.SharePoint.SoapServer;

[WebService(Namespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", Description = "Sharepoint Email Integration Web Service")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class SharepointEmailWS : WebService, IEmailHelperService
{
	private IContainer components;

	private SPEWSADManager m_adManager;

	private SPEWSApprovalManager m_approvalManager;

	private SPEWSADManager ADManager
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected O, but got Unknown
			if (m_adManager == null)
			{
				m_adManager = new SPEWSADManager();
			}
			return m_adManager;
		}
	}

	private SPEWSApprovalManager ApprovalManager
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected O, but got Unknown
			if (m_approvalManager == null)
			{
				m_approvalManager = new SPEWSApprovalManager();
			}
			return m_approvalManager;
		}
	}

	public SharepointEmailWS()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		InitializeComponent();
		m_adManager = new SPEWSADManager();
	}

	private void InitializeComponent()
	{
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			if (disposing && m_adManager != null)
			{
				m_adManager.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[WebMethod]
	public RequestStatus CreateContact(string Alias, string FirstName, string LastName, string ForwardingEmail, ContactFlags Flags)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (!SPEWSUtil.CheckCurrentUserIsAppPoolAccount())
		{
			return (RequestStatus)6;
		}
		return ADManager.CreateContact(Alias, FirstName, LastName, ForwardingEmail, Flags);
	}

	[WebMethod]
	public RequestStatus DeleteContact(string Alias)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (!SPEWSUtil.CheckCurrentUserIsAppPoolAccount())
		{
			return (RequestStatus)6;
		}
		return ADManager.DeleteContact(Alias);
	}

	[WebMethod]
	public RequestStatus ModifyContact(string OldAlias, string NewAlias, string FirstName, string LastName, string ForwardingEmail, ContactFlags Flags)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (!SPEWSUtil.CheckCurrentUserIsAppPoolAccount())
		{
			return (RequestStatus)6;
		}
		return ADManager.ModifyContact(OldAlias, NewAlias, FirstName, LastName, ForwardingEmail, Flags);
	}

	[WebMethod]
	public RequestResponse CreateDistributionGroup(string Alias, string Name, string Description, string ContactCN, RequestInfo Info, DistributionGroupFlags Flags)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		if (!SPEWSUtil.CheckCurrentUserIsAppPoolAccount())
		{
			return new RequestResponse(-1, string.Empty, (RequestStatus)6, Alias);
		}
		return ApprovalManager.CreateDistributionGroup(Alias, Name, Description, ContactCN, Info, Flags);
	}

	[WebMethod]
	public RequestResponse DeleteDistributionGroup(string Alias, RequestInfo Info)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		if (!SPEWSUtil.CheckCurrentUserIsAppPoolAccount())
		{
			return new RequestResponse(-1, string.Empty, (RequestStatus)6, Alias);
		}
		return ApprovalManager.DeleteDistributionGroup(Alias, Info);
	}

	[WebMethod]
	public RequestResponse RenameDistributionGroup(string OldAlias, string NewAlias, RequestInfo Info)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		if (!SPEWSUtil.CheckCurrentUserIsAppPoolAccount())
		{
			return new RequestResponse(-1, string.Empty, (RequestStatus)6, OldAlias);
		}
		return ApprovalManager.RenameDistributionGroup(OldAlias, NewAlias, Info);
	}

	[WebMethod]
	public RequestResponse ModifyDistributionGroup(string Alias, string Name, string Description, string ContactCN, RequestInfo Info, DistributionGroupFlags Flags)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		if (!SPEWSUtil.CheckCurrentUserIsAppPoolAccount())
		{
			return new RequestResponse(-1, string.Empty, (RequestStatus)6, Alias);
		}
		return ApprovalManager.ModifyDistributionGroup(Alias, Name, Description, ContactCN, Info, Flags);
	}

	[WebMethod]
	public RequestResponse GetJobStatus(int JobId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		if (!SPEWSUtil.CheckCurrentUserIsAppPoolAccount())
		{
			return new RequestResponse(-1, string.Empty, (RequestStatus)6, string.Empty);
		}
		return ApprovalManager.GetJobStatus(JobId);
	}

	[WebMethod]
	public RequestStatus ChangeUsersMembershipInDistributionGroup(string Alias, string[] AddNt4NameList, string[] DeleteNt4NameList, bool DeleteAllCurrentMembers)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (!SPEWSUtil.CheckCurrentUserIsAppPoolAccount())
		{
			return (RequestStatus)6;
		}
		return ADManager.ChangeUsersMembershipInDistributionGroup(Alias, AddNt4NameList, DeleteNt4NameList, DeleteAllCurrentMembers);
	}

	[WebMethod]
	public RequestStatus ChangeContactsMembershipInDistributionGroup(string Alias, string[] AddListForContacts, string[] DeleteListForContacts, bool DeleteAllCurrentMembers)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (!SPEWSUtil.CheckCurrentUserIsAppPoolAccount())
		{
			return (RequestStatus)6;
		}
		return ADManager.ChangeContactsMembershipInDistributionGroup(Alias, AddListForContacts, DeleteListForContacts, DeleteAllCurrentMembers);
	}
}
