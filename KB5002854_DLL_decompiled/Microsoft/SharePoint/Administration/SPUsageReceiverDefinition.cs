using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("85cd3815-b2c6-4a64-9bca-63a17eb06930")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUsageReceiverDefinition : SPPersistedObject
{
	[Persisted]
	private string m_ReceiverAssembly;

	[Persisted]
	private string m_ReceiverClass;

	[Persisted]
	private string m_ReceiverId;

	private SPUsageReceiver m_UsageReceiver;

	public new string Name => base.Name;

	public string ReceiverAssembly
	{
		get
		{
			return m_ReceiverAssembly;
		}
		set
		{
			m_ReceiverAssembly = value;
		}
	}

	public string ReceiverClass
	{
		get
		{
			return m_ReceiverClass;
		}
		set
		{
			m_ReceiverClass = value;
		}
	}

	internal SPUsageReceiver ReceiverObject => ReceiverObjectCore(ReceiverAssembly, ReceiverClass);

	internal string ReveiverId => m_ReceiverId;

	public SPUsageReceiverDefinition()
	{
	}

	internal SPUsageReceiverDefinition(SPUsageDefinition usageDefinition, string receiverAssembly, string receiverClass)
		: base(SPConstants.DefaultLocalObjectName, usageDefinition)
	{
		if (usageDefinition == null)
		{
			throw new ArgumentNullException("usageDefinition");
		}
		if (string.IsNullOrEmpty(receiverAssembly))
		{
			throw new ArgumentNullException("receiverAssembly");
		}
		if (string.IsNullOrEmpty(receiverClass))
		{
			throw new ArgumentNullException("receiverClass");
		}
		m_ReceiverAssembly = receiverAssembly.Trim();
		m_ReceiverClass = receiverClass.Trim();
		m_ReceiverId = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}", new object[2] { m_ReceiverClass, m_ReceiverAssembly }).ToLower(CultureInfo.InvariantCulture);
	}

	internal SPUsageReceiver ReceiverObjectCore(string receiverAssembly, string receiverClass)
	{
		if (m_UsageReceiver == null)
		{
			Assembly assembly = null;
			Type type = null;
			try
			{
				assembly = Assembly.Load(receiverAssembly);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(943207536u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Failed to load assembly '{0}' for SPUsageReceiver '{1}'. Error message: {2}", receiverAssembly, TypeName, ex.Message);
				throw;
			}
			try
			{
				type = assembly.GetType(receiverClass);
				object obj = Activator.CreateInstance(type);
				m_UsageReceiver = (SPUsageReceiver)obj;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(943207537u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Failed to create type '{0}' of assembly '{1}' for SPUsageReceiver '{2}'. Error message: {3}", receiverClass, receiverAssembly, TypeName, ex2.Message);
				throw;
			}
		}
		return m_UsageReceiver;
	}

	internal static string GetReceiverId(Type receiverType)
	{
		if (receiverType == null)
		{
			return string.Empty;
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}\\{1}", new object[2]
		{
			receiverType.FullName,
			receiverType.Assembly.FullName
		}).ToLower(CultureInfo.InvariantCulture);
	}
}
