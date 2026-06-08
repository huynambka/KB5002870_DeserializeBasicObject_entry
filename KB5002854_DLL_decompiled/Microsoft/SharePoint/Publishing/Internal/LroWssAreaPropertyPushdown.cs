using System;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class LroWssAreaPropertyPushdown : LongRunningOperationJob
{
	public delegate bool IsWebInheriting(LroWssAreaPropertyPushdown lro, SPWeb web);

	public delegate void MakeInheritanceChange(LroWssAreaPropertyPushdown lro, SPWeb webToChange, SPWeb parentWeb);

	public delegate void OperationFinished(LroWssAreaPropertyPushdown lro);

	private IsWebInheriting isInheriting;

	private MakeInheritanceChange makeChange;

	private OperationFinished operationFinished;

	private Guid startingAreaId;

	private bool shouldElevate;

	private SPSite startingSite;

	private SPWeb startingWeb;

	private bool operationSuccessful = true;

	public bool ShouldElevate
	{
		get
		{
			return shouldElevate;
		}
		set
		{
			shouldElevate = value;
		}
	}

	internal SPWeb StartingWeb
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected O, but got Unknown
			if (startingWeb == null)
			{
				startingSite = new SPSite(base.Site.Url);
				startingWeb = startingSite.OpenWeb(startingAreaId);
			}
			return startingWeb;
		}
	}

	public bool OperationSuccessful
	{
		get
		{
			return operationSuccessful;
		}
		set
		{
			operationSuccessful = value;
		}
	}

	private LroWssAreaPropertyPushdown()
	{
	}

	public LroWssAreaPropertyPushdown(PublishingWeb startingArea, IsWebInheriting isInheriting, MakeInheritanceChange makeChange, OperationFinished operationFinished)
	{
		CommonUtilities.ConfirmNotNull(startingArea, "startingArea");
		CommonUtilities.ConfirmNotNull(startingArea.Web, "startingArea.Web");
		startingAreaId = startingArea.Web.ID;
		this.isInheriting = isInheriting;
		this.makeChange = makeChange;
		this.operationFinished = operationFinished;
	}

	private void InternalDoWork()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0017: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		SPSite val = null;
		SPWeb val2 = null;
		SPSite val3 = new SPSite(base.Site.Url);
		val = val3;
		SPSite val4 = val3;
		try
		{
			SPWeb val5 = (val2 = val.OpenWeb(startingAreaId));
			try
			{
				if (val2 != null)
				{
					foreach (SPWeb item in (SPBaseCollection)val2.GetSubwebsForCurrentUser())
					{
						SPWeb subWeb = item;
						PushProperty(val2, subWeb);
					}
					val2.Close();
				}
			}
			finally
			{
				((IDisposable)val5)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val4)?.Dispose();
		}
		operationFinished(this);
	}

	public override void DoWork()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (ShouldElevate)
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					InternalDoWork();
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		else
		{
			InternalDoWork();
		}
	}

	internal void CleanUpStartingWeb()
	{
		if (startingWeb != null)
		{
			startingWeb.Close();
			startingWeb = null;
		}
		if (startingSite != null)
		{
			startingSite.Close();
			startingSite = null;
		}
	}

	private void PushProperty(SPWeb parentWeb, SPWeb subWeb)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		if (base.IsStatusUpdateNeeded)
		{
			UpdateStatus();
		}
		if (isInheriting(this, subWeb))
		{
			makeChange(this, subWeb, parentWeb);
			foreach (SPWeb item in (SPBaseCollection)subWeb.GetSubwebsForCurrentUser())
			{
				SPWeb subWeb2 = item;
				PushProperty(subWeb, subWeb2);
			}
		}
		subWeb.Close();
	}
}
