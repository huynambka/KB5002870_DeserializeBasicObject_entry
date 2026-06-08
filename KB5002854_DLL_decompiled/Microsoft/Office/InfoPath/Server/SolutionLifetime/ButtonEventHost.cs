using System;
using System.Security;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ButtonEventHost : ButtonEvent
{
	private WeakReference _solution;

	private ClickedEventHandler _clicked;

	private DelegateWrapperCollection _clickedDelegates = new DelegateWrapperCollection();

	private Solution Solution => (Solution)_solution.Target;

	public override event ClickedEventHandler Clicked
	{
		add
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Expected O, but got Unknown
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected O, but got Unknown
			ClickedEventHandler val = null;
			ClickedEventHandler val2 = null;
			ULS.SendTraceTag(1831893370u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Adding ButtonClicked event handler.");
			ClickedEventHandler val3;
			if (Solution.SecurityManager.SolutionSecurityLevel == SecurityLevel.Domain)
			{
				if (val == null)
				{
					val = (ClickedEventHandler)delegate(object sender, ClickedEventArgs e)
					{
						Document mainDocument = ((XmlFormHost)(object)Document.XmlForm).MainDocument;
						Solution.SecurityManager.DomainPermissions.PermitOnly();
						mainDocument.Reliability.InvokeBusinessLogic(delegate
						{
							value.Invoke(sender, e);
						});
						CodeAccessPermission.RevertPermitOnly();
					};
				}
				val3 = val;
			}
			else
			{
				if (val2 == null)
				{
					val2 = (ClickedEventHandler)delegate(object sender, ClickedEventArgs e)
					{
						Document mainDocument = ((XmlFormHost)(object)Document.XmlForm).MainDocument;
						mainDocument.Reliability.InvokeBusinessLogic(delegate
						{
							value.Invoke(sender, e);
						});
					};
				}
				val3 = val2;
			}
			_clickedDelegates.Add(value, (Delegate)(object)val3);
			_clicked = (ClickedEventHandler)Delegate.Combine((Delegate)(object)_clicked, (Delegate)(object)val3);
		}
		remove
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected O, but got Unknown
			ULS.SendTraceTag(1831893552u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Removing ButtonClicked event handler.");
			object obj = _clickedDelegates[value];
			ClickedEventHandler val = (ClickedEventHandler)((obj is ClickedEventHandler) ? obj : null);
			if (val != null)
			{
				_clicked = (ClickedEventHandler)Delegate.Remove((Delegate)(object)_clicked, (Delegate)(object)val);
				_clickedDelegates.Remove(value);
			}
		}
	}

	internal ButtonEventHost(Solution solution)
	{
		_solution = new WeakReference(solution);
	}

	internal void FireClickedEvent(Document document, ClickedEventArgs args)
	{
		if (_clicked != null)
		{
			ULS.SendTraceTag(1831893556u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Firing Clicked event to Listeners.");
			using (new Document.RemoveDocumentModeWrapper(document, DocumentMode.HostRestricted))
			{
				_clicked.Invoke((object)document.XmlFormHost, args);
			}
			ULS.SendTraceTag(1831893557u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Sended Clicked event to Listeners.");
		}
	}
}
