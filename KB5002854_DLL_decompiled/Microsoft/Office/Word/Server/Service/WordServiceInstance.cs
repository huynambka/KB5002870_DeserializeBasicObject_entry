using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.ConversionServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Word.Server.Service;

[Guid("B0375BD3-7015-4C7A-A825-D664CAD7E804")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class WordServiceInstance : SPIisWebServiceInstance, IFormattable
{
	public override string TypeName => ResourceHelper.GetString(LocStringId.WordServiceInstanceTypeName);

	public WordServiceInstance()
	{
	}

	internal WordServiceInstance(string name, SPServer server, WordService service)
		: base(server, (SPIisWebService)(object)service)
	{
		Log.TraceTag(1832024422u, Log.Category.ServiceInit, Log.Level.Info, "Creating new service instance for {0:T} on server {1}", service, server);
	}

	internal static WordServiceInstance FindServiceInstance(SPServer server, bool throwIfNotFound)
	{
		WordServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)server.ServiceInstances).GetValue<WordServiceInstance>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null && throwIfNotFound)
		{
			throw new InvalidOperationException(ResourceHelper.FormatString(LocStringId.ServiceInstanceNotFound_Server, server));
		}
		return value;
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return this.ToFixedTraceString(format, ((SPPersistedObject)this).TypeName, formatProvider);
	}

	public override void Delete()
	{
		Log.TraceTag(1832024423u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: Deleting from server {1}", this, ((SPServiceInstance)this).Server);
		((SPPersistedObject)this).Delete();
	}

	public override void Provision()
	{
		Log.TraceTag(1832024424u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: Starting on server {1}", this, ((SPServiceInstance)this).Server);
		((SPIisWebServiceInstance)this).Provision();
	}

	public override void Unprovision()
	{
		Log.TraceTag(1832024425u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: Stopping on server {1}", this, ((SPServiceInstance)this).Server);
		((SPIisWebServiceInstance)this).Unprovision();
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between I4 and Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between I4 and Unknown
		if (4 != (int)serverRole)
		{
			return 2 == (int)serverRole;
		}
		return true;
	}
}
