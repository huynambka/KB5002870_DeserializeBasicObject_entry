using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer.Operations;

internal class ReleaseEditSessionOwnershipOperation : Operation
{
	private bool m_allowAutoSave;

	internal override OperationBehaviorAttribute OperationBehavior => Operation.EmptyOperationBehavior;

	internal bool AllowAutoSave
	{
		set
		{
			m_allowAutoSave = value;
		}
	}

	internal ReleaseEditSessionOwnershipOperation()
	{
	}

	protected override void StartExecution()
	{
		bool flag = false;
		Session session = SessionSite.Session;
		if (SessionSite.GetCollaborationUserCount() == 0 && !SessionSite.ReleasingOwnership)
		{
			if (session != null && session.IsResponsive)
			{
				if (m_allowAutoSave && session.DonePreparing)
				{
					if (SessionWorkbook.NeedsCalcOnSave && !session.NextAutoSaveIsMarkedAsLast)
					{
						session.SetDirty(Session.SetDirtyFlags.AvoidKeepingUndoUsageCount);
					}
					if (session.Dirty)
					{
						session.ShouldExpediteNextAutoSaveDueToClosing = true;
						ULS.SendTraceTag(79301u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ReleaseEditSessionOwnershipOperation.StartExecution: A userless session is dirty. Marking it for auto-save expedition. SessionId={0}", SessionSite.SessionId);
						session.MarkNextAutoSaveIsLast();
					}
					else
					{
						flag = true;
					}
				}
				else
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
		}
		else
		{
			ULS.SendTraceTag(79302u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ReleaseEditSessionOwnershipOperation.StartExecution: Session is already releasing ownership, or new collab users sneaked in. SessionId={0}, ReleasingOwnership={1}, CollabUserCount={2}", SessionSite.SessionId, SessionSite.ReleasingOwnership, SessionSite.GetCollaborationUserCount());
		}
		if (flag)
		{
			try
			{
				SessionSite.ReleaseOwnership();
			}
			catch (SessionOwnershipException ex)
			{
				ULS.SendTraceTag(79303u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ReleaseEditSessionOwnershipOperation.StartExecute: Got exception when tried to release ownership. SessionId={0}, Exception={1}", SessionSite.SessionId, ex);
			}
		}
		Finish();
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
	}
}
