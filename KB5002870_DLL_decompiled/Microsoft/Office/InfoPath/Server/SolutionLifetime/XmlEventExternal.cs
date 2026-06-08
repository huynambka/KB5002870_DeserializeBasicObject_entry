using System;
using System.Security;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class XmlEventExternal : XmlEventHostBase
{
	internal const string ChangedEventName = "Changed";

	internal const string ValidatingEventName = "Validating";

	private EventManagerHost _eventsManager;

	private WeakReference _solution;

	private XmlValidatingEventHandler _validating;

	private DelegateWrapperCollection _validatingDelegates = new DelegateWrapperCollection();

	private XmlChangedEventHandler _changed;

	private DelegateWrapperCollection _changedDelegates = new DelegateWrapperCollection();

	private bool _isAuxDom;

	private Solution Solution => (Solution)_solution.Target;

	public override bool RaiseUndoRedoForChanged
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override event XmlChangingEventHandler Changing
	{
		add
		{
			throw new NotImplementedException();
		}
		remove
		{
			throw new NotImplementedException();
		}
	}

	public override event XmlValidatingEventHandler Validating
	{
		add
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Expected O, but got Unknown
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Expected O, but got Unknown
			XmlValidatingEventHandler val = null;
			if (_isAuxDom)
			{
				throw OMExceptionManager.CreateAuxDomEventBindingException("Validating");
			}
			if (_eventsManager.AllowEventsHookup)
			{
				ULS.SendTraceTag(1831893608u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Adding Validating event handler.");
				if (val == null)
				{
					val = (XmlValidatingEventHandler)delegate(object sender, XmlValidatingEventArgs e)
					{
						Document mainDocument = ((XmlFormHost)(object)Document.XmlForm).MainDocument;
						if (Solution.SecurityManager.SolutionSecurityLevel == SecurityLevel.Domain)
						{
							Solution.SecurityManager.DomainPermissions.PermitOnly();
							mainDocument.Reliability.InvokeBusinessLogic(delegate
							{
								value.Invoke(sender, e);
							});
							CodeAccessPermission.RevertPermitOnly();
						}
						else
						{
							mainDocument.Reliability.InvokeBusinessLogic(delegate
							{
								value.Invoke(sender, e);
							});
						}
					};
				}
				XmlValidatingEventHandler val2 = val;
				_validatingDelegates.Add(value, (Delegate)(object)val2);
				_validating = (XmlValidatingEventHandler)Delegate.Combine((Delegate)(object)_validating, (Delegate)(object)val2);
				return;
			}
			throw OMExceptionManager.CreateEventBindingException("Validating");
		}
		remove
		{
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Expected O, but got Unknown
			ULS.SendTraceTag(1831893609u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Removing Validating event handler.");
			if (_eventsManager.AllowEventsHookup)
			{
				object obj = _validatingDelegates[value];
				XmlValidatingEventHandler val = (XmlValidatingEventHandler)((obj is XmlValidatingEventHandler) ? obj : null);
				if (val != null)
				{
					_validating = (XmlValidatingEventHandler)Delegate.Remove((Delegate)(object)_validating, (Delegate)(object)val);
					_validatingDelegates.Remove(value);
				}
				return;
			}
			throw OMExceptionManager.CreateEventBindingException("Validating");
		}
	}

	public override event XmlChangedEventHandler Changed
	{
		add
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Expected O, but got Unknown
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected O, but got Unknown
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Expected O, but got Unknown
			XmlChangedEventHandler val = null;
			XmlChangedEventHandler val2 = null;
			if (_eventsManager.AllowEventsHookup)
			{
				ULS.SendTraceTag(1831893610u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Adding Changed event handler.");
				XmlChangedEventHandler val3;
				if (Solution.SecurityManager.SolutionSecurityLevel == SecurityLevel.Domain)
				{
					if (val == null)
					{
						val = (XmlChangedEventHandler)delegate(object sender, XmlEventArgs e)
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
						val2 = (XmlChangedEventHandler)delegate(object sender, XmlEventArgs e)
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
				_changedDelegates.Add(value, (Delegate)(object)val3);
				_changed = (XmlChangedEventHandler)Delegate.Combine((Delegate)(object)_changed, (Delegate)(object)val3);
				return;
			}
			throw OMExceptionManager.CreateEventBindingException("Changed");
		}
		remove
		{
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Expected O, but got Unknown
			ULS.SendTraceTag(1831893611u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Removing Changed event handler.");
			if (_eventsManager.AllowEventsHookup)
			{
				object obj = _changedDelegates[value];
				XmlChangedEventHandler val = (XmlChangedEventHandler)((obj is XmlChangedEventHandler) ? obj : null);
				if (val != null)
				{
					_changed = (XmlChangedEventHandler)Delegate.Remove((Delegate)(object)_changed, (Delegate)(object)val);
					_changedDelegates.Remove(value);
				}
				return;
			}
			throw OMExceptionManager.CreateEventBindingException("Changed");
		}
	}

	internal XmlEventExternal(EventManagerHost eventsManager, Solution solution, bool isAuxDom)
	{
		_eventsManager = eventsManager;
		_solution = new WeakReference(solution);
		_isAuxDom = isAuxDom;
	}

	internal override void FireChangingEvent(XPathNavigator sender, XmlEventArgsHost args)
	{
		throw new NotImplementedException();
	}

	internal override void FireValidatingEvent(XPathNavigator sender, XmlValidatingEventArgsHost args, UserMessages userMessages)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		ULS.SendTraceTag(1831893616u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Firing validating event to Listeners.");
		if (_validating != null)
		{
			Delegate[] invocationList = ((Delegate)(object)_validating).GetInvocationList();
			for (int i = 0; i < invocationList.Length; i++)
			{
				XmlValidatingEventHandler validatingHandler = (XmlValidatingEventHandler)invocationList[i];
				OMCall d = delegate
				{
					validatingHandler.Invoke((object)XPathNavigatorHost.Wrap(sender.Clone(), Solution), (XmlValidatingEventArgs)(object)args.Clone());
				};
				OMExceptionManager.CallFormCodeWithExceptionHandling(userMessages, d);
			}
		}
		ULS.SendTraceTag(1831893617u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Fired validating event to Listeners.");
	}

	internal override void FireChangedEvent(XPathNavigator sender, XmlEventArgsHost args, Document document)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		ULS.SendTraceTag(1831893621u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Firing changed event to Listeners.");
		if (_changed != null)
		{
			using (new Document.RemoveDocumentModeWrapper(document, DocumentMode.HostRestricted))
			{
				Delegate[] invocationList = ((Delegate)(object)_changed).GetInvocationList();
				for (int i = 0; i < invocationList.Length; i++)
				{
					XmlChangedEventHandler changedHandler = (XmlChangedEventHandler)invocationList[i];
					UserMessages userMessages = document.UserMessages;
					OMCall d = delegate
					{
						changedHandler.Invoke((object)XPathNavigatorHost.Wrap(sender.Clone(), Solution), (XmlEventArgs)(object)args.Clone());
					};
					OMExceptionManager.CallFormCodeWithExceptionHandling(userMessages, d);
				}
			}
		}
		ULS.SendTraceTag(1831893622u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Fired changed event to Listeners.");
	}

	internal bool HasValidatingListeners()
	{
		if (_validating != null)
		{
			return _validatingDelegates.Count > 0;
		}
		return false;
	}

	internal Delegate[] GetChangedEventSubscribers()
	{
		if (_changed != null)
		{
			return ((Delegate)(object)_changed).GetInvocationList();
		}
		return null;
	}
}
