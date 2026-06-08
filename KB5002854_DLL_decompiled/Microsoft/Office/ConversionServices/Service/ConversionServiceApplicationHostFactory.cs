using System;
using System.ServiceModel;
using System.ServiceModel.Activation;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.ConversionServices.Service;

internal sealed class ConversionServiceApplicationHostFactory : ServiceHostFactory, IFormattable
{
	public override ServiceHostBase CreateServiceHost(string constructorString, Uri[] baseAddresses)
	{
		Log.TraceTag(1832023345u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Creating service host", this);
		ConversionServiceApplicationHost conversionServiceApplicationHost = new ConversionServiceApplicationHost(baseAddresses);
		Log.TraceTag(1832023346u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Service host created", this);
		Log.TraceTag(1832023347u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Configuring for claims authentication", this);
		SPIisWebServiceApplication.ConfigureServiceHost((ServiceHostBase)conversionServiceApplicationHost, (SPServiceAuthenticationMode)0);
		Log.TraceTag(1832023348u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Claims authentication configured", this);
		Log.TraceTag(1832023349u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Completed creating service host", this);
		return conversionServiceApplicationHost;
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return this.ToFixedTraceString(format, "Service", formatProvider);
	}
}
