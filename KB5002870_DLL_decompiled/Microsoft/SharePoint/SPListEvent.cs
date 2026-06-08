using System;
using System.Collections;
using System.Reflection;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[Obsolete("Use V3 style events")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPListEvent : IDisposable
{
	private ListEventParams m_params;

	private Hashtable m_htPropsBefore;

	private Hashtable m_htPropsAfter;

	private SPSite m_spsite;

	public SPListEventType Type => (SPListEventType)m_params.eventType;

	public Guid ListID => m_params.guidList;

	public string Title
	{
		get
		{
			if (m_params.bstrListTitle == null)
			{
				return string.Empty;
			}
			return m_params.bstrListTitle;
		}
	}

	public string UserDisplayName
	{
		get
		{
			if (m_params.bstrUserDisplayName == null)
			{
				return string.Empty;
			}
			return m_params.bstrUserDisplayName;
		}
	}

	public string UserLoginName
	{
		get
		{
			if (m_params.bstrUserLoginName == null)
			{
				return string.Empty;
			}
			return m_params.bstrUserLoginName;
		}
	}

	public int UserID => m_params.iUserId;

	public string WebUrl
	{
		get
		{
			if (m_params.bstrWebUrl == null)
			{
				return string.Empty;
			}
			return m_params.bstrWebUrl;
		}
	}

	public string UrlBefore
	{
		get
		{
			if (m_params.bstrUrlPre == null)
			{
				return string.Empty;
			}
			return m_params.bstrUrlPre;
		}
	}

	public string UrlAfter
	{
		get
		{
			if (m_params.bstrUrlPost == null)
			{
				return string.Empty;
			}
			return m_params.bstrUrlPost;
		}
	}

	internal string SinkAssembly
	{
		get
		{
			if (m_params.bstrSinkAssembly == null)
			{
				return string.Empty;
			}
			return m_params.bstrSinkAssembly;
		}
	}

	internal string SinkClass
	{
		get
		{
			if (m_params.bstrSinkClass == null)
			{
				return string.Empty;
			}
			return m_params.bstrSinkClass;
		}
	}

	public string SinkData
	{
		get
		{
			if (m_params.bstrSinkData == null)
			{
				return string.Empty;
			}
			return m_params.bstrSinkData;
		}
	}

	public Hashtable PropertiesBefore
	{
		get
		{
			if (m_htPropsBefore == null)
			{
				m_htPropsBefore = SPUtility.HashtableFromArray(m_params.varPropertiesPre);
			}
			return m_htPropsBefore;
		}
	}

	public Hashtable PropertiesAfter
	{
		get
		{
			if (m_htPropsAfter == null)
			{
				m_htPropsAfter = SPUtility.HashtableFromArray(m_params.varPropertiesPost);
			}
			return m_htPropsAfter;
		}
	}

	public SPSite Site
	{
		get
		{
			if (m_spsite == null)
			{
				m_spsite = new SPSite(WebUrl);
			}
			return m_spsite;
		}
	}

	internal static bool EventsEnabledThisThread
	{
		get
		{
			object obj = SPThreadContext.Items["EVENTS_ENABLED_THIS_THREAD"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return true;
		}
		set
		{
			SPThreadContext.Items["EVENTS_ENABLED_THIS_THREAD"] = value;
		}
	}

	internal SPListEvent(ListEventParams p)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		m_params = p;
		m_htPropsBefore = null;
		m_htPropsAfter = null;
		m_spsite = null;
	}

	public static IListEventSink LoadHandler(string strAssembly, string strClass, string strUrl, string strTitle, out string strFailureMessage)
	{
		Assembly assembly = null;
		Type type = null;
		IListEventSink result = null;
		string name = "ListEventFailLoadAssembly";
		strFailureMessage = null;
		try
		{
			assembly = Assembly.Load(strAssembly);
			name = "ListEventGetTypeFailed";
			type = assembly.GetType(strClass, throwOnError: true, ignoreCase: false);
			name = "ListEventFailCreateInstance";
			object obj = Activator.CreateInstance(type);
			name = "ListEventFailIListEventSink";
			result = (IListEventSink)obj;
		}
		catch (Exception ex)
		{
			strFailureMessage = SPResource.GetString(name, strAssembly, strClass, strUrl, strTitle) + " " + ex.Message;
		}
		return result;
	}

	internal static void HandleEvent(object oHandler)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (!(oHandler is ListEventParams))
		{
			return;
		}
		WindowsIdentity windowsIdentity = null;
		bool flag = false;
		IListEventSink listEventSink = null;
		string strFailureMessage = null;
		string text = null;
		SPListEvent sPListEvent = new SPListEvent((ListEventParams)oHandler);
		string sinkAssembly = sPListEvent.SinkAssembly;
		string sinkClass = sPListEvent.SinkClass;
		string title = sPListEvent.Title;
		string text2 = ((string.Empty == sPListEvent.UrlAfter) ? sPListEvent.UrlBefore : sPListEvent.UrlAfter);
		try
		{
			DebugWriteLine("Handling event for " + sPListEvent.UrlAfter + ", user " + sPListEvent.UserDisplayName);
			listEventSink = LoadHandler(sinkAssembly, sinkClass, text2, title, out strFailureMessage);
			if (listEventSink != null)
			{
				flag = EventsEnabledThisThread;
				EventsEnabledThisThread = false;
				windowsIdentity = WindowsIdentity.GetCurrent();
				UnsafeNativeMethods.RevertToSelf();
				listEventSink.OnEvent(sPListEvent);
			}
		}
		catch (Exception ex)
		{
			text = ex.Message;
		}
		if (flag)
		{
			EventsEnabledThisThread = true;
		}
		windowsIdentity?.Impersonate();
		if (text != null)
		{
			strFailureMessage = SPResource.GetString("ListEventFailed", sinkAssembly, sinkClass, text2, title) + " " + text;
		}
		if (listEventSink != null && listEventSink is IDisposable)
		{
			try
			{
				((IDisposable)listEventSink).Dispose();
			}
			catch
			{
				DebugWriteLine("Sink's IDisposable::Dispose() threw an exception;");
			}
		}
		if (strFailureMessage != null)
		{
			ULSEvent.eventWSSEventManagerError.Send(strFailureMessage);
		}
		try
		{
			sPListEvent.Dispose();
			SPRequestManager.ForceDisposal();
		}
		catch
		{
			DebugWriteLine("Dispose of data for SPListEvent threw an exception;");
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
		if (m_spsite != null)
		{
			m_spsite.Dispose();
			m_spsite = null;
		}
	}

	private static void DebugWriteLine(string message)
	{
		try
		{
			using (SecurityContext.RevertToSelf())
			{
			}
		}
		catch (Exception)
		{
			throw;
		}
	}
}
