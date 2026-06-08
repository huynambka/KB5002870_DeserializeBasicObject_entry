using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Principal;
using Microsoft.AnalysisServices.SPClient.Interfaces;

namespace Microsoft.AnalysisServices.AdomdClient.Internal.SPClient.Interfaces;

internal static class ASSPClientProxyFactory
{
	private sealed class InvalidASSPClientProxy : IASSPClientProxy
	{
		public bool IsWorkbookInFarm(string in_bstrWorkbookPath)
		{
			return false;
		}

		public bool IsFarmRunning()
		{
			return false;
		}

		public ILinkFile GetLinkFile(string in_bstrLinkFilePath)
		{
			throw new InvalidOperationException();
		}

		public IWorkbookSession OpenWorkbookModel(string in_bstrWorkbookPath)
		{
			throw new InvalidOperationException();
		}

		public IWorkbookSession OpenWorkbookModel(string in_bstrWorkbookPath, SessionLifetimePolicy in_lifetimePolicy)
		{
			throw new InvalidOperationException();
		}

		public IWorkbookSession OpenWorkbookModelForRefresh(string in_bstrWorkbookPath)
		{
			throw new InvalidOperationException();
		}

		public IWorkbookSession OpenWorkbookModelForRefresh(string in_bstrWorkbookPath, SessionLifetimePolicy in_lifetimePolicy)
		{
			throw new InvalidOperationException();
		}

		public IWorkbookSession OpenWorkbookSession(string in_bstrWorkbookPath, string in_bstrSessionId)
		{
			throw new InvalidOperationException();
		}

		public IWorkbookSession OpenWorkbookSession(string in_bstrWorkbookPath, string in_bstrSessionId, SessionLifetimePolicy in_lifetimePolicy)
		{
			throw new InvalidOperationException();
		}

		public bool IsRunningInFarm(int majorVersion)
		{
			return false;
		}

		public WindowsIdentity GetWindowsIdentityFromCurrentPrincipal()
		{
			throw new InvalidOperationException();
		}

		public void Log(TraceLevel tl, string message)
		{
		}

		public void Log1(TraceLevel tl, string message, string param1)
		{
		}

		public void Log2(TraceLevel tl, string message, string param1, string param2)
		{
		}

		public void Log3(TraceLevel tl, string message, string param1, string param2, string param3)
		{
		}

		public void Log4(TraceLevel tl, string message, string param1, string param2, string param3, string param4)
		{
		}

		public void TraceError(string message, params object[] args)
		{
		}

		public void TraceVerbose(string message, params object[] args)
		{
		}

		public void TraceWarning(string message, params object[] args)
		{
		}
	}

	private sealed class StaticASSPClientProxy : IASSPClientProxy
	{
		private IASSPClientProxy staticProxy;

		public StaticASSPClientProxy(IASSPClientProxy staticProxy)
		{
			this.staticProxy = staticProxy;
		}

		public bool IsWorkbookInFarm(string in_bstrWorkbookPath)
		{
			return staticProxy.IsWorkbookInFarm(in_bstrWorkbookPath);
		}

		public bool IsFarmRunning()
		{
			return staticProxy.IsFarmRunning();
		}

		public ILinkFile GetLinkFile(string in_bstrLinkFilePath)
		{
			return new StaticLinkFile(staticProxy.GetLinkFile(in_bstrLinkFilePath));
		}

		public IWorkbookSession OpenWorkbookModel(string in_bstrWorkbookPath)
		{
			return new StaticWorkbookSession(staticProxy.OpenWorkbookModel(in_bstrWorkbookPath));
		}

		public IWorkbookSession OpenWorkbookModel(string in_bstrWorkbookPath, SessionLifetimePolicy in_lifetimePolicy)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			SessionLifetimePolicy val = (SessionLifetimePolicy)in_lifetimePolicy;
			return new StaticWorkbookSession(staticProxy.OpenWorkbookModel(in_bstrWorkbookPath, val));
		}

		public IWorkbookSession OpenWorkbookModelForRefresh(string in_bstrWorkbookPath)
		{
			return new StaticWorkbookSession(staticProxy.OpenWorkbookModelForRefresh(in_bstrWorkbookPath));
		}

		public IWorkbookSession OpenWorkbookModelForRefresh(string in_bstrWorkbookPath, SessionLifetimePolicy in_lifetimePolicy)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			SessionLifetimePolicy val = (SessionLifetimePolicy)in_lifetimePolicy;
			return new StaticWorkbookSession(staticProxy.OpenWorkbookModelForRefresh(in_bstrWorkbookPath, val));
		}

		public IWorkbookSession OpenWorkbookSession(string in_bstrWorkbookPath, string in_bstrSessionId)
		{
			return new StaticWorkbookSession(staticProxy.OpenWorkbookSession(in_bstrWorkbookPath, in_bstrSessionId));
		}

		public IWorkbookSession OpenWorkbookSession(string in_bstrWorkbookPath, string in_bstrSessionId, SessionLifetimePolicy in_lifetimePolicy)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			SessionLifetimePolicy val = (SessionLifetimePolicy)in_lifetimePolicy;
			return new StaticWorkbookSession(staticProxy.OpenWorkbookSession(in_bstrWorkbookPath, in_bstrSessionId, val));
		}

		public bool IsRunningInFarm(int majorVersion)
		{
			return staticProxy.IsRunningInFarm(majorVersion);
		}

		public WindowsIdentity GetWindowsIdentityFromCurrentPrincipal()
		{
			return staticProxy.GetWindowsIdentityFromCurrentPrincipal();
		}

		public void TraceError(string message, params object[] args)
		{
			staticProxy.TraceError(message, args);
		}

		public void TraceVerbose(string message, params object[] args)
		{
			staticProxy.TraceVerbose(message, args);
		}

		public void TraceWarning(string message, params object[] args)
		{
			staticProxy.TraceWarning(message, args);
		}

		public void Log(TraceLevel tl, string message)
		{
			staticProxy.Log(tl, message);
		}

		public void Log1(TraceLevel tl, string message, string param1)
		{
			staticProxy.Log1(tl, message, param1);
		}

		public void Log2(TraceLevel tl, string message, string param1, string param2)
		{
			staticProxy.Log2(tl, message, param1, param2);
		}

		public void Log3(TraceLevel tl, string message, string param1, string param2, string param3)
		{
			staticProxy.Log3(tl, message, param1, param2, param3);
		}

		public void Log4(TraceLevel tl, string message, string param1, string param2, string param3, string param4)
		{
			staticProxy.Log4(tl, message, param1, param2, param3, param4);
		}
	}

	private sealed class StaticLinkFile : ILinkFile
	{
		private ILinkFile staticLinkFile;

		public string Database => staticLinkFile.Database;

		public string Description => staticLinkFile.Description;

		public bool IsDelegationAllowed => staticLinkFile.IsDelegationAllowed;

		public bool IsInFarm => staticLinkFile.IsInFarm;

		public bool IsFileMalformed => staticLinkFile.IsFileMalformed;

		public string Server => staticLinkFile.Server;

		public StaticLinkFile(ILinkFile staticLinkFile)
		{
			this.staticLinkFile = staticLinkFile;
		}
	}

	private sealed class StaticWorkbookSession : IWorkbookSession, IDisposable
	{
		private IWorkbookSession staticWorkbookSession;

		public ConnectionStyle ConnectionStyle => (ConnectionStyle)staticWorkbookSession.ConnectionStyle;

		public string Database => staticWorkbookSession.Database;

		public string Server => staticWorkbookSession.Server;

		public string SessionId => staticWorkbookSession.SessionId;

		public string UserName => staticWorkbookSession.UserName;

		public WorkbookFileFormat WorkbookFormatVersion => (WorkbookFileFormat)staticWorkbookSession.WorkbookFormatVersion;

		public string WorkbookPath => staticWorkbookSession.WorkbookPath;

		public StaticWorkbookSession(IWorkbookSession staticWorkbookSession)
		{
			this.staticWorkbookSession = staticWorkbookSession;
		}

		public void BeginActivity()
		{
			staticWorkbookSession.BeginActivity();
		}

		public IStream CreateNativeStream()
		{
			return staticWorkbookSession.CreateNativeStream();
		}

		public void EndActivity()
		{
			staticWorkbookSession.EndActivity();
		}

		public void EndSession()
		{
			staticWorkbookSession.EndSession();
		}

		public void EnsureValidSession()
		{
			staticWorkbookSession.EnsureValidSession();
		}

		public void Refresh(string in_bstrTargetApplicationId, string in_bstrConnectionName)
		{
			staticWorkbookSession.Refresh(in_bstrTargetApplicationId, in_bstrConnectionName);
		}

		public void RefreshEmbeddedModel()
		{
			staticWorkbookSession.RefreshEmbeddedModel();
		}

		public string[] GetWorkbookConnections()
		{
			return staticWorkbookSession.GetWorkbookConnections();
		}

		public Stream CreateManagedStream()
		{
			return staticWorkbookSession.CreateManagedStream();
		}

		public void Save()
		{
			staticWorkbookSession.Save();
		}

		public void Dispose()
		{
			((IDisposable)staticWorkbookSession).Dispose();
		}

		public void TraceError(string message, params object[] args)
		{
			staticWorkbookSession.TraceError(message, args);
		}

		public void TraceVerbose(string message, params object[] args)
		{
			staticWorkbookSession.TraceVerbose(message, args);
		}

		public void TraceWarning(string message, params object[] args)
		{
			staticWorkbookSession.TraceWarning(message, args);
		}

		public void Log(TraceLevel tl, string message)
		{
			staticWorkbookSession.Log(tl, message);
		}

		public void Log1(TraceLevel tl, string message, string param1)
		{
			staticWorkbookSession.Log1(tl, message, param1);
		}

		public void Log2(TraceLevel tl, string message, string param1, string param2)
		{
			staticWorkbookSession.Log2(tl, message, param1, param2);
		}

		public void Log3(TraceLevel tl, string message, string param1, string param2, string param3)
		{
			staticWorkbookSession.Log3(tl, message, param1, param2, param3);
		}

		public void Log4(TraceLevel tl, string message, string param1, string param2, string param3, string param4)
		{
			staticWorkbookSession.Log4(tl, message, param1, param2, param3, param4);
		}

		public void ReportQueryExecution(int elapsedTime, string in_bstrQuery)
		{
			staticWorkbookSession.ReportQueryExecution(elapsedTime, in_bstrQuery);
		}
	}

	private const string ConcreteProxyTypeName13 = "Microsoft.AnalysisServices.SPClient.ASSPClientProxy, Microsoft.AnalysisServices.SPClient, PublicKeyToken=89845dcd8080cc91, Culture=neutral, Version=13.0.0.0";

	private const string ConcreteProxyTypeName16 = "Microsoft.AnalysisServices.SPClient16.ASSPClient16Proxy, Microsoft.AnalysisServices.SPClient16, PublicKeyToken=89845dcd8080cc91, Culture=neutral, Version=13.0.0.0";

	public static IASSPClientProxy CreateProxy()
	{
		try
		{
			IASSPClientProxy staticProxy = ASSPClientProxyFactory.CreateProxy();
			return new StaticASSPClientProxy(staticProxy);
		}
		catch
		{
			return new InvalidASSPClientProxy();
		}
	}
}
