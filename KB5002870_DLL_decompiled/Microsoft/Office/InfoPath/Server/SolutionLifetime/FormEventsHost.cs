using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class FormEventsHost : FormEvents, ISolutionComponent, IBinarySerializable
{
	[Flags]
	internal enum EventListenerType : byte
	{
		None = 0,
		Loading = 1,
		Submit = 2,
		ViewSwitched = 4,
		VersionUpgrade = 8
	}

	private const string XsfErrorMessage = "/xsf:xDocumentClass/xsf:submit/xsf:errorMessage";

	private const string LoadingEventName = "Loading";

	private const string SubmitEventName = "Submit";

	private const string ViewSwitchedEventName = "ViewSwitched";

	private const string VersionUpgradeEventName = "VersionUpgrade";

	private WeakReference _solution;

	private LoadingEventHandler _loading;

	private DelegateWrapperCollection _loadingDelegates = new DelegateWrapperCollection();

	private SubmitEventHandler _submit;

	private DelegateWrapperCollection _submitDelegates = new DelegateWrapperCollection();

	private ViewSwitchedEventHandler _viewSwitched;

	private DelegateWrapperCollection _viewSwitchedDelegates = new DelegateWrapperCollection();

	private VersionUpgradeEventHandler _versionUpgrade;

	private DelegateWrapperCollection _versionUpgradeDelegates = new DelegateWrapperCollection();

	private string _submitErrorMessage;

	private EventListenerType _externalEventListeners;

	private Solution Solution => (Solution)_solution.Target;

	internal bool AllowEventsHookup => Solution.BusinessLogicLoader.AllowEventsHookup;

	public override event LoadingEventHandler Loading
	{
		add
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Expected O, but got Unknown
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Expected O, but got Unknown
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Expected O, but got Unknown
			LoadingEventHandler val = null;
			LoadingEventHandler val2 = null;
			if (AllowEventsHookup)
			{
				ULS.SendTraceTag(1831940144u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Adding Loading event handler.");
				LoadingEventHandler val3;
				if (Solution.SecurityManager.SolutionSecurityLevel == SecurityLevel.Domain)
				{
					if (val == null)
					{
						val = (LoadingEventHandler)delegate(object sender, LoadingEventArgs e)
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
						val2 = (LoadingEventHandler)delegate(object sender, LoadingEventArgs e)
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
				_loadingDelegates.Add(value, (Delegate)(object)val3);
				_externalEventListeners |= EventListenerType.Loading;
				_loading = (LoadingEventHandler)Delegate.Combine((Delegate)(object)_loading, (Delegate)(object)val3);
				return;
			}
			throw OMExceptionManager.CreateEventBindingException("Loading");
		}
		remove
		{
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Expected O, but got Unknown
			if (AllowEventsHookup)
			{
				ULS.SendTraceTag(1831940145u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Removing Loading event handler.");
				object obj = _loadingDelegates[value];
				LoadingEventHandler val = (LoadingEventHandler)((obj is LoadingEventHandler) ? obj : null);
				if (val != null)
				{
					_loading = (LoadingEventHandler)Delegate.Remove((Delegate)(object)_loading, (Delegate)(object)val);
					_loadingDelegates.Remove(value);
				}
				return;
			}
			throw OMExceptionManager.CreateEventBindingException("Loading");
		}
	}

	public override event SubmitEventHandler Submit
	{
		add
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Expected O, but got Unknown
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Expected O, but got Unknown
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Expected O, but got Unknown
			SubmitEventHandler val = null;
			SubmitEventHandler val2 = null;
			if (AllowEventsHookup)
			{
				ULS.SendTraceTag(1831940146u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Adding Submit event handler.");
				SubmitEventHandler val3;
				if (Solution.SecurityManager.SolutionSecurityLevel == SecurityLevel.Domain)
				{
					if (val == null)
					{
						val = (SubmitEventHandler)delegate(object sender, SubmitEventArgs e)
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
						val2 = (SubmitEventHandler)delegate(object sender, SubmitEventArgs e)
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
				_submitDelegates.Add(value, (Delegate)(object)val3);
				_externalEventListeners |= EventListenerType.Submit;
				_submit = (SubmitEventHandler)Delegate.Combine((Delegate)(object)_submit, (Delegate)(object)val3);
				return;
			}
			throw OMExceptionManager.CreateEventBindingException("Submit");
		}
		remove
		{
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Expected O, but got Unknown
			if (AllowEventsHookup)
			{
				ULS.SendTraceTag(1831940147u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Removing Submit event handler.");
				object obj = _submitDelegates[value];
				SubmitEventHandler val = (SubmitEventHandler)((obj is SubmitEventHandler) ? obj : null);
				if (val != null)
				{
					_submit = (SubmitEventHandler)Delegate.Remove((Delegate)(object)_submit, (Delegate)(object)val);
					_submitDelegates.Remove(value);
				}
				return;
			}
			throw OMExceptionManager.CreateEventBindingException("Submit");
		}
	}

	public override event ViewSwitchedEventHandler ViewSwitched
	{
		add
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Expected O, but got Unknown
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Expected O, but got Unknown
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Expected O, but got Unknown
			ViewSwitchedEventHandler val = null;
			ViewSwitchedEventHandler val2 = null;
			if (AllowEventsHookup)
			{
				ULS.SendTraceTag(1831940148u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Adding ViewSwitched event handler.");
				ViewSwitchedEventHandler val3;
				if (Solution.SecurityManager.SolutionSecurityLevel == SecurityLevel.Domain)
				{
					if (val == null)
					{
						val = (ViewSwitchedEventHandler)delegate(object sender, ViewSwitchedEventArgs e)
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
						val2 = (ViewSwitchedEventHandler)delegate(object sender, ViewSwitchedEventArgs e)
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
				_viewSwitchedDelegates.Add(value, (Delegate)(object)val3);
				_externalEventListeners |= EventListenerType.ViewSwitched;
				_viewSwitched = (ViewSwitchedEventHandler)Delegate.Combine((Delegate)(object)_viewSwitched, (Delegate)(object)val3);
				return;
			}
			throw OMExceptionManager.CreateEventBindingException("ViewSwitched");
		}
		remove
		{
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Expected O, but got Unknown
			if (AllowEventsHookup)
			{
				ULS.SendTraceTag(1831940149u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Removing ViewSwitched event handler.");
				object obj = _viewSwitchedDelegates[value];
				ViewSwitchedEventHandler val = (ViewSwitchedEventHandler)((obj is ViewSwitchedEventHandler) ? obj : null);
				if (val != null)
				{
					_viewSwitched = (ViewSwitchedEventHandler)Delegate.Remove((Delegate)(object)_viewSwitched, (Delegate)(object)val);
					_viewSwitchedDelegates.Remove(value);
				}
				return;
			}
			throw OMExceptionManager.CreateEventBindingException("ViewSwitched");
		}
	}

	public override event MergeEventHandler Merge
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

	public override event VersionUpgradeEventHandler VersionUpgrade
	{
		add
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Expected O, but got Unknown
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Expected O, but got Unknown
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Expected O, but got Unknown
			VersionUpgradeEventHandler val = null;
			VersionUpgradeEventHandler val2 = null;
			if (AllowEventsHookup)
			{
				ULS.SendTraceTag(1831940150u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Adding version upgrade event handler.");
				VersionUpgradeEventHandler val3;
				if (Solution.SecurityManager.SolutionSecurityLevel == SecurityLevel.Domain)
				{
					if (val == null)
					{
						val = (VersionUpgradeEventHandler)delegate(object sender, VersionUpgradeEventArgs e)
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
						val2 = (VersionUpgradeEventHandler)delegate(object sender, VersionUpgradeEventArgs e)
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
				_versionUpgradeDelegates.Add(value, (Delegate)(object)val3);
				_externalEventListeners |= EventListenerType.VersionUpgrade;
				_versionUpgrade = (VersionUpgradeEventHandler)Delegate.Combine((Delegate)(object)_versionUpgrade, (Delegate)(object)val3);
				return;
			}
			throw OMExceptionManager.CreateEventBindingException("VersionUpgrade");
		}
		remove
		{
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Expected O, but got Unknown
			if (AllowEventsHookup)
			{
				ULS.SendTraceTag(1831940151u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Removing Submit event handler.");
				object obj = _submitDelegates[value];
				VersionUpgradeEventHandler val = (VersionUpgradeEventHandler)((obj is VersionUpgradeEventHandler) ? obj : null);
				if (val != null)
				{
					_versionUpgrade = (VersionUpgradeEventHandler)Delegate.Remove((Delegate)(object)_versionUpgrade, (Delegate)(object)val);
					_versionUpgradeDelegates.Remove(value);
				}
				return;
			}
			throw OMExceptionManager.CreateEventBindingException("VersionUpgrade");
		}
	}

	public override event ContextChangedEventHandler ContextChanged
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

	public override event SaveEventHandler Save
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

	public override event SignEventHandler Sign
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

	internal FormEventsHost(Solution solution)
	{
		_solution = new WeakReference(solution);
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.WriteStringOrNull(_submitErrorMessage);
		writer.Write((byte)_externalEventListeners);
	}

	public void Deserialize(EnhancedBinaryReader reader)
	{
		_submitErrorMessage = reader.ReadStringOrNull();
		_externalEventListeners = (EventListenerType)reader.ReadByte();
	}

	void ISolutionComponent.Parse(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, ConversionContext context)
	{
		XPathNavigator xPathNavigator = documentClassNode.SelectSingleNode("/xsf:xDocumentClass/xsf:submit/xsf:errorMessage", solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			string value = xPathNavigator.Value;
			if (!string.IsNullOrEmpty(value))
			{
				_submitErrorMessage = value;
			}
		}
	}

	bool ISolutionComponent.ViewIsImmutableForFirstRequest()
	{
		bool result = true;
		if (_loading != null || _loadingDelegates.Count != 0)
		{
			result = false;
		}
		if (_viewSwitched != null || _viewSwitchedDelegates.Count != 0)
		{
			result = false;
		}
		return result;
	}

	internal bool HasEventListener(EventListenerType eventType)
	{
		return (_externalEventListeners & eventType) != 0;
	}

	internal Delegate[] GetLoadingEventSubscribers()
	{
		if (_loading != null)
		{
			return ((Delegate)(object)_loading).GetInvocationList();
		}
		return null;
	}

	internal void FireLoadingEvent(Document document, Dictionary<string, string> inputParameters)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		try
		{
			if (_loading == null)
			{
				return;
			}
			ULS.SendTraceTag(1831940153u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Firing loading event to Listeners.");
			Delegate[] invocationList = ((Delegate)(object)_loading).GetInvocationList();
			using (new Document.RemoveDocumentModeWrapper(document, DocumentMode.HostRestricted))
			{
				using ReadOnlyDictionary<string, string> inputParameters2 = new ReadOnlyDictionary<string, string>(inputParameters, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ReadOnlyInputParametersInvalidOperation));
				LoadingEventArgsHost e = new LoadingEventArgsHost(inputParameters2, new ViewInfoCollectionHost(document));
				Delegate[] array = invocationList;
				for (int i = 0; i < array.Length; i++)
				{
					LoadingEventHandler loadingHandler = (LoadingEventHandler)array[i];
					UserMessages userMessages = document.UserMessages;
					OMCall d = delegate
					{
						loadingHandler.Invoke((object)Document.XmlForm, (LoadingEventArgs)(object)e);
					};
					OMExceptionManager.CallFormCodeWithExceptionHandling(userMessages, d);
					if (((CancelEventArgs)(object)((LoadingEventArgs)e).CancelableArgs).Cancel)
					{
						throw new InfoPathLocalizedException(string.IsNullOrEmpty(((LoadingEventArgs)e).CancelableArgs.Message) ? InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormLoadFailure) : ((LoadingEventArgs)e).CancelableArgs.Message, string.IsNullOrEmpty(((LoadingEventArgs)e).CancelableArgs.MessageDetails) ? InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormLoadFailureDetails) : ((LoadingEventArgs)e).CancelableArgs.MessageDetails);
					}
				}
			}
			ULS.SendTraceTag(1831940194u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Fired loading event to Listeners.");
		}
		finally
		{
			inputParameters.Clear();
		}
	}

	internal void FireVersionUpgrade(Document document, VersionUpgradeEventArgs args)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		if (_versionUpgrade == null)
		{
			return;
		}
		ULS.SendTraceTag(1831940195u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Firing Version Upgrade event to Listeners.");
		Delegate[] invocationList = ((Delegate)(object)_versionUpgrade).GetInvocationList();
		using (new Document.RemoveDocumentModeWrapper(document, DocumentMode.HostRestricted))
		{
			using (new Document.AddDocumentModeWrapper(document, DocumentMode.VersionUpgrade))
			{
				Delegate[] array = invocationList;
				for (int i = 0; i < array.Length; i++)
				{
					VersionUpgradeEventHandler versionUpgradeHandler = (VersionUpgradeEventHandler)array[i];
					UserMessages userMessages = document.UserMessages;
					OMCall d = delegate
					{
						versionUpgradeHandler.Invoke((object)Document.XmlForm, args);
					};
					OMExceptionManager.CallFormCodeWithExceptionHandling(userMessages, d);
					if (((CancelEventArgs)(object)args.CancelableArgs).Cancel)
					{
						throw new InfoPathLocalizedException(args.CancelableArgs.Message);
					}
				}
			}
		}
		ULS.SendTraceTag(1831940196u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Fired Version Upgrade event to Listeners.");
	}

	internal void FireSubmitEvent(Document document)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		if (_submit == null)
		{
			return;
		}
		ULS.SendTraceTag(1831940197u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Firing Submit event to Listeners.");
		Delegate[] invocationList = ((Delegate)(object)_submit).GetInvocationList();
		SubmitEventArgsHost e = new SubmitEventArgsHost();
		using (new Document.RemoveDocumentModeWrapper(document, DocumentMode.HostRestricted))
		{
			Delegate[] array = invocationList;
			int num = 0;
			if (num < array.Length)
			{
				SubmitEventHandler submitHandler = (SubmitEventHandler)array[num];
				UserMessages userMessages = document.UserMessages;
				OMCall d = delegate
				{
					submitHandler.Invoke((object)Document.XmlForm, (SubmitEventArgs)(object)e);
				};
				OMExceptionManager.CallFormCodeWithExceptionHandling(userMessages, d);
				if (((CancelEventArgs)(object)((SubmitEventArgs)e).CancelableArgs).Cancel && document.Solution.DataAdapters.ShowFailureDialogAfterSubmit)
				{
					string text = ((SubmitEventArgs)e).CancelableArgs.Message;
					string text2 = ((SubmitEventArgs)e).CancelableArgs.MessageDetails;
					if (string.IsNullOrEmpty(text))
					{
						text = (string.IsNullOrEmpty(_submitErrorMessage) ? InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormSubmitFailure) : _submitErrorMessage);
					}
					if (string.IsNullOrEmpty(text2))
					{
						text2 = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormSubmitFailureDetails);
					}
					throw new InfoPathLocalizedException(text, text2, null, saveSession: true);
				}
			}
		}
		ULS.SendTraceTag(1831940198u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Fired Submit event to Listeners.");
	}

	internal void FireViewSwitchedEvent(Document document, ViewSwitchedEventArgs args)
	{
		if (_viewSwitched == null)
		{
			return;
		}
		ULS.SendTraceTag(1831940201u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Firing ViewSwitched event to Listeners.");
		using (new Document.RemoveDocumentModeWrapper(document, DocumentMode.HostRestricted))
		{
			OMExceptionManager.CallFormCodeWithExceptionHandling(document.UserMessages, delegate
			{
				_viewSwitched.Invoke((object)Document.XmlForm, args);
			});
		}
		ULS.SendTraceTag(1831940203u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Fired ViewSwitched event to Listeners.");
	}
}
