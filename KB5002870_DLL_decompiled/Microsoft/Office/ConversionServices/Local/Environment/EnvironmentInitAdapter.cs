using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Web.Hosting;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.Web.Common.EnvironmentAdapters;
using Microsoft.Office.Web.Conversion.Framework;
using Microsoft.Office.Web.Conversion.ViewerInterface;

namespace Microsoft.Office.ConversionServices.Local.Environment;

internal sealed class EnvironmentInitAdapter : IEnvironmentInitAdapter, IServiceKnownTypes
{
	internal EnvironmentInitAdapter()
	{
	}

	void IEnvironmentInitAdapter.CheckTimeBomb()
	{
		Log.ShipAssertTag(1832021049u, Log.Category.Generic, false, "Unimplemented method called");
		throw new NotImplementedException();
	}

	void IEnvironmentInitAdapter.Init()
	{
		AppDomain.CurrentDomain.DomainUnload += CurrentDomain_DomainUnload;
	}

	internal static List<Type> GetKnownTypes()
	{
		List<Type> list = new List<Type>(3);
		list.Add(typeof(Ucid));
		list.Add(typeof(LocalConversionItem));
		list.Add(typeof(LocalWorkerRequest));
		list.Add(typeof(ConversionResponse));
		list.Add(typeof(ServerResult));
		list.Add(typeof(ServerResultCode));
		return list;
	}

	IEnumerable<Type> IServiceKnownTypes.GetKnownTypes()
	{
		return GetKnownTypes();
	}

	private void CurrentDomain_DomainUnload(object sender, EventArgs e)
	{
		ConversionServiceApplicationHost.DisposeCurrent();
		Process currentProcess = Process.GetCurrentProcess();
		Log.TraceTag(1832021089u, Log.Category.Generic, Log.Level.Info, "{0}: App domain shutting down: reason = {1}", currentProcess.ToModulePidTraceString(), HostingEnvironment.ShutdownReason.ToString());
	}
}
