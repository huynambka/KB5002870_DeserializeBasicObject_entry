using System;
using System.Collections;
using System.Reflection;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001192 RID: 4498
	[Obsolete("Use V3 style events")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPListEvent : IDisposable
	{
		// Token: 0x0600B521 RID: 46369 RVA: 0x0048D6AD File Offset: 0x0048B8AD
		internal SPListEvent(ListEventParams p)
		{
			this.m_params = p;
			this.m_htPropsBefore = null;
			this.m_htPropsAfter = null;
			this.m_spsite = null;
		}

		// Token: 0x1700369C RID: 13980
		// (get) Token: 0x0600B522 RID: 46370 RVA: 0x0048D6D1 File Offset: 0x0048B8D1
		public SPListEventType Type
		{
			get
			{
				return (SPListEventType)this.m_params.eventType;
			}
		}

		// Token: 0x1700369D RID: 13981
		// (get) Token: 0x0600B523 RID: 46371 RVA: 0x0048D6DE File Offset: 0x0048B8DE
		public Guid ListID
		{
			get
			{
				return this.m_params.guidList;
			}
		}

		// Token: 0x1700369E RID: 13982
		// (get) Token: 0x0600B524 RID: 46372 RVA: 0x0048D6EB File Offset: 0x0048B8EB
		public string Title
		{
			get
			{
				if (this.m_params.bstrListTitle == null)
				{
					return string.Empty;
				}
				return this.m_params.bstrListTitle;
			}
		}

		// Token: 0x1700369F RID: 13983
		// (get) Token: 0x0600B525 RID: 46373 RVA: 0x0048D70B File Offset: 0x0048B90B
		public string UserDisplayName
		{
			get
			{
				if (this.m_params.bstrUserDisplayName == null)
				{
					return string.Empty;
				}
				return this.m_params.bstrUserDisplayName;
			}
		}

		// Token: 0x170036A0 RID: 13984
		// (get) Token: 0x0600B526 RID: 46374 RVA: 0x0048D72B File Offset: 0x0048B92B
		public string UserLoginName
		{
			get
			{
				if (this.m_params.bstrUserLoginName == null)
				{
					return string.Empty;
				}
				return this.m_params.bstrUserLoginName;
			}
		}

		// Token: 0x170036A1 RID: 13985
		// (get) Token: 0x0600B527 RID: 46375 RVA: 0x0048D74B File Offset: 0x0048B94B
		public int UserID
		{
			get
			{
				return this.m_params.iUserId;
			}
		}

		// Token: 0x170036A2 RID: 13986
		// (get) Token: 0x0600B528 RID: 46376 RVA: 0x0048D758 File Offset: 0x0048B958
		public string WebUrl
		{
			get
			{
				if (this.m_params.bstrWebUrl == null)
				{
					return string.Empty;
				}
				return this.m_params.bstrWebUrl;
			}
		}

		// Token: 0x170036A3 RID: 13987
		// (get) Token: 0x0600B529 RID: 46377 RVA: 0x0048D778 File Offset: 0x0048B978
		public string UrlBefore
		{
			get
			{
				if (this.m_params.bstrUrlPre == null)
				{
					return string.Empty;
				}
				return this.m_params.bstrUrlPre;
			}
		}

		// Token: 0x170036A4 RID: 13988
		// (get) Token: 0x0600B52A RID: 46378 RVA: 0x0048D798 File Offset: 0x0048B998
		public string UrlAfter
		{
			get
			{
				if (this.m_params.bstrUrlPost == null)
				{
					return string.Empty;
				}
				return this.m_params.bstrUrlPost;
			}
		}

		// Token: 0x170036A5 RID: 13989
		// (get) Token: 0x0600B52B RID: 46379 RVA: 0x0048D7B8 File Offset: 0x0048B9B8
		internal string SinkAssembly
		{
			get
			{
				if (this.m_params.bstrSinkAssembly == null)
				{
					return string.Empty;
				}
				return this.m_params.bstrSinkAssembly;
			}
		}

		// Token: 0x170036A6 RID: 13990
		// (get) Token: 0x0600B52C RID: 46380 RVA: 0x0048D7D8 File Offset: 0x0048B9D8
		internal string SinkClass
		{
			get
			{
				if (this.m_params.bstrSinkClass == null)
				{
					return string.Empty;
				}
				return this.m_params.bstrSinkClass;
			}
		}

		// Token: 0x170036A7 RID: 13991
		// (get) Token: 0x0600B52D RID: 46381 RVA: 0x0048D7F8 File Offset: 0x0048B9F8
		public string SinkData
		{
			get
			{
				if (this.m_params.bstrSinkData == null)
				{
					return string.Empty;
				}
				return this.m_params.bstrSinkData;
			}
		}

		// Token: 0x170036A8 RID: 13992
		// (get) Token: 0x0600B52E RID: 46382 RVA: 0x0048D818 File Offset: 0x0048BA18
		public Hashtable PropertiesBefore
		{
			get
			{
				if (this.m_htPropsBefore == null)
				{
					this.m_htPropsBefore = SPUtility.HashtableFromArray(this.m_params.varPropertiesPre);
				}
				return this.m_htPropsBefore;
			}
		}

		// Token: 0x170036A9 RID: 13993
		// (get) Token: 0x0600B52F RID: 46383 RVA: 0x0048D83E File Offset: 0x0048BA3E
		public Hashtable PropertiesAfter
		{
			get
			{
				if (this.m_htPropsAfter == null)
				{
					this.m_htPropsAfter = SPUtility.HashtableFromArray(this.m_params.varPropertiesPost);
				}
				return this.m_htPropsAfter;
			}
		}

		// Token: 0x170036AA RID: 13994
		// (get) Token: 0x0600B530 RID: 46384 RVA: 0x0048D864 File Offset: 0x0048BA64
		public SPSite Site
		{
			get
			{
				if (this.m_spsite == null)
				{
					this.m_spsite = new SPSite(this.WebUrl);
				}
				return this.m_spsite;
			}
		}

		// Token: 0x0600B531 RID: 46385 RVA: 0x0048D888 File Offset: 0x0048BA88
		public static IListEventSink LoadHandler(string strAssembly, string strClass, string strUrl, string strTitle, out string strFailureMessage)
		{
			IListEventSink listEventSink = null;
			string text = "ListEventFailLoadAssembly";
			strFailureMessage = null;
			try
			{
				Assembly assembly = Assembly.Load(strAssembly);
				text = "ListEventGetTypeFailed";
				Type type = assembly.GetType(strClass, true, false);
				text = "ListEventFailCreateInstance";
				object obj = Activator.CreateInstance(type);
				text = "ListEventFailIListEventSink";
				listEventSink = (IListEventSink)obj;
			}
			catch (Exception ex)
			{
				strFailureMessage = SPResource.GetString(text, new object[] { strAssembly, strClass, strUrl, strTitle }) + " " + ex.Message;
			}
			return listEventSink;
		}

		// Token: 0x0600B532 RID: 46386 RVA: 0x0048D92C File Offset: 0x0048BB2C
		internal static void HandleEvent(object oHandler)
		{
			if (oHandler is ListEventParams)
			{
				WindowsIdentity windowsIdentity = null;
				bool flag = false;
				IListEventSink listEventSink = null;
				string text = null;
				string text2 = null;
				SPListEvent splistEvent = new SPListEvent((ListEventParams)oHandler);
				string sinkAssembly = splistEvent.SinkAssembly;
				string sinkClass = splistEvent.SinkClass;
				string title = splistEvent.Title;
				string text3 = ((string.Empty == splistEvent.UrlAfter) ? splistEvent.UrlBefore : splistEvent.UrlAfter);
				try
				{
					SPListEvent.DebugWriteLine("Handling event for " + splistEvent.UrlAfter + ", user " + splistEvent.UserDisplayName);
					listEventSink = SPListEvent.LoadHandler(sinkAssembly, sinkClass, text3, title, out text);
					if (listEventSink != null)
					{
						flag = SPListEvent.EventsEnabledThisThread;
						SPListEvent.EventsEnabledThisThread = false;
						windowsIdentity = WindowsIdentity.GetCurrent();
						UnsafeNativeMethods.RevertToSelf();
						listEventSink.OnEvent(splistEvent);
					}
				}
				catch (Exception ex)
				{
					text2 = ex.Message;
				}
				if (flag)
				{
					SPListEvent.EventsEnabledThisThread = true;
				}
				if (windowsIdentity != null)
				{
					windowsIdentity.Impersonate();
				}
				if (text2 != null)
				{
					text = SPResource.GetString("ListEventFailed", new object[] { sinkAssembly, sinkClass, text3, title }) + " " + text2;
				}
				if (listEventSink != null && listEventSink is IDisposable)
				{
					try
					{
						((IDisposable)listEventSink).Dispose();
					}
					catch
					{
						SPListEvent.DebugWriteLine("Sink's IDisposable::Dispose() threw an exception;");
					}
				}
				if (text != null)
				{
					ULSEvent.eventWSSEventManagerError.Send(text);
				}
				try
				{
					splistEvent.Dispose();
					SPRequestManager.ForceDisposal();
				}
				catch
				{
					SPListEvent.DebugWriteLine("Dispose of data for SPListEvent threw an exception;");
				}
			}
		}

		// Token: 0x170036AB RID: 13995
		// (get) Token: 0x0600B533 RID: 46387 RVA: 0x0048DAC0 File Offset: 0x0048BCC0
		// (set) Token: 0x0600B534 RID: 46388 RVA: 0x0048DAE8 File Offset: 0x0048BCE8
		internal static bool EventsEnabledThisThread
		{
			get
			{
				object obj = SPThreadContext.Items["EVENTS_ENABLED_THIS_THREAD"];
				return obj == null || (bool)obj;
			}
			set
			{
				SPThreadContext.Items["EVENTS_ENABLED_THIS_THREAD"] = value;
			}
		}

		// Token: 0x0600B535 RID: 46389 RVA: 0x0048DAFF File Offset: 0x0048BCFF
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Dispose()
		{
			if (this.m_spsite != null)
			{
				this.m_spsite.Dispose();
				this.m_spsite = null;
			}
		}

		// Token: 0x0600B536 RID: 46390 RVA: 0x0048DB1C File Offset: 0x0048BD1C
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

		// Token: 0x0400676E RID: 26478
		private ListEventParams m_params;

		// Token: 0x0400676F RID: 26479
		private Hashtable m_htPropsBefore;

		// Token: 0x04006770 RID: 26480
		private Hashtable m_htPropsAfter;

		// Token: 0x04006771 RID: 26481
		private SPSite m_spsite;
	}
}
