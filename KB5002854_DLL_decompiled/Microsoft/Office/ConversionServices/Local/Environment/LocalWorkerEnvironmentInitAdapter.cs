using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Web.Hosting;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.ConversionServices.Local.Environment;

internal sealed class LocalWorkerEnvironmentInitAdapter : IEnvironmentInitAdapter, IServiceKnownTypes
{
	internal LocalWorkerEnvironmentInitAdapter()
	{
	}

	void IEnvironmentInitAdapter.CheckTimeBomb()
	{
		Log.ShipAssertTag(1832021095u, Log.Category.Generic, false, "Unimplemented method called");
		throw new NotImplementedException();
	}

	void IEnvironmentInitAdapter.Init()
	{
		AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
		AppDomain.CurrentDomain.DomainUnload += CurrentDomain_DomainUnload;
	}

	IEnumerable<Type> IServiceKnownTypes.GetKnownTypes()
	{
		return EnvironmentInitAdapter.GetKnownTypes();
	}

	private void CurrentDomain_DomainUnload(object sender, EventArgs e)
	{
		Process currentProcess = Process.GetCurrentProcess();
		Log.TraceTag(1832021096u, Log.Category.SaveDocument, Log.Level.Info, "{0}: App domain shutting down: reason = {1}", currentProcess.ToModulePidTraceString(), HostingEnvironment.ShutdownReason.ToString());
	}

	private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
	{
		Process currentProcess = Process.GetCurrentProcess();
		Log.TraceTag(1832021097u, Log.Category.SaveDocument, Log.Level.Error, "{0}: Unhandled exception: {1}", currentProcess.ToModulePidTraceString(), e.ExceptionObject.ToString());
		Log.SendExceptionTag(1832021098u, Log.Category.Generic, e.ExceptionObject as Exception);
		System.Environment.FailFast(null);
	}
}
