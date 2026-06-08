using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.AnalysisServices.Streaming.OnPremise;

namespace Microsoft.AnalysisServices.Streaming;

[Serializable]
public sealed class ServerConfigurationException : BaseStreamingException, ISerializable
{
	private string serverName;

	private string serverStatus;

	public string ServerName => serverName;

	public string ServerStatus => serverStatus;

	protected override int StreamingHResultCode => 0;

	internal ServerConfigurationException()
	{
		serverName = null;
		serverStatus = null;
	}

	internal ServerConfigurationException(string message)
		: base(message)
	{
		serverName = null;
		serverStatus = null;
	}

	internal ServerConfigurationException(string message, Exception innerException)
		: base(message, innerException)
	{
		serverName = null;
		serverStatus = null;
	}

	internal ServerConfigurationException(Server server)
		: base(GetErrorMessageForServer(server))
	{
		serverName = server.Name;
		serverStatus = server.Status;
	}

	internal ServerConfigurationException(Server server, string message)
		: base(message)
	{
		serverName = server.Name;
		serverStatus = server.Status;
	}

	internal ServerConfigurationException(Server server, Exception innerException)
		: base(GetErrorMessageForServer(server), innerException)
	{
		serverName = server.Name;
		serverStatus = server.Status;
	}

	internal ServerConfigurationException(Server server, string message, Exception innerException)
		: base(message, innerException)
	{
		serverName = server.Name;
		serverStatus = server.Status;
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	private ServerConfigurationException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		serverName = (string)info.GetValue("serverName", typeof(string));
		serverStatus = (string)info.GetValue("serverStatus", typeof(string));
	}

	private static string GetErrorMessageForServer(Server server)
	{
		return string.Format(CultureInfo.InvariantCulture, "Server {0} failed configuration checks (Status = {1}).", new object[2] { server.Name, server.Status });
	}

	[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		info.AddValue("serverName", serverName, typeof(string));
		info.AddValue("serverStatus", serverStatus, typeof(string));
	}
}
