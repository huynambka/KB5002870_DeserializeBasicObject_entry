using System.ServiceModel.Channels;

namespace Microsoft.Office.ConversionServices.Service;

internal static class ChannelExtensionMethods
{
	internal static void CloseAndLog(this IChannel channel)
	{
		channel.Close();
		Log.TraceTag(295178u, Log.Category.ObjectModel, Log.Level.Verbose, "Proxy: Channel closed");
	}

	internal static void AbortAndLog(this IChannel channel)
	{
		channel.Abort();
		Log.TraceTag(295179u, Log.Category.ObjectModel, Log.Level.Verbose, "Proxy: Channel aborted");
	}
}
