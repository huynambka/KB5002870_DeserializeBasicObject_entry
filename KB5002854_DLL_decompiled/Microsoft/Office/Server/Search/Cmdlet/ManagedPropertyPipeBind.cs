using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class ManagedPropertyPipeBind : SPCmdletPipeBind<ManagedProperty>
{
	private int? pid;

	private string name;

	private ManagedProperty pipedObject;

	public ManagedPropertyPipeBind(string stringValue)
	{
		try
		{
			pid = Convert.ToInt32(stringValue);
		}
		catch (FormatException)
		{
			pid = null;
		}
		catch (OverflowException)
		{
			pid = null;
		}
		if (!pid.HasValue)
		{
			name = stringValue;
		}
	}

	public ManagedPropertyPipeBind(ManagedProperty inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(ManagedProperty managedProperty)
	{
		pid = managedProperty.PID;
		name = managedProperty.Name;
		pipedObject = managedProperty;
	}

	public override ManagedProperty Read()
	{
		return pipedObject;
	}

	public ManagedProperty Read(SearchServiceApplicationPipeBind searchAppPipeBind)
	{
		return Read(searchAppPipeBind, Guid.Empty, Guid.Empty);
	}

	public ManagedProperty Read(SearchServiceApplicationPipeBind searchAppPipeBind, Guid tenant, Guid siteCollection)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		if (pipedObject != null)
		{
			return pipedObject;
		}
		SearchServiceApplication val = null;
		if (searchAppPipeBind != null)
		{
			val = ((SPCmdletPipeBind<SearchServiceApplication>)searchAppPipeBind).Read();
		}
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2056));
		}
		Schema val2 = new Schema(val, tenant, siteCollection);
		if (pid.HasValue)
		{
			try
			{
				return val2.AllManagedProperties[pid.Value];
			}
			catch (KeyNotFoundException)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2712), new object[1] { pid.Value }));
			}
		}
		try
		{
			return val2.AllManagedProperties[name];
		}
		catch (KeyNotFoundException)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2712), new object[1] { name }));
		}
	}
}
