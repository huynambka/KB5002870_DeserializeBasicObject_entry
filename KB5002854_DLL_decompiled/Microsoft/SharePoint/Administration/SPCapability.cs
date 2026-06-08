using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

public class SPCapability
{
	internal static SPCapability Unknown = new SPCapability(Guid.Empty, string.Empty, null, SPCapabilityStatus.Unavailable);

	public string Name { get; private set; }

	public SPCapabilityStatus Status { get; private set; }

	public string Message { get; private set; }

	internal string ID { get; private set; }

	internal Version Version { get; private set; }

	internal SPCapabilityType Type { get; private set; }

	internal List<SPCapability> SubCapabilities { get; private set; }

	public SPCapability(string name, SPCapabilityStatus capabilityStatus, string message)
		: this(Guid.Empty.ToString(), name, null, capabilityStatus, SPCapabilityType.Capability, message)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(2433228u, ULSCat.msoulscat_WSS_AppMarketplace, "name", typeof(ArgumentNullException));
		}
		if (capabilityStatus == SPCapabilityStatus.Disabled && string.IsNullOrWhiteSpace(message))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(2433229u, ULSCat.msoulscat_WSS_AppMarketplace, "message", typeof(ArgumentException));
		}
	}

	internal SPCapability(Guid id, string name, Version version, SPCapabilityStatus status)
		: this(id.ToString("B"), name, version, status)
	{
	}

	internal SPCapability(string id, string name, Version version, SPCapabilityStatus status)
		: this(id, name, version, status, SPCapabilityType.Unknown)
	{
	}

	internal SPCapability(Guid id, string name, Version version, SPCapabilityStatus status, SPCapabilityType type)
		: this(id.ToString("B"), name, version, status, type)
	{
	}

	internal SPCapability(string id, string name, Version version, SPCapabilityStatus status, SPCapabilityType type)
		: this(id, name, version, status, type, null)
	{
	}

	internal SPCapability(string id, string name, Version version, SPCapabilityStatus status, SPCapabilityType type, string message)
	{
		ID = id;
		Name = name;
		Version = version;
		Status = status;
		Type = type;
		if (string.IsNullOrWhiteSpace(message))
		{
			if (type == SPCapabilityType.Feature)
			{
				Message = SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_AppPrerequisites_FeatureCapabilityGenericMessage", name);
			}
			else if (status == SPCapabilityStatus.Disabled)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(2470549u, ULSCat.msoulscat_WSS_AppMarketplace, "message", typeof(ArgumentException));
			}
			else
			{
				Message = message;
			}
		}
		else
		{
			Message = message;
		}
		SubCapabilities = new List<SPCapability>();
	}

	internal virtual string GetLogMessage()
	{
		StringBuilder stringBuilder = new StringBuilder();
		switch (Type)
		{
		case SPCapabilityType.Feature:
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Feature capability with ID='{0}', name='{1}', version='{2}' ", new object[3] { ID, Name, Version });
			break;
		case SPCapabilityType.Service:
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Service capability with name='{0}' ", new object[1] { Name });
			break;
		case SPCapabilityType.AutoProvisioning:
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Deployment capability with name='{0}' ", new object[1] { Name });
			break;
		case SPCapabilityType.Capability:
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "General capability with name='{0}' ", new object[1] { Name });
			break;
		default:
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Unknown capability with ID='{0}', name='{1}', version='{2}' ", new object[3] { ID, Name, Version });
			break;
		}
		switch (Status)
		{
		case SPCapabilityStatus.Enabled:
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "is enabled.");
			break;
		case SPCapabilityStatus.Disabled:
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "is not enabled.");
			break;
		case SPCapabilityStatus.UnlicensedForUser:
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "is not licensed for the current user.");
			break;
		case SPCapabilityStatus.UnlicensedForTenant:
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "is not licensed for the current tenant.");
			break;
		default:
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "is not available.");
			break;
		}
		return stringBuilder.ToString();
	}
}
